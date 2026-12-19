using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Vulkan;

namespace Renderer;

public class Texture : Asset
{
	public int Width { get; }
	public int Height { get; }
	public int Depth { get; }
	public Format Format { get; }
	public ImageType Type { get; }
	public ImageUsage Usage { get; }
	public ImageAspect Aspect { get; }

	internal Image Image { get; }
	internal ImageView ImageView { get; }
	internal DeviceMemory ImageMemory { get; }
	internal Sampler Sampler { get; }

	private static readonly Dictionary<ImageLayout, (Access, PipelineStage)> imageTransitionParameters = new()
	{
		{ ImageLayout.ColorAttachmentOptimal, (Access.ColorAttachmentWrite, PipelineStage.ColorAttachmentOutput) },
		{ ImageLayout.DepthAttachmentOptimal, (Access.DepthStencilAttachmentRead | Access.DepthStencilAttachmentWrite, PipelineStage.EarlyFragmentTests) },
		{ ImageLayout.PresentSrcKHR, (Access.None, PipelineStage.BottomOfPipe) },
		{ ImageLayout.ShaderReadOnlyOptimal, (Access.ShaderRead, PipelineStage.FragmentShader) },
		{ ImageLayout.TransferDstOptimal, (Access.TransferWrite, PipelineStage.Transfer) },
		{ ImageLayout.TransferSrcOptimal, (Access.TransferRead, PipelineStage.Transfer) },
		{ ImageLayout.Undefined, (0, PipelineStage.TopOfPipe) },
	};

	protected override void Free()
	{
		renderer.ToBeDisposed(Sampler);
		renderer.ToBeDisposed(ImageView);
		renderer.ToBeDisposed(Image);
		renderer.ToBeDisposed(ImageMemory);
	}

	public async Task CopyToAsync(Buffer destination, ulong? bufferOffset = null, Offset3D? imageOffset = null, Extent3D? imageExtent = null)
	{
		if (destination == null)
			throw new ArgumentNullException();

		var region = new BufferImageCopy(
			bufferOffset: bufferOffset ?? 0,
			bufferRowLength: 0,
			bufferImageHeight: 0,
			imageSubresource: new(
				aspect: this.Aspect,
				mipLevel: 0,
				baseArrayLayer: 0,
				layerCount: 1
			),
			imageOffset: imageOffset ?? new(x: 0, y: 0, z: 0),
			imageExtent: imageExtent ?? new(width: (uint)this.Width, height: (uint)this.Height, depth: (uint)this.Depth)
		);

		await renderer.TransferQueueContext.SubmitAsync(cmd => cmd.CopyImageToBuffer(this.Image, destination.VkBuffer, ImageLayout.TransferSrcOptimal, region));
	}

	public async Task TransitionLayout(ImageLayout from, ImageLayout to)
	{
		if (!imageTransitionParameters.TryGetValue(from, out var sourceTransitionParametes) || !imageTransitionParameters.TryGetValue(to, out var destinationTransitionParametes))
			throw new InvalidOperationException($"Unsupported layer transition from '{from}' to '{to}'.");

		(Access sourceAccess, PipelineStage sourceStage) = sourceTransitionParametes;
		(Access destinationAccess, PipelineStage destinationStage) = destinationTransitionParametes;

		var barrier = new ImageMemoryBarrier(
			srcAccess: sourceAccess,
			dstAccess: destinationAccess,
			oldLayout: from,
			newLayout: to,
			srcQueueFamilyIndex: ~0u,
			dstQueueFamilyIndex: ~0u,
			image: Image,
			subresourceRange: new(
				aspect: Aspect,
				baseMipLevel: 0,
				levelCount: 1,
				baseArrayLayer: 0,
				layerCount: 1
			)
		);

		await renderer.TransferQueueContext.SubmitAsync(cmd =>
			cmd.PipelineBarrier(
				srcStage: sourceStage,
				dstStage: destinationStage,
				dependencyFlags: default,
				memoryBarriers: null,
				bufferMemoryBarriers: null,
				imageMemoryBarriers: [barrier]
			)
		);
	}

