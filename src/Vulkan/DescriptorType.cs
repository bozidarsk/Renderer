namespace Vulkan;

/// <summary>
/// Specifies the type of a descriptor in a descriptor set.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorType.html">VkDescriptorType</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum DescriptorType : uint
{
	Sampler = 0,
	CombinedImageSampler = 1,
	SampledImage = 2,
	StorageImage = 3,
	UniformTexelBuffer = 4,
	StorageTexelBuffer = 5,
	UniformBuffer = 6,
	StorageBuffer = 7,
	UniformBufferDynamic = 8,
	StorageBufferDynamic = 9,
	InputAttachment = 10,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	InlineUniformBlock = 1000138000,
	/// <remarks>Provided by: VK_KHR_acceleration_structure</remarks>
	AccelerationStructureKHR = 1000150000,
	/// <remarks>Provided by: VK_NV_ray_tracing</remarks>
	AccelerationStructureNV = 1000165000,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	SampleWeightImageQCOM = 1000440000,
	/// <remarks>Provided by: VK_QCOM_image_processing</remarks>
	BlockMatchImageQCOM = 1000440001,
	/// <remarks>Provided by: VK_ARM_tensors</remarks>
	TensorARM = 1000460000,
	/// <remarks>Provided by: VK_EXT_mutable_descriptor_type</remarks>
	MutableEXT = 1000351000,
	/// <remarks>Provided by: VK_NV_partitioned_acceleration_structure</remarks>
	PartitionedAccelerationStructureNV = 1000570000,
	/// <remarks>Provided by: VK_EXT_inline_uniform_block</remarks>
	InlineUniformBlockEXT = InlineUniformBlock,
	/// <remarks>Provided by: VK_VALVE_mutable_descriptor_type</remarks>
	MutableVALVE = MutableEXT,
}
