namespace Figlo.Shared.DTOs
{
    public class PositionDto
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; } = 100;
        public int Height { get; set; } = 100;
        public int ZIndex { get; set; } = 1;
    }
}
