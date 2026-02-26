using UnityEngine;
using TMPro;

public class VRKeyboardOpener : MonoBehaviour
{
    public GameObject keyboardObject;

    public void OpenKeyboard()
    {
        keyboardObject.SetActive(true);
    }
}