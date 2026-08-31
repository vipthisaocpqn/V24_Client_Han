using System.Collections.Generic;

namespace RxjhVer23;

internal interface ICustomMenu
{
	Dictionary<string, int> MainMenu { get; }

	Dictionary<int, string> SubMenu { get; }
}
