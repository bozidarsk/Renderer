using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure describing timeline semaphore features that can be supported by an implementation.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceTimelineSemaphoreFeatures.html">VkPhysicalDeviceTimelineSemaphoreFeatures</see></term>
/// <description>Provided by: VK_VERSION_1_2</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceTimelineSemaphoreFeaturesKHR.html">VkPhysicalDeviceTimelineSemaphoreFeaturesKHR</see></term>
/// <description>Provided by: VK_KHR_timeline_semaphore</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceTimelineSemaphoreFeatures : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceTimelineSemaphoreFeatures;
	public readonly nint Next;
	public readonly bool32 TimelineSemaphore;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceTimelineSemaphoreFeatures(
		bool timelineSemaphore
	)
	{
		this.TimelineSemaphore = timelineSemaphore;
	}
}
