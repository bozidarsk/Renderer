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
public sealed class Pipeline : VulkanObject<Pipeline>
{
	private readonly PipelineHandle pipeline;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override PipelineHandle Handle => pipeline;
	public override ObjectType Type => ObjectType.Pipeline;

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
	/// Destroy a pipeline object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyPipeline.html">vkDestroyPipeline</see></term>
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

		vkDestroyPipeline(device.Handle, pipeline, allocator?.Handle ?? default);
	}

	internal Pipeline(PipelineHandle pipeline, Device device, AllocationCallbacks? allocator)
	{
		this.pipeline = pipeline;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
