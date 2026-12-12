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
	UpdateAfterBindPool = 0x00000002,
	PushDescriptor = 0x00000001,
	DescriptorBufferExt = 0x00000010,
	EmbeddedImmutableSamplersExt = 0x00000020,
	IndirectBindableNv = 0x00000080,
	HostOnlyPoolExt = 0x00000004,
	PerStageNv = 0x00000040,
	PushDescriptorKhr = PushDescriptor,
	UpdateAfterBindPoolExt = UpdateAfterBindPool,
	HostOnlyPoolValve = HostOnlyPoolExt,
}
