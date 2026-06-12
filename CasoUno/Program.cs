using System.Windows.Markup;

public class Producto
{
    private string _nombre;
    private double _precio;
    private int _stock;
    private string _categoria;

    public Producto()
    {
        _nombre = "Sin nombre";
        _precio = 0;
        _stock = 0;
        _categoria = "General";
    }
    public Producto(string nombre, double precio, int stock, string categoria)
    {
        this._nombre = nombre;
        this._precio = precio;
        this._stock = stock;
        this._categoria = categoria;
    }
    public Producto(Producto copia)
    {
        _nombre = copia._nombre;
        _precio = copia._precio;
        _stock = copia._stock;
        _categoria = copia._categoria;
    }
    public double precio
    {
        get { return _precio; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("El precio no puede ser negativo");
            }
            _precio = value;
        }
    }
    public int stock
    {
        get { return _stock; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentException("El stock no puede ser menor a 0");
            }
            _stock = value;
        }
    }
    public void AplicarDescuento(double pct)
    {
        precio = precio - (precio * pct / 100);
    }
    public void MostrarFicha()
    {
        Console.WriteLine($"Nombre: {_nombre}");
        Console.WriteLine($"Precio: {_precio}");
        Console.WriteLine($"Stock: {_stock}");
        Console.WriteLine($"Categoria: {_categoria}");
    }
}
class Program
{
    static void Main(string[]args)
    {
        Producto prod = new Producto("Arroz premiun", 45.00, 200, "Granos");
        prod.MostrarFicha();
        prod.AplicarDescuento(10);
    }
}