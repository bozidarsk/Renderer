using System;
using System.Runtime.InteropServices;

namespace Vulkan;

/// <summary>
/// Application-defined memory allocation function.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/PFN_vkAllocationFunction.html">PFN_vkAllocationFunction</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate nint AllocationFunction(nint userData, nuint size, nuint alignment, SystemAllocationScope allocationScope);

/// <summary>
/// Application-defined memory reallocation function.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/PFN_vkReallocationFunction.html">PFN_vkReallocationFunction</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate nint ReallocationFunction(nint userData, nint original, nuint size, nuint alignment, SystemAllocationScope allocationScope);

/// <summary>
/// Application-defined memory free function.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/PFN_vkFreeFunction.html">PFN_vkFreeFunction</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void FreeFunction(nint userData, nint memory);

/// <summary>
/// Application-defined memory allocation notification function.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/PFN_vkInternalAllocationNotification.html">PFN_vkInternalAllocationNotification</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void InternalAllocationNotification(nint userData, nuint size, InternalAllocationType allocationType, SystemAllocationScope allocationScope);

/// <summary>
/// Application-defined memory free notification function.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/PFN_vkInternalFreeNotification.html">PFN_vkInternalFreeNotification</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public delegate void InternalFreeNotification(nint userData, nuint size, InternalAllocationType allocationType, SystemAllocationScope allocationScope);

/// <summary>
/// Structure containing callback function pointers for memory allocation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkAllocationCallbacks.html">VkAllocationCallbacks</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class AllocationCallbacks : IDisposable
{
	private readonly AllocationCallbacksHandle allocationCallbacks;

	private readonly AllocationFunction allocationFunction;
	private readonly ReallocationFunction reallocationFunction;
	private readonly FreeFunction freeFunction;
	private readonly InternalAllocationNotification internalAllocationNotification;
	private readonly InternalFreeNotification internalFreeNotification;

	internal AllocationCallbacksHandle Handle => allocationCallbacks;

	public unsafe void Dispose()
	{
		if (allocationCallbacks == default)
			return;

		fixed (AllocationCallbacksHandle* pAllocationCallbacks = &allocationCallbacks)
		{
			Marshal.FreeHGlobal(*(nint*)pAllocationCallbacks);

			*pAllocationCallbacks = default;
		}
	}

	public override string ToString() => (allocationCallbacks != default) ? allocationCallbacks.ToString() : "null";

	public unsafe AllocationCallbacks(
		AllocationFunction allocationFunction,
		ReallocationFunction reallocationFunction,
		FreeFunction freeFunction,
		InternalAllocationNotification internalAllocationNotification,
		InternalFreeNotification internalFreeNotification,
		nint userData = 0
	)
	{
		if (allocationFunction == null || reallocationFunction == null || freeFunction == null || internalAllocationNotification == null || internalFreeNotification == null)
			throw new ArgumentNullException();

		this.allocationFunction = allocationFunction;
		this.reallocationFunction = reallocationFunction;
		this.freeFunction = freeFunction;
		this.internalAllocationNotification = internalAllocationNotification;
		this.internalFreeNotification = internalFreeNotification;

		nint* data = (nint*)Marshal.AllocHGlobal(6 * sizeof(nint));

		// this is the layout of VkAllocationCallbacks:
		data[0] = userData;
		data[1] = Marshal.GetFunctionPointerForDelegate(allocationFunction!);
		data[2] = Marshal.GetFunctionPointerForDelegate(reallocationFunction!);
		data[3] = Marshal.GetFunctionPointerForDelegate(freeFunction!);
		data[4] = Marshal.GetFunctionPointerForDelegate(internalAllocationNotification!);
		data[5] = Marshal.GetFunctionPointerForDelegate(internalFreeNotification!);

		fixed (AllocationCallbacksHandle* pAllocationCallbacks = &allocationCallbacks)
			*(nint*)pAllocationCallbacks = (nint)data;
	}
}
