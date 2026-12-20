using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Watches the travel gates: pressing E at a gate moves the hero to the next
/// area, or explains why a locked gate will not open. When a gate's
/// requirements are met, its drawn door slides open.
/// </summary>
public class GateManager : MonoBehaviour
{
    private const float GateRange = 2.0f;

    private static GateManager instance;

    private WorldLayout trackedLayout;
    private readonly List<bool> openedGates = new List<bool>();

    public static void Create()
    {
        instance = new GameObject("GateManager").AddComponent<GateManager>();
    }

    private void Update()
    {
        SyncGateVisuals();

        if (GameState.GameplayPaused) return;
        if (!GameInput.InteractPressed()) return;

        AreaManager area = AreaManager.Instance;
        if (area == null || area.Layout == null) return;
        Transform hero = GameState.HeroTransform;
        if (hero == null) return;

        GateDef nearest = default(GateDef);
        float nearestDistance = float.MaxValue;
        bool found = false;
        foreach (GateDef gate in area.Layout.Gates)
        {
            float distance = Vector2.Distance(hero.position, gate.Position);
            if (distance <= GateRange && distance < nearestDistance)
            {
                nearest = gate;
                nearestDistance = distance;
                found = true;
            }
        }
        if (!found) return;

        if (MissingFlag(nearest) != null)
        {
            GameState.ShowMessage(nearest.LockedHint.Length > 0 ? nearest.LockedHint : "The way is locked.");
            return;
        }
        if (nearest.TargetArea.Length == 0)
        {
            GameState.ShowMessage("The road east opens in a future update - for now, this is the end of the thicket!");
            return;
        }
        AreaManager.SwitchTo(nearest.TargetArea, nearest.Arrival);
    }

    /// <summary>Returns the first requirement the hero has not met yet.</summary>
    private static string MissingFlag(GateDef gate)
    {
        if (gate.RequiresFlag.Length > 0 && !GameState.HasFlag(gate.RequiresFlag)) return gate.RequiresFlag;
        if (gate.RequiresFlagB.Length > 0 && !GameState.HasFlag(gate.RequiresFlagB)) return gate.RequiresFlagB;
        return null;
    }

    /// <summary>Whenever a gate's requirements are met, slide its drawn door
    /// open - the world should show the gate opening, not just imply it.</summary>
    private void SyncGateVisuals()
    {
        AreaManager area = AreaManager.Instance;
        if (area == null || area.Layout == null) return;

        if (area.Layout != trackedLayout)
        {
            trackedLayout = area.Layout;
            openedGates.Clear();
            for (int i = 0; i < area.Layout.Gates.Count; i++) openedGates.Add(false);
        }

        for (int i = 0; i < area.Layout.Gates.Count; i++)
        {
            if (openedGates[i]) continue;
            GateDef gate = area.Layout.Gates[i];
            if (MissingFlag(gate) != null) continue;

            openedGates[i] = true;
            GameObject prop = GameObject.Find("Gate" + i);
            if (prop != null)
            {
                GateVisual visual = prop.GetComponent<GateVisual>();
                if (visual != null) visual.Open();
            }
        }
    }
}
