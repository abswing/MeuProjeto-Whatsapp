using System;
namespace WhatSenac
{
    public abstract class Mensagem
{
    public string HoraEnvio { get; set; }
    public string Conteudo { get; set; }
    public Contato Destinatario { get; set; }


    public Mensagem(string horaEnvio, string conteudo, Contato destinatario)
    {
        this.HoraEnvio = horaEnvio;
        this.Conteudo = conteudo;
        this.Destinatario = destinatario;
    }

    public abstract override string ToString();


    }
}
