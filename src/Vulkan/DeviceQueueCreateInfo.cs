using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created device queue.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDeviceQueueCreateInfo.html">VkDeviceQueueCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DeviceQueueCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DeviceQueueCreateInfo;
	public readonly nint Next;
	public readonly DeviceQueueCreateFlags Flags;
	public readonly uint QueueFamilyIndex;
	private readonly uint queueCount;
	private readonly Box<float> queuePriorities;

	public float[]? QueuePriorities => queuePriorities.ToArray(queueCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		queuePriorities.Dispose();
	}

	public DeviceQueueCreateInfo(DeviceQueueCreateFlags flags, uint queueFamilyIndex, float[]? queuePriorities)
	{
		this.Flags = flags;
		this.QueueFamilyIndex = queueFamilyIndex;

		this.queueCount = (uint)(queuePriorities?.Length ?? 0);
		this.queuePriorities = new(queuePriorities);
	}
}
