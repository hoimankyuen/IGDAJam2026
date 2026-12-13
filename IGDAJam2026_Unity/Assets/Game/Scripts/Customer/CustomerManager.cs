using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CustomerManager : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private GameObject customerPrefab;
    [SerializeField] private Hand hand;
    
    [Header("Settings")]
    [SerializeField] private int maxCustomerInQueue;
    
    private readonly Queue<Customer> _customers = new Queue<Customer>();
    
    // ======== Unity Events ========

    private void Start()
    {
    }

    private void Update()
    {
        FillCustomerToCapacity();
        
        // test
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ExitFirstCustomer();
        }
    }
    
    // ======== Functionalities ========

    private void FillCustomerToCapacity()
    {
        while (_customers.Count < maxCustomerInQueue)
        {
            Customer customer = Instantiate(customerPrefab, transform).GetComponent<Customer>();
            _customers.Enqueue(customer);

            customer.gameObject.SetActive(true);
            customer.Setup(this);
            customer.EnterQueue(_customers.Count);
            customer.MoveForward();
        }
    }

    private void ExitFirstCustomer()
    {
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
}
