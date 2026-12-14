namespace Vulkan;

/// <summary>
/// Specify an enumeration to track object handle types.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkObjectType.html">VkObjectType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum ObjectType : uint
{
	Unknown = 0,
	Instance = 1,
	PhysicalDevice = 2,
	Device = 3,
	Queue = 4,
	Semaphore = 5,
	CommandBuffer = 6,
	Fence = 7,
	DeviceMemory = 8,
	Buffer = 9,
	Image = 10,
	Event = 11,
	QueryPool = 12,
	BufferView = 13,
	ImageView = 14,
	ShaderModule = 15,
	PipelineCache = 16,
	PipelineLayout = 17,
	RenderPass = 18,
	Pipeline = 19,
	DescriptorSetLayout = 20,
	Sampler = 21,
	DescriptorPool = 22,
	DescriptorSet = 23,
	Framebuffer = 24,
	CommandPool = 25,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DescriptorUpdateTemplate = 1000085000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SamplerYcbcrConversion = 1000156000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PrivateDataSlot = 1000295000,
	/// <remarks>Provided by: VK_KHR_surface</remarks>
	SurfaceKHR = 1000000000,
	/// <remarks>Provided by: VK_KHR_swapchain</remarks>
	SwapchainKHR = 1000001000,
	/// <remarks>Provided by: VK_KHR_display</remarks>
	DisplayKHR = 1000002000,
	/// <remarks>Provided by: VK_KHR_display</remarks>
	DisplayModeKHR = 1000002001,
	/// <remarks>Provided by: VK_EXT_debug_report</remarks>
	DebugReportCallbackEXT = 1000011000,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoSessionKHR = 1000023000,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	VideoSessionParametersKHR = 1000023001,
	/// <remarks>Provided by: VK_NVX_binary_import</remarks>
	CuModuleNVX = 1000029000,
	/// <remarks>Provided by: VK_NVX_binary_import</remarks>
	CuFunctionNVX = 1000029001,
	/// <remarks>Provided by: VK_EXT_debug_utils</remarks>
	DebugUtilsMessengerEXT = 1000128000,
	/// <remarks>Provided by: VK_AMD_gpa_interface</remarks>
	GpaSessionAMD = 1000133000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureKHR = 1000150000,
	/// <remarks>Provided by: VK_EXT_validation_cache</remarks>
	ValidationCacheEXT = 1000160000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureNV = 1000165000,
	/// <remarks>Provided by: VK_INTEL_performance_query</remarks>
	PerformanceConfigurationINTEL = 1000210000,
	/// <remarks>Provided by: VK_KHR_deferred_host_operations</remarks>
	DeferredOperationKHR = 1000268000,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	IndirectCommandsLayoutNV = 1000277000,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	CudaModuleNV = 1000307000,
	/// <remarks>Provided by: VK_NV_cuda_kernel_launch</remarks>
	CudaFunctionNV = 1000307001,
	/// <remarks>Provided by: VK_FUCHSIA_buffer_collection</remarks>
	BufferCollectionFuchsia = 1000366000,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapEXT = 1000396000,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorARM = 1000460000,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorViewARM = 1000460001,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowSessionNV = 1000464000,
	/// <remarks>Provided by: VK_EXT_shader_object</remarks>
	ShaderEXT = 1000482000,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryKHR = 1000483000,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphPipelineSessionARM = 1000507000,
	/// <remarks>Provided by: VK_NV_external_compute_queue</remarks>
	ExternalComputeQueueNV = 1000556000,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectCommandsLayoutEXT = 1000572000,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	IndirectExecutionSetEXT = 1000572001,
	/// <remarks>Provided by: VK_ARM_shader_instrumentation</remarks>
	ShaderInstrumentationARM = 1000607000,
	/// <remarks>Provided by: VK_KHR_descriptor_update_template</remarks>
	DescriptorUpdateTemplateKHR = DescriptorUpdateTemplate,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	SamplerYcbcrConversionKHR = SamplerYcbcrConversion,
	/// <remarks>Provided by: VK_EXT_private_data</remarks>
	PrivateDataSlotEXT = PrivateDataSlot,
}
