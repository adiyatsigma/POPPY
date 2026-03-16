using UnityEngine.AI;
using UnityEngine;

public class HuggyAI : MonoBehaviour {
    public Transform player;
    private NavMeshAgent agent;

    void Start() {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update() {
        // Хагги всегда знает, где ты, и идет к тебе
        agent.SetDestination(player.position);

        // Дистанция для скримера
        if (Vector3.Distance(transform.position, player.position) < 2f) {
            Debug.Log("ГЕЙМ ОВЕР! СКРИМЕР!");
            // Здесь включается анимация прыжка Хагги
        }
    }
}