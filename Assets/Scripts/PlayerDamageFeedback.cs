
using System.Collections;
using UnityEngine;

public class PlayerDamageFeedback : MonoBehaviour
{
    [Header("Damage Flash")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.12f;
    [SerializeField] private int flashCount = 2;

    private Renderer[] characterRenderers;
    private MaterialPropertyBlock propertyBlock;
    private Coroutine flashCoroutine;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    private static readonly int ColorID =
        Shader.PropertyToID("_Color");

    private void Awake()
    {
        characterRenderers =
            GetComponentsInChildren<Renderer>();

        propertyBlock = new MaterialPropertyBlock();
    }

    public void PlayDamageFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            RestoreColors();
        }

        flashCoroutine = StartCoroutine(DamageFlashCoroutine());
    }

    private IEnumerator DamageFlashCoroutine()
    {
        for (int i = 0; i < flashCount; i++)
        {
            SetFlashColor();
            yield return new WaitForSeconds(flashDuration);

            RestoreColors();
            yield return new WaitForSeconds(flashDuration);
        }

        flashCoroutine = null;
    }

    private void SetFlashColor()
    {
        foreach (Renderer rend in characterRenderers)
        {
            if (rend == null) continue;

            Material[] materials = rend.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                Material mat = materials[i];

                if (mat == null) continue;

                int colorID = 0;

                if (mat.HasProperty(BaseColorID))
                    colorID = BaseColorID;
                else if (mat.HasProperty(ColorID))
                    colorID = ColorID;

                if (colorID == 0) continue;

                rend.GetPropertyBlock(propertyBlock, i);
                propertyBlock.SetColor(colorID, flashColor);
                rend.SetPropertyBlock(propertyBlock, i);
            }
        }
    }

    private void RestoreColors()
    {
        foreach (Renderer rend in characterRenderers)
        {
            if (rend == null) continue;

            for (int i = 0; i < rend.sharedMaterials.Length; i++)
            {
                rend.SetPropertyBlock(null, i);
            }
        }
    }
}
