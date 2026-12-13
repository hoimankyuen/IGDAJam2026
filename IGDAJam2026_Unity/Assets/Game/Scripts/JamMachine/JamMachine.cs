using UnityEngine;

public class JamMachine : DraggableObject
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
    private float pointerPosition = 0f ; 
    private int direction = 1; 
    private float currentSpeed ;
   

    [Space]
    [Header("Simmering Minigame Settings")]
    private float heatRate = 0.2f;
    private float freezeRate = 0.5f;
    private float coolRate = 0.05f;

    private bool isSimmering = false ;
    private float currentTemperature = 0.5f ; 
    private float simmeringProgress = 0f ; 

    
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
    
    protected override void Start()
    {
        base.Start();

        if (blenderButton != null)
        {
            blenderButton.IsOnChanged += StartBlendingIfOn;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (blenderButton != null)
        {
            blenderButton.IsOnChanged -= StartBlendingIfOn;
        }
    }
    
    protected override void Update()
    {
        base.Update();

        BlendingUpdate();
    }
    
    // ======== Functionalities ========

    // TODO: We need the core jam machine mini-games logic here

    
    //Minigames 

    private void Start(){
        blenderButton.IsOnChanged += StartBlendingIfOn;

    }


    private void Update(){

        if(isBlending){
            pointerPosition = pointerPosition + (direction * currentSpeed * Time.deltaTime);

            if(pointerPosition >= 1f){
                pointerPosition = 1f;
                direction = -1 ;
                IncreaseDifficulty();
            } else if (pointerPosition <=0f){
                pointerPosition = 0f ;
                direction = 1 ;
                IncreaseDifficulty();
            }

            blenderDisplay.SetProgress(pointerPosition);
            if(!blenderButton.IsOn){
                StopBledning();
            }
       
        }
       
        if(isSimmering){
            Simmering();
        }
    }

    //Blending mini game 
    private void StartBlendingIfOn(){
        if(blenderButton.IsOn && !isBlending){
            StartBlending();
        }
    }

    private void BlendingUpdate()
    {
        if(!isBlending)
            return;

        pointerPosition += (direction * currentSpeed * Time.deltaTime);

        if(pointerPosition >= 1f){
            pointerPosition = 1f;
            direction = -1 ;
            IncreaseDifficulty();
        } else if (pointerPosition <=0f){
            pointerPosition = 0f ;
            direction = 1 ;
            IncreaseDifficulty();
        }

        blenderDisplay.SetProgress(pointerPosition);

        if(!blenderButton.IsOn){
            StopBlending();
        }
    }

    private void StartBlending(){
        isBlending = true ;
        pointerPosition = 0f; 
        direction = 1 ;
        currentSpeed = baseSpeed ;
    }

    private void StopBlending(){
         if (!isBlending){ return; }
        isBlending = false ; 
        if( pointerPosition >= blendingDonePercentage && pointerPosition <= blendingOverPercentage){
            blenderButton.SetCovered(true);
            StartSimmering();
        } else {
           // Jam not edible 
        }
    }

    private void IncreaseDifficulty(){
        currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerBounce , maxSpeed);
    }

    //Simmering mini game 
    
    public void StartSimmering(){
        isSimmering = true ;
        currentTemperature = 0.5f;
        simmeringProgress = 0f;
    }

    private void Simmering(){
        UpdateTemperature();
        UpdateSimmeringProgress();
        CheckLever();
    }

    private void UpdateTemperature(){
        currentTemperature -= coolRate * Time.deltaTime ;

        if(heaterButton.IsOn){
            currentTemperature += heatRate * Time.deltaTime ;
        }

        if(freezerButton.IsOn){
            currentTemperature -= freezeRate * Time.deltaTime;
        }

        currentTemperature = Mathf.Clamp01(currentTemperature);
        temperatureDisplay.SetValue(currentTemperature);
    }

    private void UpdateSimmeringProgress(){
        bool isTempOptimal =(currentTemperature >= coolPercentage && currentTemperature <= hotPercentage);
        float speed = 1f/simmeringFullDuration;

        if(isTempOptimal){
            simmeringProgress += speed * Time.deltaTime;
        } else {
            simmeringProgress -= (speed * 0.5f) * Time.deltaTime;
        }
        simmeringProgress = Mathf.Clamp01(simmeringProgress);
        simmerDisplay.SetProgress(simmeringProgress);

    }

    private void CheckLever(){
        if(lever.IsOn){
            bool isJamEdible = ( simmeringProgress >= simmeringDonePercentage && simmeringProgress <= simmeringOverPercentage);

            if(isJamEdible){
                StopSimmering(true);
            
            } else{
                StopSimmering(false);
            }
        }
    }

    private void StopSimmering(bool perfectSimmer){
        isSimmering = false ;
        lever.SetIsOn(false);

        if(perfectSimmer){
            // TO DO: Handle edible jam 
        } else {
            // TO DO: Handle inedible jam 
        }
    }

}
