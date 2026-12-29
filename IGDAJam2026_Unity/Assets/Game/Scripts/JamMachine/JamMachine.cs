using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using MoonlightTools.AudioSystem;
using Unity.VisualScripting;

public class JamMachine : DraggableObject
{
    [Header("Components")]
    [SerializeField] private JamMachineBlender blender;
    [SerializeField] private JamMachineButton blenderButton;
    [SerializeField] private JamMachineButton heaterButton;
    [SerializeField] private JamMachineButton freezerButton;
    [SerializeField] private JamMachineLever lever;
    [SerializeField] private JamMachineProgressDisplay blenderDisplay;
    [SerializeField] private JamMachineProgressDisplay simmerDisplay;
    [SerializeField] private JamMachineTemperatureDisplay temperatureDisplay;
    [SerializeField] private JamMachineOverlay UpperOverlay;
    [SerializeField] private JamMachineOverlay LowerOverlay;
    [SerializeField] private ParticleSystem dustEffect;
    [SerializeField] private ParticleSystem steamEffect;
    [SerializeField] private GameObject popupPrefab;
    
    [Header("Blending Settings")]
    [SerializeField] private float blendingFullDuration;
    [SerializeField] private float blendingDonePercentage;
    [SerializeField] private float blendingOverPercentage;

    [Header("Simmering Settings")]
    [SerializeField] private float simmeringFullDuration;
    [SerializeField] private float simmeringDonePercentage;
    [SerializeField] private float simmeringOverPercentage;

    [Space]
    [SerializeField] private float hotPercentage;
    [SerializeField] private float coolPercentage;
    [SerializeField] private float heatRate;
    [SerializeField] private float freezeRate;
    [SerializeField] private float coolRate;
    
    [Header("Dispensing Settings")]
    [SerializeField] private Transform dispensePosition;
    [SerializeField] private float dispenseJamRate;
    [SerializeField] private float dispenseDuration ;
    
    // core
    private readonly List<IngredientData> jamIngredients = new List<IngredientData>();
    private Vector3 initialPosition;
    
    // blending
    private LoopingSoundPlayer blendingSoundPlayer;
    private bool isBlending; 
    private float pointerPosition; 
    private bool isNicelyBlended;
    private bool isOverBlended;
    
    // simmering
    private LoopingSoundPlayer simmeringSoundPlayer;
    private bool isSimmering;
    private float currentTemperature; 
    private float simmeringProgress; 
    private bool isBurnt;
    
    // dispensing
    private LoopingSoundPlayer dispensingSoundPlayer;
    private bool isDispensing;
    private float dispenseTimer;
    private float lastJamDropletDispenseTime;
    
