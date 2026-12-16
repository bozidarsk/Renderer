using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a device memory object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDeviceMemory.html">VkDeviceMemory</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class DeviceMemory : VulkanObject<DeviceMemory>
{
	private readonly DeviceMemoryHandle deviceMemory;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override DeviceMemoryHandle Handle => deviceMemory;
	public override ObjectType Type => ObjectType.DeviceMemory;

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
	/// Bind device memory to a buffer object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkBindBufferMemory.html">vkBindBufferMemory</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Bind(Buffer buffer, DeviceSize offset = default)
	{
		Result result = vkBindBufferMemory(device.Handle, buffer.Handle, deviceMemory, offset);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Bind device memory to an image object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkBindImageMemory.html">vkBindImageMemory</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Bind(Image image, DeviceSize offset = default)
	{
		Result result = vkBindImageMemory(device.Handle, image.Handle, deviceMemory, offset);
		if (result != Result.Success) throw new VulkanException(result);
	}

	/// <summary>
	/// Map a memory object into application address space.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkMapMemory.html">vkMapMemory</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public nint Map(DeviceSize size, DeviceSize offset, MemoryMapFlags flags)
	{
		Result result = vkMapMemory(device.Handle, deviceMemory, offset, size, flags, out nint pointer);
		if (result != Result.Success) throw new VulkanException(result);

		return pointer;
	}

	/// <summary>
	/// Unmap a previously mapped memory object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkUnmapMemory.html">vkUnmapMemory</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void Unmap()
	{
		vkUnmapMemory(device.Handle, deviceMemory);
	}

	/// <summary>
	/// Free device memory.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkFreeMemory.html">vkFreeMemory</see></term>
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

		vkFreeMemory(device.Handle, deviceMemory, allocator?.Handle ?? default);
	}

	internal DeviceMemory(DeviceMemoryHandle deviceMemory, Device device, AllocationCallbacks? allocator)
	{
		this.deviceMemory = deviceMemory;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
