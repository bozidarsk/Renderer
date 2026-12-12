using System;

using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceMemoryProperties.html">VkPhysicalDeviceMemoryProperties</see>
///  - Structure specifying physical device memory properties.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public unsafe struct PhysicalDeviceMemoryProperties
{
	private uint memoryTypeCount;
	private fixed byte memoryTypes[VK_MAX_MEMORY_TYPES * 8];
	private uint memoryHeapCount;
	private fixed byte memoryHeaps[VK_MAX_MEMORY_HEAPS * 16];

	public MemoryType[] MemoryTypes { get { fixed (byte* x = memoryTypes) return new ReadOnlySpan<MemoryType>(x, (int)memoryTypeCount).ToArray(); } }
	public MemoryHeap[] MemoryHeaps { get { fixed (byte* x = memoryHeaps) return new ReadOnlySpan<MemoryHeap>(x, (int)memoryHeapCount).ToArray(); } }
}
