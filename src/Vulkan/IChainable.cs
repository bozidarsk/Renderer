namespace Vulkan;

public interface IChainable
{
	ref T Chain<T>(ref T next) where T : struct, IChainable;
}
