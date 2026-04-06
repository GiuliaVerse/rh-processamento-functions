using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using RhProcessamentoFunctions.Models;

namespace RhProcessamentoFunctions.Functions;

public class ProcessarDocumentoEnviadoFunction
{
    [Function("processar-documento-enviado")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "processar-documento-enviado")] HttpRequestData req)
    {
        var dto = await JsonSerializer.DeserializeAsync<ProcessarDocumentoEnviadoDto>(req.Body, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteAsJsonAsync(new
        {
            mensagem = "Documento enviado processado com sucesso.",
            funcionarioId = dto?.FuncionarioId,
            documentoId = dto?.DocumentoId,
            nomeDocumento = dto?.NomeDocumento,
            processadoEm = DateTime.UtcNow
        });

        return response;
    }
}
