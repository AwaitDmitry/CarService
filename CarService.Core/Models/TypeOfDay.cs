namespace CarService.Core.Models
{
    public class TypeOfDay
    {
        private TypeOfDay(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public Guid Id { get; }
        public string Name { get; }

        public static (TypeOfDay? Item, string Error) Create(Guid id, string name)
        {
            string error = string.Empty;

            // Проверка на пустой id
            if (id == Guid.Empty)
            {
                return (null, "Id cannot be empty.");
            }

            // Проверка на пустое имя
            if (string.IsNullOrWhiteSpace(name))
            {
                return (null, "Name cannot be empty.");
            }

            // Проверка на длину имени
            if (name.Length > 100)
            {
                return (null, "Name cannot exceed 100 characters.");
            }

            var item = new TypeOfDay(id, name);
            return (item, error);
        }
    }
}
