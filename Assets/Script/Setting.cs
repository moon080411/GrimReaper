using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Setting : MonoBehaviour
{
    [SerializeField]GameObject game1;
    [SerializeField]GameObject game2;
    public static Setting Instance = null;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Back()
    {
        Time.timeScale = 1;
        game1.SetActive(false);
    }
    public void TimeStop()
    {
        game1.SetActive(true);
        Time.timeScale = 0;
    }
    public void Die()
    {
        Time.timeScale = 0;
        game2.SetActive(true);
    }
    public void ReLoad()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void Title()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Title");
    }
    public void Exit()
    {
        Application.Quit();
    }
    public void Go()
    {
        SceneManager.LoadScene(1);
    }
}
