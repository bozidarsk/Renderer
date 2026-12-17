using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure containing parameters of a memory allocation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryAllocateInfo.html">VkMemoryAllocateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct MemoryAllocateInfo : IChainable
{
	public readonly StructureType Type = StructureType.MemoryAllocateInfo;
	public readonly nint Next;
	public readonly DeviceSize AllocationSize;
	public readonly uint MemoryTypeIndex;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Allocate device memory.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkAllocateMemory.html">vkAllocateMemory</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public DeviceMemory CreateDeviceMemory(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkAllocateMemory(device.Handle, in this, allocator?.Handle ?? default, out DeviceMemoryHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public MemoryAllocateInfo(
		DeviceSize allocationSize,
		uint memoryTypeIndex
	)
	{
		this.AllocationSize = allocationSize;
		this.MemoryTypeIndex = memoryTypeIndex;
	}
}
