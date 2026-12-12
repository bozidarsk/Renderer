namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRect2D.html">VkRect2D</see>
///  - Structure specifying a two-dimensional subregion.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct Rect2D
{
	public readonly Offset2D Offset;
	public readonly Extent2D Extent;

	public Rect2D(Offset2D offset, Extent2D extent) => (this.Offset, this.Extent) = (offset, extent);
}
