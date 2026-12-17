namespace Vulkan;

/// <summary>
/// Structure specifying image format properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFormatProperties.html">VkFormatProperties</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct FormatProperties
{
	public readonly FormatFeatures LinearTilingFeatures;
	public readonly FormatFeatures OptimalTilingFeatures;
	public readonly FormatFeatures BufferFeatures;
}
