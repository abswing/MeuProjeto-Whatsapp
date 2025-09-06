using System;
namespace WhatSenac
{
    public class MsgFoto : Mensagem
{
    public int Tamanho { get; set; }

    public MsgFoto(string horaEnvio, string conteudo, Contato destinatario, int tamanho)
        : base(horaEnvio, conteudo, destinatario)
    {
        this.Tamanho = tamanho;
    }

    public override string ToString()
    {
    return $"[Foto] para {Destinatario.Nome} às {HoraEnvio}: {Conteudo}, Tamanho: {Tamanho} KB";
    }
    }
}
