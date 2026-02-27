using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventarioUI : MonoBehaviour
{
    public Transform content;
    public GameObject itemPrefab;

    public Image detalleIcono;
    public TextMeshProUGUI detalleNombre;
    public TextMeshProUGUI detalleRareza;
    public TextMeshProUGUI detalleValor;
    public TextMeshProUGUI detalleTipo;
    public TextMeshProUGUI detalleDescripcion;


    public void CargarInventario(List <Coleccionable>lista)
    {
        foreach (Transform child in content)
            Destroy(child.gameObject);
            

        foreach (var col in lista)
        {
            GameObject item = Instantiate(itemPrefab, content);
            RectTransform rt = item.GetComponent<RectTransform>();
            rt.localPosition = Vector3.zero;
            rt.anchoredPosition = Vector2.zero;

            item.GetComponent<ItemColeccionableUI>().Inicializar(col, this); //


        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(content.GetComponent<RectTransform>());
    }

    public void MostrarDetalle(Coleccionable col)
    {
        detalleNombre.text = col.nombre;
        detalleRareza.text = "Rareza:" + col.rareza;
        detalleValor.text ="Valor:" + col.valor;
        detalleTipo.text = "Tipo:" + col.tipo;
        detalleDescripcion.text = col.descripcion;

        Sprite icono = Resources.Load<Sprite>("Icons/" + col.iconoId);

        if (icono != null )
            detalleIcono.sprite = icono;

    }

}
