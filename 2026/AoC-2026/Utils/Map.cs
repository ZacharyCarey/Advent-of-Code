using System.Data;

namespace Utils
{
    public abstract class Map<T>
    {
        public abstract T this[int x, int y]
        {
            get;
            set;
        }

        public MapRow<T> Row(int y)
        {
            return new MapRow<T> { Data = this, Y = y };
        }

        public MapColumn<T> Column(int x)
        {
            return new MapColumn<T> { Data = this, X = x };
        }
    }

    public struct MapRow<T>
    {
        public Map<T> Data;
        public int Y;

        public T this[int x]
        { 
            get => Data[x, Y];
            set => Data[x, Y] = value;
        }
    }

    public struct MapColumn<T>
    {
        public Map<T> Data;
        public int X;

        public T this[int y]
        { 
            get => Data[X, y];
            set => Data[X, y] = value;
        }
    }

    public class BooleanMap : Map<bool>
    {
        public int Width { get; }
        public int Height { get; }
        
        bool[][] Data;
        bool Default;

        public BooleanMap(string input, char blankChar = '.', bool defaultValue = false)
        {
            this.Default = defaultValue;
            var lines = input.Split();
            Height = lines.Length;
            Data = new bool[Height][];
            Width = lines[0].Length;

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                if (line.Length != Width)
                    throw new Exception("Map width did not match expected.");

                Data[i] = new bool[Width];
                for (int j = 0; j < Width; j++)
                {
                    Data[i][j] = line[j] != blankChar;
                }
            }
        }

        public override bool this[int x, int y]
        {
            get
            {
                if (x >= 0 && x < Width && y >= 0 && y < Height)
                {
                    return Data[y][x];
                } else
                {
                    return Default;
                }
            }
            set => Data[y][x] = value;
        }
    }
}