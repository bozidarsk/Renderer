using System;
using System.Runtime.InteropServices;

using static Vulkan.Constants;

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

		[DllImport(VK_LIB)] static extern Result vkWaitSemaphores(DeviceHandle device, in SemaphoreWaitInfo waitInfo, ulong timeout);
	}

	public ulong GetCounterValue()
	{
		Result result = vkGetSemaphoreCounterValue(device.Handle, semaphore, out ulong value);
		if (result != Result.Success) throw new VulkanException(result);

		return value;

		[DllImport(VK_LIB)] static extern Result vkGetSemaphoreCounterValue(DeviceHandle device, SemaphoreHandle semaphore, out ulong value);
	}

	public string Name
	{
		set
		{
			var vkSetDebugUtilsObjectNameEXT = Marshal.GetDelegateForFunctionPointer<SetDebugUtilsObjectNameDelegate>(vkGetDeviceProcAddr(device.Handle, "vkSetDebugUtilsObjectNameEXT"));

			using var nameInfo = new DebugUtilsObjectNameInfo(
				next: default,
				objectType: ObjectType.Semaphore,
				objectHandle: (ulong)(nint)semaphore,
				objectName: value ?? throw new ArgumentNullException()
			);

			Result result = vkSetDebugUtilsObjectNameEXT(device.Handle, in nameInfo);
			if (result != Result.Success) throw new VulkanException(result);

			[DllImport(VK_LIB)] static extern nint vkGetDeviceProcAddr(DeviceHandle device, string name);
		}
	}

	public void Dispose()
	{
		vkDestroySemaphore(device.Handle, semaphore, allocator?.Handle ?? default);

		[DllImport(VK_LIB)] static extern void vkDestroySemaphore(DeviceHandle device, SemaphoreHandle semaphore, AllocationCallbacksHandle allocator);
	}

	public override string ToString() => semaphore.ToString();

	internal Semaphore(SemaphoreHandle semaphore, Device device, AllocationCallbacks? allocator) =>
		(this.semaphore, this.device, this.allocator) = (semaphore, device, allocator)
	;
}
