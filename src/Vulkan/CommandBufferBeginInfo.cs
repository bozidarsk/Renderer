using System;
using System.Runtime.CompilerServices;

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
public readonly struct CommandBufferBeginInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.CommandBufferBeginInfo;
	public readonly nint Next;
	public readonly CommandBufferUsage Usage;
	private readonly Box<CommandBufferInheritanceInfo> inheritanceInfo;

	public CommandBufferInheritanceInfo InheritanceInfo => inheritanceInfo;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		inheritanceInfo.Dispose();
	}

	public CommandBufferBeginInfo(CommandBufferUsage usage, CommandBufferInheritanceInfo? inheritanceInfo)
	{
		this.Usage = usage;
		this.inheritanceInfo = (inheritanceInfo is CommandBufferInheritanceInfo x) ? new(x) : default;
	}
}
