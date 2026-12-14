namespace Vulkan;

/// <summary>
/// Supported color space of the presentation engine.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkColorSpaceKHR.html">VkColorSpaceKHR</see></term>
/// <description>Provided by: VK_KHR_surface</description>
/// </item>
/// </list>
/// </remarks>
public enum ColorSpace : uint
{
	SRGBNonlinearKHR = 0,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	DisplayP3NonlinearEXT = 1000104001,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	ExtendedSRGBLinearEXT = 1000104002,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	DisplayP3LinearEXT = 1000104003,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	DCIP3NonlinearEXT = 1000104004,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	BT709LinearEXT = 1000104005,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	BT709NonlinearEXT = 1000104006,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	BT2020LinearEXT = 1000104007,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	HDR10St2084EXT = 1000104008,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	DolbyVisionEXT = 1000104009,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	HDR10HLGEXT = 1000104010,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	AdobeRGBLinearEXT = 1000104011,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	AdobeRGBNonlinearEXT = 1000104012,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	PassThroughEXT = 1000104013,
	/// <remarks>Provided by: VK_EXT_swapchain_colorspace</remarks>
	ExtendedSRGBNonlinearEXT = 1000104014,
	/// <remarks>Provided by: VK_AMD_display_native_hdr</remarks>
	DisplayNativeAMD = 1000213000,
}
