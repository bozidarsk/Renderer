namespace Vulkan;

/// <summary>
/// <see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkMemoryRequirements.html">VkMemoryRequirements</see>
///  - Structure specifying memory requirements.
/// </summary>
/// <remarks>Provided by: VK_VERSION_1_0</remarks>
public readonly struct MemoryRequirements
{
	public readonly DeviceSize Size;
	public readonly DeviceSize Alignment;
	public readonly uint MemoryType;

	public MemoryRequirements(DeviceSize size, DeviceSize alignment, uint memoryType) =>
		(this.Size, this.Alignment, this.MemoryType) = (size, alignment, memoryType)
	;
}
