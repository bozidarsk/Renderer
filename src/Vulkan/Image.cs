using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to an image object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImage.html">VkImage</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Image : VulkanObject<Image>
{
	private readonly ImageHandle image;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override ImageHandle Handle => image;
	public override ObjectType Type => ObjectType.Image;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	private MemoryRequirements? memoryRequirements = null;
	// DOCS vkGetImageMemoryRequirements
	public MemoryRequirements MemoryRequirements
	{
		get
		{
			if (this.memoryRequirements != null)
				return this.memoryRequirements.Value;

			vkGetImageMemoryRequirements(device.Handle, image, out MemoryRequirements memoryRequirements);
			this.memoryRequirements = memoryRequirements;

			return memoryRequirements;
		}
	}

	// DOCS vkDestroyImage
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyImage(device.Handle, image, allocator?.Handle ?? default);
	}

	internal Image(ImageHandle image, Device device, AllocationCallbacks? allocator)
	{
		this.image = image;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
