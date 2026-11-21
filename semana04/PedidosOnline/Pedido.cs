using System;
using System.Collections.Generic;

// Responsabilidade: guardar produtos e cliente, calcular total e gerar etiquetas.
public class Pedido
{
    private List<Produto> _produtos;
    private Cliente _cliente;

    public Pedido(Cliente cliente)
    {
        _cliente = cliente;
        _produtos = new List<Produto>();
    }

    public void AdicionarProduto(Produto produto)
    {
        _produtos.Add(produto);
    }

    public double CalcularPrecoTotal()
    {
        double total = 0;

        foreach (Produto produto in _produtos)
        {
            total += produto.CalcularCustoTotal();
        }

        if (_cliente.MoraNosEUA())
        {
            total += 5;
        }
        else
        {
            total += 35;
        }

        return total;
    }

    public string ObterEtiquetaEmbalagem()
    {
        string etiqueta = "Etiqueta de Embalagem:\n";

        foreach (Produto produto in _produtos)
        {
            etiqueta += $"{produto.ObterNome()} (ID: {produto.ObterIdProduto()})\n";
        }

        return etiqueta;
    }

    public string ObterEtiquetaEnvio()
    {
        return $"Etiqueta de Envio:\n{_cliente.ObterNome()}\n{_cliente.ObterEndereco().ObterEnderecoCompleto()}";
    }
}
