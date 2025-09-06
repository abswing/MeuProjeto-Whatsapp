using System;
namespace WhatSenac
{
    public class MsgTxt : Mensagem
    {

        public int NumChar { get; set; }
        public MsgTxt(string horaEnvio, string conteudo, Contato destinatario)
            : base(horaEnvio, conteudo, destinatario)
        {
        }

        public override string ToString()
        {
            return $"[Texto] para {Destinatario.Nome} às {HoraEnvio}: {Conteudo}, Conteúdo: {Conteudo}, caracteres: {NumChar}";
        }
    }
}
