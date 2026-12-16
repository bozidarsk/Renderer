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
public sealed class Fence : VulkanObject<Fence>
{
	private readonly FenceHandle fence;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override FenceHandle Handle => fence;
	public override ObjectType Type => ObjectType.Fence;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	// DOCS vkWaitForFences
	public void Wait()
	{
		vkWaitForFences(device.Handle, 1, ref MemoryMarshal.GetArrayDataReference([fence]), true, ulong.MaxValue);
	}

	// DOCS vkResetFences
	public void Reset()
	{
		vkResetFences(device.Handle, 1, ref MemoryMarshal.GetArrayDataReference([fence]));
	}

	// DOCS vkDestroyFence
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyFence(device.Handle, fence, allocator?.Handle ?? default);
	}

	internal Fence(FenceHandle fence, Device device, AllocationCallbacks? allocator)
	{
		this.fence = fence;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}

public static class FenceExtensions
{
	// DOCS vkWaitForFences
	public static void WaitAll(this Fence[] fences, Device device)
	{
		if (fences == null)
			throw new ArgumentNullException();

		vkWaitForFences(device.Handle, (uint)fences.Length, ref MemoryMarshal.GetArrayDataReference(fences.Select(x => x.Handle).ToArray()), true, ulong.MaxValue);
	}

	// DOCS vkResetFences
	public static void ResetAll(this Fence[] fences, Device device)
	{
		if (fences == null)
			throw new ArgumentNullException();

		vkResetFences(device.Handle, (uint)fences.Length, ref MemoryMarshal.GetArrayDataReference(fences.Select(x => x.Handle).ToArray()));
	}
}
