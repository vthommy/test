using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Hrac : MonoBehaviour
{
    
    Rigidbody teleso;
    float pohybX;
    float pohybY;
    bool muzuSkocit;

    AudioSource prehravac;

    [SerializeField]
    int rychlost;

    [SerializeField]
    GameObject kamera;
    Vector3 posun;

    [SerializeField]
    int vyskaSkoku;

    public int skore;

    [SerializeField]
    TMP_Text skoreText;
    int maxSkore;

    [SerializeField]
    TMP_Text Konec;

    [SerializeField]
    AudioClip skok;
    [SerializeField]
    AudioClip bod;


    



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        muzuSkocit = false;
        skore = 0;
        teleso = GetComponent<Rigidbody>(); //pripojeny na teleso player input
        posun = kamera.transform.position - this.transform.position;
        maxSkore = GameObject.FindGameObjectsWithTag("bod").Length;
        Konec.gameObject.SetActive(false);
        prehravac = GetComponent<AudioSource>();
    }

    void OnPohyb(InputValue hodnotaPohybu)
    {
        Vector2 ziskanyPohyb = hodnotaPohybu.Get<Vector2>();
        this.pohybX = ziskanyPohyb.x;
        this.pohybY = ziskanyPohyb.y;
       
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 smer = new Vector3(pohybX, 0.0f, pohybY); //pohyb ve 3D svete

        Debug.Log("X: " + pohybX + "\nY: " + pohybY); 
        
        teleso.AddForce(smer*rychlost); //rychlost pohybu
    }

    private void LateUpdate()
    {
        kamera.transform.position = this.transform.position + posun;
    }

    void OnSkok()
    {
        if (muzuSkocit)
        {
            Vector3 smerNahoru = new Vector3(0.0f, 1.0f, 0.0f);
            teleso.AddForce(smerNahoru * vyskaSkoku);//vyska skoku
            muzuSkocit = false;
            prehravac.PlayOneShot(skok);
        }
        

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "podlaha")
        {
            muzuSkocit = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "bod")
        {
            Debug.Log("Protnuto");
            //other.gameObject.SetActive(false);
            GameObject.Destroy(other.gameObject);
            skore++;
            skoreText.text = "Skore: " + skore;
            prehravac.PlayOneShot(bod);
            if (skore >= maxSkore)
            {
                Konec.gameObject.SetActive(true);
                //Time.timeScale = 0.0f; jakoby "zastavi" hru.
            }
        
        }
    }



    
}
