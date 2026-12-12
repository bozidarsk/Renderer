namespace Vulkan;

/// <summary>
/// Bitmask specifying which severities of events cause a debug messenger callback.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsMessageSeverityFlagBitsEXT.html">VkDebugUtilsMessageSeverityFlagBitsEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DebugUtilsMessageSeverity : uint
{
	Verbose = 0x00000001,
	Info = 0x00000010,
	Warning = 0x00000100,
	Error = 0x00001000,
}
