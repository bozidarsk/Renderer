using System;
using System.Collections.Generic;

namespace Renderer;

public class Material : Asset
{
	public ShaderProgram ShaderProgram { get; }
	public IEnumerable<object?> Uniforms => uniforms.Values;

	private readonly Dictionary<string, object?> uniforms = new();

	public object this[string name]
	{
		set
		{
			if (name == null || value == null)
				throw new ArgumentNullException();

			uniforms[name] = uniforms.ContainsKey(name) ? value : throw new ArgumentException($"Material does not have a property named '{name}'.");
		}
	}

	protected override void Free()
	{
		renderer.ToBeDisposed(ShaderProgram);
	}

	public static Material Create(string[] shaders, UniformDescription[] uniforms)
	{
		if (shaders == null || uniforms == null)
			throw new ArgumentNullException();

		var shaderProgram = ShaderProgram.Create(shaders);
		var uniformsMap = new Dictionary<string, object?>();

		foreach (var x in uniforms)
		{
			if (uniformsMap.ContainsKey(x.Name))
				throw new InvalidOperationException($"Material already contains a property with the same name '{x.Name}'.");

			if (x.DefaultValue != null && x.DefaultValue.GetType() != x.Type)
				throw new ArgumentException("The type of the default value must be the same as the type of the uniform.");

			if (x.DefaultValue != null)
				uniformsMap[x.Name] = x.DefaultValue;
			else if (x.Type.IsValueType)
				uniformsMap[x.Name] = Activator.CreateInstance(x.Type);
			else if (!x.Type.IsValueType)
				uniformsMap[x.Name] = null;
		}

		return new(shaderProgram, uniformsMap);
	}

	internal Material(
		ShaderProgram shaderProgram,
		Dictionary<string, object?> uniforms
	)
	{
		this.ShaderProgram = shaderProgram;
		this.uniforms = uniforms;
	}

	public record UniformDescription(string Name, Type Type, object? DefaultValue = null);
}
