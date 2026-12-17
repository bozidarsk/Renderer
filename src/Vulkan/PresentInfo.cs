using System;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure describing parameters of a queue presentation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPresentInfoKHR.html">VkPresentInfoKHR</see></term>
/// <description>Provided by: VK_KHR_swapchain</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PresentInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.PresentInfoKHR;
	public readonly nint Next;
	private readonly uint waitSemaphoreCount;
	private readonly Box<SemaphoreHandle> waitSemaphores;
	private readonly uint swapchainCount;
	private readonly Box<SwapchainHandle> swapchains;
	private readonly Box<uint> imageIndices;
	private readonly Box<Result> results;

	public Semaphore[]? WaitSemaphores => throw new NotImplementedException(); // cannot get device and allocator params
	public Swapchain[]? Swapchains => throw new NotImplementedException(); // cannot get device and allocator params
	public uint[]? ImageIndices => imageIndices.ToArray(swapchainCount);
	public Result[]? Results => results.ToArray(swapchainCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		waitSemaphores.Dispose();
		swapchains.Dispose();
		imageIndices.Dispose();
		results.Dispose();
	}

	public PresentInfo(
		Semaphore[]? waitSemaphores,
		Swapchain[]? swapchains,
		uint[]? imageIndices,
		Result[]? results
	)
	{
		if (swapchains?.Length != imageIndices?.Length)
			throw new ArgumentOutOfRangeException();

		this.waitSemaphoreCount = (uint)(waitSemaphores?.Length ?? 0);
		this.waitSemaphores = new(waitSemaphores?.Select(x => x.Handle).ToArray());

		this.swapchainCount = (uint)(swapchains?.Length ?? 0);
		this.swapchains = new(swapchains?.Select(x => x.Handle).ToArray());
		this.imageIndices = new(imageIndices);
		this.results = new(results);
	}
}
