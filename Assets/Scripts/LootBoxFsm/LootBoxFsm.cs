using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using UnityEngine;

namespace LootBoxFsm
{
    public class LootBoxFsm : MonoBehaviourExtBind
    {
        [SerializeField] private LootBox lootBox;
    
        [OnStart]
        private void StartThis()
        {
            Settings.Fsm = new FSM();
            Settings.Fsm.Add(new InitialLootBoxState());
            Settings.Fsm.Add(new RollingLootBoxState(lootBox));
            Settings.Fsm.Add(new ReadyToStopLootBoxState(lootBox));
            Settings.Fsm.Start("Initial");
        }

        [OnUpdate]
        private void UpdateThis()
        {
            Settings.Fsm.Update(Time.deltaTime);
        }
    }
}