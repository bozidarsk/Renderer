namespace Vulkan;

/// <summary>
/// Bitmask specifying which types of events cause a debug messenger callback.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsMessageTypeFlagBitsEXT.html">VkDebugUtilsMessageTypeFlagBitsEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DebugUtilsMessageType : uint
{
	General = 0x00000001,
	Validation = 0x00000002,
	Performance = 0x00000004,
	DeviceAddressBinding = 0x00000008,
}
