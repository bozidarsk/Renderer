using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Vulkan;

namespace Renderer;

public class SurfaceRenderTarget : RenderTarget
{
	public Extent2D Extent { private set; get; }

	private readonly Surface surface;
	private Swapchain swapchain;
	private (Image Image, ImageView ImageView)[] swapchainImages;
	private Texture[] depthTextures;
	private Fence[] imageAvailableFences;

	private uint imageIndex, currentFrame = 0;

	private static readonly Dictionary<GLFW.Window, SurfaceRenderTarget> glfwWindows = [];

	internal override void Present() => renderer.PresentationQueueContext.Present(swapchains: [swapchain], imageIndices: [imageIndex]);

	internal override async Task<Frame> GetNextFrameAsync()
	{
		uint frameIndex = currentFrame;

		imageIndex = swapchain.GetNextImage(semaphore: null, fence: imageAvailableFences[frameIndex]);

		await Task.Run(() =>
			{
				imageAvailableFences[frameIndex].Wait();
				imageAvailableFences[frameIndex].Reset();
			}
		);

		if (++currentFrame >= Frames.Length)
			currentFrame = 0;

		return Frames[imageIndex];
	}

	protected override void Free()
	{
		base.Free();

		foreach (var x in imageAvailableFences)
			renderer.ToBeDisposed(x);

		foreach (var x in depthTextures)
			renderer.ToBeDisposed(x);

		foreach ((var _, var imageView) in swapchainImages)
			renderer.ToBeDisposed(imageView);

		renderer.ToBeDisposed(swapchain);
		renderer.ToBeDisposed(surface);
	}

