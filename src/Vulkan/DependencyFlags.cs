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
	DeviceGroup = 0x00000004,
	ViewLocal = 0x00000002,
	FeedbackLoopExt = 0x00000008,
	QueueFamilyOwnershipTransferUseAllStagesKhr = 0x00000020,
	AsymmetricEventKhr = 0x00000040,
	ViewLocalKhr = ViewLocal,
	DeviceGroupKhr = DeviceGroup,
}
