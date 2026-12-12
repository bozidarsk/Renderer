using System.Runtime.InteropServices;

using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created command pool.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkCommandPoolCreateInfo.html">VkCommandPoolCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct CommandPoolCreateInfo
{
	public readonly StructureType Type = StructureType.CommandPoolCreateInfo;
	public readonly nint Next;
	public readonly CommandPoolCreateFlags Flags;
	public readonly uint QueueFamilyIndex;

	public CommandPool CreateCommandPool(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateCommandPool(device.Handle, in this, allocator?.Handle ?? default, out CommandPoolHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);

		[DllImport(VK_LIB)] static extern Result vkCreateCommandPool(DeviceHandle device, in CommandPoolCreateInfo createInfo, AllocationCallbacksHandle allocator, out CommandPoolHandle commandPool);
	}

	public CommandPoolCreateInfo(
		nint next,
		CommandPoolCreateFlags flags,
		uint queueFamilyIndex
	)
	{
		this.Next = next;
		this.Flags = flags;
		this.QueueFamilyIndex = queueFamilyIndex;
	}
}
