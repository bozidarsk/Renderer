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
	UpdateAfterBind = 0x00000002,
	HostOnlyExt = 0x00000004,
	AllowOverallocationSetsNv = 0x00000008,
	AllowOverallocationPoolsNv = 0x00000010,
	UpdateAfterBindExt = UpdateAfterBind,
	HostOnlyValve = HostOnlyExt,
}
