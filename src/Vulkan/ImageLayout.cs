namespace Vulkan;

/// <summary>
/// Layout of image and image subresources.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageLayout.html">VkImageLayout</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum ImageLayout : uint
{
	Undefined = 0,
	General = 1,
	ColorAttachmentOptimal = 2,
	DepthStencilAttachmentOptimal = 3,
	DepthStencilReadOnlyOptimal = 4,
	ShaderReadOnlyOptimal = 5,
	TransferSrcOptimal = 6,
	TransferDstOptimal = 7,
	Preinitialized = 8,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DepthReadOnlyStencilAttachmentOptimal = 1000117000,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DepthAttachmentStencilReadOnlyOptimal = 1000117001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DepthAttachmentOptimal = 1000241000,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DepthReadOnlyOptimal = 1000241001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	StencilAttachmentOptimal = 1000241002,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	StencilReadOnlyOptimal = 1000241003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ReadOnlyOptimal = 1000314000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	AttachmentOptimal = 1000314001,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	RenderingLocalRead = 1000232000,
	/// <remarks>Provided by: VK_KHR_swapchain</remarks>
	PresentSrcKHR = 1000001002,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeDstKHR = 1000024000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeSrcKHR = 1000024001,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeDpbKHR = 1000024002,
	/// <remarks>Provided by: VK_KHR_shared_presentable_image</remarks>
	SharedPresentKHR = 1000111000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	FragmentDensityMapOptimalEXT = 1000218000,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateAttachmentOptimalKHR = 1000164003,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeDstKHR = 1000299000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeSrcKHR = 1000299001,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeDpbKHR = 1000299002,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_layout</remarks>
	AttachmentFeedbackLoopOptimalEXT = 1000339000,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorAliasingARM = 1000460000,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeQuantizationMapKHR = 1000553000,
	/// <remarks>Provided by: VK_EXT_zero_initialize_device_memory</remarks>
	ZeroInitializedEXT = 1000620000,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	DepthReadOnlyStencilAttachmentOptimalKHR = DepthReadOnlyStencilAttachmentOptimal,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	DepthAttachmentStencilReadOnlyOptimalKHR = DepthAttachmentStencilReadOnlyOptimal,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	ShadingRateOptimalNV = FragmentShadingRateAttachmentOptimalKHR,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering_local_read</remarks>
	RenderingLocalReadKHR = RenderingLocalRead,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	DepthAttachmentOptimalKHR = DepthAttachmentOptimal,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	DepthReadOnlyOptimalKHR = DepthReadOnlyOptimal,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	StencilAttachmentOptimalKHR = StencilAttachmentOptimal,
	/// <remarks>Provided by: VK_KHR_separate_depth_stencil_layouts</remarks>
	StencilReadOnlyOptimalKHR = StencilReadOnlyOptimal,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ReadOnlyOptimalKHR = ReadOnlyOptimal,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	AttachmentOptimalKHR = AttachmentOptimal,
}
