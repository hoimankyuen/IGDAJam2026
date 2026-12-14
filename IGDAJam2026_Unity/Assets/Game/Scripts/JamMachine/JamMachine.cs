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
    [SerializeField] private JamMachineOverlay upperOverlay;
    [SerializeField] private JamMachineOverlay lowerOverlay;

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
    
    [Space]
    [Header("Simmering Minigame Settings")]
    private float heatRate = 0.2f;
    private float freezeRate = 0.5f;
    private float coolRate = 0.05f;

    private bool isSimmering = false ;
    private float currentTemperature = 0.5f ; 
    private float simmeringProgress = 0f ; 

    private bool _dispensingJam;
    private float _lastDespenseTime = 0;

    [Header("Dispense Settings")]
    [SerializeField] private Transform dispensePosition;
    [SerializeField] private float dispenseJamRate;

    private bool isBlending = false ; 
    private float pointerPosition = 0f ; 
    private int direction = 1; 
    private float currentSpeed ;

    private bool _isJamEdible;
    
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

        if (lever != null)
        {
            lever.IsOnChanged += LeverIsOnChanged;
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        if (blenderButton != null)
        {
            blenderButton.IsOnChanged -= StartBlendingIfOn;
        }
        
        if (lever != null)
        {
            lever.IsOnChanged -= LeverIsOnChanged;
        }
    }
    
    protected override void Update()
    {
        base.Update();

        BlendingUpdate();
        DispenseJam();
    }
    
    // ======== Blending Minigame ========

    // TODO: We need the core jam machine mini-games logic here

    
    //Minigames 
    //Blending mini game 
    private void StartBlendingIfOn(){
        if(blenderButton.IsOn && !isBlending){
            StartBlending();
        }
    }

    private void BlendingUpdate()
    {
        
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
                StopBlending();
            }
       
        }
       
        if(isSimmering){
            Simmering();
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
            upperOverlay.StartBlinking();
            _isJamEdible = false;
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
        
        if (simmeringProgress > simmeringOverPercentage)
        {
            lowerOverlay.StartBlinking();
        }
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
            StopSimmering(isJamEdible);
        }
    }

    private void StopSimmering(bool perfectSimmer)
    {
        isSimmering = false;
        lever.SetIsOn(false);

        if (perfectSimmer)
        {
            // TO DO: Handle edible jam 
        }
        else
        {
            _isJamEdible = false;
            // TO DO: Handle inedible jam 
        }
    }
    
    private void ResetBlending()
    {
        blender.SetCovered(false);
        blenderButton.SetCovered(false);
        upperOverlay.StopBlinking();
        lowerOverlay.StopBlinking();
        _isJamEdible = true;
    }
    
    // ======== Dispensing ========

    private void LeverIsOnChanged()
    {
        _dispensingJam = lever.IsOn;
        
        // need to move this to when stop dispensing
        if (!lever.IsOn)
        {
            ResetBlending();
        }
    }

    private void DispenseJam()
    {
        if (!_dispensingJam)
            return;
        
        if (Time.time - _lastDespenseTime < 1 / dispenseJamRate)
            return;
        
        JamManager.Instance.SpawnJam(dispensePosition.position);
        _lastDespenseTime = Time.time;
    }
}
