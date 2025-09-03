using SpatialSys.UnitySDK;
using UnityEngine;

public class SpatialTriggerMaterialSwitcher : MonoBehaviour
{
    public GameObject targetModel;
    public int subMeshIndex = 0;
    public Material outlineMaterial;

    // Исходный материал запомним для возврата
    private Material originalMaterial;
    private MeshRenderer meshRenderer;

    private void Awake()
    {
        if (targetModel == null)
        {
            Debug.LogError("Target model is not assigned!");
            return;
        }
        meshRenderer = targetModel.GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            Debug.LogError("No MeshRenderer found on target model!");
            return;
        }

        var mats = meshRenderer.materials;
        if (subMeshIndex < 0 || subMeshIndex >= mats.Length)
        {
            Debug.LogError("SubMesh index out of range!");
            return;
        }
        originalMaterial = mats[subMeshIndex];
    }

    // Метод для замены материала сабмеша
    public void SwitchToOutline()
    {
        var mats = meshRenderer.materials;
        mats[subMeshIndex] = outlineMaterial;
        meshRenderer.materials = mats;
    }

    // Метод для возврата исходного материала
    public void SwitchToOriginal()
    {
        var mats = meshRenderer.materials;
        mats[subMeshIndex] = originalMaterial;
        meshRenderer.materials = mats;
    }

    // Эти методы нужно в Unity редакторе привязать к событиям SpatialTriggerEvent:
    // OnEnter → SwitchToOutline
    // OnExit → SwitchToOriginal
}
