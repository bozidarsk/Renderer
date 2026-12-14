namespace Vulkan;

/// <summary>
/// Bitmask specifying queried pipeline statistics.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryPipelineStatisticFlagBits.html">VkQueryPipelineStatisticFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum QueryPipelineStatisticFlags : uint
{
	InputAssemblyVertices = 0x00000001,
	InputAssemblyPrimitives = 0x00000002,
	VertexShaderInvocations = 0x00000004,
	GeometryShaderInvocations = 0x00000008,
	GeometryShaderPrimitives = 0x00000010,
	ClippingInvocations = 0x00000020,
	ClippingPrimitives = 0x00000040,
	FragmentShaderInvocations = 0x00000080,
	TessellationControlShaderPatches = 0x00000100,
	TessellationEvaluationShaderInvocations = 0x00000200,
	ComputeShaderInvocations = 0x00000400,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	TaskShaderInvocationsEXT = 0x00000800,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	MeshShaderInvocationsEXT = 0x00001000,
	/// <remarks>Provided by: VK_HUAWEI_cluster_culling_shader</remarks>
	ClusterCullingShaderInvocationsHUAWEI = 0x00002000,
}
