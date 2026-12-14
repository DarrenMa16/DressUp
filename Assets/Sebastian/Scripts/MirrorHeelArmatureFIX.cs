using UnityEngine;
using System.Collections.Generic;

public class MirrorHeelArmatureFIX : MonoBehaviour
{
    // the flat foot armature
    public Transform targetArmature;
    // the heel armature 
    public Transform sourceArmature;

    // this is how we match the bones between the two armatures
    private List<(Transform source, Transform target)> bonePairs = new List<(Transform, Transform)>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (sourceArmature == null || targetArmature == null) // safety check
        {
            return;
        }

        Dictionary<string, Transform> sourceBones = new Dictionary<string, Transform>();
        foreach (Transform t in sourceArmature.GetComponentsInChildren<Transform>(true))
        {
            sourceBones[t.name] = t; // stores each bone in the dictionary by name
        }

        // looops through through all the bones in the armature 
        foreach (Transform targetBone in targetArmature.GetComponentsInChildren<Transform>(true))
        {
            if (targetBone == targetArmature)
            {
                continue;
            }
            if (sourceBones.TryGetValue(targetBone.name, out Transform sourceBone))
            {
                bonePairs.Add((sourceBone, targetBone)); // saves the pair to bonePairs
            }
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        foreach (var pair in bonePairs)
        {
            pair.target.localPosition = pair.source.localPosition; // copies the local position of the animation
            pair.target.localRotation = pair.source.localRotation;
        }
    }
}
