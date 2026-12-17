using System;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created image view.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageViewCreateInfo.html">VkImageViewCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ImageViewCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.ImageViewCreateInfo;
	public readonly nint Next;
	public readonly ImageViewCreateFlags Flags;
	private readonly ImageHandle image;
	public readonly ImageViewType ViewType;
	public readonly Format Format;
	public readonly ComponentMapping Components;
	public readonly ImageSubresourceRange SubresourceRange;

	public Image Image => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Create an image view from an existing image.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateImageView.html">vkCreateImageView</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public ImageView CreateImageView(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateImageView(device.Handle, in this, allocator?.Handle ?? default, out ImageViewHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public ImageViewCreateInfo(
		ImageViewCreateFlags flags,
		Image image,
		ImageViewType viewType,
		Format format,
		ComponentMapping components,
		ImageSubresourceRange subresourceRange
	)
	{
		this.Flags = flags;
		this.image = image.Handle;
		this.ViewType = viewType;
		this.Format = format;
		this.Components = components;
		this.SubresourceRange = subresourceRange;
	}
}
