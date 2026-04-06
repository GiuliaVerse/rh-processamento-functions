# RH Processamento Functions

Azure Functions em **.NET 8 Isolated Worker** para o projeto de Gestão de RH.

## Functions
- `POST /api/processar-documento-enviado`
- `POST /api/processar-documento-vencendo`

## Executar local
```bash
cp local.settings.example.json local.settings.json
func start
```

## Observação
Este repositório foi feito para ficar separado dos serviços backend, atendendo ao requisito da disciplina.
