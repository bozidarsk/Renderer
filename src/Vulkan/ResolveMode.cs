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
	ExternalFormatDownsampleAndroid = 0x00000010,
	CustomExt = 0x00000020,
	NoneKhr = None,
	SampleZeroKhr = SampleZero,
	AverageKhr = Average,
	MinKhr = Min,
	MaxKhr = Max,
}
