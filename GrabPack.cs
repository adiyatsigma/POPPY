using UnityEngine;

public class GrabPack : MonoBehaviour {
    public GameObject leftHandPrefab; 
    public Transform shootPoint;
    private GameObject activeHand;

    void Update() {
        // Выстрел синей рукой на ЛКМ
        if (Input.GetMouseButtonDown(0)) {
            if (activeHand == null) ShootHand();
            else ReturnHand();
        }
    }

    void ShootHand() {
        activeHand = Instantiate(leftHandPrefab, shootPoint.position, shootPoint.rotation);
        // Добавь сюда код полета руки (AddForce)
    }

    void ReturnHand() {
        Destroy(activeHand);
    }
}