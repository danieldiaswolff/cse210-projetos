using System;

class Program
{
    static void Main(string[] args)
    {
        Endereco endereco1 = new Endereco("123 Main Street", "Salt Lake City", "UT", "EUA");
        Cliente cliente1 = new Cliente("Maria Silva", endereco1);

        Pedido pedido1 = new Pedido(cliente1);
        pedido1.AdicionarProduto(new Produto("Teclado", "T001", 49.90, 1));
        pedido1.AdicionarProduto(new Produto("Mouse", "M002", 25.50, 2));
        pedido1.AdicionarProduto(new Produto("Headset", "H003", 79.00, 1));

        Console.WriteLine("===== PEDIDO 1 =====");
        Console.WriteLine(pedido1.ObterEtiquetaEmbalagem());
        Console.WriteLine(pedido1.ObterEtiquetaEnvio());
        Console.WriteLine($"Preço total: ${pedido1.CalcularPrecoTotal():0.00}");
        Console.WriteLine();

        Endereco endereco2 = new Endereco("Av. Paulista, 1000", "São Paulo", "SP", "Brasil");
        Cliente cliente2 = new Cliente("João Souza", endereco2);

        Pedido pedido2 = new Pedido(cliente2);
        pedido2.AdicionarProduto(new Produto("Monitor", "MON10", 899.00, 1));
        pedido2.AdicionarProduto(new Produto("Cabo HDMI", "C020", 19.90, 3));

        Console.WriteLine("===== PEDIDO 2 =====");
        Console.WriteLine(pedido2.ObterEtiquetaEmbalagem());
        Console.WriteLine(pedido2.ObterEtiquetaEnvio());
        Console.WriteLine($"Preço total: ${pedido2.CalcularPrecoTotal():0.00}");
    }
}
