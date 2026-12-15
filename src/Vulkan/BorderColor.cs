namespace Vulkan;

/// <summary>
/// Specify border color used for texture lookups.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBorderColor.html">VkBorderColor</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum BorderColor : uint
{
	FloatTransparentBlack = 0,
	IntTransparentBlack = 1,
	FloatOpaqueBlack = 2,
	IntOpaqueBlack = 3,
	FloatOpaqueWhite = 4,
	IntOpaqueWhite = 5,
	/// <remarks>Provided by: VK_EXT_custom_border_color</remarks>
	FloatCustomEXT = 1000287003,
	/// <remarks>Provided by: VK_EXT_custom_border_color</remarks>
	IntCustomEXT = 1000287004,
}
