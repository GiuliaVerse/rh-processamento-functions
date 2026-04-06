namespace RhProcessamentoFunctions.Models;

public class ProcessarDocumentoEnviadoDto
{
    public int FuncionarioId { get; set; }
    public int DocumentoId { get; set; }
    public string NomeDocumento { get; set; } = string.Empty;
}

public class ProcessarDocumentoVencendoDto
{
    public int FuncionarioId { get; set; }
    public int DocumentoId { get; set; }
    public DateTime DataVencimento { get; set; }
}
