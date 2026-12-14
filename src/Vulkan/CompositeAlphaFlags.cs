namespace Vulkan;

/// <summary>
/// Alpha compositing modes supported on a device.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCompositeAlphaFlagBitsKHR.html">VkCompositeAlphaFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum CompositeAlphaFlags : uint
{
	OpaqueKHR = 0x00000001,
	PreMultipliedKHR = 0x00000002,
	PostMultipliedKHR = 0x00000004,
	InheritKHR = 0x00000008,
}
