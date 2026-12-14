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
public sealed class CommandPool : IDisposable
{
	private readonly CommandPoolHandle commandPool;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal CommandPoolHandle Handle => commandPool;

	public void FreeCommandBuffers(params CommandBuffer[] buffers)
	{
		if (buffers == null)
			throw new ArgumentNullException();

		vkFreeCommandBuffers(device.Handle, commandPool, (uint)buffers.Length, ref MemoryMarshal.GetArrayDataReference(buffers.Select(x => x.Handle).ToArray()));
	}

	public void Dispose()
	{
		vkDestroyCommandPool(device.Handle, commandPool, allocator?.Handle ?? default);
	}

	public override string ToString() => commandPool.ToString();

	internal CommandPool(CommandPoolHandle commandPool, Device device, AllocationCallbacks? allocator) =>
		(this.commandPool, this.device, this.allocator) = (commandPool, device, allocator)
	;
}
