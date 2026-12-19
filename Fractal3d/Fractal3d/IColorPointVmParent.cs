namespace Fractal3d;

using FractureCommonLib;
using System.Threading.Tasks;   

public interface IColorPointVmParent
{
    Task UpdateRectItem(ColorPoint cp, int index);

    bool CanAdd(double colorPosition);

    Task AddRectItem(ColorPoint cp);

    Task DeleteRectItem(int index);
}
