using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying a semaphore signal or wait operation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreSubmitInfo.html">VkSemaphoreSubmitInfo</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreSubmitInfoKHR.html">VkSemaphoreSubmitInfoKHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SemaphoreSubmitInfo : IChainable
{
	public readonly StructureType Type = StructureType.SemaphoreSubmitInfo;
	public readonly nint Next;
	private readonly SemaphoreHandle semaphore;
	public readonly ulong Value;
	public readonly PipelineStage2 Stage;
	public readonly uint DeviceIndex;

	public Semaphore Semaphore => throw new NotImplementedException(); // cannot get device and allocator params

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public SemaphoreSubmitInfo(Semaphore semaphore, ulong value, PipelineStage2 stage, uint deviceIndex)
	{
		this.semaphore = semaphore.Handle;
		this.Value = value;
		this.Stage = stage;
		this.DeviceIndex = deviceIndex;
	}
}
