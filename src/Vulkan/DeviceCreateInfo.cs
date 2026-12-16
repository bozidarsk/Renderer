using System;
using System.Linq;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created device.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDeviceCreateInfo.html">VkDeviceCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DeviceCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.DeviceCreateInfo;
	public readonly nint Next;
	public readonly DeviceCreateFlags Flags;
	private readonly uint queueCreateInfoCount;
	private readonly Box<DeviceQueueCreateInfo> queueCreateInfos;
	private readonly uint enabledLayerCount;
	private readonly Box<cstring> enabledLayerNames;
	private readonly uint enabledExtensionCount;
	private readonly Box<cstring> enabledExtensionNames;
	private readonly Box<PhysicalDeviceFeaturesStruct> enabledFeatures;

	public string?[]? EnabledLayerNames => enabledLayerNames.ToArray(enabledLayerCount)?.Select(x => (string?)x).ToArray();
	public string?[]? EnabledExtensionNames => enabledExtensionNames.ToArray(enabledExtensionCount)?.Select(x => (string?)x).ToArray();

	public DeviceQueueCreateInfo[]? QueueCreateInfos => queueCreateInfos.ToArray(queueCreateInfoCount);
	public PhysicalDeviceFeatures EnabledFeatures => (PhysicalDeviceFeaturesStruct)enabledFeatures;

	/// <summary>
	/// Create a new device instance.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateDevice.html">vkCreateDevice</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Device CreateDevice(PhysicalDevice physicalDevice, AllocationCallbacks? allocator)
	{
		Result result = vkCreateDevice(physicalDevice.Handle, in this, allocator?.Handle ?? default, out DeviceHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, allocator) { ApiVersion = physicalDevice.ApiVersion };
	}

	public void Dispose()
	{
		foreach (var x in enabledLayerNames.ToArray(enabledLayerCount) ?? [])
			x.Dispose();

		foreach (var x in enabledExtensionNames.ToArray(enabledExtensionCount) ?? [])
			x.Dispose();

		enabledLayerNames.Dispose();
		enabledExtensionNames.Dispose();
		enabledFeatures.Dispose();
		queueCreateInfos.Dispose();
	}

	public DeviceCreateInfo(nint next, DeviceCreateFlags flags, DeviceQueueCreateInfo[]? queueCreateInfos, string?[]? enabledLayerNames, string?[]? enabledExtensionNames, PhysicalDeviceFeatures enabledFeatures)
	{
		this.Next = next;
		this.Flags = flags;

		this.queueCreateInfoCount = (uint)(queueCreateInfos?.Length ?? 0);
		this.queueCreateInfos = new(queueCreateInfos);

		this.enabledFeatures = new Box<PhysicalDeviceFeaturesStruct>(enabledFeatures);

		this.enabledLayerCount = (uint)(enabledLayerNames?.Length ?? 0);
		this.enabledLayerNames = new(enabledLayerNames?.Select(x => (cstring)x).ToArray());

		this.enabledExtensionCount = (uint)(enabledExtensionNames?.Length ?? 0);
		this.enabledExtensionNames = new(enabledExtensionNames?.Select(x => (cstring)x).ToArray());
	}
}
