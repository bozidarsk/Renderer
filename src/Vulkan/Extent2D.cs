namespace Vulkan;

/// <summary>
/// Structure specifying a two-dimensional extent.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkExtent2D.html">VkExtent2D</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct Extent2D
{
	public readonly uint Width;
	public readonly uint Height;

	public override string ToString() => $"({Width}, {Height})";

	public Extent2D(uint width, uint height) => (this.Width, this.Height) = (width, height);
}
