namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryHeapFlagBits.html">VkMemoryHeapFlagBits</see>
///  - Bitmask specifying attribute flags for a heap.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
[System.Flags]
public enum MemoryHeapFlags : uint
{
	DeviceLocal = 0x00000001,
	MultiInstance = 0x00000002,
	TileMemoryQcom = 0x00000008,
	MultiInstanceKhr = MultiInstance,
}
