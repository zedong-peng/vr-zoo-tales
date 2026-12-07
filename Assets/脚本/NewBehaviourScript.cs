using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    public Image icon;
    private int count = 0;

    public void OnImageButtonClick()
    {
        if(count == 1)
        {
            icon.gameObject.SetActive(true);
            count = 0;
        }
        else if(count == 0)
        {
            icon.gameObject.SetActive(false);
            count = 1;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
       OnImageButtonClick();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
