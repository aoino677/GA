using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        // 必要数揃った 
        if (StarCounter.Instance.Count <= 0)
        {
            // 自分自身のシーンを再ロード 
            string name = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(name);
        }
    }
}
