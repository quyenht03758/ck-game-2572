using UnityEngine;

public class Collectable : MonoBehaviour
{
    public int scoreValue = 10;
    public float timeBonus = 5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "Player" || other.CompareTag("Player"))
        {
            var gcObj = GameObject.Find("Gameplay Controller");
            if (gcObj != null)
                gcObj.GetComponent<GameplayController>().AddScore(scoreValue);

            // Giam tuoi (tre lai) khi nhat luong
            var timerObj = GameObject.Find("Timer");
            if (timerObj != null)
            {
                var timer = timerObj.GetComponent<Timer>();
                if (timer != null) timer.ReduceAge(2f);
            }

            Destroy(gameObject);
        }
    }
}
