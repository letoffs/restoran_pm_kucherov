using System.ComponentModel.DataAnnotations;

namespace pr3.Models
{
    [MetadataType(typeof(MenuItemsMetadata))]
    public partial class Menu_Items
    {
        // Этот файл только для метаданных, не удаляйте
    }

    public class MenuItemsMetadata
    {
        [Required(ErrorMessage = "Название блюда обязательно")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов")]
        public string name { get; set; }

        [Required(ErrorMessage = "Цена обязательна")]
        [Range(0.01, 99999.99, ErrorMessage = "Цена должна быть от 0.01 до 99999.99")]
        public decimal price { get; set; }

        [StringLength(500, ErrorMessage = "Описание не может быть длиннее 500 символов")]
        public string description { get; set; }
    }
}