using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure containing information about the semaphore wait condition.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreWaitInfo.html">VkSemaphoreWaitInfo</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreWaitInfoKHR.html">VkSemaphoreWaitInfoKHR</see></term>
/// <description>Provided by: VK_KHR_timeline_semaphore</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SemaphoreWaitInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.SemaphoreWaitInfo;
	public readonly nint Next;
	public readonly SemaphoreWaitFlags Flags;
	private readonly uint semaphoreCount;
	private readonly Box<SemaphoreHandle> semaphores;
	private readonly Box<ulong> values;

	public Semaphore[]? Semaphores => throw new NotImplementedException(); // cannot get device and allocator params
	public ulong[]? Values => values.ToArray(semaphoreCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		semaphores.Dispose();
		values.Dispose();
	}

	public SemaphoreWaitInfo(SemaphoreWaitFlags flags, Semaphore[]? semaphores, ulong[]? values)
	{
		this.Flags = flags;

		this.semaphoreCount = (uint)(semaphores?.Length ?? 0);
		this.semaphores = new(semaphores?.Select(x => x.Handle).ToArray());
		this.values = new(values);
	}
}
