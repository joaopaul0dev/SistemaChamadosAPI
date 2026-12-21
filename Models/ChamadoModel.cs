using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaChamadosAPI.Models
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public string Status { get; set; } = "Aberto";
        public string Prioridade { get; set; } = "Media";
        public DateTime DataAbertura { get; set; } = DateTime.UtcNow;

    }
}