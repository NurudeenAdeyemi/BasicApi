namespace BasicApi.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }

        public static List<Car> cars =
            [
                new Car { Id = 1, Make = "Toyota", Model = "Camry", Year = 2020, Color = "Blue" },
                new Car { Id = 2, Make = "Honda", Model = "Civic", Year = 2019, Color = "Red" },
                new Car { Id = 3, Make = "Ford", Model = "Mustang", Year = 2021, Color = "Black" },
                new Car { Id = 4, Make = "Chevrolet", Model = "Malibu", Year = 2018, Color = "White" },
            ];
    }
}
