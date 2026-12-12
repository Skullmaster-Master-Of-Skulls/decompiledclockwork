using System;
using System.Collections;

namespace System.Windows.Forms.Design
{
	/// <summary>Defines a method for getting information about how the scrollbars of windows need to be themed when displayed in the Visual Studio designer.</summary>
	// Token: 0x020002EE RID: 750
	public interface IContainsThemedScrollbarWindows
	{
		/// <summary>Gets an enumeration of <see cref="T:System.Windows.Forms.Design.ThemedScrollbarWindow" /> objects that represent windows and how their scrollbars need to be themed when displayed in the Visual Studio designer.</summary>
		/// <returns>An enumeration of objects that represent windows and how their scrollbars need to be themed when displayed in the Visual Studio designer.</returns>
		// Token: 0x06001E06 RID: 7686
		IEnumerable ThemedScrollbarWindows();
	}
}
