using AxGrid.FSM;
using AxGrid.Model;

namespace LootBoxFsm
{
    [State("ReadyToStop")]
    public class ReadyToStopLootBoxState : FSMState
    {
        private readonly LootBox lootBox;

        public ReadyToStopLootBoxState(LootBox lootBox)
        {
            this.lootBox = lootBox;
        }

        [Enter]
        private void EnterThis()
        {
            Model.Set("BtnStopButtonEnable", true);
        }

        [Bind("OnBtn")]
        public void OnBtn(string name)
        {
            if (name == "StopButton")
            {
                lootBox.StopRolling();
            }
            Parent.Change("Initial");
        }
    }
}
