using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Initiative_UI : MonoBehaviour
{
    public Initiative_Turn Turn => turn;

    [SerializeField] private bool useCurve = default;
    [SerializeField] private GameObject gameobject_Initative = default;
    [SerializeField] private Transform container;
    [SerializeField] private float curveDuration;
    [SerializeField] private AnimationCurve growCurve;

    [SerializeField] private Image image_Initiative;
    [SerializeField] private Image image_CharacterSprite;

    [SerializeField] private TextMeshProUGUI text_CharacterName;
    [SerializeField] private TextMeshProUGUI text_Initative;
    [SerializeField] private TextMeshProUGUI text_UnitCount;

    private Initiative_Turn turn;
    private bool hasInitative = false;

    public void Setup(Initiative_Turn turn)
    {
        this.turn = turn;

        image_Initiative.color = this.turn.Record.InitativeColor;
        image_CharacterSprite.sprite = this.turn.Record.Character.Sprite;

        SetColor(this.turn.Record.InitativeColor);

        text_CharacterName.text = this.turn.Record.Character.Name;

        if (text_Initative != null)
            text_Initative.text = turn.Initiative.ToString();

        if (text_UnitCount != null)
            text_UnitCount.text = turn.Record.UnitCount.ToString();

        Manager_Initative.OnInitiativeUpdated += OnInitiativeUpdated;
    }

    private void OnDestroy()
    {
        Manager_Initative.OnInitiativeUpdated -= OnInitiativeUpdated;
    }

    private void OnInitiativeUpdated(List<Initiative_Turn> activeCharacters)
    {
        if (text_UnitCount != null)
            text_UnitCount.text = turn.Record.UnitCount.ToString();
    }

    public void SetInitative(bool isActive)
    {
        if (hasInitative == isActive)
            return;

        hasInitative = isActive;

        if (!useCurve)
        {
            if (gameobject_Initative != null)
                gameobject_Initative.SetActive(hasInitative);
            return;
        }

        if (hasInitative)
        {
            if (!gameObject.activeInHierarchy)
            {
                InstantGrow();
                return;
            }

            StartCoroutine(Grow());
        }
        else
        {
            if (!gameObject.activeInHierarchy)
            {
                InstantShrink();
                return;
            }

            StartCoroutine(Shrink());
        }
    }

    private void InstantGrow()
    {
        SetScale(growCurve.Evaluate(curveDuration));
    }

    private IEnumerator Grow()
    {
        float scale;
        float timer = 0;

        while (timer < 0.3f)
        {
            scale = growCurve.Evaluate(timer);
            SetScale(scale);

            timer += Time.deltaTime;
            yield return null;
        }

        timer = curveDuration;
        scale = growCurve.Evaluate(timer);
        SetScale(scale);
    }

    private void InstantShrink()
    {
        SetScale(growCurve.Evaluate(0));
    }

    private IEnumerator Shrink()
    {
        float scale;
        float timer = curveDuration;

        while (timer > 0)
        {
            scale = growCurve.Evaluate(timer);
            SetScale(scale);

            timer -= Time.deltaTime;
            yield return null;
        }

        timer = 0;;
        scale = growCurve.Evaluate(timer);
        SetScale(scale);
    }

    private void SetScale(float scale)
    {
        container.localScale = new Vector3(scale, scale, scale);
    }

    private void SetColor(Color color)
    {
        float luminance = (0.299f * color.r) + (0.587f * color.g) + (0.114f * color.b);
        image_CharacterSprite.color = (luminance > 0.8f) ? Color.black : Color.white;
    }
}
