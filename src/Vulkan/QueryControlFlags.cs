namespace Vulkan;

/// <summary>
/// Bitmask specifying constraints on a query.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryControlFlagBits.html">VkQueryControlFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum QueryControlFlags : uint
{
	Precise = 0x00000001,
}
