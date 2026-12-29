using System.Linq;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace QoLPHOENIXf20
{
	public class TerraprismaBagItem : GlobalItem
	{
		public override void ModifyItemLoot(Item item, ItemLoot itemLoot)
		{
			if (item.type != ItemID.FairyQueenBossBag)
			{
				return;
			}

			foreach (IItemDropRule rule in itemLoot.Get())
			{
				if (rule is not OneFromOptionsNotScaledWithLuckDropRule oneFrom
					|| !oneFrom.dropIds.Contains(ItemID.PiercingStarlight)
					|| !oneFrom.dropIds.Contains(ItemID.FairyQueenMagicItem))
				{
					continue;
				}

				itemLoot.Remove(rule);

				// Enabled: Terraprisma joins the weapon pool, making each option a 20% drop.
				int[] enabledDropIds = oneFrom.dropIds.Contains(ItemID.EmpressBlade)
					? oneFrom.dropIds
					: oneFrom.dropIds.Append(ItemID.EmpressBlade).ToArray();

				LeadingConditionRule enabled = new(new TerraprismaBagDropCondition(true));
				enabled.OnSuccess(new OneFromOptionsNotScaledWithLuckDropRule(
					oneFrom.chanceDenominator,
					oneFrom.chanceNumerator,
					enabledDropIds));
				itemLoot.Add(enabled);

				// Disabled: restore the vanilla weapon pool.
				LeadingConditionRule disabled = new(new TerraprismaBagDropCondition(false));
				disabled.OnSuccess(oneFrom);
				itemLoot.Add(disabled);
				return;
			}

			Mod.Logger.Warn("Could not find Empress of Light's weapon drop pool; Terraprisma bag loot change skipped.");
		}
	}

	public class TerraprismaBagNPC : GlobalNPC
	{
		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
		{
			if (npc.type != NPCID.HallowBoss)
			{
				return;
			}

			bool removed = false;

			foreach (IItemDropRule rule in npcLoot.Get())
			{
				if (rule is LeadingConditionRule leading && leading.condition is Conditions.EmpressOfLightIsGenuinelyEnraged)
				{
					npcLoot.Remove(rule);
					removed = true;
					break;
				}
			}

			if (!removed)
			{
				Mod.Logger.Warn("Could not find the raw daytime Terraprisma drop rule; raw drop changes skipped.");
				return;
			}

			// Enabled: Classic has no treasure bag, so preserve the raw daytime drop there.
			LeadingConditionRule enabled = new(new TerraprismaBagDropCondition(true));
			LeadingConditionRule notExpert = new(new Conditions.NotExpert());
			LeadingConditionRule classicEnraged = new(new Conditions.EmpressOfLightIsGenuinelyEnraged());
			classicEnraged.OnSuccess(ItemDropRule.Common(ItemID.EmpressBlade));
			notExpert.OnSuccess(classicEnraged);
			enabled.OnSuccess(notExpert);
			npcLoot.Add(enabled);

			// Disabled: restore the vanilla raw daytime drop in every difficulty.
			LeadingConditionRule disabled = new(new TerraprismaBagDropCondition(false));
			LeadingConditionRule enraged = new(new Conditions.EmpressOfLightIsGenuinelyEnraged());
			enraged.OnSuccess(ItemDropRule.Common(ItemID.EmpressBlade));
			disabled.OnSuccess(enraged);
			npcLoot.Add(disabled);
		}
	}

	public sealed class TerraprismaBagDropCondition : IItemDropRuleCondition, IProvideItemConditionDescription
	{
		private readonly bool enabled;

		public TerraprismaBagDropCondition(bool enabled)
		{
			this.enabled = enabled;
		}

		private bool Active => ModContent.GetInstance<QoLPHOENIXf20Config>().TerraprismaBagDrop == enabled;

		public bool CanDrop(DropAttemptInfo info) => Active;

		public bool CanShowItemDropInUI() => Active;

		public string GetConditionDescription() => null;
	}
}
