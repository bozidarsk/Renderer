using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline rasterization state.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineRasterizationStateCreateInfo.html">VkPipelineRasterizationStateCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineRasterizationStateCreateInfo : IChainable
{
	public readonly StructureType Type = StructureType.PipelineRasterizationStateCreateInfo;
	public readonly nint Next;
	public readonly PipelineRasterizationStateCreateFlags Flags;
	public readonly bool32 DepthClampEnable;
	public readonly bool32 RasterizerDiscardEnable;
	public readonly PolygonMode PolygonMode;
	public readonly CullMode CullMode;
	public readonly FrontFace FrontFace;
	public readonly bool32 DepthBiasEnable;
	public readonly float DepthBiasConstantFactor;
	public readonly float DepthBiasClamp;
	public readonly float DepthBiasSlopeFactor;
	public readonly float LineWidth;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public PipelineRasterizationStateCreateInfo(
		PipelineRasterizationStateCreateFlags flags,
		bool depthClampEnable,
		bool rasterizerDiscardEnable,
		PolygonMode polygonMode,
		CullMode cullMode,
		FrontFace frontFace,
		bool depthBiasEnable,
		float depthBiasConstantFactor,
		float depthBiasClamp,
		float depthBiasSlopeFactor,
		float lineWidth
	)
	{
		this.Flags = flags;
		this.DepthClampEnable = depthClampEnable;
		this.RasterizerDiscardEnable = rasterizerDiscardEnable;
		this.PolygonMode = polygonMode;
		this.CullMode = cullMode;
		this.FrontFace = frontFace;
		this.DepthBiasEnable = depthBiasEnable;
		this.DepthBiasConstantFactor = depthBiasConstantFactor;
		this.DepthBiasClamp = depthBiasClamp;
		this.DepthBiasSlopeFactor = depthBiasSlopeFactor;
		this.LineWidth = lineWidth;
	}
}
