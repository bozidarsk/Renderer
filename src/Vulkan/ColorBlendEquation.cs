namespace Vulkan;

/// <summary>
/// Structure specifying the color blend factors and operations for an attachment.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkColorBlendEquationEXT.html">VkColorBlendEquationEXT</see></term>
/// <description>Provided by: VK_EXT_extended_dynamic_state3, VK_EXT_shader_object</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ColorBlendEquation
{
	public readonly BlendFactor SourceColorBlendFactor;
	public readonly BlendFactor DestinationColorBlendFactor;
	public readonly BlendOp ColorBlendOp;
	public readonly BlendFactor SourceAlphaBlendFactor;
	public readonly BlendFactor DestinationAlphaBlendFactor;
	public readonly BlendOp AlphaBlendOp;

	public ColorBlendEquation(BlendFactor sourceBlendFactor, BlendFactor destinationBlendFactor, BlendOp blendOp) :
		this(sourceBlendFactor, destinationBlendFactor, blendOp, sourceBlendFactor, destinationBlendFactor, blendOp)
	{
	}

	public ColorBlendEquation(
		BlendFactor sourceColorBlendFactor,
		BlendFactor destinationColorBlendFactor,
		BlendOp colorBlendOp,
		BlendFactor sourceAlphaBlendFactor,
		BlendFactor destinationAlphaBlendFactor,
		BlendOp alphaBlendOp
	)
	{
		this.SourceColorBlendFactor = sourceColorBlendFactor;
		this.DestinationColorBlendFactor = destinationColorBlendFactor;
		this.ColorBlendOp = colorBlendOp;
		this.SourceAlphaBlendFactor = sourceAlphaBlendFactor;
		this.DestinationAlphaBlendFactor = destinationAlphaBlendFactor;
		this.AlphaBlendOp = alphaBlendOp;
	}
}
