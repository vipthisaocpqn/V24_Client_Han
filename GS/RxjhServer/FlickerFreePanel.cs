using System.Windows.Forms;

namespace RxjhServer;

public class FlickerFreePanel : Panel
{
	public FlickerFreePanel()
	{
		SetStyle(ControlStyles.ResizeRedraw, value: true);
		SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
		SetStyle(ControlStyles.DoubleBuffer, value: true);
		SetStyle(ControlStyles.UserPaint, value: true);
	}
}
