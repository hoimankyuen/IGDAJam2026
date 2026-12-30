using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/RequestDataPerDay", fileName = "new RequestDataPerDay")]
public class RequestDataPerDay : ScriptableObject
{
    public List<RequestData> RequestDatas;
    public bool ShuffleCustomerRequests;
}
