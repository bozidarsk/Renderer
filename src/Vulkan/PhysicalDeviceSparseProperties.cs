namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPhysicalDeviceSparseProperties.html">VkPhysicalDeviceSparseProperties</see>
///  - Structure specifying physical device sparse memory properties.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct PhysicalDeviceSparseProperties
{
	public readonly bool32 ResidencyStandard2DBlockShape;
	public readonly bool32 ResidencyStandard2DMultisampleBlockShape;
	public readonly bool32 ResidencyStandard3DBlockShape;
	public readonly bool32 ResidencyAlignedMipSize;
	public readonly bool32 ResidencyNonResidentStrict;
}
