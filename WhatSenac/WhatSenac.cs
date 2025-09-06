namespace WhatSenac
{
    public class Whatsapp
{
    private List<Contato> contatos = new List<Contato>();
    private List<Mensagem> mensagens = new List<Mensagem>();

    public void AdicionarContato(Contato contato)
    {
        contatos.Add(contato);
    }

    public void EnviarMensagem(Mensagem msg)
    {
        mensagens.Add(msg);
    }

    public void ListarContatos()
    {
        Console.WriteLine("📱 Lista de Contatos:");
        foreach (var contato in contatos)
        {
            Console.WriteLine(contato);
        }
    }

    public void ListarMensagens()
    {
        Console.WriteLine("\n💬 Lista de Mensagens:");
        foreach (var msg in mensagens)
        {
            Console.WriteLine(msg);
        }
    }
    }
}