using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreController : MonoBehaviour
{

    public TMP_Text _text;
    public GameObject _panelGameOver;
    public AudioSource _catchSfx;

    private int score;

    void Start()
    {
        _panelGameOver.SetActive(false);
    }


    public void AddScore(int value)
    {
        score += value;
        _text.SetText(score.ToString());

        _catchSfx.Play();
    }

    public void GameOver()
    {
        _panelGameOver.SetActive(true);
    }

    public void BTN_Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BTN_Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }

}
