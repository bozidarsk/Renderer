namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryResultFlagBits.html">VkQueryResultFlagBits</see>
///  - Bitmask specifying how and when query results are returned.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum QueryResultFlags : uint
{
	Bits64 = 0x00000001,
	Wait = 0x00000002,
	WithAvailability = 0x00000004,
	Partial = 0x00000008,
	WithStatusKhr = 0x00000010,
}
