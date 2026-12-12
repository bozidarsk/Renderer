using System;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created pipeline shader stage.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineShaderStageCreateInfo.html">VkPipelineShaderStageCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct PipelineShaderStageCreateInfo : IDisposable
{
	public readonly StructureType Type = StructureType.PipelineShaderStageCreateInfo;
	public readonly nint Next;
	public readonly PipelineShaderStageCreateFlags Flags;
	public readonly ShaderStage Stage;
	private readonly ShaderModuleHandle module;
	private readonly cstring name;
	private readonly Box<SpecializationInfo> specializationInfo;

	public ShaderModule Module => throw new NotImplementedException(); // cannot get device and allocator params
	public string? Name => name;
	public SpecializationInfo SpecializationInfo => specializationInfo;

	public void Dispose()
	{
		name.Dispose();
		specializationInfo.Dispose();
	}

	public PipelineShaderStageCreateInfo(nint next, PipelineShaderStageCreateFlags flags, ShaderStage stage, ShaderModule module, string name, SpecializationInfo? specializationInfo)
	{
		this.Next = next;
		this.Flags = flags;
		this.Stage = stage;
		this.module = module.Handle;
		this.name = name;
		this.specializationInfo = (specializationInfo is SpecializationInfo x) ? new(x) : default;
	}
}
