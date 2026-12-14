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
public sealed class ImageView : IDisposable
{
	private readonly ImageViewHandle imageView;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal ImageViewHandle Handle => imageView;

	public void Dispose()
	{
		vkDestroyImageView(device.Handle, imageView, allocator?.Handle ?? default);
	}

	public override string ToString() => imageView.ToString();

	internal ImageView(ImageViewHandle imageView, Device device, AllocationCallbacks? allocator) =>
		(this.imageView, this.device, this.allocator) = (imageView, device, allocator)
	;
}
