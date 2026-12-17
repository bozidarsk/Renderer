using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a queue submit operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubmitInfo2.html">VkSubmitInfo2</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubmitInfo2KHR.html">VkSubmitInfo2KHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SubmitInfo2 : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.SubmitInfo2;
	public readonly nint Next;
	public readonly SubmitFlags flags;
	private readonly uint waitSemaphoreInfoCount;
	private readonly Box<SemaphoreSubmitInfo> waitSemaphoreInfos;
	private readonly uint commandBufferInfoCount;
	private readonly Box<CommandBufferSubmitInfo> commandBufferInfos;
	private readonly uint signalSemaphoreInfoCount;
	private readonly Box<SemaphoreSubmitInfo> signalSemaphoreInfos;

	public SemaphoreSubmitInfo[]? WaitSemaphoreInfos => waitSemaphoreInfos.ToArray(waitSemaphoreInfoCount);
	public CommandBufferSubmitInfo[]? CommandBufferInfos => commandBufferInfos.ToArray(commandBufferInfoCount);
	public SemaphoreSubmitInfo[]? SignalSemaphoreInfos => signalSemaphoreInfos.ToArray(signalSemaphoreInfoCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		waitSemaphoreInfos.Dispose();
		commandBufferInfos.Dispose();
		signalSemaphoreInfos.Dispose();
	}

	public SubmitInfo2(SubmitFlags flags, SemaphoreSubmitInfo[]? waitSemaphoreInfos, CommandBufferSubmitInfo[]? commandBufferInfos, SemaphoreSubmitInfo[]? signalSemaphoreInfos)
	{
		this.flags = flags;

		this.waitSemaphoreInfoCount = (uint)(waitSemaphoreInfos?.Length ?? 0);
		this.waitSemaphoreInfos = new(waitSemaphoreInfos);

		this.commandBufferInfoCount = (uint)(commandBufferInfos?.Length ?? 0);
		this.commandBufferInfos = new(commandBufferInfos);

		this.signalSemaphoreInfoCount = (uint)(signalSemaphoreInfos?.Length ?? 0);
		this.signalSemaphoreInfos = new(signalSemaphoreInfos);
	}
}
