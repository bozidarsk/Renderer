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
public sealed class Device : VulkanObject<Device>
{
	private readonly DeviceHandle device;
	private readonly AllocationCallbacks? allocator;

	internal override DeviceHandle Handle => device;
	public override ObjectType Type => ObjectType.Device;

	public required uint ApiVersion { get; init; }

	public override string? Name
	{
		set
		{
			SetObjectName(this, value);
			field = value;
		}
		get;
	}

	/// <summary>
	/// Give an application-defined name to an object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkSetDebugUtilsObjectNameEXT.html">vkSetDebugUtilsObjectNameEXT</see></term>
	/// <description>Provided by: VK_EXT_debug_utils</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void SetObjectName<TSelf>(VulkanObject<TSelf> obj, string? name) where TSelf : VulkanObject<TSelf>
	{
		if (obj == null)
			throw new ArgumentNullException();

		if (obj.IsDisposed)
			throw new ObjectDisposedException(nameof(obj));

		using var nameInfo = new DebugUtilsObjectNameInfo(
			next: default,
			objectType: obj.Type,
			objectHandle: (ulong)(nint)obj.Handle,
			objectName: name
		);

		Result result = vkSetDebugUtilsObjectNameEXT(device, in nameInfo);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Update the contents of a descriptor set object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkUpdateDescriptorSets.html">vkUpdateDescriptorSets</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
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

	/// <summary>
	/// Get a queue handle from a device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetDeviceQueue.html">vkGetDeviceQueue</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Queue GetQueue(uint queueFamilyIndex, uint queueIndex)
	{
		vkGetDeviceQueue(device, queueFamilyIndex, queueIndex, out QueueHandle queue);

		return new(queue, this);
	}

	/// <summary>
	/// Wait for a device to become idle.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDeviceWaitIdle.html">vkDeviceWaitIdle</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void WaitIdle()
	{
		vkDeviceWaitIdle(device);
	}

	/// <summary>
	/// Destroy a logical device.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyDevice.html">vkDestroyDevice</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();

		vkDestroyDevice(device, allocator?.Handle ?? default);
	}

	internal Device(DeviceHandle device, AllocationCallbacks? allocator)
	{
		this.device = device;
		this.allocator = allocator;
	}
}
