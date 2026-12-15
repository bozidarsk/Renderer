using System;

using static Vulkan.Constants;

namespace Vulkan;

/// <summary>
/// Structure specifying physical device memory properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceMemoryProperties.html">VkPhysicalDeviceMemoryProperties</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public unsafe struct PhysicalDeviceMemoryProperties
{
	private uint memoryTypeCount;
	private fixed byte memoryTypes[VK_MAX_MEMORY_TYPES * 8];
	private uint memoryHeapCount;
	private fixed byte memoryHeaps[VK_MAX_MEMORY_HEAPS * 16];

	public MemoryType[] MemoryTypes { get { fixed (byte* x = memoryTypes) return new ReadOnlySpan<MemoryType>(x, (int)memoryTypeCount).ToArray(); } }
	public MemoryHeap[] MemoryHeaps { get { fixed (byte* x = memoryHeaps) return new ReadOnlySpan<MemoryHeap>(x, (int)memoryHeapCount).ToArray(); } }
}
