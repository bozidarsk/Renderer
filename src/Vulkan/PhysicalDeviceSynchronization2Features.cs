using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure describing whether the implementation supports v2 synchronization commands.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceSynchronization2Features.html">VkPhysicalDeviceSynchronization2Features</see></term>
/// <description>Provided by: VK_VERSION_1_3</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceSynchronization2FeaturesKHR.html">VkPhysicalDeviceSynchronization2FeaturesKHR</see></term>
/// <description>Provided by: VK_KHR_synchronization2</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceSynchronization2Features : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceSynchronization2Features;
	public readonly nint Next;
	public readonly bool32 Synchronization2;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceSynchronization2Features(bool synchronization2)
	{
		this.Synchronization2 = synchronization2;
	}
}
