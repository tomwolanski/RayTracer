using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Akka.Actor;
using Painter.Akka.Actors.Messages;
using RayTracer;
using Color = RayTracer.Color;

namespace Painter.Akka.Actors
{
    public class RayTracerActor : ReceiveActor
    {
        private static Random _rnd = new Random();

        public RayTracerActor()
        {
            Receive<RenderSceneMessage>(HandleRenderScene, null);
        }
                
        // override protected void PreRestart(Exception reason, object message)
        // {
        //     base.PreRestart(reason, message);

        //     if (message is RenderSceneMessage)
        //     {
        //         //Self.Tell(message, Sender);
        //         //Context.Parent.Tell(message, Sender);
        //         Context.System.Scheduler.ScheduleTellOnce(TimeSpan.FromSeconds(5), Context.Parent, message, Sender);
        //     }
        // }

        private void HandleRenderScene(RenderSceneMessage msg)
        {
            Console.WriteLine($"{Self.Path} -> Rendering rectangle {msg.Rect}");
          
            // if (_rnd.NextDouble() < 0.1)
            // {
            //     Console.WriteLine("   !!!   THROWING EXCEPTION   !!!");
            //     throw new NotSupportedException();
            // }

            int w = msg.Rect.Width;
            int h = msg.Rect.Height;
            
            using (var bitmap = new Bitmap(w, h))
            {   
                for (var y = 0; y < bitmap.Height; y++)
                for (var x = 0; x < bitmap.Width; x++)
                {
                    var ray = GetRay(msg.Scene.Camera, msg.Rect.X1 + x, msg.Rect.Y1 + y);

                    var color = Tracer.castRay(msg.Scene, msg.ReflectionCount, ray);

                    var bmpColor = ToBmpColor(color);
                   
                    bitmap.SetPixel(x, y, bmpColor);
                }

                using (var ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Bmp);
                    Sender.Tell(new RenderCompletedMessage(msg.Rect, ms.GetBuffer()));
                }
            }
        }
        
        private static System.Drawing.Color ToBmpColor(Microsoft.FSharp.Core.FSharpOption<Color> color)
        {
            if (FSharpOption.TryGetValue(color, out var c))
            {
                return System.Drawing.Color.FromArgb(
                    255,
                    (int) Math.Abs(c.R),
                    (int) Math.Abs(c.G),
                    (int) Math.Abs(c.B));
            }

            return System.Drawing.Color.Transparent;
        }

        private static Ray GetRay(Camera cam, double x, double y)
        {
            var s = Vector3dModule.create3(x, y, -10000);
            var d = Vector3dModule.create3(0, 0, 1);

            var f = Vector3dModule.add(cam.Location, s);

            return new Ray(f, d);
        }        
    }
}