using fortumakov.Attributes;

namespace fortumakov.SystemBuild.building
{
    [DevelopreInfo2("Лев Соболев", "2026-11-29")]
    public class Building
    {
        public int NumberBuilding { get; }
        public float Height { get; }
        public int Tegnost { get; }
        public int NumberOfApartment { get; }
        public int NumberOfEntrances { get; }
        private static int _nextNumberBuilding = 0;

        //Генератор уникального номера здания
        private static int GeneratedNumberBuildind()
        {
            return ++_nextNumberBuilding;
        }

        //Пустой конструктор
        internal Building()
        {
            NumberBuilding = GeneratedNumberBuildind();
        }

        //Конструктор со всеми полями
        internal Building(int height, int tegnost, int numberOfApartment, int numberOfEntrances)
        {
            NumberBuilding = GeneratedNumberBuildind();
            Height = height;
            Tegnost = tegnost;
            NumberOfApartment = numberOfApartment;
            NumberOfEntrances = numberOfEntrances;
        }

        //Метод, считающий высоту этажа
        public float FloorHeight()
        {
            return Height / Tegnost;
        }

        //Метод, считающий количество квартир в подъезде
        public int NumberOfApartmentOnEntranc()
        {
            return NumberOfApartment / NumberOfEntrances;
        }

        //Метод, считающий количество квартир на этаже
        public int NumberOfApartmentOnFloor()
        {
            return NumberOfApartment / Tegnost;
        }

        //Метод, считающий количество квартир в подъезде на одном этаже
        public int NumberOfApartmentOnEntrancOneFloor()
        {
            return NumberOfApartmentOnEntranc() / Tegnost;
        }
    }
}
