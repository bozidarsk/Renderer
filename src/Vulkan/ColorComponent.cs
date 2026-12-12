namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkColorComponentFlagBits.html">VkColorComponentFlagBits</see>
///  - Bitmask controlling which components are written to the framebuffer.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum ColorComponent : uint
{
	R = 0x00000001,
	G = 0x00000002,
	B = 0x00000004,
	A = 0x00000008,
}
