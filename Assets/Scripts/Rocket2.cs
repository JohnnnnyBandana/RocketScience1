using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Rocket2 : MonoBehaviour
{
    [SerializeField] float boostPower = 1000f; 
    [SerializeField] float rotationSpeed = 300f;
    Rigidbody rb;
    GameManager gm;
    bool inTransition;
    [SerializeField] AudioClip successAudio, deathAudio;
    AudioSource audioSource;
    [SerializeField] ParticleSystem engineVFX, victoryVFX, deathVFX;
    public float timer;
    public Text timerText;
    public int coin;
    public Text coinText;
    public float oil, startOil = 100f;
    public Text oilText;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gm = FindObjectOfType<GameManager>();
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = 0;
        StartCoroutine(Timer());
        oil = startOil;
        oilText.text = oil.ToString("F1");
    }

    void Thrust()
    {
            if (Input.GetKey(KeyCode.Space))
            {
                if (oil > 0)
                {
                    rb.AddRelativeForce(Vector3.up * boostPower * Time.deltaTime);
                    audioSource.volume = 0.1f;
                    if (!engineVFX.isPlaying) engineVFX.Play();
                    oil -= 0.01f;
                    oilText.text = oil.ToString("F1");
                }
            }
            else
            {
                audioSource.volume = 0;
                engineVFX.Stop();
            }
    }
    void Rotate()
    {
        float deltaZ = -Input.GetAxis("Horizontal") * rotationSpeed * Time.deltaTime;
        if (deltaZ != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(new Vector3(0, 0, deltaZ));
            rb.freezeRotation = false;
        }
    }
    void Update()
    {
        if (!inTransition)
        {
            Thrust();
            Rotate();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (inTransition) return;
           
        switch(collision.gameObject.tag)
        {
            case "finish":
                Transition();
                break;
            case "friendly":
                break;
            case "Coin":
                AddCoin();
                Destroy(collision.gameObject);
                break;
            case "oil":
                AddOil();
                Destroy(collision.gameObject);
                break;
            default:
                Die();
                break;

        }
    }
    public void Transition()
    {
        inTransition = true;
        StartCoroutine(gm.LoadNextLevel());
        audioSource.volume = 0;
        AudioSource.PlayClipAtPoint(successAudio, Camera.main.transform.position, 0.1f);
        victoryVFX.Play();
    }
    public void Die()
    {
        inTransition = true;
        StartCoroutine(gm.ReloadLevel());
        audioSource.volume = 0;
        AudioSource.PlayClipAtPoint(deathAudio, Camera.main.transform.position, 0.1f);
        deathVFX.Play();
    }
    public void AddCoin()
    {
        coin++;
        coinText.text = coin.ToString();
    }
    public void AddOil()
    {
        oil += Random.Range(5f, 20f);
        if(oil > startOil) oil = startOil;
        oilText.text = coin.ToString("F1");
    }
    public IEnumerator Timer()
    {
        while (timer > 0)
        {
            timer--;
            timerText.text = timer.ToString();
            yield return new WaitForSeconds(1f);
        }
        if (timer <= 0)
        {
            Die();
        }
    }
}
