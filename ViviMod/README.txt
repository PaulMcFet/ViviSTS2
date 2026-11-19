Vivi elemental evolution patch (source only; not compiled).

Copy ViviModCode/Cards/*.cs over matching project files and ViviMod/localization/eng/cards.json over localisation. Back up originals first.

Fire -> Fira -> Firaga; Blizzard -> Blizzara -> Blizzaga; Thunder -> Thundara -> Thundaga, each via two upgrades. Display names omit +.

Legacy evolved classes are retained as Event rarity for older save compatibility, rather than deleted. New normal rewards should only offer the base spell classes; verify BaseLib reward filtering.

IMPORTANT: This patch has not been compiled against your local game assemblies. Build and report any errors.

Balance: Fire 8/12/20, cost 1/1/2, final +8 damage during Trance; Blizzard 6/9/12 damage, 1/2/2 Weak, 3/5/8 Block, final AoE, cost 1/1/2; Thunder 4x2/5x3/6x4, cost 1/1/2.

Note: the base card identity is unchanged and its localisation description uses tier-dependent variables. Trance copies inherit the card upgrade level if existing cloning copies state.
