namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSamplerAddressMode.html">VkSamplerAddressMode</see>
///  - Specify behavior of sampling with texture coordinates outside an image.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum SamplerAddressMode : uint
{
	Repeat = 0,
	MirroredRepeat = 1,
	ClampToEdge = 2,
	ClampToBorder = 3,
	MirrorClampToEdge = 4,
	MirrorClampToEdgeKhr = MirrorClampToEdge,
}
