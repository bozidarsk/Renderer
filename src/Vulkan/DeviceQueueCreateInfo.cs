using System;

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
public readonly struct DeviceQueueCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.DeviceQueueCreateInfo;
	public readonly nint Next;
	public readonly DeviceQueueCreateFlags Flags;
	public readonly uint QueueFamilyIndex;
	private readonly uint queueCount;
	private readonly Box<float> queuePriorities;

	public float[]? QueuePriorities => queuePriorities.ToArray(queueCount);

	public void Dispose()
	{
		queuePriorities.Dispose();
	}

	public DeviceQueueCreateInfo(nint next, DeviceQueueCreateFlags flags, uint queueFamilyIndex, float[]? queuePriorities)
	{
		this.Next = next;
		this.Flags = flags;
		this.QueueFamilyIndex = queueFamilyIndex;

		this.queueCount = (uint)(queuePriorities?.Length ?? 0);
		this.queuePriorities = new(queuePriorities);
	}
}
