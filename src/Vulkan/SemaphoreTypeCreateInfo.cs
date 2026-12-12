namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreTypeCreateInfo.html">VkSemaphoreTypeCreateInfo</see>
///  - Structure specifying the type of a newly created semaphore.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_2</remarks>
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
