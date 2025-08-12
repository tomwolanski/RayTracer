namespace Painter.Objects
{
    public struct Rect
    {
        public int X1 { get; set; }
        public int X2 { get; set; }
        public int Y1 { get; set; }
        public int Y2 { get; set; }

        public int Width => X2 - X1;
        public int Height => Y2 - Y1;

        public override string ToString() => $"X1:{X1} X2:{X2} Y1:{Y1} Y2:{Y2}";
    }

}