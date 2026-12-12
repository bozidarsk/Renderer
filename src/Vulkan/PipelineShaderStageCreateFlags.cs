namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineShaderStageCreateFlagBits.html">VkPipelineShaderStageCreateFlagBits</see>
///  - Bitmask controlling how a pipeline shader stage is created.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum PipelineShaderStageCreateFlags : uint
{
	AllowVaryingSubgroupSize = 0x00000001,
	RequireFullSubgroups = 0x00000002,
	AllowVaryingSubgroupSizeExt = AllowVaryingSubgroupSize,
	RequireFullSubgroupsExt = RequireFullSubgroups,
}
