namespace Vulkan;

/// <summary>
/// Bitmask specifying a pipeline stage.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkShaderStageFlagBits.html">VkShaderStageFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum ShaderStage : uint
{
	Vertex = 0x00000001,
	TessellationControl = 0x00000002,
	TessellationEvaluation = 0x00000004,
	Geometry = 0x00000008,
	Fragment = 0x00000010,
	Compute = 0x00000020,
	AllGraphics = 0x0000001F,
	All = 0x7FFFFFFF,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RaygenKHR = 0x00000100,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	AnyHitKHR = 0x00000200,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	ClosestHitKHR = 0x00000400,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	MissKHR = 0x00000800,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	IntersectionKHR = 0x00001000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	CallableKHR = 0x00002000,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	TaskEXT = 0x00000040,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	MeshEXT = 0x00000080,
	/// <remarks>Provided by: VK_HUAWEI_subpass_shading</remarks>
	SubpassShadingHUAWEI = 0x00004000,
	/// <remarks>Provided by: VK_HUAWEI_cluster_culling_shader</remarks>
	ClusterCullingHUAWEI = 0x00080000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	RaygenNV = RaygenKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AnyHitNV = AnyHitKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	ClosestHitNV = ClosestHitKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	MissNV = MissKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	IntersectionNV = IntersectionKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	CallableNV = CallableKHR,
	/// <remarks>Provided by: VK_NV_mesh_shader</remarks>
	TaskNV = TaskEXT,
	/// <remarks>Provided by: VK_NV_mesh_shader</remarks>
	MeshNV = MeshEXT,
}
