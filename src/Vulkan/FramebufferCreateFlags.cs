namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFramebufferCreateFlagBits.html">VkFramebufferCreateFlagBits</see>
///  - Bitmask specifying framebuffer properties.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum FramebufferCreateFlags : uint
{
	Imageless = 0x00000001,
	ImagelessKhr = Imageless,
}
