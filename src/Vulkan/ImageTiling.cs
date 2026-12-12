namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageTiling.html">VkImageTiling</see>
///  - Specifies the tiling arrangement of data in an image.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum ImageTiling : uint
{
	Optimal = 0,
	Linear = 1,
	DrmFormatModifierExt = 1000158000,
}
