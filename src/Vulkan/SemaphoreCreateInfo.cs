using System.Runtime.CompilerServices;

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
public readonly struct SemaphoreCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.SemaphoreCreateInfo;
	public readonly nint Next;
	public readonly SemaphoreCreateFlags Flags;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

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

	public SemaphoreCreateInfo(SemaphoreCreateFlags flags)
	{
		this.Flags = flags;
	}
}
