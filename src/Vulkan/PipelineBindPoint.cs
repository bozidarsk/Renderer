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
	ExecutionGraphAmdx = 1000134000,
	RayTracing = 1000165000,
	SubpassShadingHuawei = 1000369003,
	DataGraphArm = 1000507000,
	RayTracingNv = RayTracing,
}
