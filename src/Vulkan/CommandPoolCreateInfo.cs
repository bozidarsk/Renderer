using static Vulkan.Functions;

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

	/// <summary>
	/// Create a new command pool object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateCommandPool.html">vkCreateCommandPool</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public CommandPool CreateCommandPool(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateCommandPool(device.Handle, in this, allocator?.Handle ?? default, out CommandPoolHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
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
