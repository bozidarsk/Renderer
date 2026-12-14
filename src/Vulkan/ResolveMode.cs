namespace Vulkan;

/// <summary>
/// Bitmask indicating supported depth and stencil resolve modes.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkResolveModeFlagBits.html">VkResolveModeFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkResolveModeFlagBitsKHR.html">VkResolveModeFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_depth_stencil_resolve</description>
/// </item>
/// </list>
/// </remarks>
public enum ResolveMode : uint
{
	None = 0,
	SampleZero = 0x00000001,
	Average = 0x00000002,
	Min = 0x00000004,
	Max = 0x00000008,
	/// <remarks>Provided by: VK_ANDROID_external_format_resolve with VK_KHR_dynamic_rendering or VK_VERSION_1_3</remarks>
	ExternalFormatDownsampleANDROID = 0x00000010,
	/// <remarks>Provided by: VK_EXT_custom_resolve with VK_KHR_dynamic_rendering or VK_VERSION_1_3</remarks>
	CustomEXT = 0x00000020,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	NoneKhr = None,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	SampleZeroKHR = SampleZero,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	AverageKHR = Average,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	MinKHR = Min,
	/// <remarks>Provided by: VK_KHR_depth_stencil_resolve</remarks>
	MaxKHR = Max,
}