    public bool IsEmpty => jamIngredients.Count == 0;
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
            blenderButton.IsOnChanged += OnBlenderButtonIsOnChanged;
            blenderButton.SetCovered(true);
        }

        if (lever != null)
        {
            lever.IsPulledChanged += OnLeverIsPulledChanged;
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
            blenderButton.IsOnChanged -= OnBlenderButtonIsOnChanged;
        }
        
        if (lever != null)
        {
            lever.IsPulledChanged -= OnLeverIsPulledChanged;
        }
    }
    
    protected override void Update()
    {
        base.Update();

        BlendingUpdate();
        SimmeringUpdate();
        TemperatureUpdate();
        DispensingUpdate();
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
    
    // ======== Resetting ========

    public void ResetMachineForDay()
    {
        jamIngredients.Clear();
        
        isBlending = false;
        pointerPosition = 0f;
        isNicelyBlended = false;
        isOverBlended = false;
        
        blender.SetToDefault();
        blenderDisplay.SetProgress(0f);
        blenderButton.SetToDefault();
        dustEffect.Stop();
        UpperOverlay.StopBlinking();
        
        isSimmering = false;
        // currentTemperature = 0f; // do not reset temperature here
        simmeringProgress = 0f;
        isBurnt = false;
        
        simmerDisplay.SetProgress(0f);
        heaterButton.SetToDefault();
        freezerButton.SetToDefault();
        steamEffect.Stop();
        LowerOverlay.StopBlinking();

        isDispensing = false;
        dispenseTimer = 0f;
        lastJamDropletDispenseTime = 0f;
        
        lever.SetToDefault();
        
        DetermineIngredientConditions();
    }

    private void ResetMachineWithinDay()
    {
        ResetMachineForDay();       
        
        currentTemperature = 0f;
        temperatureDisplay.SetValue(0);
    }

    public void ResetPosition()
    {
        transform.position = initialPosition;
    }
    
    // ======== Jam ingredients ========

    public void AddIngredient(IngredientData data)
    {
        jamIngredients.Add(data);
        blender.SetFilled(true);
        DetermineIngredientConditions();
        blenderButton.SetCovered(false);    
        CreditManager.Instance.ConsumeCredits((int)data.Price);
        
        CreditPopup popup = Instantiate(popupPrefab, popupPrefab.transform.parent).GetComponent<CreditPopup>();
        popup.SetupAndPlay(popupPrefab.transform.position, (int)data.Price * -1, 0);
    }

    private void DetermineIngredientConditions()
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
                CurrentIngredientColour = CurrentIngredientColour == IngredientColour.None || CurrentIngredientColour == ingredient.Colour ? ingredient.Colour : IngredientColour.Other;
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
        
        blender.SetColour(CurrentIngredientColour);
    }
    
    // ======== Blending Mini Game ========
    
    private void OnBlenderButtonIsOnChanged()
    {
        if (jamIngredients.Count == 0)
            return;
        
        if (blenderButton.IsOn)
        {
            StartBlending();
        }
        else
        {
            StopBlending();
        }
    }
    
    private void StartBlending()
    {
        isBlending = true;
        pointerPosition = 0f; 
        
        blender.SetCovered(true);
        blender.SetShaking(true);
        dustEffect.Play();
        blendingSoundPlayer.Play();
        AudioManager.Instance.PlaySoundEffect("sfx_blender_start");
    }
    
    private void BlendingUpdate()
    {
        if (!isBlending)
            return;
        
        pointerPosition += 1f / blendingFullDuration * Time.deltaTime;
        pointerPosition = Mathf.Clamp01(pointerPosition);

        blenderDisplay.SetProgress(pointerPosition);

        if (pointerPosition >= blendingDonePercentage)
        {
            isNicelyBlended = true;
        }
        if (pointerPosition >= blendingOverPercentage)
        {
            isOverBlended = true;
            UpperOverlay.StartBlinking();
        }
    }
    
    private void StopBlending()
    {
        if (!isBlending) 
            return;
        
        isBlending = false; 
        
        if (pointerPosition >= blendingOverPercentage)
        {
            UpperOverlay.StartBlinking();
            AudioManager.Instance.PlaySoundEffect("sfx_blend_bad");
        } 
        else if (pointerPosition >= blendingDonePercentage)
        {
            AudioManager.Instance.PlaySoundEffect("sfx_blend_good");
        } 
        else
        {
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

    // ======== Simmering Mini Game ========
    
    private void StartSimmering()
    {
        isSimmering = true;
        simmeringProgress = 0f;
    }

    private void SimmeringUpdate()
    {
        if (!isSimmering)
            return;

        float previousSimmeringProgress = simmeringProgress;
        
        if (currentTemperature >= hotPercentage)
        {
            simmeringProgress += 1f / simmeringFullDuration * Time.deltaTime;
            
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

        if (previousSimmeringProgress < simmeringDonePercentage && simmeringProgress >= simmeringDonePercentage)
        {
            AudioManager.Instance.PlaySoundEffect("sfx_simmer_done");
        }
        
        if(simmeringProgress >= simmeringOverPercentage && isSimmering && !isBurnt)
        {
            isBurnt = true;
            LowerOverlay.StartBlinking();
        }

        simmeringProgress = Mathf.Clamp01(simmeringProgress);
        simmerDisplay.SetProgress(simmeringProgress);
    }
    
    private void StopSimmering()
    {
        isSimmering = false;
        steamEffect.Stop();
        simmeringSoundPlayer.Stop();
    }
    
    // ======== Temperature ========

    private void TemperatureUpdate()
    {
        float lastTemperature = currentTemperature;
        
        if(heaterButton.IsOn == freezerButton.IsOn)
        {
            currentTemperature -= coolRate * Time.deltaTime;
        }
        else if (heaterButton.IsOn)
        {
            currentTemperature += heatRate * Time.deltaTime;
        }
        else if(freezerButton.IsOn)
        {
            currentTemperature -= freezeRate * Time.deltaTime;
        }
        
        if (lastTemperature > coolPercentage && currentTemperature <= coolPercentage)
        {
            AudioManager.Instance.PlaySoundEffect("sfx_freeze_blast");
        }

        currentTemperature = Mathf.Clamp01(currentTemperature);
        temperatureDisplay.SetValue(currentTemperature);
    }
    
    // ======== Dispensing ========

    private void OnLeverIsPulledChanged()
    {
        if (isDispensing)
            return;

        if (!lever.IsPulled)
            return;
            
        if (jamIngredients.Count == 0)
        {
            StartCoroutine(DelayedReturnLever());
        }
        else
        {
            StartDispensing();
        }
    }

    private IEnumerator DelayedReturnLever()
    {
        yield return new WaitForSeconds(0.25f);
        StopDispensing();
    }

    private void StartDispensing()
    {
        StopBlending();
        StopSimmering();
        
        isDispensing = true;
        lastJamDropletDispenseTime = Time.time;
        dispensingSoundPlayer.Play();
    }
    
    private void DispensingUpdate()
    {
        if(!isDispensing)
            return;
        
        float nextFrameTime = 1f / dispenseJamRate;

        int spawnedCount = 0;
        while (Time.time - lastJamDropletDispenseTime >= nextFrameTime)
        {
            bool isHot = currentTemperature > coolPercentage;
            bool isCompleted = CurrentHasVolume && CurrentHasSweetening && CurrentHasSouring;
            JamManager.Instance.SpawnJam(dispensePosition.position, isHot, isCompleted, isOverBlended, !isNicelyBlended, isBurnt, CurrentCauseSickness, CurrentIngredientColour);

            lastJamDropletDispenseTime += nextFrameTime;
            spawnedCount++;

            if (spawnedCount > 5)
                break;
        }
        
        dispenseTimer += Time.deltaTime;
        if (dispenseTimer >= dispenseDuration)
        {
            StopDispensing();
        }
    }

    private void StopDispensing()
    {
        isDispensing = false;
        dispensingSoundPlayer.Stop();
        ResetMachineWithinDay();
    }   
}
