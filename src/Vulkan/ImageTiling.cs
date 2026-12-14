namespace Vulkan;

/// <summary>
/// Specifies the tiling arrangement of data in an image.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageTiling.html">VkImageTiling</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum ImageTiling : uint
{
	Optimal = 0,
	Linear = 1,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	DrmFormatModifierEXT = 1000158000,
}
