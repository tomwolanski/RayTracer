namespace Painter.Objects
{
    public struct Vector3D
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public override string ToString() => $"X={X} Y={Y} Z={Z}";

        public Vector3D Mult(double v) => new Vector3D { X = X * v, Y = Y * v, Z = Z * v };

        public Vector3D Add(double v) => new Vector3D { X = X + v, Y = Y + v, Z = Z + v };
    }
}