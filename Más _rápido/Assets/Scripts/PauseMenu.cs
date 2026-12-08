
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public RectTransform professorArm;
    public Canvas canvas;
    public float angleOffset = -5f;
    public GameObject hud;

    void Pause()
    {
        hud.SetActive(false);
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;

    }

    public void Resume()
    {
        hud.SetActive(true);
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("StartMenu");
    }

    void Start()
    {
        pauseMenuPanel.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
        }

        RotateArm();
    }

    void RotateArm()
    {
        RectTransform parentRect = professorArm.parent as RectTransform;
        
        Camera cam = null;

        if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            cam = canvas.worldCamera;
        }

        Vector2 mousePosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, Input.mousePosition, cam, out mousePosition);

        Vector2 armPosition = new Vector2(professorArm.localPosition.x, professorArm.localPosition.y);
        Vector2 direction = mousePosition - armPosition;


        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180f + angleOffset; 

        professorArm.localRotation = Quaternion.Euler(0, 0, angle);
    }
}
