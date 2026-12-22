using UnityEngine;
using  System.Collections.Generic;
using MoonlightTools.AudioSystem;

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
    [SerializeField] private JamMachineOverlay UpperOverlay;
    [SerializeField] private JamMachineOverlay LowerOverlay;
    [SerializeField] private ParticleSystem dustEffect;
    [SerializeField] private ParticleSystem steamEffect;
    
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
    [Header("Blending Settings")] 
    [SerializeField] private float baseSpeed = 0.5f;
    
    [Space]
    [Header("Simmering Settings")]
    [SerializeField] private float heatRate = 0.15f;
    [SerializeField] private float freezeRate = 0.15f;
    [SerializeField] private float coolRate = 0.05f;
    
    [Header("Dispensing Settings")]
    [SerializeField] private Transform dispensePosition;
    [SerializeField] private float dispenseJamRate;
    [SerializeField] private float dispenseDuration ;
    
    // core
    private readonly List<IngredientData> jamIngredients = new List<IngredientData>();
    private Vector3 initialPosition;
    
    // blending
    private LoopingSoundPlayer blendingSoundPlayer;
    private bool isBlending = false; 
    private bool isUnderBlended = false;
    private bool isOverBlended = false;
    private float pointerPosition = 0f; 
    private float currentSpeed;
    
    // simmering
    private LoopingSoundPlayer simmeringSoundPlayer;
    private bool isSimmering = false;
    private bool isBurnt = false;
    private bool isJamDone = false;
    private float currentTemperature; 
    private float simmeringProgress = 0f; 
    
    // dispensing
    private LoopingSoundPlayer dispensingSoundPlayer;
    private bool _dispensingJam;
    private float _lastDispenseTime = 0;
    private float dispenseTimer = 0f ;
    
    public bool IsEmpty => jamIngredients.Count == 0 ;
    public IngredientColour CurrentIngredientColour { get; private set; }
    public bool CurrentHasVolume { get; private set; }
    public bool CurrentHasSweetening { get; private set; }
    public bool CurrentHasSouring { get; private set; }
    public bool CurrentCauseSickness { get; private set; }
    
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
            blenderButton.SetCovered(true);
        }

        if (lever != null)
        {
            lever.IsOnChanged += LeverIsOnChanged;
        }
        
        blendingSoundPlayer = AudioManager.Instance.GetLoopingSoundEffectPlayer(gameObject, 
            "sfx_blender_loop",
            "sfx_blender_start", 
            "sfx_blender_stop");
        simmeringSoundPlayer = AudioManager.Instance.GetLoopingSoundEffectPlayer(gameObject, 
            "sfx_heat_loop",
            "sfx_heat_on", 
            "sfx_heat_off");
        dispensingSoundPlayer = AudioManager.Instance.GetLoopingSoundEffectPlayer(gameObject, 
            "sfx_jam_pour_loop",
            "sfx_jam_pour_start", 
            "sfx_jam_pour_stop");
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
    }

    // ======== Drag Drop Messages ========
    
    protected override void OnStartDrag(Vector3 pressPosition)
    {
        base.OnStartDrag(pressPosition);
    }
    
    protected override void OnEndDrag(Vector3 releasePosition)
    {
        base.OnEndDrag(releasePosition);
        
        AudioManager.Instance.PlaySoundEffect("sfx_machine_putdown");
    }
    
    // ======== Jam ingredients ========

    public void AddIngredient(IngredientData data){
        jamIngredients.Add(data);
        blender.SetFilled(true);
        DetermineCurrentColour();
        blenderButton.SetCovered(false);    
        CreditManager.Instance.ConsumeCredits((int)data.Price);
    }

    private void DetermineCurrentColour()
    {
        CurrentIngredientColour = IngredientColour.None;
        CurrentHasVolume = false;
        CurrentHasSweetening = false;
        CurrentHasSouring = false;
        CurrentCauseSickness = false;
        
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

            if (ingredient.CauseSickness)
            {
                CurrentCauseSickness = true;
            }
        }
    }
    
    // ======== Blending Minigame ========

    // TODO: We need the core jam machine mini-games logic here

    
    //Minigames 

    //Blending mini game 
    private void StartBlendingIfOn(){
        if(jamIngredients.Count == 0 ){ return ; }
        if(blenderButton.IsOn && !isBlending){
            blender.SetCovered(true);
            StartBlending();
            blender.SetShaking(true);
            dustEffect.Play();
            blendingSoundPlayer.Play();
            AudioManager.Instance.PlaySoundEffect("sfx_blender_start");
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
        

    }

    private void StopBlending(){

        if (!isBlending){ return; }
        isBlending = false ; 
        if( pointerPosition >= blendingOverPercentage){
            isOverBlended = true;
            AudioManager.Instance.PlaySoundEffect("sfx_blend_bad");
            
        } else if(pointerPosition >= blendingDonePercentage){
            AudioManager.Instance.PlaySoundEffect("sfx_blend_good");
        } else
        {
            isUnderBlended = true;
            UpperOverlay.StartBlinking();
            AudioManager.Instance.PlaySoundEffect("sfx_blend_bad");
        }
        blenderButton.SetCovered(true);
        blender.SetShaking(false);
        dustEffect.Stop();
        blendingSoundPlayer.Stop();
        AudioManager.Instance.PlaySoundEffect("sfx_blender_stop");
        StartSimmering();
    }

    
    //Simmering mini game 

    private void PreSimmerTempControl(){
        
    }
    
    public void StartSimmering(){

        isSimmering = true ;
        simmeringProgress = 0f;
    }

    private void Simmering(){

    
        UpdateSimmeringProgress();

    }

    private void UpdateTemperature(){

        if(heaterButton.IsOn){
            currentTemperature += heatRate * Time.deltaTime ;
        }

        if(freezerButton.IsOn){
            currentTemperature -= freezeRate * Time.deltaTime;
        }

        if(!heaterButton.IsOn && !freezerButton.IsOn || heaterButton.IsOn && freezerButton.IsOn){ 
            if(_dispensingJam ){
                return;
            } else {
                currentTemperature -= coolRate *Time.deltaTime ;
            }
            

        }

        currentTemperature = Mathf.Clamp01(currentTemperature);
        temperatureDisplay.SetValue(currentTemperature);
    }

    private void UpdateSimmeringProgress(){
        if(!isSimmering){ return ; }

        if((simmeringProgress >= simmeringDonePercentage && simmeringProgress <= simmeringOverPercentage )&& !heaterButton.IsOn){

            StopSimmering();

        } else if ( (simmeringProgress >= simmeringOverPercentage && !heaterButton.IsOn)&& !heaterButton.IsOn){
            isBurnt = true ;
            StopSimmering();
        } else if( (simmeringProgress < simmeringDonePercentage && simmeringProgress > 0.1f)  &&  !heaterButton.IsOn){

            //StopSimmering();
        }

        if( heaterButton.IsOn && freezerButton.IsOn){
            freezerButton.SetIsOn(false);
        }
       
        float speed = 1f/simmeringFullDuration;
        bool simmeringTemp = currentTemperature >= hotPercentage;

        /*
        if( heaterButton.IsOn && simmeringTemp ){
            simmeringProgress += speed * Time.deltaTime ;

        } else if ( freezerButton.IsOn && !heaterButton.IsOn){
            simmeringProgress -=speed * Time.deltaTime ;
        }
        */
        if (simmeringTemp)
        {
            simmeringProgress += speed * Time.deltaTime;
            if (!steamEffect.isPlaying)
            {
                steamEffect.Play();
                simmeringSoundPlayer.Play();
            }
        }
        else
        {
            if (steamEffect.isPlaying)
            {
                steamEffect.Stop();
                simmeringSoundPlayer.Stop();
            }
        }

        if(simmeringProgress >= simmeringOverPercentage && isSimmering){
            LowerOverlay.StartBlinking();
        }

        simmeringProgress = Mathf.Clamp01(simmeringProgress);
        simmerDisplay.SetProgress(simmeringProgress);

    }

    
    private void StopSimmering()
    {
        isSimmering = false;
        isJamDone = true ; 
        steamEffect.Stop();
        simmeringSoundPlayer.Stop();
        Debug.Log("Simmering stopped");
       

       
    }

   
    
    // ======== Dispensing ========

    private void LeverIsOnChanged()
    {
        _dispensingJam = lever.IsOn;
    }

    private void DispenseJam()
    {
        if (!_dispensingJam)
            return;
        
        if (Time.time - _lastDispenseTime < 1 / dispenseJamRate)
            return;
        
        // retrieve info
        bool isHot = currentTemperature > coolPercentage;
        bool isCompleted = CurrentHasVolume && CurrentHasSweetening && CurrentHasSouring;
        JamManager.Instance.SpawnJam(dispensePosition.position, isHot, isCompleted, isOverBlended, isUnderBlended, isBurnt, CurrentCauseSickness, CurrentIngredientColour);
        _lastDispenseTime = Time.time;
    }

    private void DispensingTimer(){
        if(!isJamDone){ return; }
        if(!lever.IsOn){ return; }
        
        DispenseJam();
        if (!dispensingSoundPlayer.AudioSource.isPlaying)
        {
            dispensingSoundPlayer.Play();
        }
        
        dispenseTimer += Time.deltaTime ;
        if(dispenseTimer >= dispenseDuration ){
            
            lever.SetIsOn(false);
            dispenseTimer = 0f;
            dispensingSoundPlayer.Stop();
            ResetMachine();
        }

        
    }

    //Resting Jam Machine

    public void ResetMachine()
    {
        blender.SetCovered(false);
        blender.SetFilled(false);
        
        isBlending = false;
        isUnderBlended = false;
        isOverBlended = false;
        pointerPosition = 0f;
        blenderDisplay.SetProgress(0f);
        blenderButton.SetCovered(true);
        blenderButton.SetIsOn(false);
        blender.SetShaking(false);
        dustEffect.Stop();
        UpperOverlay.StopBlinking();
        
        isSimmering = false;
        isBurnt = false;
        isJamDone = false;
        simmeringProgress = 0f;
        currentTemperature = 0f;
        simmeringProgress = 0f;
        simmerDisplay.SetProgress(0f);
        temperatureDisplay.SetValue(0.5f);
        steamEffect.Stop();
        LowerOverlay.StopBlinking();

  
        isJamDone = false; 
        jamIngredients.Clear();
        
        DetermineCurrentColour();
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
    }
}
