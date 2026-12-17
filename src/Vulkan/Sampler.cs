using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a sampler object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSampler.html">VkSampler</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class Sampler : VulkanObject<Sampler>
{
	private readonly SamplerHandle sampler;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override SamplerHandle Handle => sampler;
	public override ObjectType Type => ObjectType.Sampler;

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
	/// Destroy a sampler object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroySampler.html">vkDestroySampler</see></term>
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

		vkDestroySampler(device.Handle, sampler, allocator?.Handle ?? default);
	}

	internal Sampler(SamplerHandle sampler, Device device, AllocationCallbacks? allocator)
	{
		this.sampler = sampler;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
