using System;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;

using static Vulkan.Constants;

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

		[DllImport(VK_LIB)] static extern void vkUpdateDescriptorSets(
			DeviceHandle device,
			uint descriptorWriteCount,
			ref WriteDescriptorSet pDescriptorWrites,
			uint descriptorCopyCount,
			ref WriteDescriptorSet pDescriptorCopies
		);
	}

	public Queue GetQueue(uint queueFamilyIndex, uint queueIndex)
	{
		vkGetDeviceQueue(device, queueFamilyIndex, queueIndex, out QueueHandle queue);

		return new(queue);

		[DllImport(VK_LIB)] static extern void vkGetDeviceQueue(DeviceHandle device, uint queueFamilyIndex, uint queueIndex, out QueueHandle queue);
	}

	public void WaitIdle()
	{
		vkDeviceWaitIdle(device);

		[DllImport(VK_LIB)] static extern void vkDeviceWaitIdle(DeviceHandle device);
	}

	public string Name
	{
		set
		{
			var vkSetDebugUtilsObjectNameEXT = Marshal.GetDelegateForFunctionPointer<SetDebugUtilsObjectNameDelegate>(vkGetDeviceProcAddr(device, "vkSetDebugUtilsObjectNameEXT"));

			using var nameInfo = new DebugUtilsObjectNameInfo(
				next: default,
				objectType: ObjectType.Device,
				objectHandle: (ulong)(nint)device,
				objectName: value ?? throw new ArgumentNullException()
			);

			Result result = vkSetDebugUtilsObjectNameEXT(device, in nameInfo);
			if (result != Result.Success) throw new VulkanException(result);

			[DllImport(VK_LIB)] static extern nint vkGetDeviceProcAddr(DeviceHandle device, string name);
		}
	}

	public void Dispose()
	{
		vkDestroyDevice(device, allocator?.Handle ?? default);

		[DllImport(VK_LIB)] static extern void vkDestroyDevice(DeviceHandle device, AllocationCallbacksHandle allocator);
	}

	public override string ToString() => device.ToString();

	internal Device(DeviceHandle device, AllocationCallbacks? allocator) =>
		(this.device, this.allocator) = (device, allocator)
	;
}
