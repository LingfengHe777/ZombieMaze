using UnityEngine;
using UnityEngine.Playables;

public class Main : MonoBehaviour
{
    public PlayableDirector director;
    public GameObject zombie;
    public Transform zombiePos;

    private static bool isPlayed = false;

    void Start()
    {
        print(Application.persistentDataPath);
        director.playOnAwake = false;
        
        if (!isPlayed)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            isPlayed = true;
            director.stopped += (v) =>
            {
                UIManager.Instance.ShowPanel<BeginPanel>();
                Cursor.lockState = CursorLockMode.Confined;
                Cursor.visible = true;
            };

            director.Play();
        }
        else
        {
            UIManager.Instance.ShowPanel<BeginPanel>();
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            zombie.transform.position = zombiePos.position;
            zombie.transform.rotation = zombiePos.rotation;
            zombie.GetComponent<Animator>().SetTrigger("loop");
        }
    }
}
