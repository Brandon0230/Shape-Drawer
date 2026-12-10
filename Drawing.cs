using System.Collections.Generic;
using System.IO;
using MyGame;
using SplashKitSDK;
namespace ShapeDrawer
{
    public class Drawing
    {
        private Color _background;
        private  List<Shape> _shapes;

        public Drawing(Color background)
        {
            _shapes = new List<Shape>();
            _background = background;

        }
        public Drawing() : this(Color.White)
        {
            _background = Background;
        }

        public int ShapeCount
        {
            get { return _shapes.Count; }
        }

        public Color Background
        {
            get { return _background; }
            set { _background = value; }
        }
        public void AddShape(Shape s)
        {
            _shapes.Add(s);

        }
        public void RemoveShape(Shape s)
        {

            _shapes.Remove(s);

        }
        public void Draw()
        {
            SplashKit.ClearScreen(Background);
            foreach (Shape s in _shapes)
            {
                s.Draw();
                
            }
        }
        public void SelectShapesAt(Point2D pt)
        {
            foreach (Shape s in _shapes)
            {
                if (s.IsAt(pt))
                {
                    s.Selected = true;
                }
                else
                    s.Selected = false;
            }

        }
        public List<Shape> SelectedShapes
        {
            get
            {
                List<Shape> result = new List<Shape>();
                foreach (Shape s in _shapes)
                {
                    if (s.Selected == true)
                    {
                        result.Add(s);
                    }
                }
                return result;
            }
        }
        public void Save(string filename)
        {
            StreamWriter writer = new StreamWriter(filename);
            try
            {
                writer.WriteColor(Background);
                writer.WriteLine(ShapeCount);
                foreach (Shape s in _shapes)
                {
                    s.SaveTo(writer); //saves the shapes in _shapes to the writerpath
                }
            }
            finally
            {
                writer.Close();
            }
        }
        public void Load(string filename)
        {
            int count = 0; //var for number of shapes
            string Kind; //refers to the kind of shape read in
            Shape s;
            StreamReader reader = new StreamReader(filename);
            try
            {
                Background = reader.ReadColor();
                count = reader.ReadInteger();
                _shapes.Clear();
                for (int i = 0; i < count; i++)
                {
                    Kind = reader.ReadLine();

                    switch (Kind)
                    {
                        case "Rectangle":
                            { //BIG READ ERROR THat opens objects were cursor is
                                s = new MyRectangle();
                                break;
                            }
                        case "Circle":
                            {
                                s = new MyCircle();
                                break;
                            }
                        case "Line":
                            {
                                s = new MyLine();
                                break;
                            }
                        default:
                            throw new InvalidDataException("Unknown Shape Kind: " + Kind);
                    }
                    s.LoadFrom(reader);
                    AddShape(s);
                }
            }
            finally
            {
                reader.Close();
            }

        }
    }
}
        

