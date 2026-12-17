namespace Vulkan;

/// <summary>
/// Bitmask specifying how execution and memory dependencies are formed.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDependencyFlagBits.html">VkDependencyFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum DependencyFlags : uint
{
	ByRegion = 0x00000001,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	DeviceGroup = 0x00000004,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ViewLocal = 0x00000002,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_layout</remarks>
	FeedbackLoopEXT = 0x00000008,
	/// <remarks>Provided by: VK_KHR_maintenance8</remarks>
	QueueFamilyOwnershipTransferUseAllStagesKHR = 0x00000020,
	/// <remarks>Provided by: VK_KHR_maintenance9</remarks>
	AsymmetricEventKHR = 0x00000040,
	/// <remarks>Provided by: VK_KHR_multiview</remarks>
	ViewLocalKHR = ViewLocal,
	/// <remarks>Provided by: VK_KHR_device_group</remarks>
	DeviceGroupKHR = DeviceGroup,
}
