using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fanatee.Gamejam.Grupo03
{
    public class CameraManager : MonoBehaviour
    {
        [SerializeField]
        private float _distance = 7f;
        private float Distance => _distance;

        [SerializeField]
        private float _height = 3f;
        private float Height => _height;
        
        [SerializeField]
        private Vector3 _centerOffSet = Vector3.zero;
        private Vector3 CenterOffSet => _centerOffSet;

        [SerializeField]
        private bool _followOnStart = false;
        private bool FollowOnStart => _followOnStart;

        private Transform CameraTransform { get; set; }
        private Vector3 CameraOffSet { get; set; }
        private bool IsFollowing { get; set; }

        private void Start()
        {
            if (FollowOnStart)
            {
                OnFollow();
            }
        }

        private void LateUpdate()
        {
            if (IsFollowing)
            {
                Follow();
            }
        }

        private void OnFollow()
        {
            CameraTransform = Camera.main.transform;
            IsFollowing = true;
            
            Look();
        }

        private void Follow()
        {
            CameraOffSet = new Vector3(0, Height, -Distance);
            CameraTransform.position = Vector3.Lerp(CameraTransform.position, transform.position + transform.TransformVector(CameraOffSet), 0.5f * Time.deltaTime);
            CameraTransform.LookAt(transform.position + CenterOffSet);
        }

        private void Look()
        {
            CameraOffSet = new Vector3(0, Height, -Distance);
            CameraTransform.position = transform.position + transform.TransformVector(CameraOffSet);
            CameraTransform.LookAt(transform.position + CenterOffSet);
        }
    }
}