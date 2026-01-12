using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // 


    public VNController topVNController;
    public VNController bottomVNController;
    public float startDelay = 1.75f;
    public float battleDelay = 1.75f;
    public float confettiDelay = 1.75f;
    
    
    
    public ConfettiLauncher confettiLauncher;
    public ConfettiLauncher confettiLauncher_1;


    void Start()
    {
        string myJson;

        myJson = @"{
        ""nodes"": 
            [
                {
                    ""id"": ""test_01"",
                    ""content"": ""Welcome to 2026 Pokémon Championships!"",
                    ""nextNodes"": [""test_02""]
                },
                {
                    ""id"": ""test_02"",
                    ""content"": ""This is the Final Battle! One Pokémon each!"",
                    ""nextNodes"": [""test_03""]
                },
                {
                    ""id"": ""test_03"",
                    ""content"": ""Winner becomes the 2026 World Champion!"",
                    ""nextNodes"": [""test_04""]
                },
                {
                    ""id"": ""test_04"",
                    ""content"": ""Trainers... Let the battle begin!"",
                    ""nextNodes"": []
                }
            ] 
        }";
        
        string battleJson;
        
        
        battleJson = @"{
            ""nodes"": [
                {
                    ""id"": ""test_01"",
                    ""content"": ""Let's introduce our finalists for the 2026 Pokémon Championship!"",
                    ""nextNodes"": [""test_02""]
                },
                {
                    ""id"": ""test_02"",
                    ""content"": ""On the left: NEMONA! Paldea's battle prodigy with relentless passion!"",
                    ""nextNodes"": [""test_03""]
                },
                {
                    ""id"": ""test_03"",
                    ""content"": ""On the right: FRANK! A strategic veteran known for flawless execution!"",
                    ""nextNodes"": [""test_04""]
                },
                {
                    ""id"": ""test_04"",
                    ""content"": ""TRAINERS... SEND OUT YOUR POKÉMON!"",
                    ""nextNodes"": [""test_05""]
                },
                {
                    ""id"": ""test_05"",
                    ""content"": ""OH! Frank leads with his powerful CHARIZARD!"",
                    ""nextNodes"": [""test_06""]
                },
                {
                    ""id"": ""test_06"",
                    ""content"": ""Nemona responds with her trusted partner LUCARIO!"",
                    ""nextNodes"": [""test_07""]
                }
            ]
        }";

        
        StartCoroutine(StartDialogueWithDelay(topVNController, myJson, startDelay));
        StartCoroutine(StartDialogueWithDelay(bottomVNController, battleJson, battleDelay));
        
        StartCoroutine(LaunchConfettiWithDelay(confettiDelay));
        
    }
    
    IEnumerator LaunchConfettiWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        confettiLauncher.Launch(37);
        confettiLauncher_1.Launch(37);
    }
    

    IEnumerator StartDialogueWithDelay(VNController vn, string json, float delay)
    {
        // Initial delay before showing dialogue UI
        yield return new WaitForSeconds(delay);
        
        // vn.gameObject.SetActive(true);
        vn.LoadJsonFromString(json);
        
        // Small delay before starting dialogue
        // yield return new WaitForSeconds(0.1f);
        
        vn.StartDialogue("test_01");
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
