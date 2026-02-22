using UnityEngine;

[System.Serializable]
public class Coleccionables
{
    public string nombre;
    public int rareza; // 1: común, 2: poco comun, 3: raro, 4: epico , 5: legendario
    public int valor;
    public string descripcion;
    public string tipo;

    public Coleccionables(string nombre, int rareza, int valor, string descripcion, string tipo)
    {
        this.nombre = nombre;
        this.rareza = rareza;
        this.valor = valor;
        this.descripcion = descripcion;
        this.tipo = tipo;
    }
}
