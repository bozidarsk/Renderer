namespace Vulkan;

/// <summary>
/// Bitmask specifying behavior of the queue.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDeviceQueueCreateFlagBits.html">VkDeviceQueueCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DeviceQueueCreateFlags : uint
{
	Protected = 0x00000001,
}
