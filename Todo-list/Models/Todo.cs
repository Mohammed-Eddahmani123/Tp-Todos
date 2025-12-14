using System.ComponentModel.DataAnnotations;
using Todo_list.Enums;
using Todo_list.ViewModels;

namespace Todo_list.Models
{
public class Todo
{
    public Guid Id { get; set; }
    public string Libelle { get; set; }
    public string Description { get; set; }
    public DateTime DateLimite { get; set; }
    
    // Utilisez l'enum au lieu de string
    public State Statut { get; set; }
    
    public DateTime CreatedAt { get; set; }
}
}