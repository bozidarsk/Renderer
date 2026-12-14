namespace Vulkan;

/// <summary>
/// Opaque handle to a pipeline cache object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineCache.html">VkPipelineCache</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class PipelineCache : VulkanObject<PipelineCache>
{
	private readonly PipelineCacheHandle pipelineCache;

	internal override PipelineCacheHandle Handle => pipelineCache;
	public override ObjectType Type => ObjectType.PipelineCache;

	// public override string? Name
	// {
	// 	set
	// 	{
	// 		device.SetObjectName(this, value);
	// 		field = value;
	// 	}
	// 	get;
	// }

	internal PipelineCache(PipelineCacheHandle pipelineCache) => this.pipelineCache = pipelineCache;
}
