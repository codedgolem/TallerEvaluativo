using UnityEngine;

[System.Serializable]
public class Mision 
{
    public int id;
    public string titulo;
    public string descripcion;

    public Mision(int id, string titulo, string descripcion)
    {
        this.id = id;
        this.titulo = titulo;
        this.descripcion = descripcion;
    }
}
