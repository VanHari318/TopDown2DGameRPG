using UnityEngine;
using UnityEngine.SceneManagement;
public enum BattleState
{
    Start,
    PlayerTurn,
    EnemyTurn,
    Win,
    Lose
}
public class BattleSystem : MonoBehaviour
{
    public BattleState state;
    public int sceneIndex;
    public GameObject playerPrefab;
    public GameObject enemyPrefab;
    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;
    public Unit playerUnit;
    public Unit enemyUnit;
    public HUD playerHUD;
    public HUD enemyHUD;

    private void Start()
    {
        state = BattleState.Start;
        SetupBattle();
    }
    private void SetupBattle()
    {
        var playerGo = Instantiate(playerPrefab, playerSpawnPoint);
        playerUnit = playerGo.GetComponent<Unit>();
        var enemyGo =  Instantiate(enemyPrefab, enemySpawnPoint);
        enemyUnit = enemyGo.GetComponent<Unit>();
        playerHUD.SetHUD(playerUnit);
        enemyHUD.SetHUD(enemyUnit);
        state = BattleState.PlayerTurn;
        PlayerTurn();
    }
    public void PlayerTurn()
    {
        Debug.Log("Player's Turn");
        playerHUD.UpDateHealth(playerUnit);
        enemyHUD.UpDateHealth(enemyUnit);
    }
    public void EnemyTurn()
    {
        Debug.Log("Enemy's Turn");
        playerHUD.UpDateHealth(playerUnit);
        enemyHUD.UpDateHealth(enemyUnit);
    }
    public void Win()
    {
        Debug.Log("You Win!");
        playerHUD.UpDateHealth(playerUnit);
        enemyHUD.UpDateHealth(enemyUnit);
        SceneManager.LoadScene(sceneIndex);
    }
}
