namespace CarService.Core.Models
{
    public class EmployeeStatus
    {
        private EmployeeStatus(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public Guid Id { get; }
        public string Name { get; }

        public static (EmployeeStatus? Item, string Error) Create(Guid id, string name)
        {
            string error = string.Empty;

            // Проверка на валидность id
            if (id == Guid.Empty)
            {
                return (null, "Id cannot be empty.");
            }

            // Проверка на валидность name
            if (string.IsNullOrEmpty(name))
            {
                return (null, "Name cannot be null or empty.");
            }

            // Проверка на длину name 
            if (name.Length > 100)
            {
                return (null, "Name cannot exceed 100 characters.");
            }

            var item = new EmployeeStatus(id, name);
            return (item, error);
        }
    }
}
