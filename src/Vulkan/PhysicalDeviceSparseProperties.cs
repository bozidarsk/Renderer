namespace Vulkan;

/// <summary>
/// Structure specifying physical device sparse memory properties.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceSparseProperties.html">VkPhysicalDeviceSparseProperties</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PhysicalDeviceSparseProperties
{
	public readonly bool32 ResidencyStandard2DBlockShape;
	public readonly bool32 ResidencyStandard2DMultisampleBlockShape;
	public readonly bool32 ResidencyStandard3DBlockShape;
	public readonly bool32 ResidencyAlignedMipSize;
	public readonly bool32 ResidencyNonResidentStrict;
}
