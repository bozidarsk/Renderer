namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkOffset3D.html">VkOffset3D</see>
///  - Structure specifying a three-dimensional offset.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct Offset3D
{
	public readonly int x;
	public readonly int y;
	public readonly int z;

	public override string ToString() => $"({x}, {y}, {z})";

	public Offset3D(int x, int y, int z) => (this.x, this.y, this.z) = (x, y, z);
}
