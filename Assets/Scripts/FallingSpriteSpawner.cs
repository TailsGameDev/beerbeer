using UnityEngine;
using System.Collections.Generic;

public class FallingSpriteSpawner : MonoBehaviour
{
    
    
    public Sprite spriteToUse;
    public float spawnInterval = 1f;
    public float downwardSpeed = 5f;

    [SerializeField] private Transform[] spawnPoints; // Spawn positions for notes
    [SerializeField] private Transform[] targets;     // Target positions
    [SerializeField] private float checkRadius = 0.1f; // How close a note must be to a target

    [SerializeField] private Transform player;
    [SerializeField] private float playerCheckRadius = 0.7f;
    
    [SerializeField] private Transform bottomLimit;
    
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private TMPro.TextMeshProUGUI hitsText;
    [SerializeField] private TMPro.TextMeshProUGUI missText;
    [SerializeField] private TMPro.TextMeshProUGUI finalText;
    
    private bool hasStartedPlaying;
    private bool hasEndedPlaying;
    
    // Cache of spawned note GameObjects
    private List<GameObject> spawnedNotes = new List<GameObject>();
    private float nextSpawnTime = 0f;

    // In your Update method
    private int hits = 0;
    private int miss = 0;
    
    private void Update()
    {
        // if (Input.GetKeyDown(KeyCode.Z))
        // {
        //     hits += 200;
        // }
        
        if (!hasEndedPlaying)
        {
            if (hasStartedPlaying)
            {
                if ( ! audioSource.isPlaying)
                {
                    hasEndedPlaying = true;

                    if (hits >= 200)
                    {
                        finalText.text = "Congratulations. You scored: " + hits + "\nYou win!";
                    }
                    else
                    {
                        finalText.text = "Eeeeita. You scored: " + hits +"\nClose the game and open it to try again.";
                    }
                }
            }
            else
            {
                if (audioSource.isPlaying)
                {
                    hasStartedPlaying = true;
                }
                else
                {
                    return;
                }
            }
        }
        else
        {
            return;
        }
        
        
        
        if (Time.time >= nextSpawnTime)
        {
            SpawnFallingSprite();
            nextSpawnTime = Time.time + spawnInterval;
        }

        // Check if a note is near a target and if the player is near the target when the mouse button is pressed
        if (Input.GetMouseButtonDown(0))
        {
            bool hit = false;
            foreach (Transform target in targets)
            {
                // Check if player is near the target
                if (Vector2.Distance(player.position, target.position) <=
                    playerCheckRadius) // set playerCheckRadius as needed
                {
                    for (int i = spawnedNotes.Count - 1; i >= 0; i--)
                    {
                        GameObject note = spawnedNotes[i];
                        float dist = Vector2.Distance(note.transform.position, target.position);
                        if (dist <= checkRadius)
                        {
                            // Destroy the note and remove it from the list
                            Destroy(note);
                            spawnedNotes.RemoveAt(i);

                            // Score a hit and print it in hitsText
                            hits++;
                            hitsText.text = "Hits: " + hits;
                            hit = true;

                            break;
                        }
                    }
                }
            }

            if (!hit)
            {
                // Score a miss and print it in miss
                miss++;
                missText.text = "Miss: " + miss;
            }
        }

        // Remove notes below y = -7
        for (int i = spawnedNotes.Count - 1; i >= 0; i--)
        {
            GameObject note = spawnedNotes[i];
            if (note == null || note.transform.position.y < bottomLimit.position.y)
            {
                if (note != null) Destroy(note);
                spawnedNotes.RemoveAt(i);
                
                // Score a miss and print it in miss
                miss++;
                missText.text = "Miss: " + miss;
            }
        }
    }

    void SpawnFallingSprite()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("No spawn points set!");
            return;
        }

        Transform randomSpawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Vector2 spawnPosition = randomSpawn.position;

        GameObject obj = new GameObject("FallingSprite");
        obj.transform.position = spawnPosition;

        SpriteRenderer renderer = obj.AddComponent<SpriteRenderer>();
        renderer.sprite = spriteToUse;
        renderer.sortingLayerName = "Notes";

        var rb = obj.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        rb.linearVelocity = Vector2.down * downwardSpeed;

        // Cache the spawned note
        spawnedNotes.Add(obj);
    }

    public void OnRestartButtonPress()
    {
        // Reload current scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }
}