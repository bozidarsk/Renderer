using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

using Vulkan;
using Vulkan.ShaderCompiler;

namespace Renderer;

public class ShaderProgram : Asset
{
	public Shader[] Shaders { get; }
	internal ShaderModule[] Modules { get; }
	internal PipelineShaderStageCreateInfo[] Stages { get; }

	public CullMode? CullMode => this.Shaders.Select(x => x.CullMode).FirstOrDefault(x => x != null);
	public FrontFace? FrontFace => this.Shaders.Select(x => x.FrontFace).FirstOrDefault(x => x != null);
	public BlendFactor? SourceBlendFactor => this.Shaders.Select(x => x.SourceBlendFactor).FirstOrDefault(x => x != null);
	public BlendFactor? DestinationBlendFactor => this.Shaders.Select(x => x.DestinationBlendFactor).FirstOrDefault(x => x != null);
	public BlendOp? BlendOp => this.Shaders.Select(x => x.BlendOp).FirstOrDefault(x => x != null);
	public bool? DisableBlending => this.Shaders.Select(x => x.DisableBlending).FirstOrDefault(x => x != null);

	private static readonly List<Shader> compiledShaders = new();
	private static readonly Compiler shaderCompiler = new();
	private static readonly CompilerOptions shaderCompilerOptions = new()
	{
		Environment = (TargetEnvironment.Vulkan, EnvironmentVersion.Vulkan13),
		SPIRVVersion = SPIRVVersion.Version14,
		IncludeDirectories = ["Shaders"],
		InvertY = true,
		MacroDefinitions = new[]
		{
			[
				("GLOBAL_UNIFORMS", $"register(b{Renderer.GLOBAL_UNIFORMS_BINDING})"),
				("UNIFORMS", $"register(b{Renderer.OBJECT_UNIFORMS_BINDING})"),
			],
			Enumerable.Range(0, Renderer.MAX_TEXTURES).Select<int, (string, string)[]>(x =>
				[
					($"TEXTURE{x}", $"register(t{Renderer.TEXTURES_BINDING + x})"),
					($"SAMPLER{x}", $"register(s{Renderer.TEXTURES_BINDING + x})")
				]
			).SelectMany(x => x),
			Enumerable.Range(0, Renderer.MAX_BUFFERS).Select(x =>
					($"BUFFER{x}", $"register(t{Renderer.BUFFERS_BINDING + x})")
			)
		}
		.SelectMany(x => x).ToArray()
	};

	protected override void Free()
	{
		foreach (var x in Stages)
			Renderer.ToBeDisposed(x);

		foreach (var x in Modules)
			Renderer.ToBeDisposed(x);
	}

	public static ShaderProgram Create(params string[] filenames)
	{
		if (filenames == null)
			throw new ArgumentNullException();

		if (filenames.FirstOrDefault(x => !File.Exists(x)) is string notFound)
			throw new FileNotFoundException($"Shader file '{notFound}' does not exist.");

		return new(filenames);
	}

	internal ShaderProgram(
		string[] filenames,
		ShaderModule[]? modules = null,
		PipelineShaderStageCreateInfo[]? stages = null
	)
	{
		this.Shaders = new Shader[filenames.Length];
		this.Modules = modules ?? new ShaderModule[filenames.Length];
		this.Stages = stages ?? new PipelineShaderStageCreateInfo[filenames.Length];

		for (int i = 0; i < filenames.Length; i++)
		{
			string filename = Path.GetFullPath(filenames[i]);

			var query = compiledShaders.Where(x => x.File == filename);

			if (!query.Any())
			{
				var shader = shaderCompiler.Compile(filename, shaderCompilerOptions);

				compiledShaders.Add(shader);
				this.Shaders[i] = shader;
			}
			else
			{
				this.Shaders[i] = query.First();
			}

			if (modules == null)
			{
				using var shaderModuleCreateInfo = new ShaderModuleCreateInfo(
					flags: default,
					code: this.Shaders[i].Code
				);

				this.Modules[i] = shaderModuleCreateInfo.CreateShaderModule(Renderer.Device, Renderer.Allocator);
			}

			if (stages == null)
			{
				this.Stages[i] = new PipelineShaderStageCreateInfo(
					flags: default,
					stage: this.Shaders[i].Stage,
					module: this.Modules[i],
					name: this.Shaders[i].EntryPoint,
					specializationInfo: null
				);
			}
		}
	}
}
