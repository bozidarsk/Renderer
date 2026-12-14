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
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Protected = 0x00000010,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeKHR = 0x00000020,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeKHR = 0x00000040,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowNV = 0x00000100,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphARM = 0x00000400,
}
