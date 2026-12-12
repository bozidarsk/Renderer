namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentReference.html">VkAttachmentReference</see>
///  - Structure specifying an attachment reference.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct AttachmentReference
{
	public readonly uint Attachment;
	public readonly ImageLayout Layout;

	public AttachmentReference(uint attachment, ImageLayout layout) => (this.Attachment, this.Layout) = (attachment, layout);
}
