namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreWaitFlagBits.html">VkSemaphoreWaitFlagBits</see>
///  - Bitmask specifying additional parameters of a semaphore wait operation.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_2</remarks>
[System.Flags]
public enum SemaphoreWaitFlags : uint
{
	Any = 0x00000001,
}
