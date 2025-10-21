using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.CombatRoutine.View.JobView;

namespace newACR;

public class BardRotationEntry : IRotationEntry {
  private List<SlotResolverData> SlotResolvers = 
  [
      new(new SlotResolver_GCD_Base(), SlotMode.Gcd),
  ];

  
  public void Dispose() { }
  
  public Rotation? Build(string settingFolder) {
    QT = new JobViewWindow(new JobViewSave(), Save, "Test123");
    var rot = new Rotation(SlotResolvers)
    {
        TargetJob = Jobs.Bard,
        AcrType = AcrType.Normal,
        MinLevel = 0,
        MaxLevel = 100,
        Description = "123",
    };

    return rot;
  }
  
  private void Save() {}  // 等你要用设置文件了别忘了删
  
  public static JobViewWindow QT { get; private set; }

  public IRotationUI GetRotationUI() {
    return QT;
  }
  
  public void OnDrawSetting() { }
  
  public string AuthorName { get; set; } = "AE(ACR示范)";
}
