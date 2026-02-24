using UnityEngine;
using System.Collections.Generic;  
using System.IO;
using TMPro;
using UnityEngine.UI;

public class MissionManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("UI")]
    public TextMeshProUGUI missionTitleText;
    public Button completeButton;
    public Button undoButton;

    private Stack<Mision> missionStack = new Stack<Mision>();
    private Stack<Mision> historyStack = new Stack<Mision>();
    private List<Mision> missionsList = new List<Mision>();

    void Start()
    {
        CargarMisionJSON();
        IniciarPila();
        ActualizarUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void CargarMisionJSON()
    {
        string path = Application.streamingAssetsPath + "/GameData.json";

        if (File.Exists(path))
        {
            string jsonData = File.ReadAllText(path);
            GameData dataGame = JsonUtility.FromJson<GameData>(jsonData);

            if (dataGame.misiones != null)
            {
                foreach (Mision mision in dataGame.misiones)
                {
                    missionsList.Add(mision);
                }
            }
        }

    }

    void IniciarPila()
    {
        missionStack.Clear();
        historyStack.Clear();

        for (int i = missionsList.Count - 1; i >= 0; i--)
        {
            missionStack.Push(missionsList[i]);
        }
    }

    void ActualizarUI()
    {
        if (missionStack.Count > 0)
        {
            Mision currentMission = missionStack.Peek();
            missionTitleText.text = currentMission.titulo +"\n\n"+ currentMission.descripcion;
            completeButton.interactable = true;
            undoButton.interactable = historyStack.Count > 0;
        }
        else
        {
            missionTitleText.text = "No hay misiones disponibles";
            completeButton.interactable = false;
            undoButton.interactable = historyStack.Count > 0;
        }
    }

    public void CompleteMission()
    {
        if (missionStack.Count > 0)
        {
            Mision completedMission = missionStack.Pop();
            historyStack.Push(completedMission);
            ActualizarUI();
        }
    }
    public void UndoMission()
    {
        if (historyStack.Count > 0)
        {
            Mision lastCompletedMission = historyStack.Pop();
            missionStack.Push(lastCompletedMission);
            ActualizarUI();
        }
    }
}
