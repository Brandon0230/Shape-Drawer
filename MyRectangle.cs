using MyGame;
using SplashKitSDK;
using System.Collections.Generic;
using System.IO;

namespace ShapeDrawer
{
    public class MyRectangle : Shape
    {
      private int _width, _height;

      public MyRectangle(Color clr, float x, float y, int width, int height) : base (clr)
        {
            X = x;
            Y = y;   
            Width =width;
            Height =height;

        }
        public MyRectangle() : this (Color.Green, 0,0,100,100)
        {

        }
        public int Width
        {
            get { return _width; }
            set { _width = value; }
        }
        public int Height
        {
            get { return _height; }
            set { _height = value; }
        }
        public override void Draw()
        {
            SplashKit.FillRectangle(Colour, X, Y, _width, _height);
            if (Selected == true)
            {
                DrawOutline();
            }
        }
        public override void DrawOutline()
        {
            SplashKit.DrawRectangle(Color.Black, X - 2, Y - 2, _width + 4, _height + 4);
        }
        public override bool IsAt(Point2D Coordinates)
        {
            if (Coordinates.X > X && Coordinates.X < _width + X && Coordinates.Y > Y && Coordinates.Y < _height + Y)
            {
                return true;
            }
            else return false;

        }
        public override void SaveTo(StreamWriter writer)
        {
            writer.WriteLine("Rectangle");
            base.SaveTo(writer);
            writer.WriteLine(Width);
            writer.WriteLine(Height);
        }
        public override void LoadFrom(StreamReader reader)
        {
            base.LoadFrom(reader);
            Width = reader.ReadInteger();
            Height = reader.ReadInteger();
        }
    }
}
