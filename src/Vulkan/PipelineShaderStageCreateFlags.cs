namespace Vulkan;

/// <summary>
/// Bitmask controlling how a pipeline shader stage is created.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineShaderStageCreateFlagBits.html">VkPipelineShaderStageCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineShaderStageCreateFlags : uint
{
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	AllowVaryingSubgroupSize = 0x00000001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	RequireFullSubgroups = 0x00000002,
	/// <remarks>Provided by: VK_EXT_subgroup_size_control</remarks>
	AllowVaryingSubgroupSizeEXT = AllowVaryingSubgroupSize,
	/// <remarks>Provided by: VK_EXT_subgroup_size_control</remarks>
	RequireFullSubgroupsEXT = RequireFullSubgroups,
}
