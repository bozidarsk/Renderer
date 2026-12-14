namespace Vulkan;

/// <summary>
/// Specify behavior of sampling with texture coordinates outside an image.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSamplerAddressMode.html">VkSamplerAddressMode</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum SamplerAddressMode : uint
{
	Repeat = 0,
	MirroredRepeat = 1,
	ClampToEdge = 2,
	ClampToBorder = 3,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	MirrorClampToEdge = 4,
	/// <remarks>Provided by: VK_KHR_sampler_mirror_clamp_to_edge</remarks>
	MirrorClampToEdgeKHR = MirrorClampToEdge,
}
