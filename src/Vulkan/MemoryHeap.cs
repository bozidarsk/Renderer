namespace Vulkan;

/// <summary>
/// Structure specifying a memory heap.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryHeap.html">VkMemoryHeap</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct MemoryHeap
{
	public readonly DeviceSize Size;
	public readonly MemoryHeapFlags Flags;
}
