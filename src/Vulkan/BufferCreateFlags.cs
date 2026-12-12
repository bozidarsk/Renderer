namespace Vulkan;

/// <summary>
/// Bitmask specifying additional parameters of a buffer.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkBufferCreateFlagBits.html">VkBufferCreateFlagBits</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
[System.Flags]
public enum BufferCreateFlags : uint
{
	SparseBinding = 0x00000001,
	SparseResidency = 0x00000002,
	SparseAliased = 0x00000004,
	Protected = 0x00000008,
	DeviceAddressCaptureReplay = 0x00000010,
	DescriptorBufferCaptureReplayExt = 0x00000020,
	VideoProfileIndependentKhr = 0x00000040,
	DeviceAddressCaptureReplayExt = DeviceAddressCaptureReplay,
	DeviceAddressCaptureReplayKhr = DeviceAddressCaptureReplay,
}
