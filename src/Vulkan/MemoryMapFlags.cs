namespace Vulkan;

/// <summary>
/// Bitmask specifying additional parameters of a memory map.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryMapFlagBits.html">VkMemoryMapFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum MemoryMapFlags : uint
{
	/// <remarks>Provided by: VK_EXT_map_memory_placed</remarks>
	PlacedEXT = 0x00000001,
}
