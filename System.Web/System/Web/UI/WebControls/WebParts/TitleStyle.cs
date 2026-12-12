using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Specifies the style characteristics for the title bars of Web Parts controls within a zone.</summary>
	// Token: 0x0200056D RID: 1389
	public sealed class TitleStyle : TableItemStyle
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.TitleStyle" /> class.</summary>
		// Token: 0x06004677 RID: 18039 RVA: 0x000E8E96 File Offset: 0x000E7096
		public TitleStyle()
		{
			this.Wrap = false;
		}

		/// <summary>Gets or sets a value indicating whether the contents of the title bar for a part control wrap in the title bar.</summary>
		/// <returns>
		///     <see langword="true" /> if the contents of a title bar wrap in the title bar; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x06004678 RID: 18040 RVA: 0x000E8EA5 File Offset: 0x000E70A5
		// (set) Token: 0x06004679 RID: 18041 RVA: 0x000E8EAD File Offset: 0x000E70AD
		[DefaultValue(false)]
		public override bool Wrap
		{
			get
			{
				return base.Wrap;
			}
			set
			{
				base.Wrap = value;
			}
		}
	}
}
