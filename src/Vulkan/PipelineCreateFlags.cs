namespace Vulkan;

/// <summary>
/// Bitmask controlling how a pipeline is created.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineCreateFlagBits.html">VkPipelineCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineCreateFlags : uint
{
	DisableOptimization = 0x00000001,
	AllowDerivatives = 0x00000002,
	Derivative = 0x00000004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DispatchBase = 0x00000010,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ViewIndexFromDeviceIndex = 0x00000008,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	FailOnPipelineCompileRequired = 0x00000100,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	EarlyReturnOnFailure = 0x00000200,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	NoProtectedAccess = 0x08000000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	ProtectedAccessOnly = 0x40000000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingNoNullAnyHitShadersKHR = 0x00004000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingNoNullClosestHitShadersKHR = 0x00008000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingNoNullMissShadersKHR = 0x00010000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingNoNullIntersectionShadersKHR = 0x00020000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingSkipTrianglesKHR = 0x00001000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingSkipAabbsKHR = 0x00002000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingShaderGroupHandleCaptureReplayKHR = 0x00080000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	DeferCompileNV = 0x00000020,
	/// <remarks>Provided by: VK_EXT_fragment_density_map with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	RenderingFragmentDensityMapAttachmentEXT = 0x00400000,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate with VK_VERSION_1_3 or VK_KHR_dynamic_rendering</remarks>
	RenderingFragmentShadingRateAttachmentKHR = 0x00200000,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	CaptureStatisticsKHR = 0x00000040,
	/// <remarks>Provided by: VK_KHR_pipeline_executable_properties</remarks>
	CaptureInternalRepresentationsKHR = 0x00000080,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	IndirectBindableNV = 0x00040000,
	/// <remarks>Provided by: VK_KHR_pipeline_library</remarks>
	LibraryKHR = 0x00000800,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferEXT = 0x20000000,
	/// <remarks>Provided by: VK_EXT_graphics_pipeline_library</remarks>
	RetainLinkTimeOptimizationInfoEXT = 0x00800000,
	/// <remarks>Provided by: VK_EXT_graphics_pipeline_library</remarks>
	LinkTimeOptimizationEXT = 0x00000400,
	/// <remarks>Provided by: VK_NV_ray_tracing_motion_blur</remarks>
	RayTracingAllowMotionNV = 0x00100000,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_layout</remarks>
	ColorAttachmentFeedbackLoopEXT = 0x02000000,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_layout</remarks>
	DepthStencilAttachmentFeedbackLoopEXT = 0x04000000,
	/// <remarks>Provided by: VK_NV_displacement_micromap</remarks>
	RayTracingDisplacementMicromapNV = 0x10000000,
	/// <remarks>Provided by: VK_KHR_opacity_micromap</remarks>
	RayTracingOpacityMicromapKHR = 0x01000000,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	ViewIndexFromDeviceIndexKHR = ViewIndexFromDeviceIndex,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	DispatchBaseKHR = DispatchBase,
	/// <remarks>Provided by: VK_EXT_pipeline_creation_cache_control</remarks>
	FailOnPipelineCompileRequiredEXT = FailOnPipelineCompileRequired,
	/// <remarks>Provided by: VK_EXT_pipeline_creation_cache_control</remarks>
	EarlyReturnOnFailureEXT = EarlyReturnOnFailure,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	RayTracingOpacityMicromapEXT = RayTracingOpacityMicromapKHR,
	/// <remarks>Provided by: VK_EXT_pipeline_protected_access</remarks>
	NoProtectedAccessEXT = NoProtectedAccess,
	/// <remarks>Provided by: VK_EXT_pipeline_protected_access</remarks>
	ProtectedAccessOnlyEXT = ProtectedAccessOnly,
}
