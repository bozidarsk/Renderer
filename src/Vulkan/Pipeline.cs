using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a pipeline object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipeline.html">VkPipeline</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Pipeline : IDisposable
{
	private readonly PipelineHandle pipeline;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal PipelineHandle Handle => pipeline;

	public void Dispose()
	{
		vkDestroyPipeline(device.Handle, pipeline, allocator?.Handle ?? default);
	}

	public override string ToString() => pipeline.ToString();

	internal Pipeline(PipelineHandle pipeline, Device device, AllocationCallbacks? allocator) =>
		(this.pipeline, this.device, this.allocator) = (pipeline, device, allocator)
	;
}
