using System;

namespace Vulkan;

public abstract class VulkanObject<TSelf> where TSelf : VulkanObject<TSelf>
{
	internal abstract Handle<TSelf> Handle { get; }

	public abstract ObjectType Type { get; }

	public virtual string? Name
	{
		set => throw new NotImplementedException();
		get => throw new NotImplementedException();
	}

	public override string ToString() => Name ?? $"{Type}({Handle})";
}
