using System;

namespace Vulkan;

/// <summary>
/// Structure specifying a command buffer begin operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandBufferBeginInfo.html">VkCommandBufferBeginInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct CommandBufferBeginInfo : IDisposable
{
	public readonly StructureType Type = StructureType.CommandBufferBeginInfo;
	public readonly nint Next;
	public readonly CommandBufferUsage Usage;
	private readonly Box<CommandBufferInheritanceInfo> inheritanceInfo;

	public CommandBufferInheritanceInfo InheritanceInfo => inheritanceInfo;

	public void Dispose()
	{
		inheritanceInfo.Dispose();
	}

	public CommandBufferBeginInfo(nint next, CommandBufferUsage usage, CommandBufferInheritanceInfo? inheritanceInfo)
	{
		this.Next = next;
		this.Usage = usage;
		this.inheritanceInfo = (inheritanceInfo is CommandBufferInheritanceInfo x) ? new(x) : default;
	}
}
