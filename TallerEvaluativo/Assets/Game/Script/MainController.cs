using UnityEngine;
using System.IO;
using System.Collections.Generic;
using TMPro;

public class MainController : MonoBehaviour
{
    public TextMeshProUGUI itemTextList;

    List<Coleccionables> coleccionablesList = new List<Coleccionables>();
    string textLine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cargarDatos();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void cargarDatos()
    {

        string path = Application.streamingAssetsPath + "/GameData.json";

        if (File.Exists(path))
        {
            string jsonData = File.ReadAllText(path);
            GameData dataGame = JsonUtility.FromJson<GameData>(jsonData);

            Debug.Log(dataGame.misiones.Length);
            Debug.Log(dataGame.coleccionables.Length);

            if (dataGame.misiones.Length > 0)
            {
                foreach (Coleccionables item in dataGame.coleccionables)
                {
                    coleccionablesList.Add(item);
                }
                organizarLista(0);

            }
            else
            {
                Debug.Log("No se encontraron misiones en el archivo JSON.");
            }
        }
    }

    public Coleccionables GetColeccionables(string nombreBusqueda)
    {

        if (coleccionablesList.Count > 0)
        {
           Coleccionables dato = coleccionablesList.Find(x => x.nombre.Equals(nombreBusqueda));

            return dato;
        }
        else
        {
            return null;
        }

    }

    public void organizarLista (int razon)
    {
        string rareza;
        textLine = "";
        if (razon == 0)
        {
            coleccionablesList.Sort((a, b) => a.nombre.CompareTo(b.nombre));
            foreach (var col in coleccionablesList)
            {
                if (col.rareza == 0)
                {
                    rareza = "Comun";
                }
                else if (col.rareza == 1)
                {
                    rareza = "Poco comun";
                }
                else if (col.rareza == 2)
                {
                    rareza = "raro";
                }
                else if (col.rareza == 3)
                {
                    rareza = "Epico";
                }
                else if (col.rareza == 4)
                {
                    rareza = "Legendario";
                }
                else
                {
                    rareza = "Indefinido";
                }
                textLine += $" - Nombre: {col.nombre} \n Rareza: {rareza} \n Valor: {col.valor} \n Tipo: {col.tipo} \n";
            }
            itemTextList.text = textLine;
        }
        else if (razon == 1)
        {
            coleccionablesList.Sort((a, b) => b.valor.CompareTo(a.valor));
            foreach (var col in coleccionablesList)
            {
                if (col.rareza == 0)
                {
                    rareza = "Comun";
                }
                else if (col.rareza == 1)
                {
                    rareza = "Poco comun";
                }
                else if (col.rareza == 2)
                {
                    rareza = "raro";
                }
                else if (col.rareza == 3)
                {
                    rareza = "Epico";
                }
                else if (col.rareza == 4)
                {
                    rareza = "Legendario";
                }
                else
                {
                    rareza = "Indefinido";
                }
                textLine += $" - Nombre: {col.nombre} \n Rareza: {rareza} \n Valor: {col.valor} \n Tipo: {col.tipo} \n";
            }
            itemTextList.text = textLine;
        }
        else
        {
            coleccionablesList.Sort((a, b) => b.rareza.CompareTo(a.rareza));
            foreach (var col in coleccionablesList)
            {
                if (col.rareza == 0)
                {
                    rareza = "Comun";
                }
                else if (col.rareza == 1)
                {
                    rareza = "Poco comun";
                }
                else if (col.rareza == 2)
                {
                    rareza = "raro";
                }
                else if (col.rareza == 3)
                {
                    rareza = "Epico";
                }
                else if (col.rareza == 4)
                {
                    rareza = "Legendario";
                }
                else
                {
                    rareza = "Indefinido";
                }
                textLine += $" - Nombre: {col.nombre} \n Rareza: {rareza} \n Valor: {col.valor} \n Tipo: {col.tipo} \n";
            }
            itemTextList.text = textLine;
        }
    }
}
