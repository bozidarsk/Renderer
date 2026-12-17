using System;
using System.Runtime.CompilerServices;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters returned to the callback.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkDebugUtilsMessengerCallbackDataEXT.html">VkDebugUtilsMessengerCallbackDataEXT</see></term>
/// <description>Provided by: VK_EXT_debug_utils</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct DebugUtilsMessengerCallbackData : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.DebugUtilsMessengerCallbackDataEXT;
	public readonly nint Next;
	public readonly DebugUtilsMessengerCallbackDataFlags Flags;
	private readonly cstring messageIdName;
	public readonly int MessageIdNumber;
	private readonly cstring message;
	private readonly uint queueLabelCount;
	private readonly Box<DebugUtilsLabel> queueLabels;
	private readonly uint cmdBufLabelCount;
	private readonly Box<DebugUtilsLabel> cmdBufLabels;
	private readonly uint objectCount;
	private readonly Box<DebugUtilsObjectNameInfo> objects;

	public string? MessageIdName => messageIdName;
	public string? Message => message;
	public DebugUtilsLabel[]? QueueLabels => queueLabels.ToArray(queueLabelCount);
	public DebugUtilsLabel[]? CommandBufferLabels => cmdBufLabels.ToArray(cmdBufLabelCount);
	public DebugUtilsObjectNameInfo[]? Objects => objects.ToArray(objectCount);

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	public void Dispose()
	{
		foreach (var x in queueLabels.ToArray(queueLabelCount) ?? [])
			x.Dispose();

		foreach (var x in cmdBufLabels.ToArray(cmdBufLabelCount) ?? [])
			x.Dispose();

		foreach (var x in objects.ToArray(objectCount) ?? [])
			x.Dispose();

		messageIdName.Dispose();
		message.Dispose();
		queueLabels.Dispose();
		cmdBufLabels.Dispose();
		objects.Dispose();
	}

	public DebugUtilsMessengerCallbackData(
		DebugUtilsMessengerCallbackDataFlags flags,
		string? messageIdName,
		int messageIdNumber,
		string? message,
		DebugUtilsLabel[]? queueLabels,
		DebugUtilsLabel[]? cmdBufLabels,
		DebugUtilsObjectNameInfo[]? objects
	)
	{
		this.Flags = flags;
		this.messageIdName = messageIdName;
		this.MessageIdNumber = messageIdNumber;
		this.message = message;

		this.queueLabelCount = (uint)(queueLabels?.Length ?? 0);
		this.queueLabels = new(queueLabels);

		this.cmdBufLabelCount = (uint)(cmdBufLabels?.Length ?? 0);
		this.cmdBufLabels = new(cmdBufLabels);

		this.objectCount = (uint)(objects?.Length ?? 0);
		this.objects = new(objects);
	}
}
