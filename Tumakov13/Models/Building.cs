namespace Tumakov13
{
    internal class Building
    {
        private static int nextNumber = 1;
        private double height;
        private int floors;
        private int apartments;
        private int entrances;

        public int Number { get; }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        public int Floors
        {
            get { return floors; }
            set { floors = value; }
        }

        public int Apartments
        {
            get { return apartments; }
            set { apartments = value; }
        }

        public int Entrances
        {
            get { return entrances; }
            set { entrances = value; }
        }

        public Building()
        {
            Number = nextNumber;
            nextNumber++;
        }

        public Building(double height, int floors, int apartments, int entrances) : this()
        {
            this.height = height;
            this.floors = floors;
            this.apartments = apartments;
            this.entrances = entrances;
        }
    }
}