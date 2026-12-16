using TMPro;
using UnityEngine;

public class KillCounterView : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private string _format = "Kills: {0}";

    public void Show(int kills)
    {
        _text.text = string.Format(_format, kills);
    }
}