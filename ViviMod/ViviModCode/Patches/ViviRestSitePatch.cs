
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.RestSite;
using System.Reflection;

namespace ViviMod.ViviModCode.Patches;

[HarmonyPatch(typeof(NRestSiteCharacter), nameof(NRestSiteCharacter.Create))]
[HarmonyPriority(Priority.First)]
public static class ViviRestSitePatch
{
    [HarmonyPrefix]
    public static bool Prefix(
        Player player,
        int characterIndex,
        ref NRestSiteCharacter __result)
    {
        GD.Print("[ViviMod] Rest Site Harmony prefix EXECUTED");

        // Do not interfere with other characters.
        if (player.Character is not global::ViviMod.ViviModCode.Character.ViviMod)
            return true;

        GD.Print("[ViviMod] Creating custom Rest Site character");

        var character = new NRestSiteCharacter
        {
            Name = "ViviRestSite"
        };

        // Required scene hierarchy.
        var controlRoot = new Control
        {
            Name = "ControlRoot"
        };

        character.AddChild(controlRoot);

        var hitbox = new Control
        {
            Name = "Hitbox",
            UniqueNameInOwner = true,
            Size = new Vector2(180, 220),
            MouseFilter = Control.MouseFilterEnum.Stop
        };

        controlRoot.AddChild(hitbox);
        hitbox.Owner = character;

        var reticle = new NSelectionReticle
        {
            Name = "SelectionReticle",
            UniqueNameInOwner = true,
            Size = hitbox.Size,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        controlRoot.AddChild(reticle);
        reticle.Owner = character;

        var leftAnchor = new Control
        {
            Name = "ThoughtBubbleLeft",
            UniqueNameInOwner = true,
            Position = new Vector2(40, -150)
        };

        controlRoot.AddChild(leftAnchor);
        leftAnchor.Owner = character;

        var rightAnchor = new Control
        {
            Name = "ThoughtBubbleRight",
            UniqueNameInOwner = true,
            Position = new Vector2(140, -150)
        };

        controlRoot.AddChild(rightAnchor);
        rightAnchor.Owner = character;

        // Load SpriteFrames directly.
        // This avoids instantiating ViviFireside.tscn,
        // which previously triggered BaseLib conversion.
        const string framesPath =
            "res://Assets/Animations/ViviFiresideFrames.tres";

        GD.Print("[ViviMod] Loading Rest Site frames: " + framesPath);
        GD.Print("[ViviMod] Frames exist: " +
                 ResourceLoader.Exists(framesPath));

        var frames = GD.Load<SpriteFrames>(framesPath);

        if (frames == null)
        {
            GD.PrintErr("[ViviMod] Failed to load Rest Site frames");
            character.Free();
            return true;
        }

        if (!frames.HasAnimation("ViviFireside"))
        {
            GD.PrintErr("[ViviMod] ViviFireside animation not found");
            character.Free();
            return true;
        }

        // Create Vivi's animated sprite.
        var sprite = new AnimatedSprite2D
        {
            Name = "AnimatedSprite2D",
            SpriteFrames = frames,
            Position = new Vector2(-2, -4),
            Scale = new Vector2(4.083f, 4f),
            Offset = new Vector2(0, -40),
            FlipH = true
        };

        controlRoot.AddChild(sprite);
        sprite.Owner = character;

        sprite.Play("ViviFireside");

        GD.Print("[ViviMod] Rest Site animation started successfully");

        // Access the private initialization members.
        var playerProperty =
            typeof(NRestSiteCharacter).GetProperty(
                "Player",
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic
            );

        var indexField =
            typeof(NRestSiteCharacter).GetField(
                "_characterIndex",
                BindingFlags.Instance |
                BindingFlags.NonPublic
            );

        if (playerProperty == null || indexField == null)
        {
            GD.PrintErr(
                "[ViviMod] Could not find Rest Site initialization members"
            );

            character.Free();
            return true;
        }

        // Initialize the Rest Site character.
        playerProperty.SetValue(character, player);
        indexField.SetValue(character, characterIndex);

        GD.Print("[ViviMod] Rest Site character initialized successfully");

        __result = character;

        // Skip the game's original Create method.
        return false;
    }
}
