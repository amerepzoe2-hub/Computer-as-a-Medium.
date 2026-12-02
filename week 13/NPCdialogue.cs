using UnityEngine;
using TMPro;

public class NPCdialogue : MonoBehaviour
{
    public GameObject uiTextObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (uiTextObject != null)
        {
            uiTextObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            uiTextObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            uiTextObject.SetActive(false);
        }
    }
}
