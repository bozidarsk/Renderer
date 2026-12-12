namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueueFamilyProperties.html">VkQueueFamilyProperties</see>
///  - Structure providing information about a queue family.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct QueueFamilyProperties
{
	public readonly QueueFlags QueueFlags;
	public readonly uint QueueCount;
	public readonly uint TimestampValidBits;
	public readonly Extent3D MinImageTransferGranularity;
}
