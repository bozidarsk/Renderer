using System;

using static Vulkan.Functions;

namespace Vulkan;

/// <summary>
/// Opaque handle to a shader module object.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/VkShaderModule.html">VkShaderModule</see></term>
/// <description>Provided by: VK_VERSION_1_0</description>
/// </item>
/// </list>
/// </remarks>
public sealed class ShaderModule : VulkanObject<ShaderModule>
{
	private readonly ShaderModuleHandle shaderModule;
	private readonly Device device;
	private readonly AllocationCallbacks? allocator;

	internal override ShaderModuleHandle Handle => shaderModule;
	public override ObjectType Type => ObjectType.ShaderModule;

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
	/// Destroy a shader module.
	/// </summary>
	/// <remarks>
	/// <list type="bullet">
	/// <item>
	/// <term><see href="https://docs.vulkan.org/refpages/latest/refpages/source/vkDestroyShaderModule.html">vkDestroyShaderModule</see></term>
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

		vkDestroyShaderModule(device.Handle, shaderModule, allocator?.Handle ?? default);
	}

	internal ShaderModule(ShaderModuleHandle shaderModule, Device device, AllocationCallbacks? allocator)
	{
		this.shaderModule = shaderModule;
		this.device = device;
		this.allocator = allocator;

		device.Register(this);
	}
}
