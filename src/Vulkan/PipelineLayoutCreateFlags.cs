namespace Vulkan;

/// <summary>
/// Pipeline layout creation flag bits.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineLayoutCreateFlagBits.html">VkPipelineLayoutCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0, VK_EXT_graphics_pipeline_library</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineLayoutCreateFlags : uint
{
	IndependentSet = 0x00000002,
}
