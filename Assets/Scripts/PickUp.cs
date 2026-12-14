using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] GameObject EffectPrefab;
    // 当たり判定 
    private void OnTriggerEnter(Collider other)
    {
        // "Player"タグが付いてるオブジェクトが当たった 
        if (other.CompareTag("Player"))
        {
            // 取得数を加算 
            StarCounter.Instance.GetStar();

            // 星が取得出来た事をプレイヤーに教える 
            PlayerController P = other.GetComponent<PlayerController>();
            if (P != null)
            {
                P.GetStar();
            }

            // 取得エフェクトを再生 
            if (EffectPrefab != null)
            {
                Instantiate(EffectPrefab, transform.position, Quaternion.identity);
            }
            // 自分自身(星)を消す 
            Destroy(transform.parent.gameObject);
        }
    }
}
