namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorBindingFlagBits.html">VkDescriptorBindingFlagBits</see>
///  - Bitmask specifying descriptor set layout binding properties.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_2</remarks>
[System.Flags]
public enum DescriptorBindingFlags : uint
{
	UpdateAfterBind = 0x00000001,
	UpdateUnusedWhilePending = 0x00000002,
	PartiallyBound = 0x00000004,
	VariableDescriptorCount = 0x00000008,
	UpdateAfterBindExt = UpdateAfterBind,
	UpdateUnusedWhilePendingExt = UpdateUnusedWhilePending,
	PartiallyBoundExt = PartiallyBound,
	VariableDescriptorCountExt = VariableDescriptorCount,
}
