using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using RhProcessamentoFunctions.Models;

namespace RhProcessamentoFunctions.Functions;

public class ProcessarDocumentoVencendoFunction
{
    [Function("processar-documento-vencendo")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "processar-documento-vencendo")] HttpRequestData req)
    {
        var dto = await JsonSerializer.DeserializeAsync<ProcessarDocumentoVencendoDto>(req.Body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            mensagem = "Verificacao de vencimento processada com sucesso.",
            funcionarioId = dto?.FuncionarioId,
            documentoId = dto?.DocumentoId,
            dataVencimento = dto?.DataVencimento,
            processadoEm = DateTime.UtcNow
        });

        return response;
    }
}
