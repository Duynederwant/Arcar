using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ChangingMaterial : MonoBehaviour
{
    
    [Header("Target Parts")]
    [SerializeField]
    private List<Renderer> targetRenderers
        = new List<Renderer>();

    [Header("Lists")]
    [SerializeField]
    private List<GameObject> buttons
        = new List<GameObject>();

    [SerializeField]
    private List<Material> materials
        = new List<Material>();

    [Header("Reset Button")]
    [SerializeField] private GameObject resetButton;

    private Dictionary<Renderer, Material[]> originalMaterials
        = new Dictionary<Renderer, Material[]>();

    void Start()
    {
      
        foreach (Renderer rend in targetRenderers)
        {
            if (rend == null)
                continue;

            originalMaterials[rend] = rend.sharedMaterials;
        }
    }

    void Update()
    {
#if UNITY_EDITOR

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            CheckClick(Mouse.current.position.ReadValue());
        }

#else

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            CheckClick(
                Touchscreen.current.primaryTouch.position.ReadValue()
            );
        }

#endif
    }

    void CheckClick(Vector2 position)
    {
        if (Camera.main == null)
            return;

        Ray ray = Camera.main.ScreenPointToRay(position);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
           
            if (hit.collider.gameObject == resetButton)
            {
                ResetMaterial();
                return;
            }

          
            for (int i = 0; i < buttons.Count; i++)
            {
                if (hit.collider.gameObject == buttons[i])
                {
                    SetMaterial(i);
                    return;
                }
            }
        }
    }

    public void SetMaterial(int index)
    {
        if (index < 0 || index >= materials.Count)
            return;

        ApplyMaterial(materials[index]);
    }

    void ApplyMaterial(Material newMaterial)
    {
        if (newMaterial == null)
            return;

        foreach (Renderer rend in targetRenderers)
        {
            if (rend == null)
                continue;

            Material[] mats = rend.sharedMaterials;

            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = newMaterial;
            }

            rend.sharedMaterials = mats;
        }

    }

    public void ResetMaterial()
    {
        foreach (var item in originalMaterials)
        {
            if (item.Key != null)
            {
                item.Key.sharedMaterials = item.Value;
            }
        }
    }
}




