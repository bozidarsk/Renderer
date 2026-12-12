namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineCache.html">VkPipelineCache</see>
///  - Opaque handle to a pipeline cache object.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public sealed class PipelineCache
{
	private readonly PipelineCacheHandle pipelineCache;

	internal PipelineCacheHandle Handle => pipelineCache;

	public override string ToString() => pipelineCache.ToString();

	internal PipelineCache(PipelineCacheHandle pipelineCache) => this.pipelineCache = pipelineCache;
}
