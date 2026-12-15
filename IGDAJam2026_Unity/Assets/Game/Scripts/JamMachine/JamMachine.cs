using UnityEngine;
using  System.Collections.Generic;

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
    [SerializeField] private JamMachineOverlay UpperOverlay ;
    [SerializeField] private JamMachineOverlay LowerOverlay ;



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
 
    private bool isBlending = false ; 
    private float pointerPosition = 0f ; 
    private float currentSpeed ;
    private bool isOverBlended = false ;
    
    [Space]
    [Header("Simmering Minigame Settings")]
    private float heatRate = 0.08f;
    private float freezeRate = 0.15f;
    private bool simmeringrStopped = false ; 
   

    private bool isSimmering = false ;
    private bool isBurnt = false ;
    private bool isJamDone = false ;
    private float currentTemperature ; 
    private float simmeringProgress = 0f ; 
    private float coolRate = 0.05f;

    private bool _dispensingJam;
    private float _lastDispenseTime = 0;

    [Header("Dispense Settings")]
    [SerializeField] private Transform dispensePosition;
    [SerializeField] private float dispenseJamRate;
    [SerializeField] private float dispenseDuration ;
    private float dispenseTimer = 0f ;
    
    private readonly List<IngredientData> jamIngredients = new List<IngredientData>();
    private Vector3 initialPosition;

    public bool IsEmpty => jamIngredients.Count == 0 ;
    public IngredientColour CurrentIngredientColour { get; private set; }
    public bool CurrentHasVolume { get; private set; }
    public bool CurrentHasSweetening { get; private set; }
    public bool CurrentHasSouring { get; private set; }
    
    // ======== Unity Messages ========

    private void Awake()
    {
        initialPosition = transform.position;
        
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
        DispensingTimer();
        UpdateTemperature();
        JamTemperatureControl();



    }

    //Jam ingredients 

    public void AddIngredient(IngredientData data){
        jamIngredients.Add(data);
        blender.SetFilled(true);
        DetermineCurrentColour();
        CreditManager.Instance.ConsumeCredits((int)data.Price);
    }

    private void DetermineCurrentColour()
    {
        CurrentIngredientColour = IngredientColour.None;
        CurrentHasVolume = false;
        CurrentHasSweetening = false;
        CurrentHasSouring = false;
        
        foreach (IngredientData ingredient in jamIngredients)
        {
            if (ingredient.Colour != IngredientColour.None)
            {
                CurrentIngredientColour = CurrentIngredientColour == IngredientColour.None ? ingredient.Colour : IngredientColour.Other;
            }

            if (ingredient.Type == IngredientType.Fruit)
            {
                CurrentHasVolume = true;
            }
            
            if (ingredient.Type == IngredientType.Sweetener)
            {
                CurrentHasSweetening = true;
            }
            
            if (ingredient.Type == IngredientType.SouringAgent)
            {
                CurrentHasSouring = true;
            }
        }
    }
    
    // ======== Blending Minigame ========

    // TODO: We need the core jam machine mini-games logic here

    
    //Minigames 

    //Blending mini game 
    private void StartBlendingIfOn(){
        if(blenderButton.IsOn && !isBlending){
            blender.SetCovered(true);
            StartBlending();

        }
    }

    private void BlendingUpdate()
    {


        if(isBlending){

            pointerPosition = pointerPosition + ( currentSpeed * Time.deltaTime);
            pointerPosition = Mathf.Clamp01(pointerPosition);

            blenderDisplay.SetProgress(pointerPosition);

            if(pointerPosition >= blendingOverPercentage){
                UpperOverlay.StartBlinking();
            }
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
        currentSpeed = baseSpeed ;
        foreach (IngredientData data in jamIngredients){
            Debug.Log($"Blending: {data.name}");
        }

    }

    private void StopBlending(){

        if (!isBlending){ return; }
        isBlending = false ; 
        if( pointerPosition >= blendingOverPercentage){
            isOverBlended = true ;
            UpperOverlay.StopBlinking();
        } else if(pointerPosition >= blendingDonePercentage){

        } else {

        }
        blenderButton.SetCovered(true);
        StartSimmering();


    }

    
    //Simmering mini game 

    private void PreSimmerTempControl(){
        
    }
    
    public void StartSimmering(){

        isSimmering = true ;
        currentTemperature = currentTemperature;
        simmeringProgress = 0f;
    }

    private void Simmering(){

        //UpdateTemperature();
        UpdateSimmeringProgress();

    }

    private void UpdateTemperature(){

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

        if((simmeringProgress >= simmeringDonePercentage && simmeringProgress <= simmeringOverPercentage )&& !heaterButton.IsOn){

            StopSimmering();

        } else if ( (simmeringProgress >= simmeringOverPercentage && !heaterButton.IsOn)&& !heaterButton.IsOn){

            isBurnt = true ;
            LowerOverlay.StopBlinking();
            StopSimmering();
        } else if( (simmeringProgress < simmeringDonePercentage && simmeringProgress > 0.1f)  &&  !heaterButton.IsOn){
            StopSimmering();
        }

        if( heaterButton.IsOn && freezerButton.IsOn){
            freezerButton.SetIsOn(false);
        }
       
        float speed = 1f/simmeringFullDuration;
        bool heatingTemp = (currentTemperature > coolPercentage );

        if( heaterButton.IsOn && heatingTemp ){
            simmeringProgress += speed * Time.deltaTime ;

        } else if ( freezerButton.IsOn && !heaterButton.IsOn){
            simmeringProgress -=speed * Time.deltaTime ;
        }

        if(simmeringProgress >= simmeringOverPercentage){
            LowerOverlay.StartBlinking();
        }

        simmeringProgress = Mathf.Clamp01(simmeringProgress);
        simmerDisplay.SetProgress(simmeringProgress);

    }

    
    private void StopSimmering()
    {
        isSimmering = false;
        isJamDone = true ; 

        Debug.Log("Simmering stopped");

       
    }

    private void JamTemperatureControl (){
       if(isSimmering || isBlending ){return;}

        if(_dispensingJam){
            currentTemperature = currentTemperature ;
            return ;
        }

        UpdateTemperature();

        if(!heaterButton.IsOn && !freezerButton.IsOn || heaterButton.IsOn && freezerButton.IsOn){ 
            currentTemperature -= coolRate *Time.deltaTime ;

        }

    }
    
    // ======== Dispensing ========

    private void LeverIsOnChanged()
    {
        _dispensingJam = lever.IsOn;
    }

    private void DispenseJam()
    {
        //StopSimmering();
        if (!_dispensingJam)
            return;
        
        if (Time.time - _lastDispenseTime < 1 / dispenseJamRate)
            return;

        
        // retrieve info
        bool isHot = currentTemperature > hotPercentage;
        bool isCompleted = CurrentHasVolume && CurrentHasSweetening && CurrentHasSouring;
        JamManager.Instance.SpawnJam(dispensePosition.position, isHot, isCompleted, isOverBlended, isBurnt, CurrentIngredientColour);
        _lastDispenseTime = Time.time;
    }

    private void DispensingTimer(){
        // if(jamIngredients.Count == 0){ 
        //     ResetMachine();
        //     return; 
        // }
        if(!isJamDone){ return; }
        if(!lever.IsOn){ return; }
        DispenseJam();
       
        
        dispenseTimer += Time.deltaTime ;
        if(dispenseTimer >= dispenseDuration ){
            
            lever.SetIsOn(false);
            dispenseTimer = 0f;
            ResetMachine();
        }

        
    }

    //Resting Jam Machine

    public void ResetMachine(){
        blender.SetCovered(false);

        isBlending = false ;
        pointerPosition = 0f ;
        blenderDisplay.SetProgress(0f);
        blenderButton.SetCovered(false);
        blenderButton.SetIsOn(false);

        isSimmering = false ;
        simmeringProgress = 0f ;
        currentTemperature = 0.5f;
        simmeringProgress = 0f ;
        simmerDisplay.SetProgress(0f);
        temperatureDisplay.SetValue(0.5f);
        

        isJamDone = false ; 
        jamIngredients.Clear();
        
        DetermineCurrentColour();
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
    }
}
