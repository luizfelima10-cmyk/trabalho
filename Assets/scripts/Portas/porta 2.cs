using UnityEngine;

public class Porta : MonoBehaviour
{
    void Update()
    {
        if (chaves.chave == 2)
        {
            Destroy(gameObject);
            Debug.Log("porta abril");
        }




    }
}
