using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreSubmitInfo.html">VkSemaphoreSubmitInfo</see>
///  - Structure specifying a semaphore signal or wait operation.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_3</remarks>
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
