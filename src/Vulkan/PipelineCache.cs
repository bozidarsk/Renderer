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
public sealed class PipelineCache
{
	private readonly PipelineCacheHandle pipelineCache;

	internal PipelineCacheHandle Handle => pipelineCache;

	public override string ToString() => pipelineCache.ToString();

	internal PipelineCache(PipelineCacheHandle pipelineCache) => this.pipelineCache = pipelineCache;
}
