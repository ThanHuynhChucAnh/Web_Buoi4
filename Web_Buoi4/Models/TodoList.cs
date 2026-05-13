using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Web_Buoi4.Models
{
    public class TodoList
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên công việc")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        [DisplayName("Tên công việc")]
        public string Name { get; set; }

        public bool IsCompleted { get; set; }
    }
}
