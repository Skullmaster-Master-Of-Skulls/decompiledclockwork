using System;

namespace System.Web.UI
{
	/// <summary>Represents a control that renders text that can be changed by the user.</summary>
	// Token: 0x0200032F RID: 815
	public interface IEditableTextControl : ITextControl
	{
		/// <summary>Occurs when the content of the text changes between posts to the server. </summary>
		// Token: 0x1400003D RID: 61
		// (add) Token: 0x060025DF RID: 9695
		// (remove) Token: 0x060025E0 RID: 9696
		event EventHandler TextChanged;
	}
}
