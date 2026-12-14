namespace Vulkan;

/// <summary>
/// Specify the bind point of a pipeline object to a command buffer.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineBindPoint.html">VkPipelineBindPoint</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum PipelineBindPoint : uint
{
	Graphics = 0,
	Compute = 1,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	ExecutionGraphAMDX = 1000134000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingKHR = 1000165000,
	/// <remarks>Provided by: VK_HUAWEI_subpass_shading</remarks>
	SubpassShadingHUAWEI = 1000369003,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphARM = 1000507000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	RayTracingNV = RayTracingKHR,
}
