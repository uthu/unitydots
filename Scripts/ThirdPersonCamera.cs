using UnityEngine;
using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Camera Settings")]
    public float distance = 6f;
    public float minDistance = 2f;
    public float maxDistance = 12f;
    public float height = 2f;
    public float sensitivity = 3f;
    public float zoomSpeed = 2f;
    public float smoothSpeed = 10f;

    private float yaw;
    private float pitch = 20f;
    private bool cursorLocked = true;

    void Start()
    {
        LockCursor(true);
    }

    void LateUpdate()
    {
        HandleCursorLock();

        var world = World.DefaultGameObjectInjectionWorld;
        if (world == null) return;

        var entityManager = world.EntityManager;
        var query = entityManager.CreateEntityQuery(typeof(Player), typeof(LocalTransform));
        if (query.IsEmpty) return;

        var player = query.GetSingletonEntity();
        var playerTransform = entityManager.GetComponentData<LocalTransform>(player);

        // --- Mouse rotation only when cursor is locked ---
        if (cursorLocked)
        {
            float mouseX = Input.GetAxis("Mouse X") * sensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * sensitivity;
            yaw += mouseX;
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, -40f, 75f);
        }

        // --- Zoom ---
        float scroll = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance - scroll, minDistance, maxDistance);

        // --- Calculate camera position ---
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 targetPos = (Vector3)playerTransform.Position + Vector3.up * height;
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        Vector3 desiredPos = targetPos + offset;

        // --- Smooth follow ---
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        mainCam.transform.position = Vector3.Lerp(mainCam.transform.position, desiredPos, Time.deltaTime * smoothSpeed);
        mainCam.transform.LookAt(targetPos);
    }


    private void HandleCursorLock()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            LockCursor(!cursorLocked);
    }

    private void LockCursor(bool locked)
    {
        cursorLocked = locked;
        Cursor.visible = !locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
    }
}
