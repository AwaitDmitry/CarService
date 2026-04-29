namespace CarService.Core.Models
{
    public class EmployeeSpecializationWithDetails
    {
        public Guid EmployeeId { get; }
        public Guid SpecializationId { get; }
        public string Name { get; }
        public string Description { get; }


        private EmployeeSpecializationWithDetails(Guid employeeId, Guid specializationId, string name, string description)
        {
            EmployeeId = employeeId;
            SpecializationId = specializationId;
            Name = name;
            Description = description;
        }


        public static (EmployeeSpecializationWithDetails? Item, string Error) Create(Guid employeeId, Guid specializationId, string name, string description)
        {
            string error = string.Empty;

            // Проверка на валидность employeeId
            if (employeeId == Guid.Empty)
            {
                return (null, "Employee ID cannot be empty.");
            }

            // Проверка на валидность specializationId
            if (specializationId == Guid.Empty)
            {
                return (null, "Specialization ID cannot be empty.");
            }

            // Валидация на пустое имя
            if (string.IsNullOrEmpty(name))
            {
                return (null, "Specialization name cannot be empty.");
            }

            // Проверка на длину имени
            if (name.Length > 100)
            {
                return (null, "Specialization name cannot exceed 100 characters.");
            }

            // Валидация на пустое описание
            if (string.IsNullOrEmpty(description))
            {
                return (null, "Specialization description cannot be empty.");
            }

            // Проверка на длину описания
            if (description.Length > 1000)
            {
                return (null, "Specialization description cannot exceed 1000 characters.");
            }

            // Если ошибок нет, создаем объект
            var item = new EmployeeSpecializationWithDetails(employeeId, specializationId, name, description);
            return (item, string.Empty);
        }
    }
}
