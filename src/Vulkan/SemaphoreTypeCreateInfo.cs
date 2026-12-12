namespace Vulkan;

/// <summary>
/// Structure specifying the type of a newly created semaphore.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreTypeCreateInfo.html">VkSemaphoreTypeCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreTypeCreateInfoKHR.html">VkSemaphoreTypeCreateInfoKHR</see></term>
/// <description>Provided by: VK_KHR_timeline_semaphore</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SemaphoreTypeCreateInfo
{
	public readonly StructureType Type = StructureType.SemaphoreTypeCreateInfo;
	public readonly nint Next;
	public readonly SemaphoreType SemaphoreType;
	public readonly ulong InitialValue;

	public SemaphoreTypeCreateInfo(nint next, SemaphoreType semaphoreType, ulong initialValue)
	{
		this.Next = next;
		this.SemaphoreType = semaphoreType;
		this.InitialValue = initialValue;
	}
}
