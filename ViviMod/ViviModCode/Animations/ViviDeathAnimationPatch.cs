
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ViviMod.ViviModCode.Character;

namespace ViviMod.ViviModCode.Animations;

[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
public static class ViviDeathAnimationPatch
{
    [HarmonyPrefix]
    public static void Prefix(NCreature __instance)
    {
        // Only affect Vivi, not other characters or enemies.
        if (__instance.Entity?.Player?.Character is not global::ViviMod.ViviModCode.Character.ViviMod)
            return;

        var sprite = __instance.Body?
            .GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");

        if (sprite == null)
        {
            GD.PrintErr("[ViviMod] Death animation: sprite not found.");
            return;
        }

        if (!sprite.SpriteFrames.HasAnimation("Death"))
        {
            GD.PrintErr("[ViviMod] Death animation not found.");
            return;
        }

        GD.Print("[ViviMod] Playing Death animation.");

        // Use the existing offset as a starting point.
        // We can adjust this after testing in combat.
        sprite.Offset = new Vector2(0, -35);

        sprite.Play("Death");
    }
}
