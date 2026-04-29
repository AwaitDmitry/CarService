namespace CarService.Core.Models
{
    public class CarModel
    {
        private CarModel(Guid id, string name, Guid carBrandId)
        {
            Id = id;
            Name = name;
            CarBrandId = carBrandId;

        }

        public Guid Id { get; }
        public string Name { get; }
        public Guid CarBrandId { get; set; }

        public static (CarModel? Item, string Error) Create(Guid id, string name, Guid carBrandId)
        {
            // Проверка на валидность id
            if (id == Guid.Empty)
            {
                return (null, "Id cannot be empty.");
            }

            // Проверка на валидность имени
            if (string.IsNullOrEmpty(name))
            {
                return (null, "Name cannot be null or empty.");
            }

            // Проверка на длину имени
            if (name.Length > 100)
            {
                return (null, "Name cannot exceed 100 characters.");
            }

            // Проверка на валидность carBrandId
            if (carBrandId == Guid.Empty)
            {
                return (null, "Car brand ID cannot be empty.");
            }

            var item = new CarModel(id, name, carBrandId);
            return (item, string.Empty);
        }
    }
}