	public static Texture Create(int width, int height, Format format, ImageUsage usage, ImageAspect aspect)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		return new(width, height, 1, format, ImageType.TwoDimensional, usage, aspect);
	}

	public static Texture Create(int width, int height, int depth, Format format, ImageUsage usage, ImageAspect aspect)
	{
		if (width <= 0 || height <= 0 || depth <= 0)
			throw new ArgumentOutOfRangeException();

		return new(width, height, depth, format, ImageType.ThreeDimensional, usage, aspect);
	}

	public static async Task<Texture> CreateAsync(int width, int height, uint[] data)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		if (data == null)
			throw new ArgumentNullException();

		if (data.Length == 0)
			throw new ArgumentException("Data array must not be empty.");

		var texture = new Texture(width, height, 1, Format.B8G8R8A8UNorm, ImageType.TwoDimensional, ImageUsage.TransferDst | ImageUsage.Sampled, ImageAspect.Color);
		await texture.TransitionLayout(ImageLayout.Undefined, ImageLayout.TransferDstOptimal);

		using var buffer = await Buffer.CreateAsync(data, BufferUsage.TransferSrc);

		await buffer.CopyToAsync(texture);
		await texture.TransitionLayout(ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal);

		return texture;
	}

	public static async Task<Texture> CreateAsync(int width, int height, int depth, uint[] data)
	{
		if (width <= 0 || height <= 0 || depth <= 0)
			throw new ArgumentOutOfRangeException();

		if (data == null)
			throw new ArgumentNullException();

		if (data.Length == 0)
			throw new ArgumentException("Data array must not be empty.");

		var texture = new Texture(width, height, depth, Format.B8G8R8A8UNorm, ImageType.ThreeDimensional, ImageUsage.TransferDst | ImageUsage.Sampled, ImageAspect.Color);
		await texture.TransitionLayout(ImageLayout.Undefined, ImageLayout.TransferDstOptimal);

		using var buffer = await Buffer.CreateAsync(data, BufferUsage.TransferSrc);

		await buffer.CopyToAsync(texture);
		await texture.TransitionLayout(ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal);

		return texture;
	}

	public static async Task<Texture> CreateAsync(int width, int height, Color[] data)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		if (data == null)
			throw new ArgumentNullException();

		if (data.Length == 0)
			throw new ArgumentException("Data array must not be empty.");

		var texture = new Texture(width, height, 1, Format.R32G32B32A32SFloat, ImageType.TwoDimensional, ImageUsage.TransferDst | ImageUsage.Sampled, ImageAspect.Color);
		await texture.TransitionLayout(ImageLayout.Undefined, ImageLayout.TransferDstOptimal);

		using var buffer = await Buffer.CreateAsync(data, BufferUsage.TransferSrc);

		await buffer.CopyToAsync(texture);
		await texture.TransitionLayout(ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal);

		return texture;
	}

	public static async Task<Texture> CreateAsync(int width, int height, int depth, Color[] data)
	{
		if (width <= 0 || height <= 0 || depth <= 0)
			throw new ArgumentOutOfRangeException();

		if (data == null)
			throw new ArgumentNullException();

		if (data.Length == 0)
			throw new ArgumentException("Data array must not be empty.");

		var texture = new Texture(width, height, depth, Format.R32G32B32A32SFloat, ImageType.ThreeDimensional, ImageUsage.TransferDst | ImageUsage.Sampled, ImageAspect.Color);
		await texture.TransitionLayout(ImageLayout.Undefined, ImageLayout.TransferDstOptimal);

		using var buffer = await Buffer.CreateAsync(data, BufferUsage.TransferSrc);

		await buffer.CopyToAsync(texture);
		await texture.TransitionLayout(ImageLayout.TransferDstOptimal, ImageLayout.ShaderReadOnlyOptimal);

		return texture;
	}

	public static async Task<Texture> CreateAsync(string filename)
	{
		if (filename == null)
			throw new ArgumentNullException();

		if (!File.Exists(filename))
			throw new FileNotFoundException($"Texture file '{filename}' does not exist.");

		var extension = Path.GetExtension(filename).ToLower();

		switch (extension)
		{
			case ".png":
				var png = PNG.FromFile(filename);
				return await CreateAsync(png.Width, png.Height, png.Colors);
			default:
				throw new InvalidOperationException($"Failed to parse texture of type '{extension}'.");
		}
	}

	internal Texture(
		int width,
		int height,
		int depth,
		Format format,
		ImageType type,
		ImageUsage usage,
		ImageAspect aspect,
		Image? image = null,
		ImageView? imageView = null,
		DeviceMemory? imageMemory = null,
		Sampler? sampler = null
	)
	{
		this.Width = width;
		this.Height = height;
		this.Depth = depth;
		this.Format = format;
		this.Type = type;
		this.Usage = usage;
		this.Aspect = aspect;

		if (image == null)
		{
			using var imageCreateInfo = new ImageCreateInfo(
				flags: default,
				imageType: type,
				format: format,
				extent: new(width: (uint)this.Width, height: (uint)this.Height, depth: (uint)this.Depth),
				mipLevels: 1,
				arrayLayers: 1,
				samples: 1,
				tiling: ImageTiling.Optimal,
				usage: usage,
				sharingMode: SharingMode.Concurrent,
				queueFamilyIndices: renderer.QueueFamilyIndices,
				initialLayout: ImageLayout.Undefined
			);

			this.Image = imageCreateInfo.CreateImage(renderer.Device, renderer.Allocator);
		}
		else
		{
			this.Image = image;
		}

		if (imageMemory == null)
		{
			var mem = this.Image.MemoryRequirements;
			var imageMemoryAllocateInfo = new MemoryAllocateInfo(
				allocationSize: mem.Size,
				memoryTypeIndex: renderer.FindMemoryType(mem.MemoryType, MemoryProperty.DeviceLocal)
			);

			this.ImageMemory = imageMemoryAllocateInfo.CreateDeviceMemory(renderer.Device, renderer.Allocator);
			this.ImageMemory.Bind(this.Image);
		}
		else
		{
			this.ImageMemory = imageMemory;
		}

		if (imageView == null)
		{
			var imageViewCreateInfo = new ImageViewCreateInfo(
				flags: default,
				image: this.Image,
				viewType: this.Type switch
				{
					ImageType.OneDimensional => ImageViewType.OneDimensional,
					ImageType.TwoDimensional => ImageViewType.TwoDimensional,
					ImageType.ThreeDimensional => ImageViewType.ThreeDimensional,
					_ => throw new InvalidOperationException($"Cannot map {nameof(Vulkan.ImageType)}.{this.Type} to {nameof(Vulkan.ImageViewType)}.")
				},
				format: format,
				components: new(r: ComponentSwizzle.Identity, g: ComponentSwizzle.Identity, b: ComponentSwizzle.Identity, a: ComponentSwizzle.Identity),
				subresourceRange: new(
					aspect: aspect,
					baseMipLevel: 0,
					levelCount: 1,
					baseArrayLayer: 0,
					layerCount: 1
				)
			);

			this.ImageView = imageViewCreateInfo.CreateImageView(renderer.Device, renderer.Allocator);
		}
		else
		{
			this.ImageView = imageView;
		}

		if (sampler == null)
		{
			var filter = ((renderer.PhysicalDevice.GetFormatProperties(this.Format).OptimalTilingFeatures & FormatFeatures.SampledImageFilterLinear) != 0) ? Filter.Linear : Filter.Nearest;

			var samplerCreateInfo = new SamplerCreateInfo(
				flags: default,
				magFilter: filter,
				minFilter: filter,
				mipmapMode: SamplerMipmapMode.Linear,
				addressModeU: SamplerAddressMode.Repeat,
				addressModeV: SamplerAddressMode.Repeat,
				addressModeW: SamplerAddressMode.Repeat,
				mipLodBias: 0f,
				anisotropyEnable: false,
				maxAnisotropy: 1f,
				compareEnable: false,
				compareOp: CompareOp.Always,
				minLod: 0f,
				maxLod: 0f,
				borderColor: BorderColor.FloatOpaqueBlack,
				unnormalizedCoordinates: false
			);

			this.Sampler = samplerCreateInfo.CreateSampler(renderer.Device, renderer.Allocator);
		}
		else
		{
			this.Sampler = sampler;
	 	}
	}
}
