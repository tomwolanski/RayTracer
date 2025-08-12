namespace Painter.Akka.Messages
{
    public class RenderProgressMessage
    {
        public RenderProgressMessage(int parts, int done, byte[] data)
        {
            Parts = parts;
            Done = done;
            Data = data;
        }

        public int Parts { get; }
        public int Done { get; }
        public byte[] Data { get; }
    }
}