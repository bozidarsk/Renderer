using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a command buffer submission.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferSubmitInfo.html">VkCommandBufferSubmitInfo</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferSubmitInfoKHR.html">VkCommandBufferSubmitInfoKHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct CommandBufferSubmitInfo : IChainable
{
	public readonly StructureType Type = StructureType.CommandBufferSubmitInfo;
	public readonly nint Next;
	private readonly CommandBufferHandle commandBuffer;
	public readonly uint DeviceMask;

	public CommandBuffer CommandBuffer => throw new NotImplementedException(); // cannot get device and commandPool params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public CommandBufferSubmitInfo(CommandBuffer commandBuffer, uint deviceMask)
	{
		this.commandBuffer = commandBuffer.Handle;
		this.DeviceMask = deviceMask;
	}
}
