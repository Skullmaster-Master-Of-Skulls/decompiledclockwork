using System;

namespace System.Web.UI
{
	/// <summary>Allows the control serializer to get to the builder for a control.</summary>
	// Token: 0x0200029B RID: 667
	public interface IControlBuilderAccessor
	{
		/// <summary>Gets the control builder for this control.</summary>
		/// <returns>The <see cref="T:System.Web.UI.ControlBuilder" /> that built the control; otherwise, <see langword="null" /> if no builder was used.</returns>
		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001F73 RID: 8051
		ControlBuilder ControlBuilder { get; }
	}
}
