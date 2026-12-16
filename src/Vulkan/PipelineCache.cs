using static Vulkan.Functions;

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
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override PipelineCacheHandle Handle => pipelineCache;
	public override ObjectType Type => ObjectType.PipelineCache;

	public override string? Name
	{
		set
		{
			device.SetObjectName(this, value);
			field = value;
		}
		get;
	}

	/// <summary>
	/// Destroy a pipeline cache object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyPipelineCache.html">vkDestroyPipelineCache</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public override void Dispose()
	{
		if (IsDisposed)
			return;

		base.Dispose();
		device.Unregister(this);

		vkDestroyPipelineCache(device.Handle, pipelineCache, allocator?.Handle ?? default);
	}

	internal PipelineCache(PipelineCacheHandle pipelineCache, Device device, AllocationCallbacks? allocator)
	{
		this.pipelineCache = pipelineCache;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
