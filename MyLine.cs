using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using MyGame;
using SplashKitSDK;

namespace ShapeDrawer
{
    
    public class MyLine : Shape
    {
        float _endX, _endY;
        public MyLine(Color colour, float startX, float startY) : base(colour)
        {
            Colour = colour;
            X = startX;
            Y = startY;
            _endX = startX + 160;
            _endY = startY + 160;
        }
    public MyLine() : this (Color.Red, 0,0)
        {

        }

        public override void Draw()
        {
            SplashKit.DrawLine(Colour, X, Y, X +160, Y + 160);
            if (Selected == true)
            {
                DrawOutline();
            }
        }
        public override void DrawOutline()
        {
            SplashKit.DrawCircle(Color.Black, _endX, _endY, 5);
            SplashKit.DrawCircle(Color.Black, X, Y, 5);
        }
        public override bool IsAt(Point2D Coordinates)
        {
            Line templine = SplashKit.LineFrom(X, Y, _endX, _endY);
            if (SplashKit.PointOnLine(Coordinates,templine))
            {
                return true;
            }
            else return false;
        }
        public override void SaveTo(StreamWriter writer)
        {
            writer.WriteLine("Line");
            base.SaveTo(writer);
        }
        public override void LoadFrom(StreamReader reader)
        {
            base.LoadFrom(reader);
        }
    }
    

    
}
