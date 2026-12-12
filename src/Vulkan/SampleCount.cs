namespace Vulkan;

/// <summary>
/// Bitmask specifying sample counts supported for an image used for storage operations.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSampleCountFlagBits.html">VkSampleCountFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SampleCount : uint
{
	Bit1 = 0x00000001,
	Bit2 = 0x00000002,
	Bit4 = 0x00000004,
	Bit8 = 0x00000008,
	Bit16 = 0x00000010,
	Bit32 = 0x00000020,
	Bit64 = 0x00000040,
}
