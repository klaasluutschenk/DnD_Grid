using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Manager_Camera : MonoBehaviour
{
    public static Manager_Camera Instance;

    [SerializeField] private Transform cameraObject = default;
    [SerializeField] private Camera camera2 = default;

    [SerializeField] private float minZoom = default;
    [SerializeField] private float maxZoom = default;
    [SerializeField] private float sensitivity = default;

    [SerializeField] private float MoveSensitivity = default;

    [SerializeField] private bool reserveRadiusShortcut;

    private float currentZoomPercentage = 1;

    private void Awake()
    {
        Instance = this;
    }

    public Coroutine Initialize()
    {
        return StartCoroutine(InitializeRoutine());
    }

    private IEnumerator InitializeRoutine()
    {
        Debug.Log("Cursor Loaded");

        yield return null;
    }

    private void Update()
    {
        CameraInput();
    }

    private void CameraInput()
    {
        Moving();
        Zooming();
    }

    private void Moving()
    {
        Vector3 targetPos = cameraObject.transform.position;
        float trueMoveSensitvity = MoveSensitivity * currentZoomPercentage;

        if (Input.GetKey(KeyCode.A))
            targetPos.x -= trueMoveSensitvity * Time.deltaTime;
        else if (Input.GetKey(KeyCode.D))
            targetPos.x += trueMoveSensitvity * Time.deltaTime;

        if (Input.GetKey(KeyCode.W))
            targetPos.y += trueMoveSensitvity * Time.deltaTime;
        else if (Input.GetKey(KeyCode.S))
            targetPos.y -= trueMoveSensitvity * Time.deltaTime;

        cameraObject.transform.position = targetPos;
    }

    private void Zooming()
    {
        if (reserveRadiusShortcut &&
            Input.GetKey(KeyCode.R))
        {
            return;
        }

        float currentZoom = camera2.orthographicSize;
        currentZoom += Input.GetAxis("Mouse ScrollWheel") * -sensitivity;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        camera2.orthographicSize = currentZoom;

        currentZoomPercentage = currentZoom / maxZoom;
    }
}