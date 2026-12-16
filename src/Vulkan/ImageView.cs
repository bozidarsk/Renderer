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
public sealed class ImageView : VulkanObject<ImageView>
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

	/// <summary>
	/// Destroy an image view object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyImageView.html">vkDestroyImageView</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyImageView(device.Handle, imageView, allocator?.Handle ?? default);
	}

	internal ImageView(ImageViewHandle imageView, Device device, AllocationCallbacks? allocator)
	{
		this.imageView = imageView;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
