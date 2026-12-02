using UnityEngine;

public class FinishLine : MonoBehaviour
{
    private bool crossed = false;
    private bool hasObject = false;
    private bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.tag);
        if (finished)
            return;

        if (other.CompareTag("Player"))
        {
            crossed = true;
        }

        if (other.CompareTag("Grabbable"))
        {
            hasObject = true;
        }

        if(crossed && hasObject){
            finished = true;
            Debug.Log("¡HAS GANADO!");
            Time.timeScale = 0f;
        }
        else
        {   
            Debug.Log("Donde esta mi caja...");
        }
    }
}