using System;
using System.ComponentModel;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Allows programmatic access to the HTML <see langword="&lt;input type= submit&gt;" /> element on the server.</summary>
	// Token: 0x02000354 RID: 852
	[DefaultEvent("ServerClick")]
	[SupportsEventValidation]
	public class HtmlInputSubmit : HtmlInputButton, IPostBackEventHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputSubmit" /> class using default values.</summary>
		// Token: 0x06002737 RID: 10039 RVA: 0x0007F9DD File Offset: 0x0007DBDD
		public HtmlInputSubmit()
			: base("submit")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlInputSubmit" /> class using the specified type.</summary>
		/// <param name="type">The input button type. </param>
		// Token: 0x06002738 RID: 10040 RVA: 0x0007F9A0 File Offset: 0x0007DBA0
		public HtmlInputSubmit(string type)
			: base(type)
		{
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x0007F9EA File Offset: 0x0007DBEA
		internal override void RenderAttributesInternal(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				Util.WriteOnClickAttribute(writer, this, true, false, this.CausesValidation && this.Page.GetValidators(this.ValidationGroup).Count > 0, this.ValidationGroup);
			}
		}
	}
}
