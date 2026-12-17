namespace Vulkan;

/// <summary>
/// Bitmask specifying query pool properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryPoolCreateFlagBits.html">VkQueryPoolCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum QueryPoolCreateFlags : uint
{
	/// <remarks>Provided by: VK_KHR_maintenance9</remarks>
	ResetKHR = 0x00000001,
}
