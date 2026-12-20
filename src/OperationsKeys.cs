using System;
using System.Linq;
namespace Clin.FlightAssist;
public static class Shortcut
{
    // Low byte: Windows virtual key. High byte: Alt, Control, Shift.
    public static int[] Defaults()=>new[]{0x34D,0x378,0x379,0x37A};
    public static bool Valid(int k)=>k==0||k is >0 and <2048 &&
        (k&255) is >=48 and <=57 or >=65 and <=90 or >=96 and <=122 or >=124 and <=135 or 32 or 45 or 46 or >=186 and <=192 or >=219 and <=222;
    public static bool ValidSet(int[]? keys)=>keys is {Length:4}&&keys.All(Valid)&&
        keys.Where(k=>k!=0).Distinct().Count()==keys.Count(k=>k!=0);
}
