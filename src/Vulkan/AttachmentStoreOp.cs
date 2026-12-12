namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentStoreOp.html">VkAttachmentStoreOp</see>
///  - Specify how contents of an attachment are treated at the end of the subpass where it is last used.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public enum AttachmentStoreOp : uint
{
	Store = 0,
	DontCare = 1,
	None = 1000301000,
	NoneKhr = None,
	NoneQcom = None,
	NoneExt = None,
}
