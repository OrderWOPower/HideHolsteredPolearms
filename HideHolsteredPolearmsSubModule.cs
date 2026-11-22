using TaleWorlds.MountAndBlade;

namespace HideHolsteredPolearms
{
	// This mod hides holstered polearms when the player is wielding a ranged weapon.
	public class HideHolsteredPolearmsSubModule : MBSubModuleBase
	{
		public override void OnBeforeMissionBehaviorInitialize(Mission mission) => mission.AddMissionBehavior(new HideHolsteredPolearmsMissionBehavior());
	}
}
