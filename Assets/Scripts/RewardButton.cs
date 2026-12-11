using System;
using TMPro;
using UnityEngine;

public class RewardButton : MonoBehaviour
{
    public enum Reward
    {
        RewardOne,   // double current money
        RewardTwo,   // quadruple current money
        RewardThree  // x2 - x4 money boost for 5 mins (random int: 2, 3, or 4)
    }

    private const float CooldownDuration = 300.0f;

    private PlayerWallet wallet;
    private TMP_Text rewardLabel;
    private float cooldown = CooldownDuration;
    private bool canUse = true;

    public GameObject player;
    public Reward rewardOption;

    Vector3 SpawnPoint;

    private void Start()
    {
        rewardLabel = GetComponentInChildren<TMP_Text>();
        wallet = FindAnyObjectByType<PlayerWallet>();
        canUse = true;
        SpawnPoint = FindAnyObjectByType<RespawnTrigger>().respawnPoint;
    }

    private void Update()
    {
        if (rewardLabel == null) { return; }

        if (canUse)
        {
            switch (rewardOption)
            {
                case Reward.RewardOne:
                    rewardLabel.text = "Double your current cash";
                    break;

                case Reward.RewardTwo:
                    rewardLabel.text = "Quadruple your current cash";
                    break;

                case Reward.RewardThree:
                    rewardLabel.text = "x2 - x4 money boost for 5 minutes";
                    break;
            }
        }
        else
        {
            cooldown -= Time.deltaTime;

            if (cooldown <= 0f)
            {
                cooldown = CooldownDuration;
                canUse = true;
            }
            else
            {
                TimeSpan time = TimeSpan.FromSeconds(cooldown);
                string formattedTime = time.ToString(@"m\:ss");
                rewardLabel.text = $"Button on cooldown for {formattedTime}";
            }
        }
    }

    private void startCooldown()
    {
        cooldown = CooldownDuration;
        canUse = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) { return; }
        if (!canUse || wallet == null) { return; }

        switch (rewardOption)
        {
            case Reward.RewardOne:
                wallet.SetMoney(wallet.money * 2);
                break;

            case Reward.RewardTwo:
                wallet.SetMoney(wallet.money * 4);
                break;

            case Reward.RewardThree:
                wallet.ApplyMoneyBoost(UnityEngine.Random.Range(2, 5), 300.0f);
                break;
        }

        other.transform.parent.position = SpawnPoint;
        startCooldown();
    }
}