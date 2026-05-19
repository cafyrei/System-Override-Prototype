using Unity.VisualScripting;
using UnityEngine;

public class BlockCollision : MonoBehaviour
{
    [SerializeField] private int health = 3;
    [SerializeField] private MeshRenderer rend;

    private Color originalColor;

    private void Start()
    {

        rend = GetComponent<MeshRenderer>();

        if(rend == null)
            Debug.LogWarning("No Renderer found on " + gameObject.name);

        originalColor = rend.material.color;
    }
    public void Hit()
    {
        StartCoroutine(Flash());
        
        health--;

        if (health <= 0 && gameObject.CompareTag("Breakable"))
            Destroy(gameObject);
            
        if (health <= 0 && gameObject.CompareTag("Core"))
            GetComponent<CoreScript>().DestroyCore();
    }

    private System.Collections.IEnumerator Flash()
    {
        rend.material.color = Color.white;

        yield return new WaitForSeconds(0.05f);

        rend.material.color = originalColor;
    }
}