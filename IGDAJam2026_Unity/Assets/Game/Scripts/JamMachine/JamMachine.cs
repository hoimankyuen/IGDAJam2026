using UnityEngine;

public class JamMachine : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private JamMachineBlender blender;
    [SerializeField] private JamMachineButton blenderButton;
    [SerializeField] private JamMachineButton heaterButton;
    [SerializeField] private JamMachineButton freezerButton;
    [SerializeField] private JamMachineButton lever;
    [SerializeField] private JamMachineProgressDisplay blenderDisplay;
    [SerializeField] private JamMachineProgressDisplay simmerDisplay;
    [SerializeField] private JamMachineTemperatureDisplay temperatureDisplay;

    [Header("Settings")] 
    [SerializeField] private float blendingFullDuration;
    [SerializeField] private float blendingDonePercentage;
    [SerializeField] private float blendingOverPercentage;

    [Space]
    [SerializeField] private float simmeringFullDuration;
    [SerializeField] private float simmeringDonePercentage;
    [SerializeField] private float simmeringOverPercentage;

    [Space]
    [SerializeField] private float hotPercentage;
    [SerializeField] private float coolPercentage;

    [Space]
    [Header("Blending Minigame Settings")] 
    [SerializeField] private float baseSpeed = 0.5f;
    [SerializeField] private float speedIncreasePerBounce = 0.5f ;
    [SerializeField] private float maxSpeed = 2.0f ;

    private bool isBlending = false ; 
    private float pointerPostion = 0f ; 
    private int direction = 1; 
    private float currentSpeed ;

    
    // ======== Unity Messages ========

    private void Awake()
    {
        blenderDisplay.SetPercentages(blendingDonePercentage, blendingOverPercentage);
        blenderDisplay.SetProgress(0f);
        
        simmerDisplay.SetPercentages(simmeringDonePercentage, simmeringOverPercentage);
        simmerDisplay.SetProgress(0f);
        
        temperatureDisplay.SetPercentages(hotPercentage, coolPercentage);
        temperatureDisplay.SetValue(0f);
    }
    
    // ======== Functionalities ========

    // TODO: We need the core jam machine mini-games logic here

    // Blending mini game 
    private void Start(){
        blenderButton.IsOnChanged += StartBlendingIfOn;
    }

    private void StartBlendingIfOn(){
        if(blenderButton.IsOn && !isBlending){
            StartBlending();
        }
    }


    private void StartBlending(){
        isBlending = true ;
        pointerPostion = 0f; 
        direction = 1 ;
        currentSpeed = baseSpeed ;
    }

    private void Update(){

        if(!isBlending){return;}

        pointerPostion = pointerPostion + (direction * currentSpeed * Time.deltaTime);

        if(pointerPostion >= 1f){
            pointerPostion = 1f;
            direction = -1 ;
            IncreaseDiffculty();
        } else if (pointerPostion <=0f){
            pointerPostion = 0f ;
            direction = 1 ;
            IncreaseDiffculty();
        }

        blenderDisplay.SetProgress(pointerPostion);

        if(!blenderButton.IsOn){
           StopBledning();
        }
    }

    private void StopBledning(){
        isBlending = false ; 
        if( pointerPostion >= blendingDonePercentage && pointerPostion <= blendingOverPercentage){
            //Debug.Log("perfect blend");
        } else {
            //Debug.Log("bad blend jam quality affected...");
        }
    }

    private void IncreaseDiffculty(){
        currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerBounce , maxSpeed);
    }



}
