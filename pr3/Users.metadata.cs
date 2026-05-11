using System.ComponentModel.DataAnnotations.Schema;

namespace pr3.Models
{
    // Дополнительные свойства для Users (не сохраняются в БД)
    public partial class Users
    {
        [NotMapped]
        public string FirstName { get; set; }

        [NotMapped]
        public string LastName { get; set; }

        [NotMapped]
        public string MiddleName { get; set; }

        [NotMapped]
        public string FullName
        {
            get
            {
                if (!string.IsNullOrEmpty(LastName) && !string.IsNullOrEmpty(FirstName))
                {
                    if (!string.IsNullOrEmpty(MiddleName))
                        return $"{LastName} {FirstName} {MiddleName}".Trim();
                    return $"{LastName} {FirstName}".Trim();
                }

                if (!string.IsNullOrEmpty(LastName))
                    return LastName;

                if (!string.IsNullOrEmpty(FirstName))
                    return FirstName;

                return Login ?? "Пользователь";
            }
        }
    }
}