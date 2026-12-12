using System;

namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkSpecializationInfo.html">VkSpecializationInfo</see>
///  - Structure specifying specialization information.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct SpecializationInfo : IDisposable
{
	private readonly uint mapEntryCount;
	private readonly Box<SpecializationMapEntry> mapEntries;
	private readonly nuint dataSize;
	private readonly Box<byte> data;

	public SpecializationMapEntry[]? MapEntries => mapEntries.ToArray(mapEntryCount);
	public byte[]? Data => data.ToArray((uint)dataSize);

	public void Dispose()
	{
		mapEntries.Dispose();
		data.Dispose();
	}

	public SpecializationInfo(SpecializationMapEntry[]? mapEntries, byte[]? data)
	{
		this.mapEntryCount = (uint)(mapEntries?.Length ?? 0);
		this.mapEntries = new(mapEntries);

		this.dataSize = (nuint)(data?.Length ?? 0);
		this.data = new(data);
	}
}
