namespace Vulkan;

/// <summary>
/// Framebuffer blending operations.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBlendOp.html">VkBlendOp</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public enum BlendOp : uint
{
	Add = 0,
	Subtract = 1,
	ReverseSubtract = 2,
	Min = 3,
	Max = 4,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ZeroEXT = 1000148000,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	SrcEXT = 1000148001,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DstEXT = 1000148002,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	SrcOverEXT = 1000148003,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DstOverEXT = 1000148004,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	SrcInEXT = 1000148005,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DstInEXT = 1000148006,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	SrcOutEXT = 1000148007,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DstOutEXT = 1000148008,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	SrcAtopEXT = 1000148009,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DstAtopEXT = 1000148010,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	XorEXT = 1000148011,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	MultiplyEXT = 1000148012,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ScreenEXT = 1000148013,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	OverlayEXT = 1000148014,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DarkenEXT = 1000148015,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	LightenEXT = 1000148016,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ColordodgeEXT = 1000148017,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ColorburnEXT = 1000148018,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	HardlightEXT = 1000148019,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	SoftlightEXT = 1000148020,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	DifferenceEXT = 1000148021,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ExclusionEXT = 1000148022,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	InvertEXT = 1000148023,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	InvertRGBEXT = 1000148024,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	LineardodgeEXT = 1000148025,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	LinearburnEXT = 1000148026,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	VividlightEXT = 1000148027,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	LinearlightEXT = 1000148028,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PinlightEXT = 1000148029,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	HardmixEXT = 1000148030,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	HslHueEXT = 1000148031,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	HslSaturationEXT = 1000148032,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	HslColorEXT = 1000148033,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	HslLuminosityEXT = 1000148034,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PlusEXT = 1000148035,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PlusClampedEXT = 1000148036,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PlusClampedAlphaEXT = 1000148037,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	PlusDarkerEXT = 1000148038,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	MinusEXT = 1000148039,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	MinusClampedEXT = 1000148040,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	ContrastEXT = 1000148041,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	InvertOvgEXT = 1000148042,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	RedEXT = 1000148043,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	GreenEXT = 1000148044,
	/// <remarks>Provided by: VK_EXT_blend_operation_advanced</remarks>
	BlueEXT = 1000148045,
}
