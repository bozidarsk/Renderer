namespace Vulkan;

/// <summary>
/// A 64-bit mask of access flags.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAccessFlagBits2.html">VkAccessFlagBits2</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAccessFlagBits2KHR.html">VkAccessFlagBits2KHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum Access2 : ulong
{
	None = 0ul,
	IndirectCommandRead = 0x00000001ul,
	IndexRead = 0x00000002ul,
	VertexAttributeRead = 0x00000004ul,
	UniformRead = 0x00000008ul,
	InputAttachmentRead = 0x00000010ul,
	ShaderRead = 0x00000020ul,
	ShaderWrite = 0x00000040ul,
	ColorAttachmentRead = 0x00000080ul,
	ColorAttachmentWrite = 0x00000100ul,
	DepthStencilAttachmentRead = 0x00000200ul,
	DepthStencilAttachmentWrite = 0x00000400ul,
	TransferRead = 0x00000800ul,
	TransferWrite = 0x00001000ul,
	HostRead = 0x00002000ul,
	HostWrite = 0x00004000ul,
	MemoryRead = 0x00008000ul,
	MemoryWrite = 0x00010000ul,
	ShaderSampledRead = 0x100000000ul,
	ShaderStorageRead = 0x200000000ul,
	ShaderStorageWrite = 0x400000000ul,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeReadKHR = 0x800000000ul,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeWriteKHR = 0x1000000000ul,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	SamplerHeapReadEXT = 0x200000000000000ul,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	ResourceHeapReadEXT = 0x400000000000000ul,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeReadKHR = 0x2000000000ul,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeWriteKHR = 0x4000000000ul,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	ShaderTileAttachmentReadQCOM = 0x8000000000000ul,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	ShaderTileAttachmentWriteQCOM = 0x10000000000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	NoneKHR = 0ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	IndirectCommandReadKHR = 0x00000001ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	IndexReadKHR = 0x00000002ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	VertexAttributeReadKHR = 0x00000004ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	UniformReadKHR = 0x00000008ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	InputAttachmentReadKHR = 0x00000010ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ShaderReadKHR = 0x00000020ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ShaderWriteKHR = 0x00000040ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ColorAttachmentReadKHR = 0x00000080ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ColorAttachmentWriteKHR = 0x00000100ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	DepthStencilAttachmentReadKHR = 0x00000200ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	DepthStencilAttachmentWriteKHR = 0x00000400ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	TransferReadKHR = 0x00000800ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	TransferWriteKHR = 0x00001000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	HostReadKHR = 0x00002000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	HostWriteKHR = 0x00004000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	MemoryReadKHR = 0x00008000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	MemoryWriteKHR = 0x00010000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ShaderSampledReadKHR = 0x100000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ShaderStorageReadKHR = 0x200000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	ShaderStorageWriteKHR = 0x400000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_transform_feedback</remarks>
	TransformFeedbackWriteEXT = 0x02000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_transform_feedback</remarks>
	TransformFeedbackCounterReadEXT = 0x04000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_transform_feedback</remarks>
	TransformFeedbackCounterWriteEXT = 0x08000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingReadEXT = 0x00100000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_device_generated_commands</remarks>
	CommandPreprocessReadNV = 0x00020000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_device_generated_commands</remarks>
	CommandPreprocessWriteNV = 0x00040000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_device_generated_commands</remarks>
	CommandPreprocessReadEXT = 0x00020000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_device_generated_commands</remarks>
	CommandPreprocessWriteEXT = 0x00040000ul,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate with VK_KHR_synchronization2</remarks>
	FragmentShadingRateAttachmentReadKHR = 0x00800000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_shading_rate_image</remarks>
	ShadingRateImageReadNV = 0x00800000ul,
	/// <remarks>Provided by: VK_KHR_acceleration_structure with VK_KHR_synchronization2</remarks>
	AccelerationStructureReadKHR = 0x00200000ul,
	/// <remarks>Provided by: VK_KHR_acceleration_structure with VK_KHR_synchronization2</remarks>
	AccelerationStructureWriteKHR = 0x00400000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_ray_tracing</remarks>
	AccelerationStructureReadNV = 0x00200000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_NV_ray_tracing</remarks>
	AccelerationStructureWriteNV = 0x00400000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_fragment_density_map</remarks>
	FragmentDensityMapReadEXT = 0x01000000ul,
	/// <remarks>Provided by: VK_KHR_synchronization2 with VK_EXT_blend_operation_advanced</remarks>
	ColorAttachmentReadNoncoherentEXT = 0x00080000ul,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferReadEXT = 0x20000000000ul,
	/// <remarks>Provided by: VK_HUAWEI_invocation_mask</remarks>
	InvocationMaskReadHUAWEI = 0x8000000000ul,
	/// <remarks>Provided by: VK_KHR_ray_tracing_maintenance1 with (VK_KHR_synchronization2 or VK_VERSION_1_3) and VK_KHR_ray_tracing_pipeline</remarks>
	ShaderBindingTableReadKHR = 0x10000000000ul,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapReadEXT = 0x100000000000ul,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapWriteEXT = 0x200000000000ul,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowReadNV = 0x40000000000ul,
	/// <remarks>Provided by: VK_NV_optical_flow</remarks>
	OpticalFlowWriteNV = 0x80000000000ul,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphReadARM = 0x800000000000ul,
	/// <remarks>Provided by: VK_ARM_data_graph</remarks>
	DataGraphWriteARM = 0x1000000000000ul,
	/// <remarks>Provided by: VK_EXT_memory_decompression</remarks>
	MemoryDecompressionReadEXT = 0x80000000000000ul,
	/// <remarks>Provided by: VK_EXT_memory_decompression</remarks>
	MemoryDecompressionWriteEXT = 0x100000000000000ul,
}
