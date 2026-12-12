using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubmitInfo2.html">VkSubmitInfo2</see>
///  - Structure specifying a queue submit operation.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_3</remarks>
public readonly struct SubmitInfo2 : IDisposable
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

	public void Dispose()
	{
		waitSemaphoreInfos.Dispose();
		commandBufferInfos.Dispose();
		signalSemaphoreInfos.Dispose();
	}

	public SubmitInfo2(nint next, SubmitFlags flags, SemaphoreSubmitInfo[]? waitSemaphoreInfos, CommandBufferSubmitInfo[]? commandBufferInfos, SemaphoreSubmitInfo[]? signalSemaphoreInfos)
	{
		this.Next = next;
		this.flags = flags;

		this.waitSemaphoreInfoCount = (uint)(waitSemaphoreInfos?.Length ?? 0);
		this.waitSemaphoreInfos = new(waitSemaphoreInfos);

		this.commandBufferInfoCount = (uint)(commandBufferInfos?.Length ?? 0);
		this.commandBufferInfos = new(commandBufferInfos);

		this.signalSemaphoreInfoCount = (uint)(signalSemaphoreInfos?.Length ?? 0);
		this.signalSemaphoreInfos = new(signalSemaphoreInfos);
	}
}
