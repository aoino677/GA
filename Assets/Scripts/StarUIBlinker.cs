using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StarUIBlinker : MonoBehaviour
{
    [Header("点滅するUI")]
    [Tooltip("テキスト"), SerializeField]
    private TextMeshProUGUI starText;
    [Tooltip("画像"), SerializeField]
    private Image starImage;
 
    [Header("星UIの点滅")]
    [Tooltip("点滅時間"), SerializeField]
    private float blinkDuration = 1.0f;
    [Tooltip("切り替え間隔"), SerializeField]
    private float switchInterval = 0.2f;
    [Tooltip("透過度の最小値"), SerializeField]
    private float minAlfa = 0.3f;

    // タイマー 
    private float blinkTimer = 0.0f;
    private float switchTimer = 0.0f;

    // 点滅時の On/Off 切り替え 
    private bool isOn = true;
    // 更新 
    void Update()
    {
        float alfa = 1.0f;

        // 点滅中 
        if (blinkTimer > 0)
        {
            // 経過時間を減らす 
            blinkTimer -= Time.deltaTime;
            switchTimer -= Time.deltaTime;
            // 切り替えタイマーが0以下になったらOn/Offを反転 
            if (switchTimer <= 0)
            {
                isOn = !isOn;
                switchTimer = switchInterval;
            }

            // UIを薄くする 
            if (isOn == false)
            {
                alfa = minAlfa;
            }
        }

        // 透過度の変更 
        ChangeAlfa(alfa);
    }

    // 透過度の変更 
    private void ChangeAlfa(float alfa)
    {
        // 文字透過度更新 
        Color c = starText.color;
        c.a = alfa;
        starText.color = c;

        // 画像透過度更新 
        Color ic = starImage.color;
        ic.a = alfa;
        starImage.color = ic;
    }

    // 点滅開始 
    public void StartBlink()
    {
        blinkTimer = blinkDuration;
        isOn = false;
    }
}