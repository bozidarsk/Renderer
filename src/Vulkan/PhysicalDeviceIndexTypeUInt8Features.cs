using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure describing whether uint8 index type can be used.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceIndexTypeUint8Features.html">VkPhysicalDeviceIndexTypeUint8Features</see></term>
/// <description>Provided by: VK_VERSION_1_4</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceIndexTypeUint8FeaturesKHR.html">VkPhysicalDeviceIndexTypeUint8FeaturesKHR</see></term>
/// <description>Provided by: VK_KHR_index_type_uint8</description>
/// </item>
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceIndexTypeUint8FeaturesEXT.html">VkPhysicalDeviceIndexTypeUint8FeaturesEXT</see></term>
/// <description>Provided by: VK_EXT_index_type_uint8</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceIndexTypeUInt8Features : IChainable
{
	public readonly StructureType Type = StructureType.PhysicalDeviceIndexTypeUInt8Features;
	public readonly nint Next;
	public readonly bool32 IndexTypeUInt8;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PhysicalDeviceIndexTypeUInt8Features(
		bool indexTypeUInt8
	)
	{
		this.IndexTypeUInt8 = indexTypeUInt8;
	}
}
