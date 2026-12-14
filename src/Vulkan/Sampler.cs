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
public sealed class Sampler : IDisposable
{
	private readonly SamplerHandle sampler;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal SamplerHandle Handle => sampler;

	public void Dispose()
	{
		vkDestroySampler(device.Handle, sampler, allocator?.Handle ?? default);
	}

	public override string ToString() => sampler.ToString();

	internal Sampler(SamplerHandle sampler, Device device, AllocationCallbacks? allocator) =>
		(this.sampler, this.device, this.allocator) = (sampler, device, allocator)
	;
}
