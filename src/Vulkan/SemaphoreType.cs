namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreType.html">VkSemaphoreType</see>
///  - Specifies the type of a semaphore object.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_2</remarks>
public enum SemaphoreType : uint
{
	Binary = 0,
	Timeline = 1,
}
