using System;
using System.Linq;
using System.Runtime.InteropServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a command pool object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandPool.html">VkCommandPool</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class CommandPool : VulkanObject<CommandPool>
{
	private readonly CommandPoolHandle commandPool;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override CommandPoolHandle Handle => commandPool;
	public override ObjectType Type => ObjectType.CommandPool;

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
	/// Free command buffers.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkFreeCommandBuffers.html">vkFreeCommandBuffers</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void FreeCommandBuffers(params CommandBuffer[] buffers)
	{
		if (buffers == null)
			throw new ArgumentNullException();

		vkFreeCommandBuffers(device.Handle, commandPool, (uint)buffers.Length, ref MemoryMarshal.GetArrayDataReference(buffers.Select(x => x.Handle).ToArray()));
	}

	/// <summary>
	/// Destroy a command pool object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyCommandPool.html">vkDestroyCommandPool</see></term>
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

		vkDestroyCommandPool(device.Handle, commandPool, allocator?.Handle ?? default);
	}

	internal CommandPool(CommandPoolHandle commandPool, Device device, AllocationCallbacks? allocator)
	{
		this.commandPool = commandPool;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
