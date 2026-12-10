using MyGame;
using SplashKitSDK;
using System.Collections.Generic;
using System.IO;

namespace ShapeDrawer
{
    public abstract class Shape
    {
        private Color _colour;
        public float _x, _y;
        private bool _selected;

        public Shape(Color clr)
        {
            _colour = clr;
            _x = 0;
            _y = 0; 
        }
        public bool Selected
        {
            get { return _selected; }   
            set { _selected = value; }
        }
        public float X
        {
            get { return _x; }
            set { _x = value; }
        }
        public float Y
        {
            get { return _y; }
            set { _y = value; }
        }
        public Color Colour
        {
            get { return _colour; } 
            set { _colour = value; }
        }
        public virtual void SaveTo(StreamWriter writer)
        {
            writer.WriteColor(Colour);
            writer.WriteLine(X);
            writer.WriteLine(Y);
        }
        public virtual void LoadFrom(StreamReader reader)
        {
            Colour = reader.ReadColor();
            X = reader.ReadInteger();
            Y = reader.ReadInteger();
        }
        public abstract void Draw();
        public abstract void DrawOutline();
        public abstract bool IsAt(Point2D Coordinates);

     
    }
}
