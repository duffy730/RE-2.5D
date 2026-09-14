using UnityEngine;
using UnityEngine.Playables;

public class IntroCutscene : MonoBehaviour
{
    public PlayableDirector director;

    public PlayerController player;


    public GameObject hud;

    public GameObject gameplayCamera;
    public GameObject cutsceneCamera;

    void Start()
    {
        // trava player
        player.podeMover = false;

        // desativa camera gameplay

        // troca cameras
        gameplayCamera.SetActive(false);
        cutsceneCamera.SetActive(true);

        // esconde HUD
        hud.SetActive(false);

        // toca timeline
        director.Play();

        Invoke(nameof(FinalizarCutscene), (float)director.duration);
    }

    void FinalizarCutscene()
    {
        // ativa gameplay
        player.podeMover = true;

        // volta cameras
        cutsceneCamera.SetActive(false);
        gameplayCamera.SetActive(true);

        // reativa script camera

        // mostra HUD
        hud.SetActive(true);
    }
}