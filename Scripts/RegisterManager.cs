using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class RegisterManager : MonoBehaviour
{
    [Header("Input Fields")]
    public InputField usernameInput;
    public InputField passwordInput;
    public InputField confirmPasswordInput;

    [Header("UI Elements")]
    public Text feedbackText;

    [Header("Scenes")]
    public string loginSceneName = "Login";

    [Header("Audio")]
    public AudioClip buttonSound;

    public void Register()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        if (DatabaseManager.Instance == null)
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Database not ready!";
            return;
        }

        string username = usernameInput.text.Trim();
        string password = passwordInput.text;
        string confirmPassword = confirmPasswordInput.text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Username and password cannot be empty!";
            return;
        }

        if (password != confirmPassword)
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Passwords do not match!";
            return;
        }

        bool success = DatabaseManager.Instance.RegisterUser(username, password);

        if (success)
        {
            feedbackText.color = Color.white;
            feedbackText.text = "Register successful!";
            Invoke(nameof(GoToLogin), 1.2f);
        }
        else
        {
            feedbackText.color = Color.red;
            feedbackText.text = "Username already exists!";
        }
    }

    public void BackToLogin()
    {
        AudioManager.Instance?.PlaySFX(buttonSound);
        SceneManager.LoadScene(loginSceneName);
    }

    void GoToLogin()
{
    SceneManager.LoadScene(loginSceneName);
}

}
