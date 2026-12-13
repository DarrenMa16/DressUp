using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class Character : MonoBehaviour
{
    public string characterName;

    //Default Portrait for Character
    [Header("2D Option")]
    public Image portrait;

    //Default Expression
    public Sprite defaultPortrait;

    //Sprite Renderer
    public SpriteRenderer spriteRenderer;

    //Dictionary of Expressions + List to Enter them through Inspector
    public List<ExpressionEntry> expressionList = new List<ExpressionEntry>();
    private Dictionary<string, Sprite> expressions = new Dictionary<string, Sprite>();

    [Header("3D Option")]
    [SerializeField] private Animator animator;
    [SerializeField] private float crossFadeTime = 0.2f;
    [SerializeField] private SkinnedMeshRenderer face;
    public List<BlendShapeExpression> blendShapeExpressions = new List<BlendShapeExpression>();
    private Dictionary<string, int> blendShapes = new Dictionary<string, int>();
    public Transform cameraTarget;   // where a camera should look when this character speaks

    [System.Serializable]
    public class BlendShapeExpression
    {
        public string id;
        public int blendShapeIndex;
    }

    [System.Serializable]
    public class ExpressionEntry
    {
        public string id;
        public Sprite sprite;
    }


    //Fade In & Fade Out
    public CanvasGroup canvasGroup;

    public void Awake()
    {
        //Create Canvas Group
        if(canvasGroup == null)
           canvasGroup = GetComponent<CanvasGroup>();

        //Build dictionary for quick lookup of expressions
        for (int i = 0; i < expressionList.Count; i++)
            expressions[expressionList[i].id.ToLower()] = expressionList[i].sprite;

        //Set Default Portrait
        if(portrait != null)
            portrait.sprite = defaultPortrait;
        
        //Fill in blendShapes Dictionary
        //ToLower since expressionID is lowercased
        for (int i = 0; i < blendShapeExpressions.Count; i++)
            blendShapes[blendShapeExpressions[i].id.ToLower()] = blendShapeExpressions[i].blendShapeIndex;
    }

    //Play Animation
    //Called by #anim tag
    public void PlayAnimation(string stateName)
    {
        if(animator == null) return;

        int hash = Animator.StringToHash(stateName);

        if(!animator.HasState(0, hash))
        {
            Debug.LogWarning($"{characterName}: no animator state '{stateName}'");
            return;
        }

        animator.CrossFade(hash, crossFadeTime);
    }

    //Play Animations, Switch Expression, etc
    public void SetExpression(string expressionID)
    {
        expressionID = expressionID.ToLower();

        //2D Sprite Expression Setup
        //if expresison is found
        if(portrait != null && expressions.TryGetValue(expressionID, out Sprite sprite))
        {
            portrait.sprite = sprite;
            return;
        }
        //3D Sprite Expression Setup
        //TryGetValue:
        //Returns true or false for if key was found
        //Found = Value into out var (index)
        //Not Found = Index = 0
        if(face != null && blendShapes.TryGetValue(expressionID, out int index))
        {
            //Reset all expression shpaes to 0
            for(int i = 0; i < blendShapeExpressions.Count; i++)
            {
                face.SetBlendShapeWeight(blendShapeExpressions[i].blendShapeIndex, 0f);
            }

            //Turn on chosen expression
            face.SetBlendShapeWeight(index, 100f);
            return;
        }

        //If no expression found
        Debug.LogWarning($"Expression '{expressionID}' not found for {characterName}");
    }

    //Fade to targetAlpha over duration of time
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if(canvasGroup == null) yield break;

        float start = canvasGroup.alpha;
        float time = 0f;

        while (time < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, targetAlpha, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    //Helper function to set alpha of a character (Opacity)
    public void SetAlpha(float a)
    {
        if(spriteRenderer != null)
        {
            Color col = spriteRenderer.color;
            col.a = a;
            spriteRenderer.color = col;
        }
    }
}
