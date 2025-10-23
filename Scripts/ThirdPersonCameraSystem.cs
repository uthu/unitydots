using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;
using Unity.Transforms;

[UpdateInGroup(typeof(SimulationSystemGroup))]
public partial class ThirdPersonCameraSystem : SystemBase
{
    private float yaw = 0f;
    private float pitch = 20f;
    private float distance = 6f;
    private bool cursorLocked = true;

    // Settings
    private float minDistance = 2f;
    private float maxDistance = 12f;
    private float height = 2f;
    private float sensitivity = 3f;
    private float zoomSpeed = 2f;
    private float smoothSpeed = 10f;

    protected override void OnUpdate()
    {
        // Cursor handling
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorLocked = !cursorLocked;
            Cursor.visible = !cursorLocked;
            Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
        }

        float dt = (float)SystemAPI.Time.DeltaTime;

        // Input
        if (cursorLocked)
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            pitch = math.clamp(pitch, -40f, 75f);
        }

        // Zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = math.clamp(distance - scroll, minDistance, maxDistance);

        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        // Query all cameras with CameraRotation and CameraTarget
        var query = SystemAPI.QueryBuilder()
            .WithAll<CameraRotation, CameraTarget>()
            .Build();
        foreach (var (rotation, target, cameraEntity)
                 in SystemAPI.Query<RefRW<CameraRotation>, RefRO<CameraTarget>>()
                             .WithEntityAccess())
        {
            if (!SystemAPI.Exists(target.ValueRO.TargetEntity))
                continue;

            LocalTransform playerTransform = SystemAPI.GetComponent<LocalTransform>(target.ValueRO.TargetEntity);
            float3 targetPos = playerTransform.Position + new float3(0, height, 0);

            quaternion camRot = quaternion.EulerXYZ(math.radians(new float3(pitch, yaw, 0)));
            float3 offset = math.rotate(camRot, new float3(0, 0, -distance));
            float3 desiredPos = targetPos + offset;

            Camera mainCam = Camera.main;
            if (mainCam == null) return;

            mainCam.transform.position = Vector3.Lerp(
                mainCam.transform.position,
                (Vector3)desiredPos,
                dt * smoothSpeed
            );

            mainCam.transform.rotation = Quaternion.LookRotation(
                (Vector3)(targetPos - (float3)mainCam.transform.position)
            );

            //  Update ECS rotation safely
            rotation.ValueRW.Value = mainCam.transform.rotation;
        }

    }
}
