using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaChamadosAPI.Models
{
    public class Chamado
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage =  "O titulo é  um campo obrigatorio")]
        [MaxLength(50, ErrorMessage = "O titulo deve ter no max 50 caracteres")]
        public string Titulo { get; set; } = string.Empty;
        [Required(ErrorMessage =  "O Descricao é  um campo obrigatorio")]
        [MaxLength(50, ErrorMessage = "O Descricao deve ter no max 50 caracteres")]
        public string Descricao { get; set; } = string.Empty;
        public string Status { get; set; } = "Aberto";
        public string Prioridade { get; set; } = "Media";
        public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

    }
}