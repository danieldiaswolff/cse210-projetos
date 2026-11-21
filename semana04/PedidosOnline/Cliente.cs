using System;

// Responsabilidade: guardar o nome e o endereço do cliente.
public class Cliente
{
    private string _nome;
    private Endereco _endereco;

    public Cliente(string nome, Endereco endereco)
    {
        _nome = nome;
        _endereco = endereco;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public bool MoraNosEUA()
    {
        return _endereco.MoraNosEUA();
    }

    public Endereco ObterEndereco()
    {
        return _endereco;
    }
}
