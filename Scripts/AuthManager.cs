using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    [Header("UI")]
    public InputField usernameInput;
    public InputField passwordInput;
    public Text feedbackText;

    public static User LoggedInUser;

    public void Register()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            feedbackText.text = "Please enter username and password!";
            return;
        }

        bool success = DatabaseManager.Instance.RegisterUser(username, password);

        if (success)
        {
            // Auto-login after registration
            User user = DatabaseManager.Instance.LoginUser(username, password);
            LoggedInUser = user;

            // ✅ Set CurrentUserId
            DatabaseManager.Instance.SetCurrentUser(user.Id);

            feedbackText.text = "Registration successful! Starting level 1...";
            SceneManager.LoadScene("Level_1");
        }
        else
        {
            feedbackText.text = "Username already exists!";
        }
    }
}
