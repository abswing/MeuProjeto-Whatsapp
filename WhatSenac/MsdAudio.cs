using System;
namespace WhatSenac
{
    public class MsgAudio : Mensagem
    {
        public int Duracao { get; set; }

        public MsgAudio(string horaEnvio, string conteudo, Contato destinatario, int duracao)
            : base(horaEnvio, conteudo, destinatario)
        {
            this.Duracao = duracao;
        }

        public override string ToString()
        {
            return $"[Áudio] para {Destinatario.Nome} às {HoraEnvio}: {Conteudo}, Duração: {Duracao} segundos";
        }
    }
}
