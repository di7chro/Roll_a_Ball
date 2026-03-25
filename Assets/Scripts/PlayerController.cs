using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class PlayerController : MonoBehaviour {
    public float speed;
    public int numOfPickUps = 10;
    private float jumpForce = 260.0f;
    private float ballOnFloor = 0.5f;
    private float endOfTheLine = -26.0f;

    public Text countText;
    public Text timerText;
    public Text winText;
    public Text winTimerText;

    public GameObject pickupEffect;
    private AudioSource myAudioSource;
    public AudioClip coin_Sound;
    public AudioClip jumpSound;

    private int count;
    private bool restart;

    void Start() {
        count = 0;
        restart = false;
        SetCountText();

        winText.text = "";
        winTimerText.text = "";
        timerText.text = "Start";
        myAudioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate() {
        if (timerText != null)
            timerText.text = "Tid: " + Time.timeSinceLevelLoad.ToString("00") + "s";
        float moveHorisontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveHorisontal, 0.0f, moveVertical);

        GetComponent<Rigidbody>().AddForce(movement * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.tag == "PickUp") {
            other.gameObject.SetActive(false);
            count++;
            SetCountText();
            AudioSource coinSound = GetComponent<AudioSource>();
            myAudioSource.PlayOneShot(coin_Sound);
            Instantiate(pickupEffect, transform.position, transform.rotation);
        }
    }

    void Update() {
        // Man vill hoppa
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded()) {
            Vector3 jump = new Vector3(0.0f, jumpForce, 0.0f);
            myAudioSource.PlayOneShot(jumpSound, 0.15F);
            GetComponent<Rigidbody>().AddForce(jump);
        }

        // Man har ramlat utanför spelbrädet
        if (GetComponent<Transform>().position.y <= endOfTheLine) {
            GetComponent<Transform>().position = new Vector3Int(0, 2, 0);
        }
        // Man vill sluta spela
        if (Input.GetKey("escape"))
            Application.Quit();

        // Man vill starta om spelet
        if (restart) {
            if (Input.GetKeyDown(KeyCode.R)) {
                SceneManager.LoadScene(0);
            }
        }
    }

    private bool isGrounded() {
        if (GetComponent<Transform>().position.y == ballOnFloor) {
            return true;
        }
        return false;
    }

    void SetCountText() {
        if (countText != null)
            countText.text = "Fångade: " + count.ToString();
        if (count >= numOfPickUps) {
            Destroy(timerText);
            Destroy(countText);
            winTimerText.text = "Din tid: " + Time.timeSinceLevelLoad.ToString("00") + " sek";
            winText.text = "Tryck 'R' för att köra igen, 'ESC' avslutar";
            restart = true;
        }
    }
}
