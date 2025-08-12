using System;
using System.IO;
using System.IO.Compression;
using Painter.Objects;

namespace Painter.Akka.Messages
{

    public class RenderMessage
    {
        public RenderMessage(int reflectionCount, Rect rect)
        {
            ReflectionCount = reflectionCount;
            Rect = rect;
        }

        public int ReflectionCount { get; }
        public Rect Rect { get; }
    }
}