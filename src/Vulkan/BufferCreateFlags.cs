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
	/// <remarks>Provided by: VK_VERSION_1_1</remarks>
	Protected = 0x00000008,
	/// <remarks>Provided by: VK_VERSION_1_2</remarks>
	DeviceAddressCaptureReplay = 0x00000010,
	/// <remarks>Provided by: VK_EXT_descriptor_buffer</remarks>
	DescriptorBufferCaptureReplayEXT = 0x00000020,
	/// <remarks>Provided by: VK_KHR_video_maintenance1</remarks>
	VideoProfileIndependentKHR = 0x00000040,
	/// <remarks>Provided by: VK_EXT_buffer_device_address</remarks>
	DeviceAddressCaptureReplayEXT = DeviceAddressCaptureReplay,
	/// <remarks>Provided by: VK_KHR_buffer_device_address</remarks>
	DeviceAddressCaptureReplayKHR = DeviceAddressCaptureReplay,
}
