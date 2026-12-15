using TMPro;
using UnityEngine;

public class LookAtText : MonoBehaviour
{
  [SerializeField] private playerInteractor playerInteractor;
   [SerializeField] private TMP_Text lookAtText;
     void Update()
    {
    var interactable = playerInteractor.CurrentLookedAt;
        if (interactable != null)
        {
            lookAtText.text = interactable.GetDisplayName(playerInteractor);
        }
        else
        {
            lookAtText.text = string.Empty;
        }
    }
}
