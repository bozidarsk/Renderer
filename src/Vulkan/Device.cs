using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a device object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDevice.html">VkDevice</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Device : IDisposable
{
	private readonly DeviceHandle device;
	private readonly AllocationCallbacks? allocator;

	internal DeviceHandle Handle => device;

	public unsafe void UpdateDescriptorSets(WriteDescriptorSet[]? writes, WriteDescriptorSet[]? copies)
	{
		vkUpdateDescriptorSets(
			device,
			(uint)(writes?.Length ?? 0),
			ref (writes != null) ? ref MemoryMarshal.GetArrayDataReference(writes) : ref Unsafe.AsRef<WriteDescriptorSet>(default),
			(uint)(copies?.Length ?? 0),
			ref (copies != null) ? ref MemoryMarshal.GetArrayDataReference(copies) : ref Unsafe.AsRef<WriteDescriptorSet>(default)
		);
	}

	public Queue GetQueue(uint queueFamilyIndex, uint queueIndex)
	{
		vkGetDeviceQueue(device, queueFamilyIndex, queueIndex, out QueueHandle queue);

		return new(queue);
	}

	public void WaitIdle()
	{
		vkDeviceWaitIdle(device);
	}

	public void Dispose()
	{
		vkDestroyDevice(device, allocator?.Handle ?? default);
	}

	public override string ToString() => device.ToString();

	internal Device(DeviceHandle device, AllocationCallbacks? allocator) =>
		(this.device, this.allocator) = (device, allocator)
	;
}
