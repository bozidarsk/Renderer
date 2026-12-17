namespace Vulkan;

/// <summary>
/// Bitmask specifying descriptor set layout binding properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorBindingFlagBits.html">VkDescriptorBindingFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorBindingFlagBitsEXT.html">VkDescriptorBindingFlagBitsEXT</see></term>
/// <description>Provided by: VK_EXT_descriptor_indexing</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DescriptorBindingFlags : uint
{
	UpdateAfterBind = 0x00000001,
	UpdateUnusedWhilePending = 0x00000002,
	PartiallyBound = 0x00000004,
	VariableDescriptorCount = 0x00000008,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	UpdateAfterBindEXT = UpdateAfterBind,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	UpdateUnusedWhilePendingEXT = UpdateUnusedWhilePending,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	PartiallyBoundEXT = PartiallyBound,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	VariableDescriptorCountEXT = VariableDescriptorCount,
}
