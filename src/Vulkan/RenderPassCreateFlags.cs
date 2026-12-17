namespace Vulkan;

/// <summary>
/// Bitmask specifying additional properties of a render pass.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkRenderPassCreateFlagBits.html">VkRenderPassCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum RenderPassCreateFlags : uint
{
	/// <remarks>Provided by: VK_QCOM_render_pass_transform</remarks>
	TransformQCOM = 0x00000002,
	/// <remarks>Provided by: VK_VALVE_fragment_density_map_layered</remarks>
	PerLayerFragmentDensityVALVE = 0x00000004,
}
