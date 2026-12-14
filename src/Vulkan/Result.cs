namespace Vulkan;

/// <summary>
/// Vulkan command return codes.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkResult.html">VkResult</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum Result : int
{
	Success = 0,
	NotReady = 1,
	Timeout = 2,
	EventSet = 3,
	EventReset = 4,
	Incomplete = 5,
	ErrorOutOfHostMemory = -1,
	ErrorOutOfDeviceMemory = -2,
	ErrorInitializationFailed = -3,
	ErrorDeviceLost = -4,
	ErrorMemoryMapFailed = -5,
	ErrorLayerNotPresent = -6,
	ErrorExtensionNotPresent = -7,
	ErrorFeatureNotPresent = -8,
	ErrorIncompatibleDriver = -9,
	ErrorTooManyObjects = -10,
	ErrorFormatNotSupported = -11,
	ErrorFragmentedPool = -12,
	ErrorUnknown = -13,
	/// <remarks>Provided by: VK_VERSION_1_0</remarks>
	ErrorValidationFailed = -1000011001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ErrorOutOfPoolMemory = -1000069000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ErrorInvalidExternalHandle = -1000072003,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	ErrorInvalidOpaqueCaptureAddress = -1000257000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	ErrorFragmentation = -1000161000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PipelineCompileRequired = 1000297000,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	ErrorNotPermitted = -1000174001,
	/// <remarks>Provided by: VK_KHR_surface</remarks>
	ErrorSurfaceLostKHR = -1000000000,
	/// <remarks>Provided by: VK_KHR_surface</remarks>
	ErrorNativeWindowInUseKHR = -1000000001,
	/// <remarks>Provided by: VK_KHR_swapchain</remarks>
	SuboptimalKHR = 1000001003,
	/// <remarks>Provided by: VK_KHR_swapchain</remarks>
	ErrorOutOfDateKHR = -1000001004,
	/// <remarks>Provided by: VK_KHR_display_swapchain</remarks>
	ErrorIncompatibleDisplayKHR = -1000003001,
	/// <remarks>Provided by: VK_NV_glsl_shader</remarks>
	ErrorInvalidShaderNV = -1000012000,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ErrorImageUsageNotSupportedKHR = -1000023000,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ErrorVideoPictureLayoutNotSupportedKHR = -1000023001,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ErrorVideoProfileOperationNotSupportedKHR = -1000023002,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ErrorVideoProfileFormatNotSupportedKHR = -1000023003,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ErrorVideoProfileCodecNotSupportedKHR = -1000023004,
	/// <remarks>Provided by: VK_KHR_video_queue</remarks>
	ErrorVideoStdVersionNotSupportedKHR = -1000023005,
	/// <remarks>Provided by: VK_EXT_image_drm_format_modifier</remarks>
	ErrorInvalidDrmFormatModifierPlaneLayoutEXT = -1000158000,
	/// <remarks>Provided by: VK_EXT_present_timing</remarks>
	ErrorPresentTimingQueueFullEXT = -1000208000,
	/// <remarks>Provided by: VK_EXT_full_screen_exclusive</remarks>
	ErrorFullScreenExclusiveModeLostEXT = -1000255000,
	/// <remarks>Provided by: VK_KHR_deferred_host_operations</remarks>
	ThreadIdleKHR = 1000268000,
	/// <remarks>Provided by: VK_KHR_deferred_host_operations</remarks>
	ThreadDoneKHR = 1000268001,
	/// <remarks>Provided by: VK_KHR_deferred_host_operations</remarks>
	OperationDeferredKHR = 1000268002,
	/// <remarks>Provided by: VK_KHR_deferred_host_operations</remarks>
	OperationNotDeferredKHR = 1000268003,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	ErrorInvalidVideoStdParametersKHR = -1000299000,
	/// <remarks>Provided by: VK_EXT_image_compression_control</remarks>
	ErrorCompressionExhaustedEXT = -1000338000,
	/// <remarks>Provided by: VK_NV_application_driver_state</remarks>
	ErrorIncompatibleApplicationDriverStateNV = -1000432000,
	/// <remarks>Provided by: VK_EXT_shader_object</remarks>
	IncompatibleShaderBinaryEXT = 1000482000,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	PipelineBinaryMissingKHR = 1000483000,
	/// <remarks>Provided by: VK_KHR_pipeline_binary</remarks>
	ErrorNotEnoughSpaceKHR = -1000483000,
	/// <remarks>Provided by: VK_EXT_debug_report</remarks>
	ErrorValidationFailedEXT = ErrorValidationFailed,
	/// <remarks>Provided by: VK_KHR_maintenance1</remarks>
	ErrorOutOfPoolMemoryKHR = ErrorOutOfPoolMemory,
	/// <remarks>Provided by: VK_KHR_external_memory</remarks>
	ErrorInvalidExternalHandleKHR = ErrorInvalidExternalHandle,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	ErrorFragmentationEXT = ErrorFragmentation,
	/// <remarks>Provided by: VK_EXT_global_priority</remarks>
	ErrorNotPermittedEXT = ErrorNotPermitted,
	/// <remarks>Provided by: VK_KHR_global_priority</remarks>
	ErrorNotPermittedKHR = ErrorNotPermitted,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	ErrorInvalidDeviceAddressEXT = ErrorInvalidOpaqueCaptureAddress,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	ErrorInvalidOpaqueCaptureAddressKHR = ErrorInvalidOpaqueCaptureAddress,
	/// <remarks>Provided by: VK_EXT_pipeline_creation_cache_control</remarks>
	PipelineCompileRequiredEXT = PipelineCompileRequired,
	/// <remarks>Provided by: VK_EXT_pipeline_creation_cache_control</remarks>
	ErrorPipelineCompileRequiredEXT = PipelineCompileRequired,
}
