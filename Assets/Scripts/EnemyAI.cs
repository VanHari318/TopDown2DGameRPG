using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    private enum State
    {
        Roaming
    }
    private float[] choices = { -1f, 0f, 1f };
    private State state;
    private EnemyPathFinding pathFinding;
    

    private void Awake()
    {
        pathFinding = GetComponent<EnemyPathFinding>();
        state = State.Roaming;
    }
    private void Start()
    {
        StartCoroutine(RoamingRoutine());
    }
    private IEnumerator RoamingRoutine()
    {
        while(state == State.Roaming)
        {
            Vector2 roampos = GetRoamingPos();
            pathFinding.MoveTo(roampos);
            yield return new WaitForSeconds(3f); // Wait for 2 seconds before moving to a new position
        }
    }
    private Vector2 GetRoamingPos()
    {
        float value1 = choices[Random.Range(0, choices.Length)];
        float value2 = choices[Random.Range(0, choices.Length)];
        return new Vector2(value1, value2).normalized;
    }
}
