using System;
using System.Globalization;

namespace System.Web.Globalization
{
	/// <summary>Represents an interface for a string localizer provider.</summary>
	// Token: 0x02000694 RID: 1684
	public interface IStringLocalizerProvider
	{
		/// <summary>Gets the localized string.</summary>
		/// <param name="culture">The culture.</param>
		/// <param name="name">The key to the localized string.</param>
		/// <param name="arguments">Parameters to pass to the localized string.</param>
		/// <returns>The localized string.</returns>
		// Token: 0x06005126 RID: 20774
		string GetLocalizedString(CultureInfo culture, string name, params object[] arguments);
	}
}
