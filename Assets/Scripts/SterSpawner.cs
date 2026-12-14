using UnityEngine;

public class SterSpawner : MonoBehaviour
{
    [Tooltip("生成間隔"), SerializeField]
    private float interval = 2.0f;
    [Tooltip("星プレハブ"), SerializeField]
    private GameObject starPrefab;
    [Tooltip("生成する親オブジェクト"), SerializeField]
    private Transform parent;

    [Tooltip("開始点"), SerializeField]
    private Transform startPoint;
    [Tooltip("終了点"), SerializeField]
    private Transform endPoint;

    // 経過時間 
    private float timer;

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > interval)
        {
            timer = 0.0f;
            Instantiate(starPrefab, GetPoint(), Quaternion.identity, parent);
        }
    }

    // 生成位置を取得 
    private Vector3 GetPoint()
    {
        // startSpawnPoint.position をそのまま使うのは長いから一時保持 
        Vector3 startPos = startPoint.position;
        Vector3 endPos = endPoint.position;

        // 中心位置から乱数の位置に生成 
        float x = Random.Range(startPos.x, endPos.x);
        float y = Random.Range(startPos.y, endPos.y);
        float z = Random.Range(startPos.z, endPos.z);

        // 乱数で取得した位置を返す 
        return new Vector3(x, y, z);
    }
}


