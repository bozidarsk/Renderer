namespace Vulkan;

/// <summary>
/// Specifies the type of a semaphore object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreType.html">VkSemaphoreType</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreTypeKHR.html">VkSemaphoreTypeKHR</see></term>
/// <description>Provided by: VK_KHR_timeline_semaphore</description>
/// </item>
/// </list>
/// </remarks>
public enum SemaphoreType : uint
{
	Binary = 0,
	Timeline = 1,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	BinaryKHR = Binary,
	/// <remarks>Provided by: VK_KHR_timeline_semaphore</remarks>
	TimelineKHR = Timeline,
}
