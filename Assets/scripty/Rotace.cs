using UnityEngine;

public class Rotace : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(new Vector3(30, 30, 30) * Time.deltaTime);
    }
}
