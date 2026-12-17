namespace Vulkan;

/// <summary>
/// Control polygon rasterization mode.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPolygonMode.html">VkPolygonMode</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum PolygonMode : uint
{
	Fill = 0,
	Line = 1,
	Point = 2,
	/// <remarks>Provided by: VK_NV_fill_rectangle</remarks>
	FillRectangleNV = 1000153000,
}
