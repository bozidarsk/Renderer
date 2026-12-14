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
	/// <remarks>Provided by: VK_KHR_maintenance11 with VK_EXT_shader_object, VK_EXT_graphics_pipeline_library</remarks>
	IndependentSetsEXT = 0x00000002,
	/// <remarks>Provided by: VK_KHR_maintenance11 with VK_EXT_shader_object and (VK_EXT_mesh_shader or VK_NV_mesh_shader)</remarks>
	NoTaskShaderKHR = 0x00000004,
}
