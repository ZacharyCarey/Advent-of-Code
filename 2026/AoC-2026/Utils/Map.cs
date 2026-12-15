using System.Data;
using System.Diagnostics;
using System.Drawing;

namespace Utils
{
    #region Interface
    public interface IMap<T> where T : struct, IEquatable<T>
    {
        public int Width { get; }
        public int Height { get; }

        public T this[int x, int y]
        {
            get;
            set;
        }
        public T this[Point p]
        {
            get;
            set;
        }
        public IMapLine<T> Row(int y);
        public IMapLine<T> Column(int x);
        public bool Find(T element, out int x, out int y);
        public bool Find(T element, out Point p);
    }

    public interface IMapLine<T> where T : struct, IEquatable<T>
    {
        public int Index { get; }
        public T this[int x]
        { 
            get;
            set;
        }
    }
    #endregion

    #region Generic Map
    public class Map<T> : IMap<T> where T : struct, IEquatable<T>
    {
        public int Width { get; }
        public int Height { get; }

        T[][] Data;
        T? Default = null; // Null means we throw errors instead of returning a default value

        /// <summary>
        /// When set to true, will throw an error when attempting to write outside the bounds of the map
        /// Otherwise, writes outside the map are silently ignored.
        /// </summary>
        public bool ThrowErrorWhenSetting = true;

        public T this[int x, int y]
        {
            get
            {
                if (x >= 0 && x < Width && y >= 0 && y < Height)
                {
                    return Data[y][x];
                } else
                {
                    return Default ?? throw new IndexOutOfRangeException("Value was not within the map bounds.");
                }
            }

            set
            {
                if (x >= 0 && x < Width && y >= 0 && y < Height)
                {
                    Data[y][x] = value;
                } else if (ThrowErrorWhenSetting)
                {
                    throw new IndexOutOfRangeException("Value was not within the map bounds.");
                }
            }
        }

        public T this[Point p]
        {
            get => this[p.X, p.Y];
            set => this[p.X, p.Y] = value;
        }

        public IMapLine<T> Row(int y)
        {
            return new MapRow<T> { Data = this, Y = y };
        }

        public IMapLine<T> Column(int x)
        {
            return new MapColumn<T> { Data = this, X = x };
        }

        public bool Find(T element, out int x, out int y)
        {
            x = -1;
            y = -1;
            for (y = 0; y < Height; y++)
            {
                for (x = 0; x < Width; x++)
                {
                    if (Data[y][x].Equals(element))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public bool Find(T element, out Point p)
        {
            int x, y;
            bool result = Find(element, out x, out y);
            p = new Point(x, y);
            return result;
        }

        public void Print()
        {
            for (int y = 0; y < Height; y++)
            {
                Console.WriteLine(string.Join(", ", Data[y].Select(x => x.ToString())));
            }
        }

        private Map(T[][] data, int width, int height, T? defaultValue)
        {
            Data = data;
            Width = width;
            Height = height;
            Default = defaultValue;
        }

        public Map(int width, int height, T? initValue = null, T? defaultValue = null)
        {
            Width = width;
            Height = height;
            Default = defaultValue;
            Data = new T[height][];
            for (int y = 0; y < height; y++)
            {
                Data[y] = new T[width];
                if (initValue != null)
                    Array.Fill(Data[y], initValue.Value);
            }
        }

        public static Map<bool> FromBooleanInput(string input, char blankChar = '.', bool? defaultValue = null)
        {
            var lines = input.Split();
            int height = lines.Length;
            bool[][] data = new bool[height][];
            int width = lines[0].Length;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.Length != width)
                    throw new Exception("Map width did not match expected.");

                data[i] = new bool[width];
                for (int j = 0; j < width; j++)
                {
                    data[i][j] = line[j] != blankChar;
                }
            }

            return new Map<bool>(data, width, height, defaultValue);
        }
    }

    public struct MapRow<T> : IMapLine<T> where T : struct, IEquatable<T>
    {
        public IMap<T> Data;
        public int Y;
        public int Index => Y;

        public T this[int x]
        { 
            get => Data[x, Y];
            set => Data[x, Y] = value;
        }
    }

    public struct MapColumn<T> : IMapLine<T> where T : struct, IEquatable<T>
    {
        public IMap<T> Data;
        public int X;
        public int Index => X;

        public T this[int y]
        { 
            get => Data[X, y];
            set => Data[X, y] = value;
        }
    }
    #endregion

