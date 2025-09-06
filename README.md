# MeuProjeto-Whatsapp

Este projeto é um trabalho prático de Atividade de Aula.

## Descrição

O sistema simula um aplicativo de mensagens simples, semelhante ao WhatsApp, permitindo:
- Cadastro de contatos
- Envio de mensagens de texto, áudio e foto
- Listagem de contatos e mensagens

## Estrutura do Projeto

- `Program.cs`: Ponto de entrada do programa, onde são criados contatos, mensagens e executadas as operações principais.
- `WhatSenac/`: Pasta com as classes principais do sistema:
  - `Contato.cs`: Representa um contato (nome e telefone)
  - `Mensagem.cs`: Classe abstrata base para mensagens
  - `MsgTxt.cs`: Mensagem de texto
  - `MsgFoto.cs`: Mensagem de foto
  - `MsdAudio.cs`: Mensagem de áudio
  - `WhatSenac.cs`: Classe principal que gerencia contatos e mensagens

## Como Executar

1. Clone o repositório:
   ```bash
   git clone <url-do-repositorio>
   ```
2. Entre na pasta do projeto:
   ```bash
   cd MeuProjeto-Whatsapp
   ```
3. Execute o projeto:
   ```bash
   dotnet run
   ```

## Exemplo de Saída

```
📱 Lista de Contatos:
Maria (99999-1111)
João (98888-2222)

💬 Lista de Mensagens:
[Texto] para Maria às 10:00: Oi Maria!, Conteúdo: Oi Maria!, caracteres: 0
[Áudio] para João às 10:05: Áudio enviado, Duração: 120 segundos
[Foto] para Maria às 10:10: Foto enviada, Tamanho: 2048 KB
```

---
Trabalho prático desenvolvido para fins educacionais.
