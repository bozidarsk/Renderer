namespace Vulkan;

/// <summary>
/// Bitmask specifying behavior of the instance.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkInstanceCreateFlagBits.html">VkInstanceCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum InstanceCreateFlags : uint
{
	/// <remarks>Provided by: VK_KHR_portability_enumeration</remarks>
	EnumeratePortabilityKHR = 0x00000001,
}
