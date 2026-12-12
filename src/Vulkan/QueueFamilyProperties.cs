namespace Vulkan;

/// <summary>
/// Structure providing information about a queue family.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueueFamilyProperties.html">VkQueueFamilyProperties</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct QueueFamilyProperties
{
	public readonly QueueFlags QueueFlags;
	public readonly uint QueueCount;
	public readonly uint TimestampValidBits;
	public readonly Extent3D MinImageTransferGranularity;
}
