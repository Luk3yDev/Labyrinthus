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
    public float theEvilThreshold = 0.0005f;
    [SerializeField] RenderTexture screen;
    float fieldOfViewRad;
    float startAngle;
    float viewAngleRad;
    Texture2D screenTexture;
    bool renderIn2D = false;

    private void Awake()
    {
        fieldOfViewRad = fieldOfView * Mathf.Deg2Rad;
        screenTexture = new Texture2D(resolution,
            yResolution,
            TextureFormat.RGB24, 
            false);

        Cursor.lockState = CursorLockMode.Locked;
    }

    ContactFilter2D contactFilter;
    private void Start()
    {
        contactFilter = new ContactFilter2D
        {
            useTriggers = false,
            layerMask = LayerMask.GetMask("Wall")
        };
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
        if (Keyboard.current.aKey.isPressed &&
            CollisionCheck(transform.position + transform.up * speed * Time.deltaTime))
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }
        if (Keyboard.current.dKey.isPressed &&
            CollisionCheck(transform.position - transform.up * speed * Time.deltaTime))
        {
            transform.position -= transform.up * speed * Time.deltaTime;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
            renderIn2D = !renderIn2D;

        float rotationVector = Mouse.current.delta.x.value;
        transform.Rotate(Vector3.forward * rotationVector * turnSpeed);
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
                viewDistance,
                contactFilter.layerMask);

            float distance = viewDistance;
            if (hit.collider != null)
            {
                distance = hit.distance;
            }

            float invDistance = 1 - (distance / viewDistance);

            Color color = new Color(invDistance, invDistance, invDistance, 1);
            // apply the evil threshold to step the ray slighty more, to get the color of the tile
            Vector3Int tilePosHit = mazeTilemap.WorldToCell(hit.point + new Vector2(dirX, dirY) * theEvilThreshold);

            if (mazeTilemap.GetTile(tilePosHit) != null)
                color *= mazeTilemap.GetColor(tilePosHit);

            if (Vector3.Dot(hit.normal, Vector3.up) > 0.99f)
                color *= 0.6f;
            if (Vector3.Dot(hit.normal, Vector3.down) > 0.99f)
                color *= 0.6f;

            Debug.DrawRay(transform.position, new Vector2(dirX, dirY) * distance, color, 0.01f);

            if (renderIn2D)
                distance *= Mathf.Cos(currentAngle - viewAngleRad);

            for (int y = 0; y < screenTexture.height; y++)
            {
                screenTexture.SetPixel(resolution - 1 - i, y, color);

                // Debug Standard 2D Raycast
                if (renderIn2D)
                {
                    float height = screenTexture.height / (distance * 0.1f);
                    if (y < (screenTexture.height - height) / 2f || y > (screenTexture.height + height) / 2f)
                    {
                        screenTexture.SetPixel(resolution - 1 - i, y, Color.black);
                    }
                }
            }
        }
        screenTexture.Apply();
        Graphics.Blit(screenTexture, screen);
    }

    bool CollisionCheck(Vector3 positionToGoTo)
    {
        bool canIGoThere = false;

        if (!Physics2D.OverlapCircle(positionToGoTo, playerRadius, contactFilter.layerMask))
        {
            canIGoThere = true;
        }

        return canIGoThere;
    }
}
