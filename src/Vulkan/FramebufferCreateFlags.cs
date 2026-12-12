namespace Vulkan;

/// <summary>
/// Bitmask specifying framebuffer properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFramebufferCreateFlagBits.html">VkFramebufferCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum FramebufferCreateFlags : uint
{
	Imageless = 0x00000001,
	ImagelessKhr = Imageless,
}
