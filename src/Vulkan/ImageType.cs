namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageType.html">VkImageType</see>
///  - Specifies the type of an image object.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum ImageType : uint
{
	OneDimensional = 0,
	Generic1D = OneDimensional,
	TwoDimensional = 1,
	Generic2D = TwoDimensional,
	ThreeDimensional = 2,
	Generic3D = ThreeDimensional,
}
