namespace Vulkan;

/// <summary>
/// Bitmask specifying which aspects of an image are included in a view.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageAspectFlagBits.html">VkImageAspectFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum ImageAspect : uint
{
	Color = 0x00000001,
	Depth = 0x00000002,
	Stencil = 0x00000004,
	Metadata = 0x00000008,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Plane0 = 0x00000010,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Plane1 = 0x00000020,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Plane2 = 0x00000040,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	None = 0,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	MemoryPlane0EXT = 0x00000080,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	MemoryPlane1EXT = 0x00000100,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	MemoryPlane2EXT = 0x00000200,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	MemoryPlane3EXT = 0x00000400,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	Plane0KHR = Plane0,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	Plane1KHR = Plane1,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	Plane2KHR = Plane2,
	/// <remarks>Provided by: VK_KHR_maintenance4</remarks>
	NoneKHR = None,
}
