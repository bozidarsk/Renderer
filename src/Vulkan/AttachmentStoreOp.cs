namespace Vulkan;

/// <summary>
/// Specify how contents of an attachment are treated at the end of the subpass where it is last used.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAttachmentStoreOp.html">VkAttachmentStoreOp</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum AttachmentStoreOp : uint
{
	Store = 0,
	DontCare = 1,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	None = 1000301000,
	/// <remarks>Provided by: VK_KHR_dynamic_rendering, VK_KHR_load_store_op_none</remarks>
	NoneKHR = None,
	/// <remarks>Provided by: VK_QCOM_render_pass_store_ops</remarks>
	NoneQCOM = None,
	/// <remarks>Provided by: VK_EXT_load_store_op_none</remarks>
	NoneEXT = None,
}
