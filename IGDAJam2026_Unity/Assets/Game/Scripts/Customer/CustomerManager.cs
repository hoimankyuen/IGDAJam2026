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
    
    private readonly List<RequestData> _requestDatas = new List<RequestData>();
    private readonly Queue<Customer> _customers = new Queue<Customer>();
    private SpeechManager _speechManager;
    private int indexForTesting;
    
    // ======== Unity Events ========

    private void Start()
    {
        _speechManager = GetComponentInChildren<SpeechManager>();
        SetupRequestData(0);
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

    public void ShowHand()
    {
        hand.Show();
    }

    public void HideHand()
    {
        hand.Hide();
    }

    public void ShowSpeech(List<string> speech)
    {
        _speechManager.ShowSpeech(speech);
    }

    public void HideSpeech()
    {
        _speechManager.HideSpeech();
    }
}
