using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying render pass instance begin info.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderingInfo.html">VkRenderingInfo</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderingInfoKHR.html">VkRenderingInfoKHR</see></term>
/// <description>Provided by: VK_KHR_dynamic_rendering</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct RenderingInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.RenderingInfo;
	public readonly nint Next;
	public readonly RenderingFlags Flags;
	public readonly Rect2D RenderArea;
	public readonly uint LayerCount;
	public readonly uint ViewMask;
	private readonly uint colorAttachmentCount;
	private readonly Box<RenderingAttachmentInfo> colorAttachments;
	private readonly Box<RenderingAttachmentInfo> depthAttachment;
	private readonly Box<RenderingAttachmentInfo> stencilAttachment;

	public RenderingAttachmentInfo[]? ColorAttachments => colorAttachments.ToArray(colorAttachmentCount);
	public RenderingAttachmentInfo DepthAttachment => depthAttachment;
	public RenderingAttachmentInfo StencilAttachment => stencilAttachment;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		colorAttachments.Dispose();
		depthAttachment.Dispose();
		stencilAttachment.Dispose();
	}

	public RenderingInfo(
		RenderingFlags flags,
		Rect2D renderArea,
		uint layerCount,
		uint viewMask,
		RenderingAttachmentInfo[]? colorAttachments,
		RenderingAttachmentInfo? depthAttachment,
		RenderingAttachmentInfo? stencilAttachment
	)
	{
		this.Flags = flags;
		this.RenderArea = renderArea;
		this.LayerCount = layerCount;
		this.ViewMask = viewMask;

		this.colorAttachmentCount = (uint)(colorAttachments?.Length ?? 0);
		this.colorAttachments = new(colorAttachments);

		this.depthAttachment = (depthAttachment != null) ? new((RenderingAttachmentInfo)depthAttachment) : default;
		this.stencilAttachment = (stencilAttachment != null) ? new((RenderingAttachmentInfo)stencilAttachment) : default;
	}
}
