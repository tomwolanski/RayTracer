using Painter.Objects;

namespace Painter.Akka.Actors.Messages
{
    public class RenderCompletedMessage
    {
        public RenderCompletedMessage(Rect rect, byte[] chunk)
        {
            Rect = rect;
            Chunk = chunk;
        }

        public Rect Rect { get; }
        public byte[] Chunk { get; }
    }
}