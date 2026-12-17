namespace Vulkan;

/// <summary>
/// Structure describing what extended dynamic state can be used.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceExtendedDynamicStateFeaturesEXT.html">VkPhysicalDeviceExtendedDynamicStateFeaturesEXT</see></term>
/// <description>Provided by: VK_EXT_extended_dynamic_state</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceExtendedDynamicStateFeatures
{
	public readonly StructureType Type = StructureType.PhysicalDeviceExtendedDynamicStateFeaturesEXT;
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
