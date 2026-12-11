namespace Vulkan;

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
