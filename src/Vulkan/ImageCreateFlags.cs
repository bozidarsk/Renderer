namespace Vulkan;

/// <summary>
/// Bitmask specifying additional parameters of an image.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkImageCreateFlagBits.html">VkImageCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum ImageCreateFlags : uint
{
	SparseBinding = 0x00000001,
	SparseResidency = 0x00000002,
	SparseAliased = 0x00000004,
	MutableFormat = 0x00000008,
	CubeCompatible = 0x00000010,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Alias = 0x00000400,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	SplitInstanceBindRegions = 0x00000040,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	TwoDimensionalArrayCompatible = 0x00000020,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	BlockTexelViewCompatible = 0x00000080,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	ExtendedUsage = 0x00000100,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Protected = 0x00000800,
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Disjoint = 0x00000200,
	/// <remarks>Provided by: VK_NV_corner_sampled_image</remarks>
	CornerSampledNV = 0x00002000,
	/// <remarks>Provided by: VK_EXT_descriptor_heap</remarks>
	DescriptorHeapCaptureReplayEXT = 0x00010000,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	SampleLocationsCompatibleDepthEXT = 0x00001000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map</remarks>
	SubsampledEXT = 0x00004000,
	/// <remarks>Provided by: VK_EXT_multisampled_render_to_single_sampled</remarks>
	MultisampledRenderToSingleSampledEXT = 0x00040000,
	/// <remarks>Provided by: VK_EXT_image_2d_view_of_3d</remarks>
	TwoDimensionalViewCompatibleEXT = 0x00020000,
	/// <remarks>Provided by: VK_KHR_video_maintenance1</remarks>
	VideoProfileIndependentKHR = 0x00100000,
	/// <remarks>Provided by: VK_EXT_fragment_density_map_offset</remarks>
	FragmentDensityMapOffsetEXT = 0x00008000,
	/// <remarks>Provided by: VK_KHR_maintenance11</remarks>
	AliasSingleLayerDescriptorKHR = 0x00400000,
	/// <remarks>Provided by: VK_KHR_bind_memory2 with VK_KHR_device_group</remarks>
	SplitInstanceBindRegionsKHR = SplitInstanceBindRegions,
	/// <remarks>Provided by: VK_KHR_maintenance1</remarks>
	TwoDimensionalArrayCompatibleKHR = TwoDimensionalArrayCompatible,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	BlockTexelViewCompatibleKHR = BlockTexelViewCompatible,
	/// <remarks>Provided by: VK_KHR_maintenance2</remarks>
	ExtendedUsageKHR = ExtendedUsage,
	/// <remarks>Provided by: VK_KHR_sampler_ycbcr_conversion</remarks>
	DisjointKHR = Disjoint,
	/// <remarks>Provided by: VK_KHR_bind_memory2</remarks>
	AliasKHR = Alias,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferCaptureReplayEXT = DescriptorHeapCaptureReplayEXT,
	/// <remarks>Provided by: VK_QCOM_fragment_density_map_offset</remarks>
	FragmentDensityMapOffsetQCOM = FragmentDensityMapOffsetEXT,
}
