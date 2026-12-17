using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a queue submit operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSubmitInfo.html">VkSubmitInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SubmitInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.SubmitInfo;
	public readonly nint Next;
	private readonly uint waitSemaphoreCount;
	private readonly Box<SemaphoreHandle> waitSemaphores;
	private readonly Box<PipelineStage> waitDstStageMasks;
	private readonly uint commandBufferCount;
	private readonly Box<CommandBufferHandle> commandBuffers;
	private readonly uint signalSemaphoreCount;
	private readonly Box<SemaphoreHandle> signalSemaphores;

	public Semaphore[]? WaitSemaphores => throw new NotImplementedException(); // cannot get allocator and device params
	public PipelineStage[]? WaitDstStage => throw new NotImplementedException(); // cannot get allocator and device params
	public CommandBuffer[]? CommandBuffers => throw new NotImplementedException(); // cannot get allocator and device params
	public Semaphore[]? SignalSemaphores => throw new NotImplementedException(); // cannot get allocator and device params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		waitSemaphores.Dispose();
		waitDstStageMasks.Dispose();
		commandBuffers.Dispose();
		signalSemaphores.Dispose();
	}

	public SubmitInfo(
		Semaphore[]? waitSemaphores,
		PipelineStage[]? waitDstStageMasks,
		CommandBuffer[]? commandBuffers,
		Semaphore[]? signalSemaphores
	)
	{
		if (waitSemaphores?.Length != waitDstStageMasks?.Length)
			throw new ArgumentOutOfRangeException();

		this.waitSemaphoreCount = (uint)(waitSemaphores?.Length ?? 0);
		this.waitSemaphores = new(waitSemaphores?.Select(x => x.Handle).ToArray());
		this.waitDstStageMasks = new(waitDstStageMasks);

		this.commandBufferCount = (uint)(commandBuffers?.Length ?? 0);
		this.commandBuffers = new(commandBuffers?.Select(x => x.Handle).ToArray());

		this.signalSemaphoreCount = (uint)(signalSemaphores?.Length ?? 0);
		this.signalSemaphores = new(signalSemaphores?.Select(x => x.Handle).ToArray());
	}
}
