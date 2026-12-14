namespace Vulkan;

/// <summary>
/// Bitmask specifying certain supported operations on a descriptor pool.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDescriptorPoolCreateFlagBits.html">VkDescriptorPoolCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DescriptorPoolCreateFlags : uint
{
	FreeDescriptorSet = 0x00000001,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	UpdateAfterBind = 0x00000002,
	/// <remarks>Provided by: VK_EXT_mutable_descriptor_type</remarks>
	HostOnlyEXT = 0x00000004,
	/// <remarks>Provided by: VK_NV_descriptor_pool_overallocation</remarks>
	AllowOverallocationSetsNV = 0x00000008,
	/// <remarks>Provided by: VK_NV_descriptor_pool_overallocation</remarks>
	AllowOverallocationPoolsNV = 0x00000010,
	/// <remarks>Provided by: VK_EXT_descriptor_indexing</remarks>
	UpdateAfterBindEXT = UpdateAfterBind,
	/// <remarks>Provided by: VK_VALVE_mutable_descriptor_type</remarks>
	HostOnlyVALVE = HostOnlyEXT,
}
