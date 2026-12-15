namespace Vulkan;

/// <summary>
/// Specify rate at which vertex attributes are pulled from buffers.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkVertexInputRate.html">VkVertexInputRate</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum VertexInputRate : uint
{
	Vertex = 0,
	Instance = 1,
}
