namespace Vulkan;

/// <summary>
/// Presentation transforms supported on a device.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSurfaceTransformFlagBitsKHR.html">VkSurfaceTransformFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SurfaceTransformFlags : uint
{
	IdentityKHR = 0x00000001,
	Rotate90KHR = 0x00000002,
	Rotate180KHR = 0x00000004,
	Rotate270KHR = 0x00000008,
	HorizontalMirrorKHR = 0x00000010,
	HorizontalMirrorRotate90KHR = 0x00000020,
	HorizontalMirrorRotate180KHR = 0x00000040,
	HorizontalMirrorRotate270KHR = 0x00000080,
	InheritKHR = 0x00000100,
}
