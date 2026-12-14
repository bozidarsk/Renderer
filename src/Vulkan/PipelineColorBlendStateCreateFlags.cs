namespace Vulkan;

/// <summary>
/// Bitmask specifying additional color blend state information.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineColorBlendStateCreateFlagBits.html">VkPipelineColorBlendStateCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0, VK_EXT_rasterization_order_attachment_access</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum PipelineColorBlendStateCreateFlags : uint
{
	/// <remarks>Provided by: VK_EXT_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentAccessEXT = 0x00000001,
	/// <remarks>Provided by: VK_ARM_rasterization_order_attachment_access</remarks>
	RasterizationOrderAttachmentAccessARM = RasterizationOrderAttachmentAccessEXT,
}
