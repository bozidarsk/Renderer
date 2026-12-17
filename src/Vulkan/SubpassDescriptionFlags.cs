namespace Vulkan;

/// <summary>
/// Bitmask specifying usage of a subpass.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubpassDescriptionFlagBits.html">VkSubpassDescriptionFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SubpassDescriptionFlags : uint
{
	/// <remarks>Provided by: VK_NVX_multiview_per_view_attributes</remarks>
	PerViewAttributesNVX = 0x00000001,
	/// <remarks>Provided by: VK_NVX_multiview_per_view_attributes</remarks>
	PerViewPositionXOnlyNVX = 0x00000002,
	/// <remarks>Provided by: VK_QCOM_tile_shading</remarks>
	TileShadingApronQCOM = 0x00000100,
	/// <remarks>Provided by: VK_EXT_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentColorAccessEXT = 0x00000010,
	/// <remarks>Provided by: VK_EXT_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentDepthAccessEXT = 0x00000020,
	/// <remarks>Provided by: VK_EXT_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentStencilAccessEXT = 0x00000040,
	/// <remarks>Provided by: VK_EXT_legacy_dithering</remarks>
	EnableLegacyDitheringEXT = 0x00000080,
	/// <remarks>Provided by: VK_EXT_custom_resolve</remarks>
	FragmentRegionEXT = 0x00000004,
	/// <remarks>Provided by: VK_EXT_custom_resolve</remarks>
	CustomResolveEXT = 0x00000008,
	/// <remarks>Provided by: VK_QCOM_render_pass_shader_resolve</remarks>
	FragmentRegionQCOM = FragmentRegionEXT,
	/// <remarks>Provided by: VK_QCOM_render_pass_shader_resolve</remarks>
	ShaderResolveQCOM = CustomResolveEXT,
	/// <remarks>Provided by: VK_ARM_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentColorAccessARM = RasterizationOrderAttachmentColorAccessEXT,
	/// <remarks>Provided by: VK_ARM_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentDepthAccessARM = RasterizationOrderAttachmentDepthAccessEXT,
	/// <remarks>Provided by: VK_ARM_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentStencilAccessARM = RasterizationOrderAttachmentStencilAccessEXT,
}
