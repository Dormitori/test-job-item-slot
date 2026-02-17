using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;
using UnityEngine;

[State("Rolling")]
public class RollingLootBoxState : FSMState
{
    private LootBox lootBox;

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
