namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFormatProperties.html">VkFormatProperties</see>
///  - Structure specifying image format properties.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct FormatProperties
{
	public readonly FormatFeatures LinearTilingFeatures;
	public readonly FormatFeatures OptimalTilingFeatures;
	public readonly FormatFeatures BufferFeatures;
}
