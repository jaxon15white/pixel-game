using UnityEngine;

/// <summary>
/// The Guide's bounty quests (Q19): accept a bounty, defeat the target
/// animals anywhere, return to the Guide to claim the tokens. Bounties
/// cycle through the list, and progress is saved with the slot.
/// </summary>
public static class Quests
{
    public class Def
    {
        public readonly Enemy.Kind Target;
        public readonly int Count;
        public readonly int Reward;
        public readonly string Text;

        public Def(Enemy.Kind target, int count, int reward, string text)
        {
            Target = target;
            Count = count;
            Reward = reward;
            Text = text;
        }
    }

    public static readonly Def[] All =
    {
        new Def(Enemy.Kind.Goblin, 4, 30, "Goblin raiders sneak from Darkling Woods. Cull 4 of them."),
        new Def(Enemy.Kind.Wolf, 5, 25, "Wolves stalk the meadow paths. Cull 5 of them."),
        new Def(Enemy.Kind.Bear, 3, 35, "Bears have grown bold. Cull 3 of them."),
        new Def(Enemy.Kind.Slime, 6, 20, "Slimes ooze everywhere. Clean up 6 of them."),
        new Def(Enemy.Kind.Boar, 3, 30, "Boars thunder through Gustfall Thicket. Cull 3 of them."),
        new Def(Enemy.Kind.Wasp, 4, 28, "Wasps dive at travelers in the thicket. Squash 4 of them."),
    };

    public const int StateNone = 0;
    public const int StateAccepted = 1;
    public const int StateReady = 2;

    public static Def Current()
    {
        return All[Mathf.Clamp(GameState.QuestIndex, 0, All.Length - 1)];
    }

    public static void Accept()
    {
        Def def = Current();
        GameState.QuestState = StateAccepted;
        GameState.QuestRemaining = def.Count;
        SaveSystem.Save(GameState.CurrentSlot);
        GameState.ShowMessage("Bounty accepted: " + def.Count + " " + TargetName(def) + ".");
    }

    /// <summary>Called by Enemy.Die - every kill anywhere can count.</summary>
    public static void OnKill(Enemy.Kind kind)
    {
        if (GameState.QuestState != StateAccepted) return;
        if (Current().Target != kind) return;

        GameState.QuestRemaining -= 1;
        if (GameState.QuestRemaining <= 0)
        {
            GameState.QuestRemaining = 0;
            GameState.QuestState = StateReady;
            GameState.ShowMessage("Bounty fulfilled - return to the Guide for your tokens!");
        }
    }

    public static void Claim()
    {
        if (GameState.QuestState != StateReady) return;
        Def def = Current();
        GameState.Tokens += def.Reward;
        GameState.QuestIndex = (GameState.QuestIndex + 1) % All.Length;
        GameState.QuestState = StateNone;
        GameState.QuestRemaining = 0;
        SaveSystem.Save(GameState.CurrentSlot);
        GameState.ShowMessage("+" + def.Reward + " tokens! The Guide has another bounty.");
    }

    public static string TargetName(Def def)
    {
        return def.Target.ToString().ToLower() + "s";
    }
}
