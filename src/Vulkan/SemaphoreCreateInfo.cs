using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created semaphore.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSemaphoreCreateInfo.html">VkSemaphoreCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct SemaphoreCreateInfo
{
	public readonly StructureType Type = StructureType.SemaphoreCreateInfo;
	public readonly nint Next;
	public readonly SemaphoreCreateFlags Flags;

	/// <summary>
	/// Create a new queue semaphore object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateSemaphore.html">vkCreateSemaphore</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public Semaphore CreateSemaphore(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateSemaphore(device.Handle, in this, allocator?.Handle ?? default, out SemaphoreHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public SemaphoreCreateInfo(nint next, SemaphoreCreateFlags flags) => (this.Next, this.Flags) = (next, flags);
}
