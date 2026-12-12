using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Stores dynamically added server controls on the Web page.</summary>
	// Token: 0x020004A0 RID: 1184
	[ControlBuilder(typeof(PlaceHolderControlBuilder))]
	public class PlaceHolder : Control
	{
		/// <summary>Gets or sets a value indicating whether themes apply to this control.</summary>
		/// <returns>
		///     <see langword="true" /> to use themes; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x06003B6E RID: 15214 RVA: 0x00075AE5 File Offset: 0x00073CE5
		// (set) Token: 0x06003B6F RID: 15215 RVA: 0x00075AED File Offset: 0x00073CED
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}
	}
}
