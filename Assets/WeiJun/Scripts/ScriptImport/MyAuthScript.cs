
using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.SceneManagement;
using System;
using Firebase;

public class MyAuthScript : MonoBehaviour
{
    public AudioSource[] sounds;
    public TMP_InputField email;
    public TMP_InputField password;
    public TMP_Text errorMessage;
    public TMP_InputField playerName;
    public GameObject Menu;
    private float typingTimer = 0f;
    public float typingSoundDuration = 0.15f;

    public void Start()
    {
        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChangeHandler;
    }

    private void Update()
    {
        if (typingTimer > 0)
        {
            typingTimer -= Time.deltaTime;

            if (typingTimer <= 0)
            {
                sounds[3].Stop();
            }
        }
    }

    private void OnDestroy()
    {
        FirebaseAuth.DefaultInstance.StateChanged -= AuthStateChangeHandler;
    }

    private void AuthStateChangeHandler(object sender, EventArgs e)
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser != null)
        {
            var user = FirebaseAuth.DefaultInstance.CurrentUser;
            Debug.Log($"Current user is {user.Email} {user.UserId}");
        }
        else
        {
            Debug.Log("No user is signed in.");
        }
    }

    public bool CheckInputs()
    {
        errorMessage.text = "";

        if (email.text.Length == 0)
        {
            errorMessage.text = "Email cannot be empty.";
            return false;
        }
        else if (password.text.Length == 0)
        {
            errorMessage.text = "Password cannot be empty.";
            return false;
        }
        else if (password.text.Length < 8)
        {
            errorMessage.text = "Password must be at least 8 characters long.";
            return false;
        }

        return true;
    }

    // REGISTER NEW PLAYER
    public void SignUp()
    {
        sounds[0].Play();
        if (!CheckInputs())
            return;

        if (playerName.text.Trim().Length == 0)
        {
            errorMessage.text = "Player name cannot be empty.";
            return;
        }

        FirebaseAuth.DefaultInstance
            .CreateUserWithEmailAndPasswordAsync(email.text, password.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);

                    var firebaseException =
                        task.Exception.GetBaseException() as FirebaseException;

                    if (firebaseException != null)
                    {
                        AuthError authError =
                            (AuthError)firebaseException.ErrorCode;

                        switch (authError)
                        {
                            case AuthError.EmailAlreadyInUse:
                                errorMessage.text = "Email already in use.";
                                break;

                            case AuthError.InvalidEmail:
                                errorMessage.text = "Invalid email address.";
                                break;

                            case AuthError.WeakPassword:
                                errorMessage.text = "Weak password.";
                                break;

                            default:
                                errorMessage.text = "Sign up failed. Please try again.";
                                break;
                        }
                    }

                    return;
                }

                if (task.IsCanceled)
                {
                    errorMessage.text = "Sign up canceled.";
                    return;
                }

                FirebaseUser user = task.Result.User;

                Debug.Log("New Player UID: " + user.UserId);

                // Get this player's Firebase folder
                DatabaseReference playerRef = FirebaseDatabase.DefaultInstance
                    .GetReference("players")
                    .Child(user.UserId);

                // Save player name
                playerRef.Child("playerName")
                    .SetValueAsync(playerName.text.Trim())
                    .ContinueWithOnMainThread(saveTask =>
                    {
                        if (saveTask.IsFaulted || saveTask.IsCanceled)
                        {
                            Debug.LogError("Player name save failed!");
                            errorMessage.text = "Failed to save player name.";
                            return;
                        }

                        Debug.Log("Player name saved!");
                    });
            });
    }

    // LOGIN EXISTING PLAYER
    public void LogIn()
    {
        sounds[1].Play();
        if (!CheckInputs())
            return;

        FirebaseAuth.DefaultInstance
            .SignInWithEmailAndPasswordAsync(email.text, password.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);

                    var firebaseException =
                        task.Exception.GetBaseException() as FirebaseException;

                    if (firebaseException != null)
                    {
                        AuthError authError =
                            (AuthError)firebaseException.ErrorCode;

                        switch (authError)
                        {
                            case AuthError.InvalidEmail:
                                errorMessage.text = "Invalid email address.";
                                break;

                            case AuthError.UserNotFound:
                                errorMessage.text = "User not found.";
                                break;

                            case AuthError.WrongPassword:
                                errorMessage.text = "Incorrect password.";
                                break;

                            case AuthError.UserDisabled:
                                errorMessage.text = "User account has been disabled.";
                                break;

                            default:
                                errorMessage.text = "Login failed. Please try again.";
                                break;
                        }
                    }

                    return;
                }

                if (task.IsCanceled)
                {
                    errorMessage.text = "Login canceled.";
                    return;
                }

                FirebaseUser user = task.Result.User;

                Debug.Log("Logged in Player UID: " + user.UserId);

                // Load game scene.
                // TreeInspect will read this player's saved data.
                SceneManager.LoadScene("GameScene");
            });
    }

    // FORGOT PASSWORD
    public void ForgotPassword()
    {
        sounds[0].Play();
        errorMessage.text = "";

        if (email.text.Length == 0)
        {
            errorMessage.text = "Email cannot be empty.";
            return;
        }

        FirebaseAuth.DefaultInstance
            .SendPasswordResetEmailAsync(email.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);

                    var firebaseException =
                        task.Exception.GetBaseException() as FirebaseException;

                    if (firebaseException != null)
                    {
                        AuthError authError =
                            (AuthError)firebaseException.ErrorCode;

                        switch (authError)
                        {
                            case AuthError.UserNotFound:
                                errorMessage.text = "User not found.";
                                break;

                            default:
                                errorMessage.text =
                                    "Failed to send password reset email.";
                                break;
                        }
                    }
                }
                else if (task.IsCanceled)
                {
                    errorMessage.text = "Forgot password canceled.";
                }
                else
                {
                    errorMessage.text =
                        "Please check your email for reset password instructions.";
                }
            });
    }

    // SIGN OUT
    public void SignOut()
    {
        sounds[0].Play();
        FirebaseAuth.DefaultInstance.SignOut();
        SceneManager.LoadScene("SampleScene");
    }

    // MENU
    public void OnMenu()
    {
        Menu.SetActive(!Menu.activeSelf);
    }
    // Play sound when an input field is selected.
    public void InputSelected()
    {
        sounds[2].Play();
    }

    // Play sound when the player types.
    public void TypingSound(string text)
    {
        if (!sounds[3].isPlaying)
        {
            sounds[3].Play();
        }

        typingTimer = typingSoundDuration;
    }
}
