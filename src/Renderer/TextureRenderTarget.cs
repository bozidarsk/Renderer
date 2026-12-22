using System;
using System.Threading.Tasks;

using Vulkan;

namespace Renderer;

public class TextureRenderTarget : RenderTarget
{
	public Texture ColorTexture { get; }
	public Texture DepthTexture { get; }

	protected override void Free()
	{
		base.Free();

		renderer.ToBeDisposed(ColorTexture);
		renderer.ToBeDisposed(DepthTexture);
	}

	public static async Task<TextureRenderTarget> CreateAsync(int width, int height)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		var colorTexture = Texture.Create(width, height, format: Format.R8G8B8A8UNorm, usage: ImageUsage.ColorAttachment | ImageUsage.Sampled, aspect: ImageAspect.Color);
		var depthTexture = Texture.Create(width, height, format: Format.D32SFloat, usage: ImageUsage.DepthStencilAttachment, aspect: ImageAspect.Depth);

		var frame = new Frame(
			width,
			height,
			colorAttachments: [
				new(
					colorTexture,
					AttachmentLoadOp.Clear,
					AttachmentStoreOp.Store,
					new ClearValue(new ClearColorValue(0f, 0f, 0f, 0f)),
					null
				)
			],
			depthAttachment: new(
				depthTexture,
				AttachmentLoadOp.Clear,
				AttachmentStoreOp.DontCare,
				new ClearValue(new ClearDepthStencilValue(depth: 0, stencil: 0)),
				null
			),
			stencilAttachment: null,
			beginDependencies:
			[
				new TextureDependency(
					colorTexture,
					ImageLayout.ShaderReadOnlyOptimal,
					ImageLayout.ColorAttachmentOptimal,
					PipelineStage2.None,
					Access2.None,
					PipelineStage2.ColorAttachmentOutput,
					Access2.ColorAttachmentWrite
				)
			],
			endDependencies:
			[
				new TextureDependency(
					colorTexture,
					ImageLayout.ColorAttachmentOptimal,
					ImageLayout.ShaderReadOnlyOptimal,
					PipelineStage2.ColorAttachmentOutput,
					Access2.ColorAttachmentWrite,
					PipelineStage2.BottomOfPipe,
					Access2.None
				)
			]
		);

		await colorTexture.TransitionLayout(ImageLayout.Undefined, ImageLayout.ShaderReadOnlyOptimal);
		await depthTexture.TransitionLayout(ImageLayout.Undefined, ImageLayout.DepthAttachmentOptimal);

		return new(frame, colorTexture, depthTexture);
	}

	internal TextureRenderTarget(
		Frame frame,
		Texture colorTexture,
		Texture depthTexture
	) : base([frame])
	{
		this.ColorTexture = colorTexture;
		this.DepthTexture = depthTexture;
	}
}
