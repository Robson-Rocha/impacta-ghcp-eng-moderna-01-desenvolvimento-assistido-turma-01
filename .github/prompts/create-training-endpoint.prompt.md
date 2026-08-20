---
description: "Cria exatamente um endpoint na API de treinamentos a partir de operação, rota, contrato e validação informados."
name: "Criar endpoint de treinamento"
argument-hint: "operation=<operação> route=<rota> contract=<contrato> validation=<comando ou teste>"
agent: "agent"
---

Implemente exatamente um endpoint na API de treinamentos.

Entradas:
- Operação: ${input:operation:Informe o método/operação HTTP}
- Rota: ${input:route:Informe a rota do endpoint}
- Contrato: ${input:contract:Informe entrada, respostas, status e regras aprovadas}
- Validação: ${input:validation:Informe o teste ou comando de validação esperado}

Siga este fluxo:

1. Leia as repository instructions e a especificação vigente do catálogo antes de planejar ou editar.
2. Inspecione o endpoint de criação existente e seus testes para identificar as convenções já validadas de contratos, erros, armazenamento, OpenAPI e testes.
3. Compare as entradas com a especificação. Se houver conflito, decisão aberta ou regra ausente, pare antes de editar, descreva o ponto e peça esclarecimento. Não invente regras, mensagens, status HTTP ou comportamento.
4. Antes de editar, apresente um plano curto, liste os arquivos que pretende criar ou alterar e explique por quê.
5. Implemente somente a operação e rota informadas nesta invocação. Não crie endpoints auxiliares, não refatore código não relacionado e preserve os contratos existentes.
6. Preserve as repository instructions e as convenções já validadas no projeto. Não adicione dependências sem necessidade explícita e justificativa.
7. Adicione ou ajuste somente os testes necessários para comprovar o contrato informado.
8. Execute exatamente a validação informada. Se ela não puder ser executada ou não comprovar o contrato, explique a lacuna e peça esclarecimento em vez de escolher outra validação silenciosamente.
9. Ao final, relacione cada resultado observado ao contrato informado e reporte:
   - arquivos alterados;
   - endpoint implementado;
   - validação executada e resultado;
   - correspondência entre respostas observadas e contrato;
   - desvios ou decisões pendentes.

Não implemente mais de um endpoint por invocação.
