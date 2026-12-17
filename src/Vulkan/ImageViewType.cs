namespace Vulkan;

/// <summary>
/// Image view types.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageViewType.html">VkImageViewType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum ImageViewType : uint
{
	OneDimensional = 0,
	TwoDimensional = 1,
	ThreeDimensional = 2,
	Cube = 3,
	OneDimensionalArray = 4,
	TwoDimensionalArray = 5,
	CubeArray = 6,
}
