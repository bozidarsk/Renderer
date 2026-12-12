using System;
using System.Linq;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreWaitInfo.html">VkSemaphoreWaitInfo</see>
///  - Structure containing information about the semaphore wait condition.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_2</remarks>
public readonly struct SemaphoreWaitInfo : IDisposable
{
	public readonly StructureType Type = StructureType.SemaphoreWaitInfo;
	public readonly nint Next;
	public readonly SemaphoreWaitFlags Flags;
	private readonly uint semaphoreCount;
	private readonly Box<SemaphoreHandle> semaphores;
	private readonly Box<ulong> values;

	public Semaphore[]? Semaphores => throw new NotImplementedException(); // cannot get device and allocator params
	public ulong[]? Values => values.ToArray(semaphoreCount);

	public void Dispose()
	{
		semaphores.Dispose();
		values.Dispose();
	}

	public SemaphoreWaitInfo(nint next, SemaphoreWaitFlags flags, Semaphore[]? semaphores, ulong[]? values)
	{
		this.Next = next;
		this.Flags = flags;

		this.semaphoreCount = (uint)(semaphores?.Length ?? 0);
		this.semaphores = new(semaphores?.Select(x => x.Handle).ToArray());
		this.values = new(values);
	}
}
