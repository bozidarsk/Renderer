using System;
using System.Linq;
using System.Runtime.InteropServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying the allocation parameters for command buffer object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferAllocateInfo.html">VkCommandBufferAllocateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct CommandBufferAllocateInfo
{
	public readonly StructureType Type = StructureType.CommandBufferAllocateInfo;
	public readonly nint Next;
	private readonly CommandPoolHandle commandPool;
	public readonly CommandBufferLevel Level;
	public readonly uint CommandBufferCount;

	public CommandPool CommandPool => throw new NotImplementedException(); // cannot get allocator and device params

	/// <summary>
	/// Allocate command buffers from an existing command pool.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkAllocateCommandBuffers.html">vkAllocateCommandBuffers</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public CommandBuffer[] CreateCommandBuffers(Device device, CommandPool commandPool)
	{
		var commandBuffers = new CommandBufferHandle[this.CommandBufferCount];

		Result result = vkAllocateCommandBuffers(device.Handle, in this, ref MemoryMarshal.GetArrayDataReference(commandBuffers));
		if (result != Result.Success) throw new VulkanException(result);

		return commandBuffers.Select(x => new CommandBuffer(x, device, commandPool)).ToArray();
	}

	public CommandBufferAllocateInfo(
		nint next,
		CommandPool commandPool,
		CommandBufferLevel level,
		uint commandBufferCount
	)
	{
		this.Next = next;
		this.commandPool = commandPool.Handle;
		this.Level = level;
		this.CommandBufferCount = commandBufferCount;
	}
}
