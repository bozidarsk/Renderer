using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying attachment information.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderingAttachmentInfo.html">VkRenderingAttachmentInfo</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderingAttachmentInfoKHR.html">VkRenderingAttachmentInfoKHR</see></term>
/// <description>Provided by: VK_KHR_dynamic_rendering</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct RenderingAttachmentInfo : IChainable
{
	public readonly StructureType Type = StructureType.RenderingAttachmentInfo;
	public readonly nint Next;
	private readonly ImageViewHandle imageView;
	public readonly ImageLayout ImageLayout;
	public readonly ResolveMode ResolveMode;
	private readonly ImageViewHandle resolveImageView;
	public readonly ImageLayout ResolveImageLayout;
	public readonly AttachmentLoadOp LoadOp;
	public readonly AttachmentStoreOp StoreOp;
	public readonly ClearValue ClearValue;

	public ImageView ImageView => throw new NotImplementedException(); // cannot get allocator and device params
	public ImageView ResolveImageView => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public RenderingAttachmentInfo(
		ImageView imageView,
		ImageLayout imageLayout,
		ResolveMode resolveMode,
		ImageView? resolveImageView,
		ImageLayout resolveImageLayout,
		AttachmentLoadOp loadOp,
		AttachmentStoreOp storeOp,
		ClearValue clearValue
	)
	{
		this.imageView = imageView.Handle;
		this.ImageLayout = imageLayout;
		this.ResolveMode = resolveMode;
		this.resolveImageView = resolveImageView?.Handle ?? default;
		this.ResolveImageLayout = resolveImageLayout;
		this.LoadOp = loadOp;
		this.StoreOp = storeOp;
		this.ClearValue = clearValue;
	}
}
