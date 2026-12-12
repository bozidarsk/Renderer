namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBorderColor.html">VkBorderColor</see>
///  - Specify border color used for texture lookups.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum BorderColor : uint
{
	FloatTransparentBlack = 0,
	IntTransparentBlack = 1,
	FloatOpaqueBlack = 2,
	IntOpaqueBlack = 3,
	FloatOpaqueWhite = 4,
	IntOpaqueWhite = 5,
	FloatCustomExt = 1000287003,
	IntCustomExt = 1000287004,
}
