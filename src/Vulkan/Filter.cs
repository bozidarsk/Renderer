namespace Vulkan;

/// <summary>
/// Specify filters used for texture lookups.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFilter.html">VkFilter</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum Filter : uint
{
	Nearest = 0,
	Linear = 1,
	/// <remarks>Provided by: VK_EXT_filter_cubic</remarks>
	CubicEXT = 1000015000,
	/// <remarks>Provided by: VK_IMG_filter_cubic</remarks>
	CubicIMG = CubicEXT,
}
