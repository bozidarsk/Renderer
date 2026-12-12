namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceIndexTypeUint8Features.html">VkPhysicalDeviceIndexTypeUint8Features</see>
///  - Structure describing whether uint8 index type can be used.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_4</remarks>
public readonly struct PhysicalDeviceIndexTypeUInt8Features
{
	public readonly StructureType Type = StructureType.PhysicalDeviceIndexTypeUInt8Features;
	public readonly nint Next;
	public readonly bool32 IndexTypeUInt8;

	public PhysicalDeviceIndexTypeUInt8Features(
		nint next,
		bool indexTypeUInt8
	)
	{
		this.Next = next;
		this.IndexTypeUInt8 = indexTypeUInt8;
	}
}
