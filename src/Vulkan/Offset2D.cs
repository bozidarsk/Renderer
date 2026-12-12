namespace Vulkan;

/// <summary>
/// Structure specifying a two-dimensional offset.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkOffset2D.html">VkOffset2D</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct Offset2D
{
	public readonly int x;
	public readonly int y;

	public override string ToString() => $"({x}, {y})";

	public Offset2D(int x, int y) => (this.x, this.y) = (x, y);
}
