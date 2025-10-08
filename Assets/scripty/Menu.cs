using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

    [SerializeField]
    GameObject skakaciKoule;

    float cas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cas = 0;
        
    }

    // Update is called once per frame
    void Update()
    {
        cas += Time.deltaTime;
        if ( cas > 0.3f)
        {
            GameObject novy = GameObject.Instantiate(skakaciKoule, 
                new Vector3(Random.Range(-20,20), 9, Random.Range(-15,4)), 
                skakaciKoule.transform.rotation);
            cas = 0;
            GameObject.Destroy(novy, 1.0f);
        }
        
    }

    public void Zacni()
    {
        SceneManager.LoadScene(0);
        Debug.Log("START");
    }

    public void Konec()
    {
        Application.Quit();
        Debug.Log("Konec");
    }
}
