namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryHeap.html">VkMemoryHeap</see>
///  - Structure specifying a memory heap.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct MemoryHeap
{
	public readonly DeviceSize Size;
	public readonly MemoryHeapFlags Flags;
}
