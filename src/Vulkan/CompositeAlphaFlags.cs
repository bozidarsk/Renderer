namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCompositeAlphaFlagBitsKHR.html">VkCompositeAlphaFlagBitsKHR</see>
///  - Alpha compositing modes supported on a device.
/// </summary>
/// <remarks>Provided by: VK_KHR_surface</remarks>
[System.Flags]
public enum CompositeAlphaFlags : uint
{
	Opaque = 0x00000001,
	PreMultiplied = 0x00000002,
	PostMultiplied = 0x00000004,
	Inherit = 0x00000008,
}
