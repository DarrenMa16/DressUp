using UnityEngine;
using System.Collections.Generic;

public class MirrorHeelArmature : MonoBehaviour
{
    // the flat foot armature
    public Transform targetArmature;
    // the heel armature 
    public Transform sourceArmature;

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
            sourceBones[t.name] = t;
        }


        foreach (Transform targetBone in targetArmature.GetComponentsInChildren<Transform>(true))
        {
            if (targetBone == targetArmature)
            {
                continue;
            }
            if (sourceBones.TryGetValue(targetBone.name, out Transform sourceBone))
            {
                bonePairs.Add((sourceBone, targetBone));
            }
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        foreach (var pair in bonePairs)
        {
            pair.target.localPosition = pair.source.localPosition;
            pair.target.localRotation = pair.source.localRotation;
        }
    }
}
