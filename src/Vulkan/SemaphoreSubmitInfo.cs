using System;

namespace Vulkan;

public readonly struct SemaphoreSubmitInfo
{
	public readonly StructureType Type = StructureType.SemaphoreSubmitInfo;
	public readonly nint Next;
	private readonly SemaphoreHandle semaphore;
	public readonly ulong Value;
	public readonly PipelineStage2 Stage;
	public readonly uint DeviceIndex;

	public Semaphore Semaphore => throw new NotImplementedException(); // cannot get device and allocator params

	public SemaphoreSubmitInfo(nint next, Semaphore semaphore, ulong value, PipelineStage2 stage, uint deviceIndex)
	{
		this.Next = next;
		this.semaphore = semaphore.Handle;
		this.Value = value;
		this.Stage = stage;
		this.DeviceIndex = deviceIndex;
	}
}
