using System;
using System.Runtime.InteropServices;

using static GLFW.Constants;

namespace GLFW;

public sealed class Monitor
{
	private readonly MonitorHandle monitor;

	internal MonitorHandle Handle => monitor;

	public unsafe string Name
	{
		get
		{
			return new(glfwGetMonitorName(monitor));

			[DllImport(GLFW_LIB)] static extern sbyte* glfwGetMonitorName(MonitorHandle monitor);
		}
	}

	public (int, int) Position
	{
		get
		{
			glfwGetMonitorPos(monitor, out int x, out int y);
			return (x, y);

			[DllImport(GLFW_LIB)] static extern void glfwGetMonitorPos(MonitorHandle monitor, out int x, out int y);
		}
	}

	public (int, int) PhysicalSize
	{
		get
		{
			glfwGetMonitorPhysicalSize(monitor, out int x, out int y);
			return (x, y);

			[DllImport(GLFW_LIB)] static extern void glfwGetMonitorPhysicalSize(MonitorHandle monitor, out int x, out int y);
		}
	}

	public (float, float) ContentSize
	{
		get
		{
			glfwGetMonitorContentSize(monitor, out float x, out float y);
			return (x, y);

			[DllImport(GLFW_LIB)] static extern void glfwGetMonitorContentSize(MonitorHandle monitor, out float x, out float y);
		}
	}

	public (int, int, int, int) WorkArea
	{
		get
		{
			glfwGetMonitorWorkarea(monitor, out int x, out int y, out int width, out int height);
			return (x, y, width, height);

			[DllImport(GLFW_LIB)] static extern void glfwGetMonitorWorkarea(MonitorHandle monitor, out int x, out int y, out int width, out int height);
		}
	}

	public nint UserPointer
	{
		set
		{
			glfwSetMonitorUserPointer(monitor, value);

			[DllImport(GLFW_LIB)] static extern void glfwSetMonitorUserPointer(MonitorHandle monitor, nint pointer);
		}
		get
		{
			return glfwGetMonitorUserPointer(monitor);

			[DllImport(GLFW_LIB)] static extern nint glfwGetMonitorUserPointer(MonitorHandle monitor);
		}
	}

	public static Monitor PrimaryMonitor
	{
		get
		{
			return new(glfwGetPrimaryMonitor());

			[DllImport(GLFW_LIB)] static extern MonitorHandle glfwGetPrimaryMonitor();
		}
	}

	public static unsafe Monitor[] AllMonitors
	{
		get
		{
			var span = new Span<MonitorHandle>(glfwGetMonitors(out int count), count);
			var monitors = new Monitor[span.Length];

			for (int i = 0; i < monitors.Length; i++)
				monitors[i] = new(span[i]);

			return monitors;

			[DllImport(GLFW_LIB)] static extern MonitorHandle* glfwGetMonitors(out int count);
		}
	}

	public override string ToString() => monitor.ToString();

	internal Monitor(MonitorHandle monitor) => this.monitor = monitor;
}
