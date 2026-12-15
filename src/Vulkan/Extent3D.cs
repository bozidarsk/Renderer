namespace Vulkan;

/// <summary>
/// Structure specifying a three-dimensional extent.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkExtent3D.html">VkExtent3D</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct Extent3D
{
	public readonly uint Width;
	public readonly uint Height;
	public readonly uint Depth;

	public override string ToString() => $"({Width}, {Height}, {Depth})";

	public Extent3D(uint width, uint height, uint depth) => (this.Width, this.Height, this.Depth) = (width, height, depth);
}
