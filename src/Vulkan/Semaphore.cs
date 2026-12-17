using System;

using static Vulkan.Constants;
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

	/// <summary>
	/// Wait for timeline semaphores on the host.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkWaitSemaphores.html">vkWaitSemaphores</see></term>
	/// <description>Provided by: VK_VERSION_1_2</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkWaitSemaphoresKHR.html">vkWaitSemaphoresKHR</see></term>
	/// <description>Provided by: VK_KHR_timeline_semaphore</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Wait(ulong value)
	{
		using var waitInfo = new SemaphoreWaitInfo(
			next: default,
			flags: SemaphoreWaitFlags.Any,
			semaphores: [this],
			values: [value]
		);

		Result result;

#if VK_VERSION_1_2_OR_GREATER
		result = vkWaitSemaphores(device.Handle, in waitInfo, ulong.MaxValue);
#elif VK_KHR_timeline_semaphore
		result = vkWaitSemaphoresKHR(device.Handle, in waitInfo, ulong.MaxValue);
#else
		if (device.ApiVersion >= VK_VERSION_1_2)
			result = vkWaitSemaphores(device.Handle, in waitInfo, ulong.MaxValue);
		else
			result = vkWaitSemaphoresKHR(device.Handle, in waitInfo, ulong.MaxValue);
#endif
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Query the current state of a timeline semaphore.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetSemaphoreCounterValue.html">vkGetSemaphoreCounterValue</see></term>
	/// <description>Provided by: VK_VERSION_1_2</description>
	/// </item>
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetSemaphoreCounterValueKHR.html">vkGetSemaphoreCounterValueKHR</see></term>
	/// <description>Provided by: VK_KHR_timeline_semaphore</description>
	/// </item>
	/// </list>
	/// </remarks>
	public ulong GetCounterValue()
	{
		Result result;
		ulong value;

#if VK_VERSION_1_2
		result = vkGetSemaphoreCounterValue(device.Handle, semaphore, out value);
#elif VK_KHR_timeline_semaphore
		result = vkGetSemaphoreCounterValueKHR(device.Handle, semaphore, out value);
#else
		if (device.ApiVersion >= VK_VERSION_1_2)
			result = vkGetSemaphoreCounterValue(device.Handle, semaphore, out value);
		else
			result = vkGetSemaphoreCounterValueKHR(device.Handle, semaphore, out value);

		if (result != Result.Success) throw new VulkanException(result);

		return value;
#endif
	}

	/// <summary>
	/// Destroy a semaphore object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroySemaphore.html">vkDestroySemaphore</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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
