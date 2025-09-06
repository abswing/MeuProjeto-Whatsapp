
using System;
using System.Collections.Generic;
using WhatSenac;        

class Program 
{
    static void Main(string[] args)
    {
        Whatsapp app = new Whatsapp();

        Contato c1 = new Contato("Maria", "99999-1111");
        Contato c2 = new Contato("João", "98888-2222");

        app.AdicionarContato(c1);
        app.AdicionarContato(c2);

        Mensagem m1 = new MsgTxt("10:00", "Oi Maria!", c1);
        Mensagem m2 = new MsgAudio( "10:05", "Áudio enviado",c2, 120);
        Mensagem m3 = new MsgFoto( "10:10", "Foto enviada", c1, 2048);

        app.EnviarMensagem(m1);
        app.EnviarMensagem(m2);
        app.EnviarMensagem(m3);

        app.ListarContatos();
        app.ListarMensagens();
    }
}
