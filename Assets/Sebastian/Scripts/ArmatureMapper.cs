using UnityEngine;
using System.Collections.Generic;

public class ArmatureMapper : MonoBehaviour
{
    // this is how we sync the acccessories armature to the body base's armature (targetBodyRenderer)
    [SerializeField] SkinnedMeshRenderer targetBodyRenderer;
    SkinnedMeshRenderer accessoryRenderer; // ref to the skinnedmeshrenderer of the accessory 

    void Awake()
    {
        accessoryRenderer = GetComponent<SkinnedMeshRenderer>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (targetBodyRenderer != null)
        {
            RebindBones(targetBodyRenderer);
        }
    }

    public void RebindBones(SkinnedMeshRenderer newBodyType)
    {
        if (accessoryRenderer == null)
        {
            accessoryRenderer = GetComponent<SkinnedMeshRenderer>();
        }
        if (accessoryRenderer == null || newBodyType == null) // safety check
        {
            return;
        }

        targetBodyRenderer = newBodyType;

        Dictionary<string, Transform> boneMap = new Dictionary<string, Transform>();
        foreach (Transform bone in targetBodyRenderer.bones) // for every bone in the armature this assigns a reference in the dictionary that we can call later
        {
            boneMap[bone.name] = bone;
        }

        Transform[] newBones = new Transform[accessoryRenderer.bones.Length]; // new array the length of however many bones exist
        for (int i = 0; i < accessoryRenderer.bones.Length; i++)
        {
            string boneName = accessoryRenderer.bones[i].name; // records the name of the bone at index i 
            if (boneMap.TryGetValue(boneName, out Transform matchedBone)) // if the name matches a name in boneMap
            {
                newBones[i] = matchedBone; // assign it 
            }
        }

        accessoryRenderer.bones = newBones; // replaces the accessory's old bone to the new bone
        accessoryRenderer.rootBone = targetBodyRenderer.rootBone; // sets accessory's root bone to the same root bone as the body base
    }

}
