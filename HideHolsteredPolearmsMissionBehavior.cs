using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.GauntletUI.Mission;

namespace HideHolsteredPolearms
{
	public class HideHolsteredPolearmsMissionBehavior : MissionBehavior
	{
		private readonly Dictionary<EquipmentIndex, MissionWeapon> _polearmsToHide;

		public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

		public HideHolsteredPolearmsMissionBehavior() => _polearmsToHide = new Dictionary<EquipmentIndex, MissionWeapon>();

		public override void AfterStart()
		{
			// Show the holstered polearms when the player opens the radial equipment menu.
			Mission.GetMissionBehavior<MissionGauntletMainAgentEquipmentControllerView>().OnEquipmentDropInteractionViewToggled += SetPolearmVisibility;
			Mission.GetMissionBehavior<MissionGauntletMainAgentEquipmentControllerView>().OnEquipmentEquipInteractionViewToggled += SetPolearmVisibility;
			Mission.OnItemDrop += OnItemDrop;
		}

		public override void OnAgentControllerSetToPlayer(Agent agent)
		{
			agent.OnMainAgentWieldedItemChange += UpdatePolearmsToHide;

			_polearmsToHide.Clear();
		}

		protected override void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
		{
			if (oldController == AgentControllerType.Player)
			{
				agent.OnMainAgentWieldedItemChange -= UpdatePolearmsToHide;

				_polearmsToHide.Clear();
			}
		}

		public override void OnObjectStoppedBeingUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			if (userAgent.IsMainAgent && usedObject is SpawnedItemEntity)
			{
				// Update the polearms to hide when the player finishes picking up a weapon.
				UpdatePolearmsToHide();
			}
		}

		private void OnItemDrop(Agent agent, SpawnedItemEntity spawnedItem)
		{
			if (agent.IsMainAgent)
			{
				// Update the polearms to hide when the player drops a weapon.
				UpdatePolearmsToHide();
			}
		}

		private void UpdatePolearmsToHide()
		{
			Agent mainAgent = Agent.Main;

			// Execute only if the player is wielding a ranged weapon.
			if (!mainAgent.WieldedWeapon.IsEmpty && mainAgent.WieldedWeapon.GetWeaponComponentDataForUsage(0).IsRangedWeapon)
			{
				// Get the polearms to hide.
				for (EquipmentIndex index = EquipmentIndex.WeaponItemBeginSlot; index < EquipmentIndex.ExtraWeaponSlot; index++)
				{
					MissionWeapon weapon = mainAgent.Equipment[index];

					// Exclude javelins.
					if (!weapon.IsEmpty && !weapon.HasAnyUsageWithWeaponClass(WeaponClass.Javelin) && weapon.CurrentUsageItem.IsPolearm)
					{
						if (!_polearmsToHide.TryGetValue(index, out _))
						{
							_polearmsToHide.Add(index, weapon);
						}
					}
					else
					{
						_polearmsToHide.Remove(index);
					}
				}

				SetPolearmVisibility(false);
			}
			else
			{
				SetPolearmVisibility(true);

				_polearmsToHide.Clear();
			}
		}

		private void SetPolearmVisibility(bool shouldShow)
		{
			Agent mainAgent = Agent.Main;

			foreach (KeyValuePair<EquipmentIndex, MissionWeapon> polearm in _polearmsToHide.ToList())
			{
				EquipmentIndex index = polearm.Key;
				MissionWeapon weapon = polearm.Value;

				// Execute only if the player is not interacting with a game object (such as picking up a weapon).
				if (!shouldShow && !mainAgent.InteractingWithAnyGameObject())
				{
					// Hide the holstered polearms.
					mainAgent.AgentVisuals.ClearWeaponMeshes(index);
				}
				else
				{
					// Show the holstered polearms.
					mainAgent.EquipWeaponWithNewEntity(index, ref weapon);
				}
			}
		}
	}
}
