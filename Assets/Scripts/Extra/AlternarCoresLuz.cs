using System.Collections;
using UnityEngine;

public class AlternarCoresLuz : MonoBehaviour
{
    private Light minhaLuz;

    [Header("Configurações")]
    public float intervalo = 0.5f;
    public Color corA = Color.red;
    public Color corB = Color.blue;

    private bool usandoCorA = true;

    void Start()
    {
        minhaLuz = GetComponent<Light>();
        if (minhaLuz != null)
        {
            minhaLuz.color = corA;
            StartCoroutine(TrocarCores());
        }
    }

    IEnumerator TrocarCores()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalo);

            // Alterna entre as cores mudando o estado do booleano
            usandoCorA = !usandoCorA;
            minhaLuz.color = usandoCorA ? corA : corB;
        }
    }
}
