namespace Vulkan;

/// <summary>
/// Bitmask specifying additional parameters of a semaphore wait operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreWaitFlagBits.html">VkSemaphoreWaitFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreWaitFlagBitsKHR.html">VkSemaphoreWaitFlagBitsKHR</see></term>
/// <description>Provided by: VK_KHR_timeline_semaphore</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum SemaphoreWaitFlags : uint
{
	Any = 0x00000001,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	AnyKHR = Any,
}
