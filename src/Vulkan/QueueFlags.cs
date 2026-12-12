namespace Vulkan;

/// <summary>
/// Bitmask specifying capabilities of queues in a queue family.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueueFlagBits.html">VkQueueFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum QueueFlags : uint
{
	Graphics = 0x00000001,
	Compute = 0x00000002,
	Transfer = 0x00000004,
	SparseBinding = 0x00000008,
	Protected = 0x00000010,
	VideoDecode = 0x00000020,
	VideoEncode = 0x00000040,
	OpticalFlowNv = 0x00000100,
	DataGraphArm = 0x00000400,
}
