using System.ComponentModel.DataAnnotations;

namespace ChapterAPI.DTOs {
    public class LivroDTO {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(150)]
        public string Titulo {get; set;} = string.Empty;

        public int? QuantidadePaginas { get; set;}
        public bool? Disponivel { get; set; }
    }
}
