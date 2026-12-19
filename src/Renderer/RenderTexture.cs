using System;
using System.Threading.Tasks;

using Vulkan;

namespace Renderer;

public class RenderTexture : Asset
{
	public RenderTarget Target { get; }
	public Texture ColorTexture { get; }
	public Texture DepthTexture { get; }

	protected override void Free()
	{
		renderer.ToBeDisposed(Target);
		renderer.ToBeDisposed(ColorTexture);
		renderer.ToBeDisposed(DepthTexture);
	}

	public static async Task<RenderTexture> CreateAsync(int width, int height)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		var colorTexture = Texture.Create(width, height, format: Format.R8G8B8A8UNorm, usage: ImageUsage.ColorAttachment | ImageUsage.Sampled, aspect: ImageAspect.Color);
		var depthTexture = Texture.Create(width, height, format: Format.D32SFloat, usage: ImageUsage.DepthStencilAttachment, aspect: ImageAspect.Depth);

		var target = RenderTarget.Create(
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
				new RenderTarget.TextureDependency(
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
				new RenderTarget.TextureDependency(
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

		return new(target, colorTexture, depthTexture);
	}

	internal RenderTexture(
		RenderTarget target,
		Texture colorTexture,
		Texture depthTexture
	)
	{
		this.Target = target;
		this.ColorTexture = colorTexture;
		this.DepthTexture = depthTexture;
	}
}
