namespace Vulkan;

/// <summary>
/// Bitmask specifying memory access types that will participate in a memory dependency.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAccessFlagBits.html">VkAccessFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum Access : uint
{
	IndirectCommandRead = 0x00000001,
	IndexRead = 0x00000002,
	VertexAttributeRead = 0x00000004,
	UniformRead = 0x00000008,
	InputAttachmentRead = 0x00000010,
	ShaderRead = 0x00000020,
	ShaderWrite = 0x00000040,
	ColorAttachmentRead = 0x00000080,
	ColorAttachmentWrite = 0x00000100,
	DepthStencilAttachmentRead = 0x00000200,
	DepthStencilAttachmentWrite = 0x00000400,
	TransferRead = 0x00000800,
	TransferWrite = 0x00001000,
	HostRead = 0x00002000,
	HostWrite = 0x00004000,
	MemoryRead = 0x00008000,
	MemoryWrite = 0x00010000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	None = 0,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackWriteEXT = 0x02000000,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackCounterReadEXT = 0x04000000,
	/// <remarks>Provided by: VK_EXT_transform_feedback</remarks>
	TransformFeedbackCounterWriteEXT = 0x08000000,
	/// <remarks>Provided by: VK_EXT_conditional_rendering</remarks>
	ConditionalRenderingReadEXT = 0x00100000,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ColorAttachmentReadNoncoherentEXT = 0x00080000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureReadKHR = 0x00200000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureWriteKHR = 0x00400000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	FragmentDensityMapReadEXT = 0x01000000,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateAttachmentReadKHR = 0x00800000,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	CommandPreprocessReadEXT = 0x00020000,
	/// <remarks>Provided by: VK_EXT_device_generated_commands</remarks>
	CommandPreprocessWriteEXT = 0x00040000,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	ShadingRateImageReadNV = FragmentShadingRateAttachmentReadKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureReadNV = AccelerationStructureReadKHR,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureWriteNV = AccelerationStructureWriteKHR,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	CommandPreprocessReadNV = CommandPreprocessReadEXT,
	/// <remarks>Provided by: VK_NV_device_generated_commands</remarks>
	CommandPreprocessWriteNV = CommandPreprocessWriteEXT,
	/// <remarks>Provided by: VK_KHR_synchronization2</remarks>
	NoneKHR = None,
}
