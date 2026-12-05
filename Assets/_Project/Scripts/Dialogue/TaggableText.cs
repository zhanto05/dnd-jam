using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class TaggableText : MonoBehaviour
{
    [SerializeField]
    TextMeshProUGUI textMesh;
    [Multiline]
    public string text = new string("");
    [SerializeField][Multiline]
    string startText;
    bool fakeStart;

    public bool isActive = false;
    public int visibleCharacters = 1000;

    void Start()
    {
        if (!string.IsNullOrEmpty(startText))
        {
            fakeStart = false;
        }
        //Invoke("FakeLateStart", 0.75f);
        FakeLateStart();
    }

    void FakeLateStart()
    {
        if (!string.IsNullOrEmpty(startText))
        {
            SetText(startText);
        }
        fakeStart = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!textMesh.IsActive() || !isActive)
        {
            return;
        }
        if (!fakeStart)
        {
            return;
        }
        DoTextAnimation();
    }

    public List<TagObject> parsedTags = new List<TagObject>();
    public void SetText(string newText, bool setActive)
    {
        isActive = true;
        SetText(newText);
    }
    public void SetText(string newText)
    {
        if (text == newText)
        {
            return;
        }
        text = newText;
        string rawText;
        TagParser parser = new TagParser();
        parser.ParseText(text);
        parsedTags = parser.tags;
        rawText = parser.rawText;
        foreach (TagObject tag in parsedTags)
        {
            switch (tag.Name)
            {
                case "br":
                    rawText = rawText.Insert(tag.startIndex + 1, "<br>");
                    break;
            }
        }
        textMesh.text = rawText;
    }
    public void SetText(string newText, out string rawText)
    {
        text = newText;
        TagParser parser = new TagParser();
        parser.ParseText(text);
        parsedTags = parser.tags;
        rawText = parser.rawText;
        foreach (TagObject tag in parsedTags)
        {
            switch (tag.Name)
            {
                case "br":
                    rawText = rawText.Insert(tag.startIndex + 1, "<br>");
                    break;
                case "sprite":
                    if (tag.Properties.Count == 1 && tag.Properties[0].key == "id")
                    {
                        //rawText = rawText.Insert(tag.startIndex + 1, "<sprite="+tag.Properties[0].value+">");
                    }
                    break;
            }
        }
        textMesh.text = rawText;
    }
    [SerializeField]
    float effectScale = 2f;
    [SerializeField]
    float wavyEffectScale = 1f;
    [SerializeField]
    float shakyEffectScale = 1.5f;
    void DoTextAnimation()
    {
        textMesh.maxVisibleCharacters = visibleCharacters;
        textMesh.ForceMeshUpdate();
        if (string.IsNullOrEmpty(text))
        {
            return;
        }
        var textInfo = textMesh.textInfo;
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            var charInfo = textInfo.characterInfo[i];
            if (!charInfo.isVisible)
            {
                continue;
            }
            var verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;
            bool wavy = false, shaky = false, loud = false;
            float wavyScale = 1f, shakyScale = 1f;
            foreach (TagObject tag in parsedTags)
            {
                switch (tag.Name)
                {
                    case "wavy":
                        wavy = tag.ArrayOfIndices.Contains(i);
                        if (wavy)
                        {
                            if (tag.Properties.Count != 0 && tag.Properties[0].key == "scale")
                            {
                                float.TryParse(tag.Properties[0].value, out wavyScale);
                            }
                        }
                        break;
                    case "shaky":
                        shaky = tag.ArrayOfIndices.Contains(i);
                        if (shaky)
                        {
                            if (tag.Properties.Count != 0 && tag.Properties[0].key == "scale")
                            {
                                float.TryParse(tag.Properties[0].value, out shakyScale);
                            }
                        }
                        break;
                    case "loud":
                        loud = tag.ArrayOfIndices.Contains(i);
                        break;
                    default:
                        break;
                }
            }
            Vector3 mod = Vector3.zero;
            if (shaky)
            {
                mod += Random.onUnitSphere * 1f * shakyScale * shakyEffectScale;
                mod.z += 0f;
            }
            if (wavy)
            {
                mod.y += Mathf.Sin(Time.unscaledTime * 9f + i * 0.75f) * 1f * wavyScale * wavyEffectScale;
                mod.x += Mathf.Cos(Time.unscaledTime * 9f + i * 0.75f) * 1f * wavyScale * wavyEffectScale;
            }
            for (int j = 0; j < 4; j++)
            {
                var og = verts[charInfo.vertexIndex + j];
                verts[charInfo.vertexIndex + j] = og + mod;
            }
        }
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            var meshInfo = textInfo.meshInfo[i];
            meshInfo.mesh.vertices = meshInfo.vertices;
            textMesh.UpdateGeometry(meshInfo.mesh, i);
        }
    }
}
