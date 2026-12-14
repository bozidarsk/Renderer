namespace Vulkan;

/// <summary>
/// A 64-bit mask of pipeline stage flags.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineStageFlagBits2.html">VkPipelineStageFlagBits2</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineStageFlagBits2KHR.html">VkPipelineStageFlagBits2KHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineStage2 : ulong
{
	None = 0ul,
	TopOfPipe = 0x00000001ul,
	DrawIndirect = 0x00000002ul,
	VertexInput = 0x00000004ul,
	VertexShader = 0x00000008ul,
	TessellationControlShader = 0x00000010ul,
	TessellationEvaluationShader = 0x00000020ul,
	GeometryShader = 0x00000040ul,
	FragmentShader = 0x00000080ul,
	EarlyFragmentTests = 0x00000100ul,
	LateFragmentTests = 0x00000200ul,
	ColorAttachmentOutput = 0x00000400ul,
	ComputeShader = 0x00000800ul,
	AllTransfer = 0x00001000ul,
	Transfer = 0x00001000ul,
	BottomOfPipe = 0x00002000ul,
	Host = 0x00004000ul,
	AllGraphics = 0x00008000ul,
	AllCommands = 0x00010000ul,
	Copy = 0x100000000ul,
	Resolve = 0x200000000ul,
	Blit = 0x400000000ul,
	Clear = 0x800000000ul,
	IndexInput = 0x1000000000ul,
	VertexAttributeInput = 0x2000000000ul,
	PreRasterizationShaders = 0x4000000000ul,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeKHR = 0x04000000ul,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeKHR = 0x08000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	NoneKHR = 0ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	TopOfPipeKHR = 0x00000001ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	DrawIndirectKHR = 0x00000002ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	VertexInputKHR = 0x00000004ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	VertexShaderKHR = 0x00000008ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	TessellationControlShaderKHR = 0x00000010ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	TessellationEvaluationShaderKHR = 0x00000020ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	GeometryShaderKHR = 0x00000040ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	FragmentShaderKHR = 0x00000080ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	EarlyFragmentTestsKHR = 0x00000100ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	LateFragmentTestsKHR = 0x00000200ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ColorAttachmentOutputKHR = 0x00000400ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ComputeShaderKHR = 0x00000800ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	AllTransferKHR = 0x00001000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	TransferKHR = 0x00001000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	BottomOfPipeKHR = 0x00002000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	HostKHR = 0x00004000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	AllGraphicsKHR = 0x00008000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	AllCommandsKHR = 0x00010000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	CopyKHR = 0x100000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ResolveKHR = 0x200000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	BlitKHR = 0x400000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ClearKHR = 0x800000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	IndexInputKHR = 0x1000000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	VertexAttributeInputKHR = 0x2000000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	PreRasterizationShadersKHR = 0x4000000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_transform_feedback</remarks>
	TransformFeedbackEXT = 0x01000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingEXT = 0x00040000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_device_generated_commands</remarks>
	CommandPreprocessNV = 0x00020000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_device_generated_commands</remarks>
	CommandPreprocessEXT = 0x00020000ul,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate with VK_KHR_synchronization2</remarks>
	FragmentShadingRateAttachmentKHR = 0x00400000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_shading_rate_image</remarks>
	ShadingRateImageNV = 0x00400000ul,
	/// <remarks>Provided by: VK_KHR_acceleration_structure with VK_KHR_synchronization2</remarks>
	AccelerationStructureBuildKHR = 0x02000000ul,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline with VK_KHR_synchronization2</remarks>
	RayTracingShaderKHR = 0x00200000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_ray_tracing</remarks>
	RayTracingShaderNV = 0x00200000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_ray_tracing</remarks>
	AccelerationStructureBuildNV = 0x02000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_fragment_density_map</remarks>
	FragmentDensityProcessEXT = 0x00800000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_mesh_shader</remarks>
	TaskShaderNV = 0x00080000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_mesh_shader</remarks>
	MeshShaderNV = 0x00100000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_mesh_shader</remarks>
	TaskShaderEXT = 0x00080000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_mesh_shader</remarks>
	MeshShaderEXT = 0x00100000ul,
	/// <remarks>Provided by: VK_HUAWEI_subpass_shading</remarks>
	SubpassShaderHUAWEI = 0x8000000000ul,
	/// <remarks>Provided by: VK_HUAWEI_invocation_mask</remarks>
	InvocationMaskHUAWEI = 0x10000000000ul,
	/// <remarks>Provided by: VK_KHR_ray_tracing_maintenance1 with VK_KHR_synchronization2 or VK_VERSION_1_3</remarks>
	AccelerationStructureCopyKHR = 0x10000000ul,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapBuildEXT = 0x40000000ul,
	/// <remarks>Provided by: VK_HUAWEI_cluster_culling_shader</remarks>
	ClusterCullingShaderHUAWEI = 0x20000000000ul,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowNV = 0x20000000ul,
	/// <remarks>Provided by: VK_NV_cooperative_vector</remarks>
	ConvertCooperativeVectorMatrixNV = 0x100000000000ul,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphARM = 0x40000000000ul,
	/// <remarks>Provided by: VK_KHR_copy_memory_indirect</remarks>
	CopyIndirectKHR = 0x400000000000ul,
	/// <remarks>Provided by: VK_EXT_memory_decompression</remarks>
	MemoryDecompressionEXT = 0x200000000000ul,
	/// <remarks>Provided by: VK_EXT_cooperative_vector</remarks>
	ConvertCooperativeVectorMatrixEXT = 0x100000000000ul,
}
