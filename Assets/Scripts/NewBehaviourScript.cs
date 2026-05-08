using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NewBehaviourScript : MonoBehaviour
{
public textMeshProUGUI txt_ObjetoDestruido;

void start()
{
    txt_ObjetoDestruido.gameObject.SetActive(false);
}
}
