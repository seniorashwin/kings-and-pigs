using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorTransition : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private string targetScene;
    [SerializeField] private bool isDoorIn; // true = exit door, false = entry door

    Animator anim;
    bool activated;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Start()
    {
        if (isDoorIn) return;

        anim.SetTrigger("open");
        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) pc.LockForDoor(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated || !isDoorIn) return;
        if (!other.CompareTag("Player")) return;
        if (string.IsNullOrEmpty(targetScene)) return;

        PlayerController pc = other.GetComponent<PlayerController>();
        if (pc == null || pc.IsDead || pc.IsLocked) return;

        activated = true;
        pc.LockForDoor(true);
        anim.SetTrigger("open");
    }

    // ===== Animation Events =====

    // Call at END of opening_Door (DoorIn)
    public void OnDoorOpened()
    {
        if (isDoorIn && !string.IsNullOrEmpty(targetScene))
            SceneManager.LoadScene(targetScene);
    }

    // Call at END of closing_Door (DoorOut)
    public void OnDoorClosed()
    {
        if (isDoorIn) return;

        PlayerController pc = FindFirstObjectByType<PlayerController>();
        if (pc != null) pc.UnlockFromDoor();
    }
}
