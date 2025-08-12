using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Akka.Actor;
using Akka.Routing;
using Painter.Akka.Actors.Messages;
using Painter.Akka.Messages;
using Painter.Objects;

namespace Painter.Akka.Actors
{
    public class SceneRenderingActor : ReceiveActor
    {
        private int _parts;
        private int _done;
        private Bitmap _bitmap;
        private Graphics _graphics;
        private IActorRef _owner;

       private IActorRef _rayTracerActorRef;

        public SceneRenderingActor()
        {
            var rayTracerActorProps = Props   
                .Create<RayTracerActor>()
                .WithRouter(FromConfig.Instance);

           _rayTracerActorRef = Context.ActorOf(rayTracerActorProps, "rayTracer");

            Context.Watch(_rayTracerActorRef);

            Receive<RenderSceneMessage>(HandleRenderScene, null);
            Receive<Terminated>(HandlerRayTracerTerminated, null);
        }

        private void HandlerRayTracerTerminated(Terminated obj)
        {
            Console.WriteLine("Ray tracer terminated!!!!!!");
        }

        protected override SupervisorStrategy SupervisorStrategy()
        {
            return new OneForOneStrategy(10, TimeSpan.FromMinutes(1), _ => Directive.Restart);
        }

        private void RenderingState()
        {
            Receive<RenderCompletedMessage>(HandleRenderComplete, null);
        }

        private void HandleRenderScene(RenderSceneMessage msg)
        {
            BecomeStacked(RenderingState);
            _owner = msg.Owner;
            
            // var rayTracerActorRef = GetRayTracerActor(); 

            int w = msg.Rect.Width;
            int h = msg.Rect.Height;

            var rects = SplitRectangles(msg.Rect).ToArray();
            _parts = rects.Length;
            _done = 0;
            
            _bitmap = new Bitmap(w, h);
            _graphics = Graphics.FromImage(_bitmap);

            foreach (var rect in rects)
            {
                _rayTracerActorRef.Tell(new RenderSceneMessage(msg.ReflectionCount, rect, msg.Scene, msg.Owner));
            }
        }

        private void HandleRenderComplete(RenderCompletedMessage msg)
        {
            Console.WriteLine($"{Self.Path} -> Merging rectangle {msg.Rect}");

            RenderSquare(msg.Chunk, msg.Rect);
            _done++;

            using (var memory = new MemoryStream())
            { 
               _bitmap.Save(memory, ImageFormat.Bmp);
                _owner.Tell(new RenderProgressMessage(_parts, _done, memory.ToArray()));
            }

            if (_done == _parts)
            {
                UnbecomeStacked();
                _owner = null;
            }
        }

        private void RenderSquare(byte[] chunk, Rect rect)
        {
            using (var ms = new MemoryStream(chunk))
            using (var tmp = Image.FromStream(ms))
            {
                _graphics.DrawImage(tmp, rect.X1, rect.Y1, rect.Width, rect.Height);

                //_graphics.DrawImageUnscaled(tmp, rect.X1, rect.Y1);
            }
        }

        private static IEnumerable<Rect> SplitRectangles(Rect rect)
        {
            const int DX = 20;
            const int DY = 20;
            
            for (var y = rect.Y1; y <= rect.Y2; y += DY)
            {
                var h = Math.Min(rect.Y2 - y, DY);
                
                for (var x = rect.X1; x < rect.X2; x += DX)
                {
                    var w = Math.Min(rect.X2 - x, DX);

                    yield return new Rect
                    {
                        X1 = x,
                        X2 = x + w,
                        Y1 = y,
                        Y2 = y + h
                    };
                }    
            }
        }
    }
}