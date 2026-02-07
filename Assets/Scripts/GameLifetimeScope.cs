using Unity.Entities;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterEntryPoint<InputService>().As<IInputService>();
        builder.RegisterInstance(World.DefaultGameObjectInjectionWorld);
    }
}
