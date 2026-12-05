using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

public class GameControllerScript : MonoBehaviour
{
    public static GameControllerScript instance;
    private void Awake()
    {
        if(instance != null)
        {
            Destroy(this);
        }
        instance = this;
    }
    public GameObject player;
    public List<BaseEnemyController> charmedEnemies = new List<BaseEnemyController>();
    public DialogueUIController dialogueUIController;
    public InGameUIController gameUIController;
    public bool DetectPair(BaseEnemyController enemy)
    {
        foreach(BaseEnemyController e in charmedEnemies)
        {
            if(!e.enabled || !enemy.enabled)
            {
                continue;
            }
            if(e == enemy || e.type != enemy.type)
            {
                continue;
            }
            e.OnPairTo(enemy);
            enemy.OnPairedTo(e);
            return true;
        }
        return false;
    }

    public void LogCharmedEnemy(BaseEnemyController enemy)
    {
        if (charmedEnemies.Contains(enemy))
        {
            return;
        }
        charmedEnemies.Add(enemy);
    }

    public void UnlogCharmedEnemy(BaseEnemyController enemy)
    {
        if (!charmedEnemies.Contains(enemy))
        {
            return;
        }
        charmedEnemies.Remove(enemy);
    }

    public void BeginDialogueScreen(BaseEnemyController monster1, BaseEnemyController monster2)
    {
        //pause game
        if (dialogueUIController.isInTimeout())
        {
            return;
        }
        PauseController.instance.SetDialoguePause(true);
        dialogueUIController.BeginDialogue(monster1, monster2);
    }

    public void GrantItem(MonsterAbiliityData data)
    {
        player.GetComponent<MonsterAbiliityController>().abilityList.Add(data);
    }

    public void ExitDialogueScreen()
    {
        dialogueUIController.ExitDialogue();
        PauseController.instance.SetDialoguePause(false);
        //unpause game
    }
}
