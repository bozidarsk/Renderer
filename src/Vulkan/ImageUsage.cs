namespace Vulkan;

/// <summary>
/// Bitmask specifying intended usage of an image.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageUsageFlagBits.html">VkImageUsageFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum ImageUsage : uint
{
	TransferSrc = 0x00000001,
	TransferDst = 0x00000002,
	Sampled = 0x00000004,
	Storage = 0x00000008,
	ColorAttachment = 0x00000010,
	DepthStencilAttachment = 0x00000020,
	TransientAttachment = 0x00000040,
	InputAttachment = 0x00000080,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	HostTransfer = 0x00400000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeDstKHR = 0x00000400,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeSrcKHR = 0x00000800,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeDpbKHR = 0x00001000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	FragmentDensityMapEXT = 0x00000200,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateAttachmentKHR = 0x00000100,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeDstKHR = 0x00002000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeSrcKHR = 0x00004000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeDpbKHR = 0x00008000,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_layout</remarks>
	AttachmentFeedbackLoopEXT = 0x00080000,
	/// <remarks>Provided by: VK_HUAWEI_invocation_mask</remarks>
	InvocationMaskHUAWEI = 0x00040000,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	SampleWeightQCOM = 0x00100000,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	SampleBlockMatchQCOM = 0x00200000,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorAliasingARM = 0x00800000,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	TileMemoryQCOM = 0x08000000,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeQuantizationDeltaMapKHR = 0x02000000,
	/// <remarks>Provided by: VK_KHR_video_encode_quantization_map</remarks>
	VideoEncodeEmphasisMapKHR = 0x04000000,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	ShadingRateImageNV = FragmentShadingRateAttachmentKHR,
	/// <remarks>Provided by: VK_EXT_host_image_copy</remarks>
	HostTransferEXT = HostTransfer,
}
