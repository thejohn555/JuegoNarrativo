
using UnityEngine;

public class Outliner : MonoBehaviour
{
    [SerializeField]
    private Color outlineColor = Color.white;

    [SerializeField]
    private Color interactionOutlineColor = Color.yellow;
    private bool interactionHighlight;

    [SerializeField]
    private Sprite outlineSprite;

    private SpriteRenderer sourceRenderer;
    private SpriteRenderer outlineRenderer;
    private GameObject outlineObject;

    public Color OutlineColor
    {
        get => outlineColor;
        set
        {
            outlineColor = value;
            UpdateOutline();
        }
    }

    public Color InteractionOutlineColor
    {
        get => interactionOutlineColor;
        set
        {
            interactionOutlineColor = value;
            UpdateOutline();
        }
    }

    public void SetInteractionHighlight(bool active)
    {
        interactionHighlight = active;
        UpdateOutline();
    }

    public Sprite OutlineSprite
    {
        get => outlineSprite;
        set
        {
            outlineSprite = value;
            UpdateOutline();
        }
    }

    private void Awake()
    {
        sourceRenderer = GetComponentInChildren<SpriteRenderer>();
        if (sourceRenderer == null)
        {
            Debug.LogWarning("Outliner: no se encontro un SpriteRenderer en el objeto o sus hijos.", this);
            enabled = false;
            return;
        }

        // El sprite del contorno se configura desde la fábrica.
        outlineObject = new GameObject("Outline");
        outlineObject.transform.SetParent(sourceRenderer.transform, false);
        outlineObject.transform.localPosition = Vector3.zero;
        outlineObject.transform.localRotation = Quaternion.identity;
        outlineObject.transform.localScale = Vector3.one;

        outlineRenderer = outlineObject.AddComponent<SpriteRenderer>();

        // Copiamos la configuración visual del sprite original.
        outlineRenderer.sprite = outlineSprite;
        outlineRenderer.flipX = sourceRenderer.flipX;
        outlineRenderer.flipY = sourceRenderer.flipY;
        outlineRenderer.drawMode = sourceRenderer.drawMode;
        outlineRenderer.maskInteraction = sourceRenderer.maskInteraction;
        outlineRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
        outlineRenderer.sortingOrder = sourceRenderer.sortingOrder - 1;

        UpdateOutline();
    }

    private void LateUpdate()
    {
        if (sourceRenderer == null || outlineRenderer == null)
            return;

        // Conservamos el sprite independiente y sincronizamos su presentación.
        outlineRenderer.flipX = sourceRenderer.flipX;
        outlineRenderer.flipY = sourceRenderer.flipY;
        outlineRenderer.enabled = sourceRenderer.enabled;

        outlineRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
        outlineRenderer.sortingOrder = sourceRenderer.sortingOrder - 1;

        UpdateOutline();
    }

    private void UpdateOutline()
    {
        if (outlineRenderer == null)
            return;

        outlineRenderer.color = interactionHighlight ? interactionOutlineColor : outlineColor;

        outlineRenderer.transform.localScale = Vector3.one;
    }

    private void OnDestroy()
    {
        if (outlineObject != null)
            Destroy(outlineObject);
    }
    public void SwapOutline()
    {
        outlineRenderer.gameObject.SetActive(!outlineRenderer.gameObject.activeSelf);
    }
}
