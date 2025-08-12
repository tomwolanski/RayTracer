using Painter.Objects;

namespace Painter.Akka.Messages
{

    public class AddSphereMessage
    {
        public AddSphereMessage(Vector3D position, double radius, ColorRGB color)
        {
            Position = position;
            Radius = radius;
            Color = color;
        }

        public Vector3D Position { get; }
        public double Radius { get; }
        public ColorRGB Color { get; }
    }
}