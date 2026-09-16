using System.Collections;
using UnityEngine;

public class ObjAparecerDesaparecer : MonoBehaviour
{
    // Tempo em segundos que a luz fica ligada e desligada
    public float intervalo = 0.5f;

    // Guarda o componente de Luz
    private Light minhaLuz;

    void Start()
    {
        // Pega automaticamente o componente Light do objeto
        minhaLuz = GetComponent<Light>();

        if (minhaLuz != null)
        {
            // Inicia o ciclo de piscar
            StartCoroutine(AlternarLuz());
        }
        else
        {
            Debug.LogError("Nenhum componente 'Light' foi encontrado neste GameObject!");
        }
    }

    IEnumerator AlternarLuz()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalo);

            // Inverte o estado da luz (se está ligada, desliga; se está desligada, liga)
            minhaLuz.enabled = !minhaLuz.enabled;
        }
    }
}