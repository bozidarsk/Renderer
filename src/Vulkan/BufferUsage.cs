namespace Vulkan;

/// <summary>
/// Bitmask specifying allowed usage of a buffer.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferUsageFlagBits.html">VkBufferUsageFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum BufferUsage : uint
{
	TransferSrc = 0x00000001,
	TransferDst = 0x00000002,
	UniformTexelBuffer = 0x00000004,
	StorageTexelBuffer = 0x00000008,
	UniformBuffer = 0x00000010,
	StorageBuffer = 0x00000020,
	IndexBuffer = 0x00000040,
	VertexBuffer = 0x00000080,
	IndirectBuffer = 0x00000100,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	ShaderDeviceAddress = 0x00020000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeSrcKHR = 0x00002000,
	/// <remarks>Provided by: VK_KHR_video_decode_queue</remarks>
	VideoDecodeDstKHR = 0x00004000,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackBufferEXT = 0x00000800,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackCounterBufferEXT = 0x00001000,
	/// <remarks>Provided by: VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingEXT = 0x00000200,
	/// <remarks>Provided by: VK_AMDX_shader_enqueue</remarks>
	ExecutionGraphScratchAMDX = 0x02000000,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	DescriptorHeapEXT = 0x10000000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureBuildInputReadOnlyKHR = 0x00080000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureStorageKHR = 0x00100000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	ShaderBindingTableKHR = 0x00000400,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeDstKHR = 0x00008000,
	/// <remarks>Provided by: VK_KHR_video_encode_queue</remarks>
	VideoEncodeSrcKHR = 0x00010000,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	SamplerDescriptorBufferEXT = 0x00200000,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	ResourceDescriptorBufferEXT = 0x00400000,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	PushDescriptorsDescriptorBufferEXT = 0x04000000,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapBuildInputReadOnlyEXT = 0x00800000,
	/// <remarks>Provided by: VK_EXT_opacity_micromap</remarks>
	MicromapStorageEXT = 0x01000000,
	/// <remarks>Provided by: VK_QCOM_tile_memory_heap</remarks>
	TileMemoryQCOM = 0x08000000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	RayTracingNV = ShaderBindingTableKHR,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	ShaderDeviceAddressEXT = ShaderDeviceAddress,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	ShaderDeviceAddressKHR = ShaderDeviceAddress,
}
