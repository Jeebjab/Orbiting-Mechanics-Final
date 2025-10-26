using UnityEngine;
using UnityEngine.SceneManagement; 

public class Enemy : MonoBehaviour
{

    private Transform moveTarget;

  
    public float moveSpeed = 5.0f;


    public int scoreValue = 1;

   
    public void SetTarget(Transform target)
    {
        moveTarget = target;
    }

    // Update is called once per frame
    void Update()
    {
  
        if (moveTarget == null)
        {
            return;
        }


        float step = moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, moveTarget.position, step);


        if (Vector3.Distance(transform.position, moveTarget.position) < 0.01f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
    
            if (scoreValue > 0)
            {
               
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(scoreValue);
                }
         
                Destroy(gameObject);
            }
            else 
            {
                SceneManager.LoadScene("Game Over");
            }
        }
    }
}