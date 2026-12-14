using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a query pool object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkQueryPool.html">VkQueryPool</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class QueryPool : IDisposable
{
	private readonly QueryPoolHandle queryPool;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal QueryPoolHandle Handle => queryPool;

	public void GetPoolResults(uint firstQuery, uint queryCount, int dataSize, ref byte data, int stride, QueryResultFlags flags)
	{
		vkGetQueryPoolResults(device.Handle, queryPool, firstQuery, queryCount, (nuint)dataSize, ref data, (ulong)stride, flags);
	}

	public void Dispose()
	{
		vkDestroyQueryPool(device.Handle, queryPool, allocator?.Handle ?? default);
	}

	public override string ToString() => queryPool.ToString();

	internal QueryPool(QueryPoolHandle framebuffer, Device device, AllocationCallbacks? allocator) =>
		(this.queryPool, this.device, this.allocator) = (framebuffer, device, allocator)
	;
}
