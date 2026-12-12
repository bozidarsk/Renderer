using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferSubmitInfo.html">VkCommandBufferSubmitInfo</see>
///  - Structure specifying a command buffer submission.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_3</remarks>
public readonly struct CommandBufferSubmitInfo
{
	public readonly StructureType Type = StructureType.CommandBufferSubmitInfo;
	public readonly nint Next;
	private readonly CommandBufferHandle commandBuffer;
	public readonly uint DeviceMask;

	public CommandBuffer CommandBuffer => throw new NotImplementedException(); // cannot get device and commandPool params

	public CommandBufferSubmitInfo(nint next, CommandBuffer commandBuffer, uint deviceMask)
	{
		this.Next = next;
		this.commandBuffer = commandBuffer.Handle;
		this.DeviceMask = deviceMask;
	}
}
