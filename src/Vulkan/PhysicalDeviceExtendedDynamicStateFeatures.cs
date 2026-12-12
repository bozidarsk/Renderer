namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceExtendedDynamicStateFeaturesEXT.html">VkPhysicalDeviceExtendedDynamicStateFeaturesEXT</see>
///  - Structure describing what extended dynamic state can be used.
/// </summary>
/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
public readonly struct PhysicalDeviceExtendedDynamicStateFeatures
{
	public readonly StructureType Type = StructureType.PhysicalDeviceExtendedDynamicStateFeatures;
	public readonly nint Next;
	public readonly bool32 ExtendedDynamicState;

	public PhysicalDeviceExtendedDynamicStateFeatures(
		nint next,
		bool extendedDynamicState
	)
	{
		this.Next = next;
		this.ExtendedDynamicState = extendedDynamicState;
	}
}
