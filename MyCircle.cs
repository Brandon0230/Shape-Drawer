using System.Collections.Generic;
using System.IO;
using MyGame;
using SplashKitSDK;

namespace ShapeDrawer
{
    public class MyCircle : Shape
    {
        private int _radius;
        public MyCircle(Color color, float x, float y, int radius) : base(color)
        {
            X = x;
            y = Y;
            _radius = radius;
            _radius = 50;
        }
        public MyCircle() : this (Color.Blue, 0,0,50)
        {

        }
        public int Radius
        {
            get { return _radius; }
            set { _radius = value; }
        }
        public override void Draw()
        {
            if (Selected)
                DrawOutline();
            SplashKit.FillCircle(Colour, X, Y, _radius);
        }
        public override void DrawOutline()
        {
            SplashKit.DrawCircle(Color.Black, X, Y, _radius + 2);
        }
        public override bool IsAt(Point2D Coordinates)
        {
            if (Coordinates.X > X - Radius && Coordinates.X < Radius + X && Coordinates.Y > Y - Radius && Coordinates.Y < Radius + Y)
            {
                return true;
            }
            else return false;
        }
        public override void SaveTo(StreamWriter writer)
        {
            writer.WriteLine("Circle");
            base.SaveTo(writer);
            writer.WriteLine(Radius);
        }
        public override void LoadFrom(StreamReader reader)
        {
            base.LoadFrom(reader);
            Radius = reader.ReadInteger();
        }
    }
}
