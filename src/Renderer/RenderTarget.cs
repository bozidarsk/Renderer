using System;
using System.Linq;
using System.Threading.Tasks;

using Vulkan;

namespace Renderer;

public class RenderTarget : Asset
{
	private uint currentFrame = 0;

	internal Frame[] Frames { private protected set; get; }

	internal virtual void Present() { }

	internal virtual async Task<Frame> GetNextFrameAsync()
	{
		var frame = Frames[currentFrame];

		if (++currentFrame >= Frames.Length)
			currentFrame = 0;

		return frame;
	}

	protected override void Free()
	{
		foreach (var x in Frames)
			Renderer.ToBeDisposed(x);
	}

	public static RenderTarget Create(params Frame[] frames)
	{
		if (frames == null)
			throw new ArgumentNullException();

		return new(frames);
	}

	internal RenderTarget(Frame[] frames)
	{
		this.Frames = frames;
	}

	public class Dependency
	{
		public PipelineStage2 SourceStage { get; }
		public Access2 SourceAccess { get; }
		public PipelineStage2 DestinationStage { get; }
		public Access2 DestinationAccess { get; }

		internal MemoryBarrier2 CreateMemoryBarrier() => new(
			srcStage: SourceStage,
			srcAccess: SourceAccess,
			dstStage: DestinationStage,
			dstAccess: DestinationAccess
		);

		public Dependency(
			PipelineStage2 sourceStage,
			Access2 sourceAccess,
			PipelineStage2 destinationStage,
			Access2 destinationAccess
		)
		{
			this.SourceStage = sourceStage;
			this.SourceAccess = sourceAccess;
			this.DestinationStage = destinationStage;
			this.DestinationAccess = destinationAccess;
		}
	}

	public class TextureDependency : Dependency
	{
		public ImageLayout OldLayout { get; }
		public ImageLayout NewLayout { get; }

		internal Image Image { get; }
		internal ImageAspect Aspect { get; }

		new internal ImageMemoryBarrier2 CreateMemoryBarrier() => new(
			srcStage: SourceStage,
			srcAccess: SourceAccess,
			dstStage: DestinationStage,
			dstAccess: DestinationAccess,
			oldLayout: OldLayout,
			newLayout: NewLayout,
			srcQueueFamilyIndex: ~0u,
			dstQueueFamilyIndex: ~0u,
			image: Image,
			subresourceRange: new ImageSubresourceRange(Aspect, 0, 1, 0, 1)
		);

		internal TextureDependency(
			Texture texture,
			ImageLayout oldLayout,
			ImageLayout newLayout,
			PipelineStage2 sourceStage,
			Access2 sourceAccess,
			PipelineStage2 destinationStage,
			Access2 destinationAccess
		) : this(texture.Image, texture.Aspect, oldLayout, newLayout, sourceStage, sourceAccess, destinationStage, destinationAccess)
		{
		}

		internal TextureDependency(
			Image image,
			ImageAspect aspect,
			ImageLayout oldLayout,
			ImageLayout newLayout,
			PipelineStage2 sourceStage,
			Access2 sourceAccess,
			PipelineStage2 destinationStage,
			Access2 destinationAccess
		) : base(sourceStage, sourceAccess, destinationStage, destinationAccess)
		{
			this.Image = image;
			this.Aspect = aspect;
			this.OldLayout = oldLayout;
			this.NewLayout = newLayout;
		}
	}

	public class BufferDependency : Dependency
	{
		internal Vulkan.Buffer Buffer { get; }
		internal DeviceSize Size { get; }

		new internal BufferMemoryBarrier2 CreateMemoryBarrier() => new(
			srcStage: SourceStage,
			srcAccess: SourceAccess,
			dstStage: DestinationStage,
			dstAccess: DestinationAccess,
			srcQueueFamilyIndex: ~0u,
			dstQueueFamilyIndex: ~0u,
			buffer: Buffer,
			offset: 0,
			size: Size
		);

		public BufferDependency(
			Buffer buffer,
			PipelineStage2 sourceStage,
			Access2 sourceAccess,
			PipelineStage2 destinationStage,
			Access2 destinationAccess
		) : this(buffer.VkBuffer, buffer.Size, sourceStage, sourceAccess, destinationStage, destinationAccess)
		{
		}

		internal BufferDependency(
			Vulkan.Buffer buffer,
			DeviceSize size,
			PipelineStage2 sourceStage,
			Access2 sourceAccess,
			PipelineStage2 destinationStage,
			Access2 destinationAccess
		) : base(sourceStage, sourceAccess, destinationStage, destinationAccess)
		{
			this.Buffer = buffer;
			this.Size = size;
		}
	}

	public class Attachment
	{
		public AttachmentLoadOp LoadOp { get; }
		public AttachmentStoreOp StoreOp { get; }
		public ClearValue ClearValue { get; }
		public PipelineColorBlendAttachmentState? Blending { get; }

		internal ImageView ImageView { get; }
		internal Format Format { get; }

		public Attachment(
			Texture texture,
			AttachmentLoadOp loadOp,
			AttachmentStoreOp storeOp,
			ClearValue clearValue,
			PipelineColorBlendAttachmentState? blending
		) : this(texture.ImageView, texture.Format, loadOp, storeOp, clearValue, blending)
		{
		}

