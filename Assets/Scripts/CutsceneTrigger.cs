using UnityEngine;
using UnityEngine.Playables;

public class CutsceneTrigger : MonoBehaviour
{
    private PlayableDirector director;
    [SerializeField] GameObject player;
    private PlayerMovement playerScript;

    void Awake()
    {
        director = GetComponent<PlayableDirector>();
        if (player != null)
        {
            playerScript = player.GetComponent<PlayerMovement>();
        }   
    }
    
    private void OnEnable()
    {
        if (director != null)
        {
            director.stopped += OnPlayableDirectorStopped;
        }
    }

    private void OnDisable()
    {
        if (director != null)
        {
            director.stopped -= OnPlayableDirectorStopped;
        }
    }

    // Update is called once per frame
    public void PlayCutscene()
    {
        if (player != null)
        {
            playerScript.canMove = false;
        }
        if (director != null)
        {
            director.Play();
            
        }
    }

    private void OnPlayableDirectorStopped(PlayableDirector stoppedDirector)
    {
        if (stoppedDirector == director)
        {
            if (player != null)
            {
                playerScript.canMove = true;
            } 
        }
    }
}
