namespace Vulkan;

/// <summary>
/// Bitmask specifying descriptor set layout properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorSetLayoutCreateFlagBits.html">VkDescriptorSetLayoutCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DescriptorSetLayoutCreateFlags : uint
{
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	UpdateAfterBindPool = 0x00000002,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	PushDescriptor = 0x00000001,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferEXT = 0x00000010,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	EmbeddedImmutableSamplersEXT = 0x00000020,
	/// <remarks>Provided by: VK_NV_device_generated_commands_compute</remarks>
	IndirectBindableNV = 0x00000080,
	/// <remarks>Provided by: VK_EXT_mutable_descriptor_type</remarks>
	HostOnlyPoolEXT = 0x00000004,
	/// <remarks>Provided by: VK_NV_per_stage_descriptor_set</remarks>
	PerStageNV = 0x00000040,
	/// <remarks>Provided by: VK_KHR_push_descriptor</remarks>
	PushDescriptorKHR = PushDescriptor,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	UpdateAfterBindPoolEXT = UpdateAfterBindPool,
	/// <remarks>Provided by: VK_VALVE_mutable_descriptor_type</remarks>
	HostOnlyPoolVALVE = HostOnlyPoolEXT,
}
