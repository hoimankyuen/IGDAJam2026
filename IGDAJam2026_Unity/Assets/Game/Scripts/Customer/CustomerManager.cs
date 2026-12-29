using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoonlightTools.AudioSystem;
using MoonlightTools.MathTools;
using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Hand hand;
    
    [Header("Components")]
    [SerializeField] private SpeechManager speechManager;
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private GameObject popupPrefab;
    
    [Header("Settings")]
    [SerializeField] List<RequestDataPerDay> requestDataPerDays = new List<RequestDataPerDay>();
    [SerializeField] private int maxCustomerInQueue;
    [SerializeField] private bool shuffleCustomerRequests;

    [Space] // can move these to customer later if we want per customer behaviour
    [SerializeField] private float jamCheckDelay;
    [SerializeField] private float customerLeaveDelay;
    [SerializeField] private int requiredJams;
    [SerializeField] private int requiredCorrectJams;
    
    [Space]
    [SerializeField] private int creditRewardedForHotJam;
    [SerializeField] private int creditRewardedForPerfectJam;
    
    public int TotalCustomersServed { get; private set; }
    
    public int CustomersServed { get; private set; }
    public event Action CustomerServedChanged;
    
    public int TotalSickCustomers { get; private set; }
    public int SickCustomers { get; private set; }
    
    public bool NoMoreCustomersInQueue => _customers.Count == 0;
    
    private readonly List<RequestData> _requestDatas = new List<RequestData>();
    private readonly Queue<Customer> _customers = new Queue<Customer>();
    private bool _customerEntering;
    private int indexForTesting;

    private Coroutine _jamCheckCoroutine;
    
    // ======== Unity Events ========

    private void Awake()
    {
        if (hand != null)
        {
            hand.JamCollected += OnJamCollected;
        }
    }
    
    private void OnDestroy()
    {
        if (hand != null)
        {
            hand.JamCollected -= OnJamCollected;
        }
    }

    private void Update()
    {
        FillCustomerToCapacity();
        
        // test
        /*
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ExitFirstCustomer();
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            indexForTesting++;
            SetupRequestData(indexForTesting);
        }
        */
    }
    
    // ======== Resetting ========

    public void ResetCustomersToStart()
    {
        _requestDatas.Clear();
        ExitAllCustomer();
        SetupRequestData(0);
        
        TotalCustomersServed = 0;

        CustomersServed = 0;
        CustomerServedChanged?.Invoke();

        SickCustomers = 0;
        
        _customerEntering = false;
    }
    
    public void ResetCustomersAsDay(int day)
    {
        _requestDatas.Clear();
        ExitAllCustomer();
        SetupRequestData(day);

        CustomersServed = 0;
        CustomerServedChanged?.Invoke();

        SickCustomers = 0;
        
        _customerEntering = false;
    }
    
    // ======== Functionalities ========

    private void SetupRequestData(int day)
    {
        _requestDatas.Clear();
        _requestDatas.AddRange(requestDataPerDays[day].RequestDatas);
        if (shuffleCustomerRequests)
            _requestDatas.Shuffle();
    }

    public void StartCustomerEntering()
    {
        _customerEntering = true;
    }
    
    private void FillCustomerToCapacity()
    {
        if (!_customerEntering)
            return;
        
        while (_customers.Count < maxCustomerInQueue && _requestDatas.Count > 0)
        {
            RequestData requestData = _requestDatas[0];
            _requestDatas.RemoveAt(0);

            GameObject selectedPrefab = requestData.AssociatedCustomer != null ? requestData.AssociatedCustomer : customerPrefab;
            Customer customer = Instantiate(selectedPrefab, transform).GetComponent<Customer>();
            _customers.Enqueue(customer);

            customer.gameObject.SetActive(true);
            customer.Setup(this, customerPrefab.transform.position, customer.transform.localScale, requestData, requestData.AssociatedCustomer == null);
            customer.EnterQueue(_customers.Count);
            customer.MoveForward();
        }
    }

    private void ExitFirstCustomer()
    {
        if (_customers.Count <= 0)
            return;
        
        Customer firstCustomer = _customers.Dequeue();
        firstCustomer.ExitQueue();

        AudioManager.Instance.PlaySoundEffect("sfx_customer_step");

        foreach (Customer customer in _customers)
        {
            customer.MoveForward();
        }
    }

    private void ExitAllCustomer()
    {
        AudioManager.Instance.PlaySoundEffect("sfx_customer_step");

        foreach (Customer customer in _customers)
        {
            customer.ExitQueue();
        }
    }
    
    // ======== Hands ========


    public void ShowHand()
    {
        hand.Show();
    }

    public void HideHand()
    {
        hand.Hide();
    }
    
    // ======== Jam Detection ========
    
    private void OnJamCollected()
    {
        if (hand.CollectedJams.Count >= requiredJams)
        {
            if (_jamCheckCoroutine != null)
                return;

            _jamCheckCoroutine = StartCoroutine(JamCheckSequence(hand.CollectedJams.ToArray()));
        }
        else
        {
            if (_jamCheckCoroutine == null)
                return;
            
            StopCoroutine(_jamCheckCoroutine);
            _jamCheckCoroutine = null;
        }
    }

    private IEnumerator JamCheckSequence(Jam[] jams)
    {
        yield return new WaitForSeconds(jamCheckDelay);
        
        speechManager.HideSpeech();

        bool served = false;
        
        var request = _customers.First().RequestData;
        List<string> response = new List<string>();
       
        if (jams.Count(x => x.IsOverBlended) > requiredCorrectJams)
        {
            response.Add(request.OverBlendedResponse);
        }
        else if (jams.Count(x => x.IsUnderBlended) > requiredCorrectJams)
        {
            response.Add(request.UnderBlendedResponse);
        }
        else if (jams.Count(x => x.IsBurnt) > requiredCorrectJams) 
        {
            response.Add(request.BurntResponse);
        }
        else if (jams.Count(x => !x.IsCompleted) > requiredCorrectJams)
        {
            response.Add(request.IncompleteResponse);
        }
        else if (jams.Count(x => x.IsHot) > requiredCorrectJams)
        {
            response.Add(request.HotResponse);
            CreditManager.Instance.ReceiveCredits(creditRewardedForHotJam);
            
            CreditPopup popup = Instantiate(popupPrefab, popupPrefab.transform.parent).GetComponent<CreditPopup>();
            popup.SetupAndPlay(popupPrefab.transform.position, creditRewardedForHotJam, 1);
            
            int clipNumber = UnityEngine.Random.Range(1, 3);
            AudioManager.Instance.PlaySoundEffect($"vox_burn_{_customers.First().RequestData.AssociatedCustomerAudioName}_0{clipNumber}");
        }
        else if (jams.Count(x => x.Colour == request.IngredientColour) > requiredCorrectJams)
        {
            response.Add(request.SatisfiedResponse);
            CreditManager.Instance.ReceiveCredits(creditRewardedForPerfectJam);
            
            CreditPopup popup = Instantiate(popupPrefab, popupPrefab.transform.parent).GetComponent<CreditPopup>();
            popup.SetupAndPlay(popupPrefab.transform.position, creditRewardedForPerfectJam, 1);
            
            int clipNumber = UnityEngine.Random.Range(1, 3);
            AudioManager.Instance.PlaySoundEffect($"vox_{_customers.First().RequestData.AssociatedCustomerAudioName}_0{clipNumber}");
            AudioManager.Instance.PlaySoundEffect("sfx_pay_good");
            
            served = true;
        }
        else
        {
            response.Add(request.WrongOrderResponse);
        } 

        speechManager.ShowSpeech(response);

        yield return new WaitForSeconds(customerLeaveDelay);
        
        ExitFirstCustomer();

        if (served)
        {
            TotalCustomersServed++; 
            CustomersServed++;
            CustomerServedChanged?.Invoke();
        }
        
        if (jams.Count(x => x.IsOverBlended) > requiredCorrectJams)
        {
            TotalSickCustomers++;
            SickCustomers++;
        }
        
        _jamCheckCoroutine = null;
    }

    // ======== Speech ========
    
    public void ShowSpeech(List<string> speech)
    {
        speechManager.ShowSpeech(speech);
    }

    public void HideSpeech()
    {
        speechManager.HideSpeech();
    }
}
