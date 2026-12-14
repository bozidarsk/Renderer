namespace Vulkan;

/// <summary>
/// Bitmask specifying behavior of a submission.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubmitFlagBits.html">VkSubmitFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubmitFlagBitsKHR.html">VkSubmitFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SubmitFlags : uint
{
	Protected = 0x00000001,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ProtectedKHR = Protected,
}