    #region MapTransformer
    /// <summary>
    /// Order of transformations -> FlipX/FlipY, Rotation, Offset
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public struct MapTransformer<T> : IMap<T> where T : struct, IEquatable<T>
    {
        IMap<T> Map;

        /// <summary>
        /// Clockwise rotation
        /// </summary>
        public int Rotation = 0;
        
        /// <summary>
        /// Flip horizontally (left to right).
        /// </summary>
        public bool FlipX = false;

        /// <summary>
        /// Flip Vertically (up to down)
        /// </summary>
        public bool FlipY = false;

        /// <summary>
        /// Coordinates offset.
        /// An offset of 1, 1 means calling print(this[0, 0]) would return the data in the map at [-1, -1], as  if the map moved right and down 1 space
        /// </summary>
        public Point Offset = new();

        public MapTransformer(IMap<T> originalMap)
        {
            this.Map = originalMap;
        }

        public T this[int x, int y] {
            get
            {
                (x, y) = TransformedToMap(x, y);
                return Map[x, y];
            } 
            set
            {
                (x, y) = TransformedToMap(x, y);
                Map[x, y] = value;
            }
        }
        public T this[Point p]
        {
            get => this[p.X, p.Y];
            set => this[p.X, p.Y] = value;
        }

        /// <summary>
        /// Original map coordinates to transformed coordinates
        /// </summary>
        public (int x, int y) MapToTransformed(int x, int y)
        {
            if (FlipX)
                x = Map.Width - 1 - x;
            if (FlipY)
                y = Map.Height - 1- y;
            
            int rx, ry;
            switch(this.Rotation % 4)
            {
                case 0:
                    rx = x;
                    ry = y;
                    break;
                case 1:
                    rx = Map.Height - 1 - y;
                    ry = x;
                    break;
                case 2:
                    rx = Map.Width - 1 - x;
                    ry = Map.Height - 1 - y;
                    break;
                case 3:
                    rx = y;
                    ry = Map.Width - 1 - x;
                    break;
                default:
                    throw new Exception("Invalid rotation");
            }

            return (rx + Offset.X, ry + Offset.Y);
        }

        /// <inheritdoc cref="MapToTransformed(int, int)"/>
        public Point MapToTransformed(Point p)
        {
            (int x, int y) = MapToTransformed(p.X, p.Y);
            return new Point(x, y);
        }

        /// <summary>
        /// Transformed coordinates to original map coordinates
        /// </summary>
        private (int x, int y) TransformedToMap(int x, int y)
        {
            x -= Offset.X;
            y -= Offset.Y;

            int rx, ry;
            switch(this.Rotation % 4)
            {
                case 0:
                    rx = x;
                    ry = y;
                    break;
                case 1:
                    rx = y;
                    ry = Map.Height - 1 - x;
                    break;
                case 2:
                    rx = Map.Width - 1 - x;
                    ry = Map.Height - 1 - y;
                    break;
                case 3:
                    rx = Map.Width - 1 - y;
                    ry = x;
                    break;
                default:
                    throw new Exception("Invalid rotation");
            }

            if (FlipY)
                ry = Map.Height - 1 - ry;
            if (FlipX)
                rx = Map.Width - 1 - rx;

            return (rx, ry);
        }

        /// <inheritdoc cref="TransformedToMap(int, int)"/>
        public Point TransformedToMap(Point p)
        {
            (int x, int y) = TransformedToMap(p.X, p.Y);
            return new Point(x, y);
        }

        public int Width => (this.Rotation % 2 == 0) ? Map.Width : Map.Height;
        public int Height => (this.Rotation % 2 == 0) ? Map.Height : Map.Width;

        public IMapLine<T> Row(int y)
        {
            return new MapRow<T> { Data = this, Y = y };
        }

        public IMapLine<T> Column(int x)
        {
            return new MapColumn<T> { Data = this, X = x };
        }

        public bool Find(T element, out int x, out int y)
        {
            bool result = Map.Find(element, out x, out y);
            (x, y) = MapToTransformed(x, y);
            return result;
        }

        public bool Find(T element, out Point p)
        {
            int x, y;
            bool result = Find(element, out x, out y);
            p = new Point(x, y);
            return result;
        }

        public void Print()
        {
            for (int y = 0; y < this.Height; y++)
            {
                List<T> values = new();
                for (int x = 0; x < this.Width; x++)
                    values.Add(this[x + this.Offset.X, y + this.Offset.Y]);
                Console.WriteLine(string.Join(", ", values.Select(x => x.ToString())));        
            }
        }
    }
    #endregion
}