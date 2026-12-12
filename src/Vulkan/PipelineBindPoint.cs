namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineBindPoint.html">VkPipelineBindPoint</see>
///  - Specify the bind point of a pipeline object to a command buffer.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum PipelineBindPoint : uint
{
	Graphics = 0,
	Compute = 1,
	ExecutionGraphAmdx = 1000134000,
	RayTracing = 1000165000,
	SubpassShadingHuawei = 1000369003,
	DataGraphArm = 1000507000,
	RayTracingNv = RayTracing,
}
