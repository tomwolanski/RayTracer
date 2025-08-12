using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Akka.Actor;
using Microsoft.FSharp.Core;
using Painter.Akka.Actors;
using Painter.Akka.Messages;
using Painter.Objects;
using RayTracer;
using Color = RayTracer.Color;

namespace Runner
{
    class Program
    {
        static void Main(string[] args)
        {
            
            var gate = new Gate();
            
            gate.AddSphere(
                new Vector3D {X = 180, Y = 240, Z = 1700},
                100,
                new ColorRGB {R = 255, G = 255, B = 0});

            gate.AddSphere(
                new Vector3D {X = 710, Y = 20, Z = 2000},
                200,
                new ColorRGB {R = 255, G = 0, B = 0});
                
            gate.AddSphere(
                new Vector3D {X = 50, Y = 480, Z = 2000},
                200,
                new ColorRGB {R = 0, G = 255, B = 0});
            
            gate.AddSphere(
                new Vector3D {X = 380, Y = 250, Z = 2000},
                200,
                new ColorRGB {R = 0, G = 0, B = 255});

            gate.SetCamera(
                new Vector3D {X = 380, Y = 250, Z = -5500},
                new Vector3D {X = 0, Y = 0, Z = 00});

            var pic = gate.Render(
                new Rect() {X1 = 0, Y1 = 0, X2 = 760, Y2 = 483},
                3);
            
        }
    }
}