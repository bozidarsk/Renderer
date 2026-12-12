namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineLayoutCreateFlagBits.html">VkPipelineLayoutCreateFlagBits</see>
///  - Pipeline layout creation flag bits.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0, VK_EXT_graphics_pipeline_library</remarks>
[System.Flags]
public enum PipelineLayoutCreateFlags : uint
{
	IndependentSet = 0x00000002,
}
