namespace Vulkan;

/// <summary>
/// Indicate which dynamic state is taken from dynamic state commands.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDynamicState.html">VkDynamicState</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum DynamicState : uint
{
	Viewport = 0,
	Scissor = 1,
	LineWidth = 2,
	DepthBias = 3,
	BlendConstants = 4,
	DepthBounds = 5,
	StencilCompareMask = 6,
	StencilWriteMask = 7,
	StencilReference = 8,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	CullMode = 1000267000,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	FrontFace = 1000267001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PrimitiveTopology = 1000267002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ViewportWithCount = 1000267003,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	ScissorWithCount = 1000267004,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	VertexInputBindingStride = 1000267005,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DepthTestEnable = 1000267006,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DepthWriteEnable = 1000267007,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DepthCompareOp = 1000267008,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DepthBoundsTestEnable = 1000267009,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	StencilTestEnable = 1000267010,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	StencilOp = 1000267011,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	RasterizerDiscardEnable = 1000377001,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	DepthBiasEnable = 1000377002,
	/// <remarks>Provided by: VK_VERSION_1_3</remarks>
	PrimitiveRestartEnable = 1000377004,
	/// <remarks>Provided by: VK_VERSION_1_4</remarks>
	LineStipple = 1000259000,
	/// <remarks>Provided by: VK_NV_clip_space_w_scaling</remarks>
	ViewportWScalingNV = 1000087000,
	/// <remarks>Provided by: VK_EXT_discard_rectangles</remarks>
	DiscardRectangleEXT = 1000099000,
	/// <remarks>Provided by: VK_EXT_discard_rectangles</remarks>
	DiscardRectangleEnableEXT = 1000099001,
	/// <remarks>Provided by: VK_EXT_discard_rectangles</remarks>
	DiscardRectangleModeEXT = 1000099002,
	/// <remarks>Provided by: VK_EXT_sample_locations</remarks>
	SampleLocationsEXT = 1000143000,
	/// <remarks>Provided by: VK_KHR_ray_tracing_pipeline</remarks>
	RayTracingPipelineStackSizeKHR = 1000347000,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	ViewportShadingRatePaletteNV = 1000164004,
	/// <remarks>Provided by: VK_NV_shading_rate_image</remarks>
	ViewportCoarseSampleOrderNV = 1000164006,
	/// <remarks>Provided by: VK_NV_scissor_exclusive</remarks>
	ExclusiveScissorEnableNV = 1000205000,
	/// <remarks>Provided by: VK_NV_scissor_exclusive</remarks>
	ExclusiveScissorNV = 1000205001,
	/// <remarks>Provided by: VK_KHR_fragment_shading_rate</remarks>
	FragmentShadingRateKHR = 1000226000,
	/// <remarks>Provided by: VK_EXT_vertex_input_dynamic_state</remarks>
	VertexInputEXT = 1000352000,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state2</remarks>
	PatchControlPointsEXT = 1000377000,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state2</remarks>
	LogicOpEXT = 1000377003,
	/// <remarks>Provided by: VK_EXT_color_write_enable</remarks>
	ColorWriteEnableEXT = 1000381000,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	DepthClampEnableEXT = 1000455003,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	PolygonModeEXT = 1000455004,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	RasterizationSamplesEXT = 1000455005,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	SampleMaskEXT = 1000455006,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	AlphaToCoverageEnableEXT = 1000455007,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	AlphaToOneEnableEXT = 1000455008,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	LogicOpEnableEXT = 1000455009,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	ColorBlendEnableEXT = 1000455010,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	ColorBlendEquationEXT = 1000455011,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3</remarks>
	ColorWriteMaskEXT = 1000455012,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_KHR_maintenance2 or VK_VERSION_1_1</remarks>
	TessellationDomainOriginEXT = 1000455002,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_EXT_transform_feedback</remarks>
	RasterizationStreamEXT = 1000455013,
	/// <remarks>Provided by: VK_EXT_conservative_rasterization with VK_EXT_extended_dynamic_state3</remarks>
	ConservativeRasterizationModeEXT = 1000455014,
	/// <remarks>Provided by: VK_EXT_conservative_rasterization with VK_EXT_extended_dynamic_state3</remarks>
	ExtraPrimitiveOverestimationSizeEXT = 1000455015,
	/// <remarks>Provided by: VK_EXT_depth_clip_enable with VK_EXT_extended_dynamic_state3</remarks>
	DepthClipEnableEXT = 1000455016,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_EXT_sample_locations</remarks>
	SampleLocationsEnableEXT = 1000455017,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced with VK_EXT_extended_dynamic_state3</remarks>
	ColorBlendAdvancedEXT = 1000455018,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_EXT_provoking_vertex</remarks>
	ProvokingVertexModeEXT = 1000455019,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_VERSION_1_4 or VK_KHR_line_rasterization or VK_EXT_line_rasterization</remarks>
	LineRasterizationModeEXT = 1000455020,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_VERSION_1_4 or VK_KHR_line_rasterization or VK_EXT_line_rasterization</remarks>
	LineStippleEnableEXT = 1000455021,
	/// <remarks>Provided by: VK_EXT_depth_clip_control with VK_EXT_extended_dynamic_state3</remarks>
	DepthClipNegativeOneToOneEXT = 1000455022,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_clip_space_w_scaling</remarks>
	ViewportWScalingEnableNV = 1000455023,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_viewport_swizzle</remarks>
	ViewportSwizzleNV = 1000455024,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_fragment_coverage_to_color</remarks>
	CoverageToColorEnableNV = 1000455025,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_fragment_coverage_to_color</remarks>
	CoverageToColorLocationNV = 1000455026,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_framebuffer_mixed_samples</remarks>
	CoverageModulationModeNV = 1000455027,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_framebuffer_mixed_samples</remarks>
	CoverageModulationTableEnableNV = 1000455028,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_framebuffer_mixed_samples</remarks>
	CoverageModulationTableNV = 1000455029,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_shading_rate_image</remarks>
	ShadingRateImageEnableNV = 1000455030,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_representative_fragment_test</remarks>
	RepresentativeFragmentTestEnableNV = 1000455031,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state3 with VK_NV_coverage_reduction_mode</remarks>
	CoverageReductionModeNV = 1000455032,
	/// <remarks>Provided by: VK_EXT_attachment_feedback_loop_dynamic_state</remarks>
	AttachmentFeedbackLoopEnableEXT = 1000524000,
	/// <remarks>Provided by: VK_EXT_depth_clamp_control</remarks>
	DepthClampRangeEXT = 1000582000,
	/// <remarks>Provided by: VK_EXT_line_rasterization</remarks>
	LineStippleEXT = LineStipple,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	CullModeEXT = CullMode,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	FrontFaceEXT = FrontFace,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	PrimitiveTopologyEXT = PrimitiveTopology,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	ViewportWithCountEXT = ViewportWithCount,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	ScissorWithCountEXT = ScissorWithCount,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	VertexInputBindingStrideEXT = VertexInputBindingStride,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	DepthTestEnableEXT = DepthTestEnable,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	DepthWriteEnableEXT = DepthWriteEnable,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	DepthCompareOpEXT = DepthCompareOp,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	DepthBoundsTestEnableEXT = DepthBoundsTestEnable,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	StencilTestEnableEXT = StencilTestEnable,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state</remarks>
	StencilOpEXT = StencilOp,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state2</remarks>
	RasterizerDiscardEnableEXT = RasterizerDiscardEnable,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state2</remarks>
	DepthBiasEnableEXT = DepthBiasEnable,
	/// <remarks>Provided by: VK_EXT_extended_dynamic_state2</remarks>
	PrimitiveRestartEnableEXT = PrimitiveRestartEnable,
	/// <remarks>Provided by: VK_KHR_line_rasterization</remarks>
	LineStippleKHR = LineStipple,
}
