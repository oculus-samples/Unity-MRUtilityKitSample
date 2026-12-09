// Copyright (c) Meta Platforms, Inc. and affiliates.

using Oculus.Interaction;
using System.Collections;
using UnityEngine;

public class LookAndTapController
    : MonoBehaviour
{
    [SerializeField] private Meta.XR.OVRGazePinchInputSource _pinchInputSrc;

    private bool _hasPermission;
    private bool _shouldUseGazeAsInput = false;
    private void OnEnable() => StartCoroutine(WaitForPermission());

    private IEnumerator WaitForPermission()
    {
        if (!OVRPermissionsRequester.IsPermissionGranted(OVRPermissionsRequester.Permission.EyeTracking))
        {
            Debug.Log($"[UIGazeAndPinch]: {nameof(OVRPermissionsRequester.Permission.EyeTracking)} is not granted");
            yield return null;
        }
        while (!OVRPermissionsRequester.IsPermissionGranted(OVRPermissionsRequester.Permission.EyeTracking))
        {
            yield return null;
        }
        _hasPermission = true;
    }

    void Update()
    {
        if (_hasPermission && OVRPlugin.eyeGazeInteractionsSupported && OVRPlugin.eyeGazeInteractionsEnabled)
        {
            if (!_shouldUseGazeAsInput)
            {
                _shouldUseGazeAsInput = true;
                _pinchInputSrc.enabled = true;
            }
        }
        else
        {
            if (_shouldUseGazeAsInput)
            {
                _shouldUseGazeAsInput = false;
                _pinchInputSrc.enabled = false;
            }
        }
    }
}
