namespace Vulkan;

/// <summary>
/// Structure specifying an attachment reference.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentReference.html">VkAttachmentReference</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct AttachmentReference
{
	public readonly uint Attachment;
	public readonly ImageLayout Layout;

	public AttachmentReference(uint attachment, ImageLayout layout) => (this.Attachment, this.Layout) = (attachment, layout);
}
