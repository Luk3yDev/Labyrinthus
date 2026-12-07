using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.Tilemaps;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float turnSpeed = 2f;
    [SerializeField] Tilemap mazeTilemap;
    [SerializeField] int resolution;
    [SerializeField] int yResolution;
    [SerializeField] float fieldOfView = 70f;
    [SerializeField] float viewDistance = 5f;
    [SerializeField] float playerRadius = 0.5f;
    [SerializeField] RenderTexture screen;
    float fieldOfViewRad;
    float startAngle;
    float viewAngleRad;
    Texture2D screenTexture;

    private void Awake()
    {
        fieldOfViewRad = fieldOfView * Mathf.Deg2Rad;
        screenTexture = new Texture2D(resolution,
            yResolution,
            TextureFormat.RGB24, 
            false);

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Keyboard.current.wKey.isPressed && 
            CollisionCheck(transform.position + transform.right * speed * Time.deltaTime))
        {
            transform.position += transform.right * speed * Time.deltaTime;
        }
        if (Keyboard.current.sKey.isPressed &&
            CollisionCheck(transform.position - transform.right * speed * Time.deltaTime))
        {
            transform.position -= transform.right * speed * Time.deltaTime;
        }

        float rotationVector = Mouse.current.delta.x.value;
        transform.Rotate(Vector3.forward * rotationVector * turnSpeed * Time.deltaTime);
        viewAngleRad = transform.eulerAngles.z * Mathf.Deg2Rad;

        startAngle = viewAngleRad - (fieldOfViewRad / 2f);
        float angleStep = resolution > 1 ? fieldOfViewRad / (resolution - 1) : 0;

        for (int i = 0; i < resolution; i++)
        {
            float currentAngle = startAngle + (i * angleStep);

            float dirX = Mathf.Cos(currentAngle);
            float dirY = Mathf.Sin(currentAngle);

            RaycastHit2D hit = Physics2D.Raycast(transform.position, 
                new Vector2(dirX, dirY), 
                viewDistance);

            float distance = viewDistance;
            if (hit.collider != null)
            {
                distance = hit.distance;
            }
            float invDistance = 1 - (distance / viewDistance);

            Color color = new Color(invDistance, invDistance, invDistance, 1);
            Vector3Int tilePosHit = mazeTilemap.WorldToCell(hit.point + new Vector2(dirX, dirY) * 0.0002f);

            if (mazeTilemap.GetTile(tilePosHit) != null)
                color *= mazeTilemap.GetColor(tilePosHit);

            if (Vector3.Dot(hit.normal, Vector3.up) > 0.99f)
                color *= 0.6f;
            if (Vector3.Dot(hit.normal, Vector3.down) > 0.99f)
                color *= 0.6f;

            Debug.DrawRay(transform.position, new Vector2(dirX, dirY) * distance, color, 0.01f);

            for (int y = 0; y < screenTexture.height; y++)
            {
                screenTexture.SetPixel(resolution - 1 - i, y, color);

                // Debug Standard 2D Raycast
                /*
                float height = screenTexture.height / (distance * 0.1f);
                if (y < (screenTexture.height - height) / 2f || y > (screenTexture.height + height) / 2f)
                {
                    screenTexture.SetPixel(resolution - 1 - i, y, Color.black);
                }
                */
                
            }
        }
        screenTexture.Apply();
        Graphics.Blit(screenTexture, screen);
    }

    bool CollisionCheck(Vector3 positionToGoTo)
    {
        bool canIGoThere = false;

        if (!Physics2D.OverlapCircle(positionToGoTo, playerRadius))
        {
            canIGoThere = true;
        }

        return canIGoThere;
    }
}
