using UnityEngine;
using TMPro;
public class LoginManager
{
    public TMP_InputField inputName;
    public TMP_InputField inputPassword;

    public void Login()
    {
        Debug.Log($"Attempting login for {inputName}");
        return;
    }

    public void Register()
    {

    }
}
