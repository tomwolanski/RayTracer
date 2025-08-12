using System;
using System.Drawing;
using System.IO;
using System.Reactive.Subjects;
using System.Threading;
using Akka.Actor;
using Akka.Configuration;
using Painter.Akka.Actors.Messages;
using Painter.Akka.Messages;
using Painter.Objects;
using RayTracer;

namespace Painter.Akka.Actors
{
    public class PainterActorSystem
    {
        private readonly ActorSystem _system;
        private readonly IActorRef _builderActorRef;
        private readonly IActorRef _rendererActorRef;
        private readonly string _sceneName;

        public PainterActorSystem(string sceneName)
        {
            _sceneName = sceneName;

            var cfg = File.ReadAllText(@"akka.conf");
            _system = ActorSystem.Create("painterSystem", ConfigurationFactory.ParseString(cfg));
            
            var builderActorProps = Props.Create<SceneBuildingActor>(sceneName);
            _builderActorRef = _system.ActorOf(builderActorProps, "builder");

            var rendererActorProps = Props.Create<SceneRenderingActor>();
            _rendererActorRef = _system.ActorOf(rendererActorProps, "renderer");
        }

        public void AddSphere(Vector3D position, double radius, ColorRGB color)
        {
            _builderActorRef.Tell(new AddSphereMessage(position, radius, color));
        }
        
        public void SetCamera(Vector3D position, Vector3D lookAt)
        {
            _builderActorRef.Tell(new SetCameraMessage(position, lookAt));
        }

        public void Reset()
        {
            _builderActorRef.Tell(new ResetSceneMessage());
        }
        
        public IObservable<Image> Render(Rect rect, int reflectionCount)
        {
            Subject<Image> sink = new Subject<Image>();
            

            var b1 = _builderActorRef.IsNobody();

             var ff = _system.ActorSelection(_builderActorRef.Path).Anchor;

                var gg = _system.ActorSelection(_builderActorRef.Path).Ask<ActorIdentity>(new Identify(Guid.NewGuid())).GetAwaiter().GetResult();


            var builderActorRef = gg.Subject;

            if (builderActorRef == null)
            {
                var builderActorProps = Props.Create<SceneBuildingActor>(_sceneName);
                builderActorRef = _system.ActorOf(builderActorProps, "builder");
            }




            builderActorRef.Ask<Scene>(new ProduceSceneObjectMessage())
                .ContinueWith(n =>
                {
                    var renderSinkActorProps = Props.Create(() => new RenderSinkActor(sink));
                    var renderSinkActorRef = _system.ActorOf(renderSinkActorProps);
                    sink.Subscribe(_ => { }, () => _system.Stop(renderSinkActorRef));

                    var msg = new RenderSceneMessage(reflectionCount, rect, n.Result, renderSinkActorRef);
                    _rendererActorRef.Tell(msg, renderSinkActorRef);
                });

            return sink;
        }

        class RenderSinkActor : ReceiveActor
        {
            private readonly ISubject<Image> _sink;

            public RenderSinkActor(ISubject<Image> sink)
            {
                _sink = sink;

                Receive<RenderProgressMessage>(HandleRenderProgress, null);
            }

            private void HandleRenderProgress(RenderProgressMessage msg)
            {
                using (var ms = new MemoryStream(msg.Data))
                {
                    var bmp = Bitmap.FromStream(ms);
                    _sink.OnNext(bmp);
                }

                if (msg.Done == msg.Parts)
                {
                    _sink.OnCompleted();
                }
            }
        }
    }
}