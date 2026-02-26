using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField passwordInput;
    public TMP_InputField usernameInput;
    public GameObject errorText;

    public string correctPassword = "1234"; // change this
    public string correctUsername = "yippiee"; // change this

    public void CheckInfo()
    {
        if (passwordInput.text == correctPassword && usernameInput.text == correctUsername)
        {
            SceneManager.LoadScene("SampleScene"); 
            // Change to your scene name
        }
        else
        {
            errorText.SetActive(true);
            Invoke("HideError", 2f);
        }
    }

    void HideError()
    {
        errorText.SetActive(false);
    }
}