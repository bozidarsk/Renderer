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
public sealed class Image : IDisposable
{
	private readonly ImageHandle image;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal ImageHandle Handle => image;

	public MemoryRequirements MemoryRequirements
	{
		get
		{
			vkGetImageMemoryRequirements(device.Handle, image, out MemoryRequirements requirements);
			return requirements;
		}
	}

	public void Dispose()
	{
		vkDestroyImage(device.Handle, image, allocator?.Handle ?? default);
	}

	public override string ToString() => image.ToString();

	internal Image(ImageHandle image, Device device, AllocationCallbacks? allocator) =>
		(this.image, this.device, this.allocator) = (image, device, allocator)
	;
}
