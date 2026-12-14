using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to an image view object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageView.html">VkImageView</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class ImageView : VulkanObject<ImageView>, IDisposable
{
	private readonly ImageViewHandle imageView;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override ImageViewHandle Handle => imageView;
	public override ObjectType Type => ObjectType.ImageView;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	public void Dispose()
	{
		vkDestroyImageView(device.Handle, imageView, allocator?.Handle ?? default);
	}

	internal ImageView(ImageViewHandle imageView, Device device, AllocationCallbacks? allocator) =>
		(this.imageView, this.device, this.allocator) = (imageView, device, allocator)
	;
}
