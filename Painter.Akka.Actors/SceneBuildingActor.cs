using System;
using Akka;
using System.Collections.Generic;
using Akka.Actor;
using Painter.Akka.Actors.Messages;
using Painter.Akka.Messages;
using RayTracer;
using Color = RayTracer.Color;
using Akka.Persistence;

namespace Painter.Akka.Actors
{
    //TODO persistense
    public class SceneBuildingActor : ReceiveActor// ReceivePersistentActor
    {
        private readonly string _sceneName;

        private readonly List<ColoredGeometry> _geometryList = new List<ColoredGeometry>();
        private Camera _camera = CameraModule.create(Vector3dModule.create1(0), Vector3dModule.create1(0));

        //public override string PersistenceId => _sceneName;

        public SceneBuildingActor(string sceneName)
        {
            _sceneName = sceneName;

            //SetReceiveTimeout(TimeSpan.FromSeconds(20));

            //Recover<ResetSceneMessage>(HandleResetScene, null);
            //Recover<AddSphereMessage>(HandleAddSphere, null);
            //Recover<SetCameraMessage>(HandleSetCamera, null);

            //Command<ResetSceneMessage>(msg => Persist(msg, HandleResetScene));
            //Command<AddSphereMessage>(msg => Persist(msg, HandleAddSphere));
            //Command<SetCameraMessage>(msg => Persist(msg, HandleSetCamera));

            //Command<ProduceSceneObjectMessage>(HandleProduceSceneObject, null);

            //Command<ReceiveTimeout>(HandleIdleTimeout, null);

            Receive<ResetSceneMessage>(HandleResetScene);
            Receive<AddSphereMessage>(HandleAddSphere);
            Receive<SetCameraMessage>(HandleSetCamera);


            Receive<ProduceSceneObjectMessage>(HandleProduceSceneObject, null);

            Receive<ReceiveTimeout>(HandleIdleTimeout, null);
        }

        private void HandleIdleTimeout(ReceiveTimeout t)
        {
             Console.WriteLine("STOPPING BUILDER !!!!!");
             Self.GracefulStop(TimeSpan.FromSeconds(1));         
        }

        private void HandleResetScene(ResetSceneMessage msg)
        {
            Console.WriteLine("Resetting scene");

            _geometryList.Clear();
            _camera = CameraModule.create(Vector3dModule.create1(0), Vector3dModule.create1(0));
        }
        
        private void HandleAddSphere(AddSphereMessage msg)
        {
            Console.WriteLine($"Adding sphere at {msg.Position}, r={msg.Radius}");
            
            var s = new Sphere(
                Vector3dModule.create3(
                    msg.Position.X,
                    msg.Position.Y,
                    msg.Position.Z),
                msg.Radius);
            
            var c = ColorModule.create(msg.Color.R, msg.Color.G, msg.Color.B);
            var g = new ColoredGeometry(Geometry.NewSphere(s), c);
            
            _geometryList.Add(g);
        }

        private void HandleSetCamera(SetCameraMessage msg)
        {
            Console.WriteLine($"Setting camera angle pos: {msg.Position}; lookAt: {msg.LookAt}");

            _camera = CameraModule.create(
                Vector3dModule.create3(
                    msg.Position.X,
                    msg.Position.Y,
                    msg.Position.Z),
                Vector3dModule.create3(
                    msg.LookAt.X,
                    msg.LookAt.Y,
                    msg.LookAt.Z));
        }

        private void HandleProduceSceneObject(ProduceSceneObjectMessage msg)
        {
            Console.WriteLine("Producing scene object");
            Sender.Tell(new Scene(_camera, _geometryList.ToArray()));
        }
    }
}