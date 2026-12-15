namespace Vulkan;

/// <summary>
/// Specify mipmap mode used for texture lookups.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSamplerMipmapMode.html">VkSamplerMipmapMode</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum SamplerMipmapMode : uint
{
	Nearest = 0,
	Linear = 1,
}
