// Copyright (c) Meta Platforms, Inc. and affiliates.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Meta.XR.MRUtilityKitSamples.PassthroughRelighting
{
    [RequireComponent(typeof(Canvas))]
    public class CanvasPointerHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private readonly HashSet<int> _pointers = new HashSet<int>();

        public bool IsPointedAt => _pointers.Count > 0;

        void IPointerEnterHandler.OnPointerEnter(PointerEventData e)
        {
            if (e.IsVRPointer())
            {
                _pointers.Add(e.pointerId);
            }
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData e)
        {
            _pointers.Remove(e.pointerId);
        }

        private void OnDisable()
        {
            _pointers.Clear();
        }
    }
}
