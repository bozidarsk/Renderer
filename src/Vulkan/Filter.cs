namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFilter.html">VkFilter</see>
///  - Specify filters used for texture lookups.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum Filter : uint
{
	Nearest = 0,
	Linear = 1,
	Cubic = 1000015000,
	CubicImg = Cubic,
}
