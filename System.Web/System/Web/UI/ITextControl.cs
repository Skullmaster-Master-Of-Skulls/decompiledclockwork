using System;

namespace System.Web.UI
{
	/// <summary>Defines the interface a control implements to get or set its text content.</summary>
	// Token: 0x02000331 RID: 817
	public interface ITextControl
	{
		/// <summary>Gets or sets the text content of a control.</summary>
		/// <returns>The text content of a control.</returns>
		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060025E4 RID: 9700
		// (set) Token: 0x060025E5 RID: 9701
		string Text { get; set; }
	}
}
