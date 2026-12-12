namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSamplerMipmapMode.html">VkSamplerMipmapMode</see>
///  - Specify mipmap mode used for texture lookups.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum SamplerMipmapMode : uint
{
	Nearest = 0,
	Linear = 1,
}
