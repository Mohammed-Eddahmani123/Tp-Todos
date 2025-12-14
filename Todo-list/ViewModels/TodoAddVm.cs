using Todo_list.Enums;
using System.ComponentModel.DataAnnotations;

namespace Todo_list.ViewModels
{
    public class TodoAddVM
    {
        [Required(ErrorMessage ="la libelle est obligatoire")]
        public string Libelle { get; set; }
         [MaxLength(400, ErrorMessage ="la description ne doit pas depasser 400 caractere")]
        public string Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }
    }
}