namespace Vulkan;

/// <summary>
/// Specifies the type of an image object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageType.html">VkImageType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum ImageType : uint
{
	OneDimensional = 0,
	TwoDimensional = 1,
	ThreeDimensional = 2,
}
