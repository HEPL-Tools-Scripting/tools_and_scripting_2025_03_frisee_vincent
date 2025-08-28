using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UIElements;

public class Traduction : MonoBehaviour
{
    [SerializeField] private LocalizedString _message;
    void Start()
    {
        _message.StringChanged += (value) => gameObject.GetComponent<TextMeshPro>().text = value;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
