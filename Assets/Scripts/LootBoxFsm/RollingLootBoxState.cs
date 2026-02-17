using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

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
