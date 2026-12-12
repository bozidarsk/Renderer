namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPrimitiveTopology.html">VkPrimitiveTopology</see>
///  - Supported primitive topologies.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum PrimitiveTopology : uint
{
	PointList = 0,
	LineList = 1,
	LineStrip = 2,
	TriangleList = 3,
	TriangleStrip = 4,
	TriangleFan = 5,
	LineListWithAdjacency = 6,
	LineStripWithAdjacency = 7,
	TriangleListWithAdjacency = 8,
	TriangleStripWithAdjacency = 9,
	PatchList = 10,
}
