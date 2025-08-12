using System;
using System.IO;
using System.IO.Compression;
using Painter.Objects;

namespace Painter.Akka.Messages
{
    
    public class SetCameraMessage
    {
        public SetCameraMessage(Vector3D position, Vector3D lookAt)
        {
            Position = position;
            LookAt = lookAt;
        }

        public Vector3D Position { get; }
        public Vector3D LookAt { get; }
    }
}