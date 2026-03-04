using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoginManager : MonoBehaviour
{
    public InputField usernameInput;
    public InputField passwordInput;
    public Text feedbackText;
    [Header("Audio")]
    public AudioClip buttonSound;

    public void Login()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text.Trim();
        AudioManager.Instance?.PlaySFX(buttonSound);

        User user = DatabaseManager.Instance.LoginUser(username, password);
        if (user != null)
        {
            AuthManager.LoggedInUser = user;

            // ✅ IMPORTANT: set current user in DatabaseManager
            DatabaseManager.Instance.SetCurrentUser(user.Id);

            feedbackText.color = Color.white;
            feedbackText.text = "Login successful!";
            SceneLoader.Load("MainMenu");
            // SceneManager.LoadScene("MainMenu"); // load Main Menu
        }
        else
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Invalid username or password!";
        }
    }

    public void GoToRegister()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        SceneManager.LoadScene("Register");
    }
}
