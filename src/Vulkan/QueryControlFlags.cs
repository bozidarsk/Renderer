namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryControlFlagBits.html">VkQueryControlFlagBits</see>
///  - Bitmask specifying constraints on a query.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum QueryControlFlags : uint
{
	Precise = 0x00000001,
}
