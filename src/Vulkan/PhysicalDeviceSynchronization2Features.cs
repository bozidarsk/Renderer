namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceSynchronization2Features.html">VkPhysicalDeviceSynchronization2Features</see>
///  - Structure describing whether the implementation supports v2 synchronization commands.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_3</remarks>
public readonly struct PhysicalDeviceSynchronization2Features
{
	public readonly StructureType Type = StructureType.PhysicalDeviceSynchronization2Features;
	public readonly nint Next;
	public readonly bool32 Synchronization2;

	public PhysicalDeviceSynchronization2Features(nint next, bool synchronization2)
	{
		this.Next = next;
		this.Synchronization2 = synchronization2;
	}
}
