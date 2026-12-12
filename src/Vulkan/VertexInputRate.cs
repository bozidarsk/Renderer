namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkVertexInputRate.html">VkVertexInputRate</see>
///  - Specify rate at which vertex attributes are pulled from buffers.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum VertexInputRate : uint
{
	Vertex = 0,
	Instance = 1,
}
