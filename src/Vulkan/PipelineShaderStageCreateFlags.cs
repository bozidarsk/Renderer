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
	AllowVaryingSubgroupSize = 0x00000001,
	RequireFullSubgroups = 0x00000002,
	AllowVaryingSubgroupSizeExt = AllowVaryingSubgroupSize,
	RequireFullSubgroupsExt = RequireFullSubgroups,
}
