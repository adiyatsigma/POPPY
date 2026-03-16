using UnityEngine;

public class GrabPackHand : MonoBehaviour
{
    public GameObject handPrefab; // Префаб ладошки
    public Transform shootPoint;  // Точка вылета (дуло)
    public float launchSpeed = 20f;
    public float maxDistance = 10f;

    private GameObject currentHand;
    private bool isLaunched = false;
    private LineRenderer rope; // Для визуализации троса

    void Start()
    {
        rope = gameObject.AddComponent<LineRenderer>();
        rope.startWidth = 0.05f;
        rope.endWidth = 0.05f;
        rope.enabled = false;
    }

    void Update()
    {
        // ЛКМ для выстрела
        if (Input.GetMouseButtonDown(0) && !isLaunched)
        {
            LaunchHand();
        }

        // ПКМ для возврата
        if (Input.GetMouseButtonDown(1) && isLaunched)
        {
            ReturnHand();
        }

        if (isLaunched && currentHand != null)
        {
            UpdateRope();
        }
    }

    void LaunchHand()
    {
        isLaunched = true;
        currentHand = Instantiate(handPrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody rb = currentHand.GetComponent<Rigidbody>();
        rb.velocity = shootPoint.forward * launchSpeed;
        rope.enabled = true;
    }

    void UpdateRope()
    {
        rope.SetPosition(0, shootPoint.position);
        rope.SetPosition(1, currentHand.transform.position);

        // Если рука улетела слишком далеко — возвращаем
        if (Vector3.Distance(shootPoint.position, currentHand.transform.position) > maxDistance)
        {
            ReturnHand();
        }
    }

    void ReturnHand()
    {
        Destroy(currentHand);
        isLaunched = false;
        rope.enabled = false;
    }
}