	private void Resize(int width, int height)
	{
		foreach (var x in Frames)
			renderer.ToBeDisposed(x);

		if (imageAvailableFences != null)
			foreach (var x in imageAvailableFences)
				renderer.ToBeDisposed(x);

		if (swapchainImages != null)
			foreach ((var _, var imageView) in swapchainImages)
				renderer.ToBeDisposed(imageView);

		swapchain?.Dispose();

		SwapchainProperties swapchainProperties = new(renderer.PhysicalDevice, surface);
		SurfaceFormat surfaceFormat = swapchainProperties.GetSurfaceFormat(Format.R8G8B8A8SRGB, ColorSpace.SRGBNonlinearKHR);
		var swapchainImageExtent = swapchainProperties.GetExtent(width, height);
		var swapchainImageFormat = surfaceFormat.Format;

		Extent = swapchainImageExtent;

		PresentMode presentMode = swapchainProperties.GetPresentMode(PresentMode.MailboxKHR);
		uint imageCount = swapchainProperties.Capabilities.MinImageCount + 1;

		if (swapchainProperties.Capabilities.MaxImageCount > 0 && imageCount > swapchainProperties.Capabilities.MaxImageCount)
			imageCount = swapchainProperties.Capabilities.MaxImageCount;

		using var swapchainCreateInfo = new SwapchainCreateInfo(
			flags: default,
			surface: surface,
			minImageCount: imageCount,
			imageFormat: swapchainImageFormat,
			imageColorSpace: surfaceFormat.ColorSpace,
			imageExtent: swapchainImageExtent,
			imageArrayLayers: 1,
			imageUsage: ImageUsage.ColorAttachment,
			imageSharingMode: SharingMode.Concurrent,
			queueFamilyIndices: renderer.QueueFamilyIndices,
			preTransform: swapchainProperties.Capabilities.CurrentTransform,
			compositeAlpha: CompositeAlphaFlags.OpaqueKHR,
			presentMode: presentMode,
			clipped: true,
			oldSwapchain: default
		);

		swapchain = swapchainCreateInfo.CreateSwapchain(renderer.Device, renderer.Allocator);

		var images = swapchain.GetImages();
		var imageViews = images
			.Select(x =>
				{
					var imageViewCreateInfo = new ImageViewCreateInfo(
						flags: default,
						image: x,
						viewType: ImageViewType.TwoDimensional,
						format: swapchainImageFormat,
						components: new(r: ComponentSwizzle.Identity, g: ComponentSwizzle.Identity, b: ComponentSwizzle.Identity, a: ComponentSwizzle.Identity),
						subresourceRange: new(
							aspect: ImageAspect.Color,
							baseMipLevel: 0,
							levelCount: 1,
							baseArrayLayer: 0,
							layerCount: 1
						)
					);

					return imageViewCreateInfo.CreateImageView(renderer.Device, renderer.Allocator);
				}
			)
			.ToArray()
		;

		swapchainImages = Enumerable
			.Range(0, images.Length)
			.Select(x => (images[x], imageViews[x]))
			.ToArray()
		;

		var depthFormat = renderer.FindSupportedFormat(
			[Format.D32SFloat, Format.D32SFloatS8UInt, Format.D24UNormS8UInt],
			ImageTiling.Optimal,
			FormatFeatures.DepthStencilAttachment
		);

		depthTextures = Enumerable
			.Range(0, swapchainImages.Length)
			.Select(x => new Texture((int)swapchainImageExtent.Width, (int)swapchainImageExtent.Height, 1, depthFormat, ImageType.TwoDimensional, ImageUsage.DepthStencilAttachment | ImageUsage.Sampled, ImageAspect.Depth))
			.ToArray()
		;

		Frames = Enumerable
			.Range(0, swapchainImages.Length)
			.Select(x =>
				new Frame(
					width: (int)swapchainImageExtent.Width,
					height: (int)swapchainImageExtent.Height,
					colorAttachments:
					[
						new(
							imageView: swapchainImages[x].ImageView,
							format: swapchainImageFormat,
							loadOp: AttachmentLoadOp.Clear,
							storeOp: AttachmentStoreOp.Store,
							clearValue: new ClearValue(new ClearColorValue(0f, 0f, 0f, 0f)),
							blending: null
						)
					],
					depthAttachment: new(
						texture: depthTextures[x],
						loadOp: AttachmentLoadOp.Clear,
						storeOp: AttachmentStoreOp.DontCare,
						clearValue: new ClearValue(new ClearDepthStencilValue(0f, 0)),
						blending: null
					),
					stencilAttachment: null,
					beginDependencies:
					[
						new TextureDependency(
							swapchainImages[x].Image,
							ImageAspect.Color,
							ImageLayout.Undefined,
							ImageLayout.ColorAttachmentOptimal,
							PipelineStage2.None,
							Access2.None,
							PipelineStage2.ColorAttachmentOutput,
							Access2.ColorAttachmentWrite
						),
						new TextureDependency(
							depthTextures[x],
							ImageLayout.Undefined,
							ImageLayout.DepthAttachmentOptimal,
							PipelineStage2.None,
							Access2.None,
							PipelineStage2.EarlyFragmentTests,
							Access2.DepthStencilAttachmentRead | Access2.DepthStencilAttachmentWrite
						)
					],
					endDependencies:
					[
						new TextureDependency(
							swapchainImages[x].Image,
							ImageAspect.Color,
							ImageLayout.ColorAttachmentOptimal,
							ImageLayout.PresentSrcKHR,
							PipelineStage2.ColorAttachmentOutput,
							Access2.ColorAttachmentWrite,
							PipelineStage2.BottomOfPipe,
							Access2.None
						)
					]
				)
			)
			.ToArray()
		;

		var fenceCreateInfo = new FenceCreateInfo(
			flags: default
		);

		imageAvailableFences = new Fence[Frames.Length];

		for (int i = 0; i < Frames.Length; i++)
			imageAvailableFences[i] = fenceCreateInfo.CreateFence(renderer.Device, renderer.Allocator);
	}

	// overloads here for other surface types (wayland, x11, sdl, ...)
	public static SurfaceRenderTarget Create(GLFW.Window window)
	{
		if (!glfwWindows.TryGetValue(window, out var target))
		{
			(int width, int height) = window.FramebufferSize;

			target = new(renderer => renderer.Instance.CreateSurface(window));
			target.Resize(width, height);

			window.OnFramebufferSize += (s, e) => target.Resize(e.Width, e.Height);
		}

		return target;
	}

	internal SurfaceRenderTarget(Func<Renderer, Surface> createSurface) : base([])
	{
		this.surface = createSurface(renderer);

		this.swapchain = null!;
		this.swapchainImages = null!;
		this.depthTextures = null!;
		this.imageAvailableFences = null!;
	}
}
