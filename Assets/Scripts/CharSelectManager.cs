using UnityEngine;

public class CharSelectManager : MonoBehaviour
{

    [SerializeField] GameObject scoreCanvas; 
    [SerializeField] GameObject dinoSprite; 
    [SerializeField] GameObject frogSprite; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 0; 
    }

    void BeginGame()
    {
        Time.timeScale = 1; 
        scoreCanvas.SetActive(true);
        gameObject.SetActive(false);

    }

    public void SelectDino()
    {
        dinoSprite.SetActive(true);
        frogSprite.SetActive(false);
        BeginGame();

    }

    public void SelectFrog()
    {
        dinoSprite.SetActive(false);
        frogSprite.SetActive(true);
        BeginGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
