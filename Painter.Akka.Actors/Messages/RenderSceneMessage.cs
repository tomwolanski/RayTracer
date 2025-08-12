using Akka.Actor;
using Painter.Akka.Messages;
using Painter.Objects;
using RayTracer;

namespace Painter.Akka.Actors.Messages
{
    public class RenderSceneMessage : RenderMessage
    {
        public RenderSceneMessage(int reflectionCount, Rect rect, Scene scene, IActorRef owner)
            : base(reflectionCount, rect)
        {
            Scene = scene;
            Owner = owner;
        }

        public Scene Scene { get; }

        public IActorRef Owner { get; }
    }

    public class ProduceSceneObjectMessage
    {
    }
    
}