using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject panelPausa;

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;
        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Pausar()
    {
        isPaused = true;
        Time.timeScale = 0f;
        if (panelPausa != null)
        {
            panelPausa.SetActive(true);
        }
    }

    public void Reanudar()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (panelPausa != null)
        {
            panelPausa.SetActive(false);
        }
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}