using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LivesDisplay : MonoBehaviour
{
    public TMP_Text playerNameText;
    public TMP_Text livesText;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            playerNameText.text = "MARIO";
            livesText.text = $"x  {GameManager.Instance.lives}";
        }

        StartCoroutine(LoadLevel());
    }

    private IEnumerator LoadLevel()
    {
        yield return new WaitForSeconds(3f);
        GameManager.Instance.LoadLevel(GameManager.Instance.world, GameManager.Instance.stage);
    }
}
