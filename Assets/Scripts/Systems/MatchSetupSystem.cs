using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchSetupSystem : MonoBehaviour
{
    private void Start()
    {
        // Heal HP
        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Blood Bowl"))
        {
            GameDataManager.Instance.CurrentHeroHP += 2;
            if (GameDataManager.Instance.CurrentHeroHP > GameDataManager.Instance.MaxHeroHP)
            {
                GameDataManager.Instance.CurrentHeroHP = GameDataManager.Instance.MaxHeroHP;
            }
        }
        
        if (GameDataManager.Instance.indexEnemy == 2)
        {
            if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Pulsing Behemoth Heart"))
                {
                GameDataManager.Instance.CurrentHeroHP += 25;
                if (GameDataManager.Instance.CurrentHeroHP > GameDataManager.Instance.MaxHeroHP)
                {
                    GameDataManager.Instance.CurrentHeroHP = GameDataManager.Instance.MaxHeroHP;
                }
            }
        }

        // Setup Hero
        HeroSystem.Instance.Setup(GameDataManager.Instance.heroData);
 
        // Setup Enemies
        if (GameDataManager.Instance != null && GameDataManager.Instance.NextEncounter.Count > 0)
        {
            EnemySystem.Instance.Setup(GameDataManager.Instance.NextEncounter);
        }
        
        CardSystem.Instance.Setup(GameDataManager.Instance.CurrentDeck);
        if (GameDataManager.Instance.RelicDatas != null)
        {
            foreach (RelicData relicData in GameDataManager.Instance.RelicDatas)
            {
                RelicSystem.Instance.AddRelic(new Relic(relicData));
            }
        }

        if (GameDataManager.Instance.ScrollDatas != null)
        {
            foreach (ScrollData scrollData in GameDataManager.Instance.ScrollDatas)
            {
                ScrollSystem.Instance.AddScroll(new Scroll(scrollData));
            }
        }


        if (GameDataManager.Instance != null)
        {
            if (GameDataManager.Instance.HasRelic("Cursed Tome") && GameDataManager.Instance.HasRelic("Spell Book"))
            {
                DrawCardsGA drawCardsGA = new(9);
                ActionSystem.Instance.Perform(drawCardsGA);
            } else if (GameDataManager.Instance.HasRelic("Cursed Tome") || GameDataManager.Instance.HasRelic("Spell Book"))
            {
                if (GameDataManager.Instance.HasRelic("Spell Book +"))
                {
                    DrawCardsGA drawCardsGA = new(8);
                    ActionSystem.Instance.Perform(drawCardsGA);
                } else
                {
                    DrawCardsGA drawCardsGA = new(7);
                    ActionSystem.Instance.Perform(drawCardsGA);
                }
            }
            else
            {
                DrawCardsGA drawCardsGA = new(5);
                ActionSystem.Instance.Perform(drawCardsGA);
            }
        } 

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Fossilized Armor"))
        {
            HeroSystem.Instance.HeroView.AddStatusEffect(StatusEffectType.ARMOR, 10, HeroSystem.Instance.HeroView);
        }

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Sapphire Ring"))
        {
            ManaSystem.Instance.GainMana(1);
        }

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Developer's Diary"))
        {
            ManaSystem.Instance.GainMana(1);
        }

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Dagger"))
        {
            List<EnemyView> enemies = EnemySystem.Instance.Enemies;
            foreach (EnemyView enemy in enemies)
            {
                enemy.AddStatusEffect(StatusEffectType.BLEED, 2, enemy);
            }
        }

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Dagger +"))
        {
            List<EnemyView> enemies = EnemySystem.Instance.Enemies;
            foreach (EnemyView enemy in enemies)
            {
                enemy.AddStatusEffect(StatusEffectType.BLEED, 4, enemy);
            }
        }

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Iron Dagger"))
        {
            HeroSystem.Instance.HeroView.AddStatusEffect(StatusEffectType.STRENGTH, 1, HeroSystem.Instance.HeroView);
        }

        if (GameDataManager.Instance != null && GameDataManager.Instance.HasRelic("Swift Boots"))
        {
            HeroSystem.Instance.HeroView.AddStatusEffect(StatusEffectType.DEXTERITY, 1, HeroSystem.Instance.HeroView);
        }

        TurnBanner.Begin();
        StartCoroutine(ShowTutorialWhenReady());
    }

    // The first battle explains the screen, once the opening hand has been dealt.
    private IEnumerator ShowTutorialWhenReady()
    {
        if (TutorialPanel.HasSeen("Battle")) yield break;
        yield return new WaitForSeconds(0.5f);
        while (ActionSystem.Instance != null && ActionSystem.Instance.IsPerforming) yield return null;
        yield return new WaitForSeconds(0.3f);
        TutorialPanel.ShowOnce("Battle", TutorialPanel.BattleSteps());
    }
}
