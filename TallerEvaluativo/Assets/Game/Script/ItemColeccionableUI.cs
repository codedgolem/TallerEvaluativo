using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class ItemColeccionableUI : MonoBehaviour
{
    public TextMeshProUGUI nombreText;
    public Image iconImage;

    private Coleccionable data;
    private InventarioUI inventarioUI;

    public void Inicializar(Coleccionable coleccionable, InventarioUI invUI)
    {
        data = coleccionable;
        inventarioUI = invUI;

        nombreText.text = coleccionable.nombre;

        Sprite icono = Resources.Load<Sprite>("Icons/" + coleccionable.iconoId);

        if (icono != null)
            iconImage.sprite = icono;

        Button btn = GetComponent<Button>();
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        inventarioUI.MostrarDetalle(data);

    }


}
