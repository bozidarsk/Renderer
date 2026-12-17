namespace Vulkan;

/// <summary>
/// Specify the type of queries managed by a query pool.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryType.html">VkQueryType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum QueryType : uint
{
	Occlusion = 0,
	PipelineStatistics = 1,
	Timestamp = 2,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ResultStatusOnlyKHR = 1000023000,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackStreamEXT = 1000028004,
	/// <remarks>Provided by: VK_KHR_performance_query</remarks>
	PerformanceQueryKHR = 1000116000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureCompactedSizeKHR = 1000150000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureSerializationSizeKHR = 1000150001,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureCompactedSizeNV = 1000165000,
	/// <remarks>Provided by: VK_QCOM_elapsed_timer_query</remarks>
	TimeElapsedQCOM = 1000173000,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	PerformanceQueryINTEL = 1000210000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeFeedbackKHR = 1000299000,
	/// <remarks>Provided by: VK_EXT_mesh_shader</remarks>
	MeshPrimitivesGeneratedEXT = 1000328000,
	/// <remarks>Provided by: VK_EXT_primitives_generated_query</remarks>
	PrimitivesGeneratedEXT = 1000382000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_maintenance1</remarks>
	AccelerationStructureSerializationBottomLevelPointersKHR = 1000386000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_maintenance1</remarks>
	AccelerationStructureSizeKHR = 1000386001,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapSerializationSizeEXT = 1000396000,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapCompactedSizeEXT = 1000396001,
}
