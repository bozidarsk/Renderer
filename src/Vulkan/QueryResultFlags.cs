namespace Vulkan;

/// <summary>
/// Bitmask specifying how and when query results are returned.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryResultFlagBits.html">VkQueryResultFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum QueryResultFlags : uint
{
	As64Bits = 0x00000001,
	Wait = 0x00000002,
	WithAvailability = 0x00000004,
	Partial = 0x00000008,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	WithStatusKHR = 0x00000010,
}
