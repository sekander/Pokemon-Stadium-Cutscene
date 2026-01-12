using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.VisualScripting;

public class ConfettiLauncher : MonoBehaviour
{
    
    [Header("CONFETTI SETUP")]
    public Sprite[] yourConfettiImages; // <-- DRAG YOUR IMAGES HERE!
    
    [Header("LAUNCH")]
    public Vector2 shootDirection = Vector2.up;
    public float strength = 200f;
    public float angleSpread = 25f;
    
    [Header("PHYSICS")]
    public float gravity = 300f;
    public float rotationSpeed = 120f;
    
    private List<GameObject> allConfetti = new List<GameObject>();
    private List<Vector2> velocities = new List<Vector2>();
    private List<float> rotations = new List<float>();

    void Start(){
       //Randomize the list of confetti 
       for (int i = 0; i < allConfetti.Count; i++)
       {
            allConfetti[i] = allConfetti[Random.Range(0, allConfetti.Count)];
       }

    }

    void Update()
    {
        // Update physics for all confetti
        for (int i = allConfetti.Count - 1; i >= 0; i--)
        {
            GameObject confetti = allConfetti[i];
            
            // Apply gravity
            velocities[i] = new Vector2(
                velocities[i].x,
                velocities[i].y - gravity * Time.deltaTime
            );
            
            // Move
            RectTransform rt = confetti.GetComponent<RectTransform>();
            rt.anchoredPosition += velocities[i] * Time.deltaTime;
            
            // Rotate
            rt.Rotate(0, 0, rotations[i] * Time.deltaTime);
            
            // Remove if below screen
            if (rt.anchoredPosition.y < -Screen.height/2 - 100)
            {
                Destroy(confetti);
                allConfetti.RemoveAt(i);
                velocities.RemoveAt(i);
                rotations.RemoveAt(i);
            }
        }
    }
    
    // ONE LINE TO LAUNCH CONFETTI!
    public void Launch(int pieces = 25)
    {
        if (yourConfettiImages == null || yourConfettiImages.Length == 0)
        {
            Debug.Log("Add your confetti images first!");
            return;
        }
        
        for (int i = 0; i < pieces; i++)
        {
            // Create confetti piece
            GameObject confetti = new GameObject("ConfettiPiece");
            confetti.transform.SetParent(transform);
            
            // Add your image
            Image img = confetti.AddComponent<Image>();
            img.sprite = yourConfettiImages[Random.Range(0, yourConfettiImages.Length)];
            // img.color = Random.ColorHSV(0, 1, 0.7f, 1, 0.7f, 1);
            
            // Setup
            RectTransform rt = confetti.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(40, 40);
            rt.anchoredPosition = Vector2.zero;
            rt.rotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
            
            // Calculate launch direction with spread
            float angle = Random.Range(-angleSpread, angleSpread);
            Vector2 dir = Quaternion.Euler(0, 0, angle) * shootDirection.normalized;
            Vector2 velocity = dir * strength * Random.Range(0.7f, 1.3f);
            
            // Add some random horizontal motion
            velocity.x += Random.Range(-50f, 50f);
            
            // Store for updates
            allConfetti.Add(confetti);
            velocities.Add(velocity);
            rotations.Add(Random.Range(-rotationSpeed, rotationSpeed));
        }
    }
    
    // Clean up
    public void CleanUp()
    {
        foreach (GameObject confetti in allConfetti)
        {
            Destroy(confetti);
        }
        allConfetti.Clear();
        velocities.Clear();
        rotations.Clear();
    }

}
