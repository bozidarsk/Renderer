using System;
using System.Runtime.CompilerServices;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Structure specifying parameters of a newly created shader module.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkShaderModuleCreateInfo.html">VkShaderModuleCreateInfo</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public readonly struct ShaderModuleCreateInfo : IDisposable, IChainable
{
	public readonly StructureType Type = StructureType.ShaderModuleCreateInfo;
	public readonly nint Next;
	public readonly ShaderModuleCreateFlags Flags;
	private readonly nuint codeSize;
	private readonly Box<byte> code;

	public byte[] Code => code.ToArray((uint)codeSize)!;

	public unsafe ref readonly T Chain<T>(ref readonly T next) where T : struct, IChainable
	{
		Unsafe.AsRef(in Next) = (nint)Unsafe.AsPointer(ref Unsafe.AsRef(in next));

		return ref next;
	}

	/// <summary>
	/// Creates a new shader module object.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkCreateShaderModule.html">vkCreateShaderModule</see></term>
	/// <description>Provided by: VK_VERSION_1_0</description>
	/// </item>
	/// </list>
	/// </remarks>
	public ShaderModule CreateShaderModule(Device device, AllocationCallbacks? allocator)
	{
		Result result = vkCreateShaderModule(device.Handle, in this, allocator?.Handle ?? default, out ShaderModuleHandle handle);
		if (result != Result.Success) throw new VulkanException(result);

		return new(handle, device, allocator);
	}

	public void Dispose()
	{
		code.Dispose();
	}

	public ShaderModuleCreateInfo(ShaderModuleCreateFlags flags, byte[] code)
	{
		if (code == null)
			throw new ArgumentNullException();

		this.Flags = flags;

		this.codeSize = (nuint)code.Length;
		this.code = new(code);
	}
}
