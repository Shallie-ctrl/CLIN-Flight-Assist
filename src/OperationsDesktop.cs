using System.Collections.Generic;
using System.Linq;

namespace Clin.FlightAssist;
internal static class DesktopPolicy
{
    public static bool Editable(bool editing,bool locked)=>editing||!locked;
    public static int WindowFlags(int flags,bool locked)=>locked?flags|0x08000020:flags&~0x08000020;
    public static List<int> Switch(Dictionary<string,List<int>> layouts,string current,IEnumerable<int> items,string next,IEnumerable<int> defaults)
    {
        layouts[current]=items.ToList();
        return layouts.TryGetValue(next,out var saved)?saved.ToList():defaults.ToList();
    }
}
