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
	Generic1D = 0,
	Generic2D = 1,
	Generic3D = 2,
	Cube = 3,
	Array1D = 4,
	Array2D = 5,
	CubeArray = 6,
}
