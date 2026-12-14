using System;
using System.Linq;
using System.Runtime.InteropServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a fence object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFence.html">VkFence</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Fence : IDisposable
{
	private readonly FenceHandle fence;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal FenceHandle Handle => fence;

	public void Wait()
	{
		vkWaitForFences(device.Handle, 1, ref MemoryMarshal.GetArrayDataReference([fence]), true, ulong.MaxValue);
	}

	public void Reset()
	{
		vkResetFences(device.Handle, 1, ref MemoryMarshal.GetArrayDataReference([fence]));
	}

	public void Dispose()
	{
		vkDestroyFence(device.Handle, fence, allocator?.Handle ?? default);
	}

	public override string ToString() => fence.ToString();

	internal Fence(FenceHandle fence, Device device, AllocationCallbacks? allocator) =>
		(this.fence, this.device, this.allocator) = (fence, device, allocator)
	;
}

public static class FenceExtensions
{
	public static void WaitAll(this Fence[] fences, Device device)
	{
		if (fences == null)
			throw new ArgumentNullException();

		vkWaitForFences(device.Handle, (uint)fences.Length, ref MemoryMarshal.GetArrayDataReference(fences.Select(x => x.Handle).ToArray()), true, ulong.MaxValue);
	}

	public static void ResetAll(this Fence[] fences, Device device)
	{
		if (fences == null)
			throw new ArgumentNullException();

		vkResetFences(device.Handle, (uint)fences.Length, ref MemoryMarshal.GetArrayDataReference(fences.Select(x => x.Handle).ToArray()));
	}
}
