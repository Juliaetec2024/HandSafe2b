using System.ComponentModel.DataAnnotations;

namespace HandSafeWeb.Models
{
    [MetadataType(typeof(EmpresaMetadata))]
    public partial class Empresa
    {
    }

    public class EmpresaMetadata
    {
        [Display(Name = "Código")]
        public int IdEmpresa { get; set; }

        [Required(ErrorMessage = "Informe a razão social.")]
        [StringLength(150)]
        [Display(Name = "Razão social")]
        public string RazaoSocial { get; set; }

        [Required(ErrorMessage = "Informe o nome fantasia.")]
        [StringLength(100)]
        [Display(Name = "Nome fantasia")]
        public string NomeFantasia { get; set; }

        [Required(ErrorMessage = "Informe o CNPJ.")]
        [StringLength(18)]
        [RegularExpression(
            @"^\d{2}\.\d{3}\.\d{3}/\d{4}-\d{2}$",
            ErrorMessage = "Use o formato 00.000.000/0000-00."
        )]
        [Display(Name = "Cnpj")]
        public string Cnpj { get; set; }

        [Required(ErrorMessage = "Informe o ramo de atividade.")]
        [StringLength(100)]
        [Display(Name = "Ramo de atividade")]
        public string RamoAtividade { get; set; }

        [Required(ErrorMessage = "Informe o endereço.")]
        [StringLength(200)]
        [Display(Name = "Endereço")]
        public string Endereco { get; set; }

        [Required(ErrorMessage = "Informe a cidade.")]
        [StringLength(80)]
        public string Cidade { get; set; }

        [Required(ErrorMessage = "Informe o estado.")]
        [RegularExpression(
            @"^[A-Za-z]{2}$",
            ErrorMessage = "Informe a sigla do estado com duas letras."
        )]
        public string Estado { get; set; }

        [Required(ErrorMessage = "Informe o telefone.")]
        [RegularExpression(
            @"^\(\d{2}\) \d{4,5}-\d{4}$",
            ErrorMessage = "Use o formato (00) 00000-0000."
        )]
        public string Telefone { get; set; }

        [Required(ErrorMessage = "Informe o e-mail corporativo.")]
        [StringLength(150)]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [Display(Name = "E-mail corporativo")]
        public string EmailCorporativo { get; set; }
    }

    [MetadataType(typeof(PessoaMetadata))]
    public partial class Pessoa
    {
    }

    public class PessoaMetadata
    {
        [Display(Name = "Código")]
        public int Codigo { get; set; }

        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(100)]
        public string Nome { get; set; }

        [Range(0, 120, ErrorMessage = "Informe uma idade válida.")]
        public int? Idade { get; set; }
    }
}