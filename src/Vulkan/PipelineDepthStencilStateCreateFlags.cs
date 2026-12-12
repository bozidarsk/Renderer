namespace Vulkan;

/// <summary>
/// Bitmask specifying additional depth/stencil state information.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineDepthStencilStateCreateFlagBits.html">VkPipelineDepthStencilStateCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0, VK_EXT_rasterization_order_attachment_access</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineDepthStencilStateCreateFlags : uint
{
	RasterizationOrderAttachmentDepthAccessExt = 0x00000001,
	RasterizationOrderAttachmentStencilAccessExt = 0x00000002,
	RasterizationOrderAttachmentDepthAccessArm = RasterizationOrderAttachmentDepthAccessExt,
	RasterizationOrderAttachmentStencilAccessArm = RasterizationOrderAttachmentStencilAccessExt,
}
