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
public sealed class Semaphore : VulkanObject<Semaphore>
{
	private readonly SemaphoreHandle semaphore;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override SemaphoreHandle Handle => semaphore;
	public override ObjectType Type => ObjectType.Semaphore;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	// DOCS vkWaitSemaphores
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

	// DOCS vkGetSemaphoreCounterValue
	public ulong GetCounterValue()
	{
		Result result = vkGetSemaphoreCounterValue(device.Handle, semaphore, out ulong value);
		if (result != Result.Success) throw new VulkanException(result);

		return value;
	}

	// DOCS vkDestroySemaphore
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroySemaphore(device.Handle, semaphore, allocator?.Handle ?? default);
	}

	internal Semaphore(SemaphoreHandle semaphore, Device device, AllocationCallbacks? allocator)
	{
		this.semaphore = semaphore;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
