using System.ComponentModel.DataAnnotations;

namespace Todo_list.ViewModels
{
    public class TodoEditVM
    {
        [Required]
        public string Libelle { get; set; }
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        public string Statut { get; set; }
        public Guid Id { get;  set; }
    }
}
