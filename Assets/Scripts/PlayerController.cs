using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    public float rotationAmount = 90f;
    public GameManager gameManager;
    private float targetXRotation = 0f;

    public float boostAmount = 3f;
    public float slowAmount = 3f;

    public Collider playerCollider;

    private float ghostDuration = 3f;

     private void Start()
    {
        targetXRotation = transform.eulerAngles.x;

    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            targetXRotation += rotationAmount;

            transform.DORotate(new Vector3(targetXRotation, 0f, 0f), 0.25f) .SetEase(Ease.OutQuad);
        }
    }



    void OnTriggerEnter(Collider other)
    {
            if (other.CompareTag("Door"))
            {
                bool playerVertical = Mathf.Abs((int)transform.eulerAngles.x % 180) == 0;
                bool doorVertical = Mathf.Abs((int)other.transform.eulerAngles.x % 180) == 0;

                if (playerVertical == doorVertical)
                {
                    GameManager.Instance.AddScore(1);
                }
                else
                {
                    Time.timeScale = 0f; 
                    
                }
            return;
        }


            if (other.CompareTag("GameOverPoint"))
        {

            Time.timeScale = 0f;
        }
        else if (other.CompareTag("ScorePoint"))
        {

            GameManager.Instance.AddScore(1);
        }

        if (other.CompareTag("SpeedBoost"))
        {
            GameManager.Instance.IncreaseSpeed(boostAmount);
            Destroy(other.gameObject);
            GameManager.Instance.TemporarySpeedBoost(2f, 3f);
            GameManager.Instance.ShowPowerText("Speed Boost!",Color.green, 3f);
        }

        if (other.CompareTag("SpeedDown"))
        {
            GameManager.Instance.DecreaseSpeed(slowAmount);
            Destroy(other.gameObject);
            GameManager.Instance.TemporarySpeedDown(2f, 3f);
            GameManager.Instance.ShowPowerText("Speed Down!",Color.red, 3f);

        }

        if (other.CompareTag("Invisible"))
        {
            Destroy(other.gameObject);
            StartCoroutine(GhostMode());
            GameManager.Instance.ShowPowerText("Ghost Mode!",Color.cyan, 3f);

        }
        
     }

    private IEnumerator GhostMode()
    {
        gameObject.layer = LayerMask.NameToLayer("PlayerGhost");

        yield return new WaitForSeconds(ghostDuration);

        gameObject.layer = LayerMask.NameToLayer("PlayerNormal");
    }


}