		internal Attachment(
			ImageView imageView,
			Format format,
			AttachmentLoadOp loadOp,
			AttachmentStoreOp storeOp,
			ClearValue clearValue,
			PipelineColorBlendAttachmentState? blending
		)
		{
			this.ImageView = imageView;
			this.Format = format;
			this.LoadOp = loadOp;
			this.StoreOp = storeOp;
			this.ClearValue = clearValue;
			this.Blending = blending;
		}
 	}

	public class Frame : IDisposable
	{
		public int Width { get; }
		public int Height { get; }
		public Attachment[] ColorAttachments { get; }
		public Attachment? DepthAttachment { get; }
		public Attachment? StencilAttachment { get; }
		public Dependency[] BeginDependencies { get; }
		public Dependency[] EndDependencies { get; }

		internal Extent2D Extent { get; }
		internal RenderingInfo RenderingInfo { get; }
		internal DependencyInfo BeginDependencyInfo { get; }
		internal DependencyInfo EndDependencyInfo { get; }

		public void Dispose()
		{
			RenderingInfo.Dispose();
			BeginDependencyInfo.Dispose();
			EndDependencyInfo.Dispose();
		}

		public Frame(
			int width,
			int height,
			Attachment[] colorAttachments,
			Attachment? depthAttachment,
			Attachment? stencilAttachment,
			Dependency[] beginDependencies,
			Dependency[] endDependencies
		)
		{
			if (width <= 0 || height <= 0)
				throw new ArgumentOutOfRangeException();

			if (colorAttachments == null || beginDependencies == null || endDependencies == null)
				throw new ArgumentNullException();

			this.Width = width;
			this.Height = height;
			this.ColorAttachments = colorAttachments;
			this.DepthAttachment = depthAttachment;
			this.StencilAttachment = stencilAttachment;
			this.BeginDependencies = beginDependencies;
			this.EndDependencies = endDependencies;

			this.Extent = new Extent2D((uint)width, (uint)height);

			this.RenderingInfo = new RenderingInfo(
				flags: default,
				renderArea: new(offset: new(0, 0), extent: this.Extent),
				layerCount: 1,
				viewMask: 0,
				colorAttachments: this.ColorAttachments.Select(x => new RenderingAttachmentInfo(
						imageView: x.ImageView,
						imageLayout: ImageLayout.ColorAttachmentOptimal,
						resolveMode: ResolveMode.None,
						resolveImageView: null,
						resolveImageLayout: ImageLayout.Undefined,
						loadOp: x.LoadOp,
						storeOp: x.StoreOp,
						clearValue: x.ClearValue
					)
				).ToArray(),
				depthAttachment: (this.DepthAttachment != null)
					? new RenderingAttachmentInfo(
						imageView: this.DepthAttachment.ImageView,
						imageLayout: ImageLayout.DepthAttachmentOptimal,
						resolveMode: ResolveMode.None,
						resolveImageView: null,
						resolveImageLayout: ImageLayout.Undefined,
						loadOp: this.DepthAttachment.LoadOp,
						storeOp: this.DepthAttachment.StoreOp,
						clearValue: this.DepthAttachment.ClearValue
					)
					: null,
				stencilAttachment: (this.StencilAttachment != null)
					? new RenderingAttachmentInfo(
						imageView: this.StencilAttachment.ImageView,
						imageLayout: ImageLayout.StencilAttachmentOptimal,
						resolveMode: ResolveMode.None,
						resolveImageView: null,
						resolveImageLayout: ImageLayout.Undefined,
						loadOp: this.StencilAttachment.LoadOp,
						storeOp: this.StencilAttachment.StoreOp,
						clearValue: this.StencilAttachment.ClearValue
					)
					: null
			);

			this.BeginDependencyInfo = new DependencyInfo(
				dependencyFlags: default,
				memoryBarriers: this.BeginDependencies
					.Where(x => x is not BufferDependency && x is not TextureDependency)
					.Select(x => x.CreateMemoryBarrier())
					.ToArray(),
				bufferMemoryBarriers: this.BeginDependencies
					.OfType<BufferDependency>()
					.Select(x => x.CreateMemoryBarrier())
					.ToArray(),
				imageMemoryBarriers: this.BeginDependencies
					.OfType<TextureDependency>()
					.Select(x => x.CreateMemoryBarrier())
					.ToArray()
			);

			this.EndDependencyInfo = new DependencyInfo(
				dependencyFlags: default,
				memoryBarriers: this.EndDependencies
					.Where(x => x is not BufferDependency && x is not TextureDependency)
					.Select(x => x.CreateMemoryBarrier())
					.ToArray(),
				bufferMemoryBarriers: this.EndDependencies
					.OfType<BufferDependency>()
					.Select(x => x.CreateMemoryBarrier())
					.ToArray(),
				imageMemoryBarriers: this.EndDependencies
					.OfType<TextureDependency>()
					.Select(x => x.CreateMemoryBarrier())
					.ToArray()
			);
		}
	}
}
