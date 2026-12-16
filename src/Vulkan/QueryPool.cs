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
public sealed class QueryPool : VulkanObject<QueryPool>
{
	private readonly QueryPoolHandle queryPool;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override QueryPoolHandle Handle => queryPool;
	public override ObjectType Type => ObjectType.QueryPool;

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
	/// Copy results of queries in a query pool to a host memory region.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkGetQueryPoolResults.html">vkGetQueryPoolResults</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public void GetPoolResults(uint firstQuery, uint queryCount, int dataSize, ref byte data, int stride, QueryResultFlags flags)
	{
		vkGetQueryPoolResults(device.Handle, queryPool, firstQuery, queryCount, (nuint)dataSize, ref data, (ulong)stride, flags);
	}

	/// <summary>
	/// Destroy a query pool object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyQueryPool.html">vkDestroyQueryPool</see></term>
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

		vkDestroyQueryPool(device.Handle, queryPool, allocator?.Handle ?? default);
	}

	internal QueryPool(QueryPoolHandle queryPool, Device device, AllocationCallbacks? allocator)
	{
		this.queryPool = queryPool;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
