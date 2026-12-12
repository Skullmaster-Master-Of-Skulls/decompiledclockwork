using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents the style for a section of a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
	// Token: 0x020004EE RID: 1262
	public class TableSectionStyle : Style
	{
		/// <summary>Gets or sets a value indicating whether the table section is displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the table section is displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06003EE7 RID: 16103 RVA: 0x000CA188 File Offset: 0x000C8388
		// (set) Token: 0x06003EE8 RID: 16104 RVA: 0x000CA1B1 File Offset: 0x000C83B1
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("TableSectionStyle_Visible")]
		[NotifyParentProperty(true)]
		public bool Visible
		{
			get
			{
				object obj = base.ViewState["Visible"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.ViewState["Visible"] = value;
			}
		}
	}
}
