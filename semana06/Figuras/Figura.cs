using System;

// Responsabilidade: guardar a cor e definir o método de área das figuras.
public class Figura
{
    private string _cor;

    public Figura(string cor)
    {
        _cor = cor;
    }

    public string ObterCor()
    {
        return _cor;
    }

    public void DefinirCor(string cor)
    {
        _cor = cor;
    }

    public virtual double ObterArea()
    {
        return 0;
    }
}
