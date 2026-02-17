using AxGrid.FSM;

namespace LootBoxFsm
{
    [State("Rolling")]
    public class RollingLootBoxState : FSMState
    {
        private readonly LootBox lootBox;

        public RollingLootBoxState(LootBox lootBox)
        {
            this.lootBox = lootBox;
        }

        [Enter]
        private void EnterThis()
        {
            Model.Set("BtnStartButtonEnable", false);
            lootBox.StartRolling();
        }

        [One(3f)]
        private void ReadyToStop()
        {
            Parent.Change("ReadyToStop");
        }
    }
}
