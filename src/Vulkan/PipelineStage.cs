namespace Vulkan;

/// <summary>
/// Bitmask specifying pipeline stages.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineStageFlagBits.html">VkPipelineStageFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineStage : uint
{
	TopOfPipe = 0x00000001,
	DrawIndirect = 0x00000002,
	VertexInput = 0x00000004,
	VertexShader = 0x00000008,
	TessellationControlShader = 0x00000010,
	TessellationEvaluationShader = 0x00000020,
	GeometryShader = 0x00000040,
	FragmentShader = 0x00000080,
	EarlyFragmentTests = 0x00000100,
	LateFragmentTests = 0x00000200,
	ColorAttachmentOutput = 0x00000400,
	ComputeShader = 0x00000800,
	Transfer = 0x00001000,
	BottomOfPipe = 0x00002000,
	Host = 0x00004000,
	AllGraphics = 0x00008000,
	AllCommands = 0x00010000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	None = 0,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackEXT = 0x01000000,
	/// <remarks>Provided by: VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingEXT = 0x00040000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureBuildKHR = 0x02000000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingShaderKHR = 0x00200000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	FragmentDensityProcessEXT = 0x00800000,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateAttachmentKHR = 0x00400000,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	TaskShaderEXT = 0x00080000,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	MeshShaderEXT = 0x00100000,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	CommandPreprocessEXT = 0x00020000,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	ShadingRateImageNV = FragmentShadingRateAttachmentKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	RayTracingShaderNV = RayTracingShaderKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureBuildNV = AccelerationStructureBuildKHR,
	/// <remarks>Provided by: VK_NV_mesh_shader</remarks>
	TaskShaderNV = TaskShaderEXT,
	/// <remarks>Provided by: VK_NV_mesh_shader</remarks>
	MeshShaderNV = MeshShaderEXT,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	CommandPreprocessNV = CommandPreprocessEXT,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	NoneKHR = None,
}
