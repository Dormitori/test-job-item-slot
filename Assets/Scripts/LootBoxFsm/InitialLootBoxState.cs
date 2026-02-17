using AxGrid.FSM;
using AxGrid.Model;

namespace LootBoxFsm
{
    [State("Initial")]
    public class InitialLootBoxState : FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Model.Set("BtnStartButtonEnable", true);
            Model.Set("BtnStopButtonEnable", false);
        }
    
        [Bind("OnBtn")]
        public void OnBtn(string name)
        {
            if (name == "StartButton")
                Parent.Change("Rolling");      
        }
    }
}
