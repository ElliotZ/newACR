using AEAssist.CombatRoutine.Module;
using AEAssist.Helper;

namespace newACR;

public class SlotResolver_GCD_Base : ISlotResolver {
  private const uint HeavyShot = 97u;
  
  public int Check() {
    return 0;
  }
  
  public void Build(Slot slot) {
    slot.Add(HeavyShot.GetSpell());
  }
}
