using System;
using System.Collections;
using System.Collections.Generic;
using MoonlightTools.MathTools;
using UnityEngine;
using UnityEngine.InputSystem;

public class CustomerManager : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Hand hand;
    
    [Header("Settings")]
    [SerializeField] List<RequestDataPerDay> requestDataPerDays = new List<RequestDataPerDay>();
    [SerializeField] private int maxCustomerInQueue;
    [SerializeField] private bool shuffleCustomerRequests;

    [Space] // can move these to customer later if we want per customer behaviour
    [SerializeField] private float jamCheckDelay;
    [SerializeField] private int requiredJams;
    [SerializeField] private int requiredCorrectJams;
    
    private readonly List<RequestData> _requestDatas = new List<RequestData>();
    private readonly Queue<Customer> _customers = new Queue<Customer>();
    private SpeechManager _speechManager;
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
    
    private void Start()
    {
        _speechManager = GetComponentInChildren<SpeechManager>();
        SetupRequestData(0);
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
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ExitFirstCustomer();
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            indexForTesting++;
            SetupRequestData(indexForTesting);
        }
    }
    
    // ======== Functionalities ========

    private void SetupRequestData(int day)
    {
        _requestDatas.Clear();
        _requestDatas.AddRange(requestDataPerDays[day].RequestDatas);
        if (shuffleCustomerRequests) _requestDatas.Shuffle();
    }
    
    private void FillCustomerToCapacity()
    {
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

        foreach (Customer customer in _customers)
        {
            customer.MoveForward();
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

            _jamCheckCoroutine = StartCoroutine(JamCheckSequence());
        }
        else
        {
            if (_jamCheckCoroutine == null)
                return;
            
            StopCoroutine(_jamCheckCoroutine);
            _jamCheckCoroutine = null;
        }
    }

    private IEnumerator JamCheckSequence()
    {
        yield return new WaitForSeconds(jamCheckDelay);
        
        ExitFirstCustomer();
        _jamCheckCoroutine = null;
    }

    // ======== Speech ========
    
    public void ShowSpeech(List<string> speech)
    {
        _speechManager.ShowSpeech(speech);
    }

    public void HideSpeech()
    {
        _speechManager.HideSpeech();
    }
    
}
