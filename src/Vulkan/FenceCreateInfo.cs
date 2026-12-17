using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created fence.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkFenceCreateInfo.html">VkFenceCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct FenceCreateInfo
{
	public readonly StructureType Type = StructureType.FenceCreateInfo;
	public readonly nint Next;
	public readonly FenceCreateFlags Flags;

	/// <summary>
	/// Create a new fence object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateFence.html">vkCreateFence</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Fence CreateFence(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateFence(device.Handle, in this, allocator?.Handle ?? default, out FenceHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public FenceCreateInfo(nint next, FenceCreateFlags flags) => (this.Next, this.Flags) = (next, flags);
}
