using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a pipeline layout object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkPipelineLayout.html">VkPipelineLayout</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class PipelineLayout : VulkanObject<PipelineLayout>
{
	private readonly PipelineLayoutHandle pipelineLayout;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override PipelineLayoutHandle Handle => pipelineLayout;
	public override ObjectType Type => ObjectType.PipelineLayout;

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
	/// Destroy a pipeline layout object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyPipelineLayout.html">vkDestroyPipelineLayout</see></term>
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

		vkDestroyPipelineLayout(device.Handle, pipelineLayout, allocator?.Handle ?? default);
	}

	internal PipelineLayout(PipelineLayoutHandle pipelineLayout, Device device, AllocationCallbacks? allocator)
	{
		this.pipelineLayout = pipelineLayout;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
