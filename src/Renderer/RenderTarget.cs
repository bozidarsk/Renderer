using System;
using System.Linq;

using Vulkan;

namespace Renderer;

public class RenderTarget : Asset
{
	public int Width { get; }
	public int Height { get; }

	public Attachment[] ColorAttachments { get; }
	public Attachment? DepthAttachment { get; }
	public Attachment? StencilAttachment { get; }
	public Dependency[] BeginDependencies { get; }
	public Dependency[] EndDependencies { get; }

	internal RenderingInfo RenderingInfo { get; }
	internal DependencyInfo BeginDependencyInfo { get; }
	internal DependencyInfo EndDependencyInfo { get; }

	protected override void Free()
	{
		renderer.ToBeDisposed(RenderingInfo);
		renderer.ToBeDisposed(BeginDependencyInfo);
		renderer.ToBeDisposed(EndDependencyInfo);
	}

	public static RenderTarget Create(int width, int height, Attachment[] colorAttachments, Attachment? depthAttachment, Attachment? stencilAttachment, Dependency[] beginDependencies, Dependency[] endDependencies)
	{
		if (width <= 0 || height <= 0)
			throw new ArgumentOutOfRangeException();

		if (colorAttachments == null || beginDependencies == null || endDependencies == null)
			throw new ArgumentNullException();

		return new(width, height, colorAttachments, depthAttachment, stencilAttachment, beginDependencies, endDependencies);
	}

	internal RenderTarget(
		int width,
		int height,
		Attachment[] colorAttachments,
		Attachment? depthAttachment,
		Attachment? stencilAttachment,
		Dependency[] beginDependencies,
		Dependency[] endDependencies,
		RenderingInfo? renderingInfo = null,
		DependencyInfo? beginDependencyInfo = null,
		DependencyInfo? endDependencyInfo = null
	)
	{
		this.Width = width;
		this.Height = height;
		this.ColorAttachments = colorAttachments;
		this.DepthAttachment = depthAttachment;
		this.StencilAttachment = stencilAttachment;
		this.BeginDependencies = beginDependencies;
		this.EndDependencies = endDependencies;

		if (renderingInfo == null)
		{
			this.RenderingInfo = new RenderingInfo(
				flags: default,
				renderArea: new(offset: new(0, 0), extent: new((uint)width, (uint)height)),
				layerCount: 1,
				viewMask: 0,
				colorAttachments: colorAttachments.Select(x => new RenderingAttachmentInfo(
						imageView: x.Texture.ImageView,
						imageLayout: ImageLayout.ColorAttachmentOptimal,
						resolveMode: ResolveMode.None,
						resolveImageView: null,
						resolveImageLayout: ImageLayout.Undefined,
						loadOp: x.LoadOp,
						storeOp: x.StoreOp,
						clearValue: x.ClearValue
					)
				).ToArray(),
				depthAttachment: (depthAttachment != null)
					? new RenderingAttachmentInfo(
						imageView: depthAttachment.Texture.ImageView,
						imageLayout: ImageLayout.DepthAttachmentOptimal,
						resolveMode: ResolveMode.None,
						resolveImageView: null,
						resolveImageLayout: ImageLayout.Undefined,
						loadOp: depthAttachment.LoadOp,
						storeOp: depthAttachment.StoreOp,
						clearValue: depthAttachment.ClearValue
					)
					: null,
				stencilAttachment: (stencilAttachment != null)
					? new RenderingAttachmentInfo(
						imageView: stencilAttachment.Texture.ImageView,
						imageLayout: ImageLayout.StencilAttachmentOptimal,
						resolveMode: ResolveMode.None,
						resolveImageView: null,
						resolveImageLayout: ImageLayout.Undefined,
						loadOp: stencilAttachment.LoadOp,
						storeOp: stencilAttachment.StoreOp,
						clearValue: stencilAttachment.ClearValue
					)
					: null
			);
		}
		else
		{
			this.RenderingInfo = (RenderingInfo)renderingInfo;
		}

		if (beginDependencyInfo == null)
		{
			this.BeginDependencyInfo = new DependencyInfo(
				dependencyFlags: default,
				memoryBarriers: beginDependencies
					.Where(x => x is not BufferDependency && x is not TextureDependency)
					.Select(x => x.Create())
					.ToArray(),
				bufferMemoryBarriers: beginDependencies
					.OfType<BufferDependency>()
					.Select(x => x.Create())
					.ToArray(),
				imageMemoryBarriers: beginDependencies
					.OfType<TextureDependency>()
					.Select(x => x.Create())
					.ToArray()
			);
		}
		else
		{
			this.BeginDependencyInfo = (DependencyInfo)beginDependencyInfo;
		}

		if (endDependencyInfo == null)
		{
			this.EndDependencyInfo = new DependencyInfo(
				dependencyFlags: default,
				memoryBarriers: endDependencies
					.Where(x => x is not BufferDependency && x is not TextureDependency)
					.Select(x => x.Create())
					.ToArray(),
				bufferMemoryBarriers: endDependencies
					.OfType<BufferDependency>()
					.Select(x => x.Create())
					.ToArray(),
				imageMemoryBarriers: endDependencies
					.OfType<TextureDependency>()
					.Select(x => x.Create())
					.ToArray()
			);
		}
		else
		{
			this.EndDependencyInfo = (DependencyInfo)endDependencyInfo;
	 	}
	}

	public record Attachment(
		Texture Texture,
		AttachmentLoadOp LoadOp,
		AttachmentStoreOp StoreOp,
		ClearValue ClearValue,
		PipelineColorBlendAttachmentState? Blending
	);

	public record Dependency(
		PipelineStage2 SourceStage,
		Access2 SourceAccess,
		PipelineStage2 DestinationStage,
		Access2 DestinationAccess
	)
	{
		internal MemoryBarrier2 Create() => new(
			srcStage: SourceStage,
			srcAccess: SourceAccess,
			dstStage: DestinationStage,
			dstAccess: DestinationAccess
		);
	}

	public record TextureDependency(
		Texture Texture,
		ImageLayout OldLayout,
		ImageLayout NewLayout,
		PipelineStage2 SourceStage,
		Access2 SourceAccess,
		PipelineStage2 DestinationStage,
		Access2 DestinationAccess
	) : Dependency(SourceStage, SourceAccess, DestinationStage, DestinationAccess)
	{
		new internal ImageMemoryBarrier2 Create() => new(
			srcStage: SourceStage,
			srcAccess: SourceAccess,
			dstStage: DestinationStage,
			dstAccess: DestinationAccess,
			oldLayout: OldLayout,
			newLayout: NewLayout,
			srcQueueFamilyIndex: ~0u,
			dstQueueFamilyIndex: ~0u,
			image: Texture.Image,
			subresourceRange: new ImageSubresourceRange(Texture.Aspect, 0, 1, 0, 1)
		);
	}

	public record BufferDependency(
		Buffer Buffer,
		PipelineStage2 SourceStage,
		Access2 SourceAccess,
		PipelineStage2 DestinationStage,
		Access2 DestinationAccess
	) : Dependency(SourceStage, SourceAccess, DestinationStage, DestinationAccess)
	{
		new internal BufferMemoryBarrier2 Create() => new(
			srcStage: SourceStage,
			srcAccess: SourceAccess,
			dstStage: DestinationStage,
			dstAccess: DestinationAccess,
			srcQueueFamilyIndex: ~0u,
			dstQueueFamilyIndex: ~0u,
			buffer: Buffer.VkBuffer,
			offset: 0,
			size: Buffer.Size
		);
	}
}
