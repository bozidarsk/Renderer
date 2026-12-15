namespace Vulkan;

/// <summary>
/// Specify how a component is swizzled.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkComponentSwizzle.html">VkComponentSwizzle</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum ComponentSwizzle
{
	Identity = 0,
	Zero = 1,
	One = 2,
	R = 3,
	G = 4,
	B = 5,
	A = 6
}
