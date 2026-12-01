using UnityEngine;
using UnityEngine.UI;

public class Reticle : MonoBehaviour
{

    [SerializeField] private playerInteractor playerInteractor;
    [SerializeField] private Image reticleImage;
    [SerializeField] private Color neutralColor, interactColor;
    private void Start()
    {
        reticleImage.color = neutralColor;
    }
    void LateUpdate()
    {
        var interactable = playerInteractor.CurrentLookedAt;
        if (interactable != null)
        {
           reticleImage.color = interactColor;
        }
        else
        {
            reticleImage.color = neutralColor;
        }
    }
}
