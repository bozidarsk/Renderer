using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a semaphore object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphore.html">VkSemaphore</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Semaphore : IDisposable
{
	private readonly SemaphoreHandle semaphore;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal SemaphoreHandle Handle => semaphore;

	public void Wait(ulong value)
	{
		using var waitInfo = new SemaphoreWaitInfo(
			next: default,
			flags: SemaphoreWaitFlags.Any,
			semaphores: [this],
			values: [value]
		);

		Result result = vkWaitSemaphores(device.Handle, in waitInfo, ulong.MaxValue);
		if (result != Result.Success) throw new VulkanException(result);
	}

	public ulong GetCounterValue()
	{
		Result result = vkGetSemaphoreCounterValue(device.Handle, semaphore, out ulong value);
		if (result != Result.Success) throw new VulkanException(result);

		return value;
	}

	public void Dispose()
	{
		vkDestroySemaphore(device.Handle, semaphore, allocator?.Handle ?? default);
	}

	public override string ToString() => semaphore.ToString();

	internal Semaphore(SemaphoreHandle semaphore, Device device, AllocationCallbacks? allocator) =>
		(this.semaphore, this.device, this.allocator) = (semaphore, device, allocator)
	;
}
