using System;
using System.ComponentModel;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A class used within <see cref="T:Telerik.Web.UI.RadGrid" /> columns inhereted from <see cref="T:System.Web.UI.WebControls.ImageButton" />.
	/// Used as a sort icon.
	/// </summary>
	// Token: 0x0200110F RID: 4367
	[ToolboxItem(false)]
	public class GridImageButton : ImageButton
	{
		// Token: 0x0600B2CD RID: 45773 RVA: 0x0026E07A File Offset: 0x0026C27A
		public GridImageButton(GridColumn ownerColumn)
		{
			this.owner = ownerColumn;
		}

		// Token: 0x0600B2CE RID: 45774 RVA: 0x0026E089 File Offset: 0x0026C289
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (!this.owner.ShowSortIcon)
			{
				writer.AddAttribute("style", "display:none");
			}
		}

		/// <summary>
		/// Gets or sets the border width of the Web server control.
		/// </summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Unit" /> that represents the
		/// border width of a Web server control. The default value is <see cref="F:System.Web.UI.WebControls.Unit.Empty" />,
		/// which indicates that this property is not set.</returns>
		/// <exception cref="T:System.ArgumentException">The specified border width is a
		/// negative value. </exception>
		/// <value></value>
		// Token: 0x170039E9 RID: 14825
		// (get) Token: 0x0600B2CF RID: 45775 RVA: 0x0026E0AF File Offset: 0x0026C2AF
		// (set) Token: 0x0600B2D0 RID: 45776 RVA: 0x0026E0CB File Offset: 0x0026C2CB
		[DefaultValue(typeof(Unit), "0px")]
		public override Unit BorderWidth
		{
			get
			{
				if (!base.ControlStyleCreated)
				{
					return Unit.Pixel(0);
				}
				return base.ControlStyle.BorderWidth;
			}
			set
			{
				if (value.Value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value.Value > 0.0)
				{
					base.ControlStyle.BorderWidth = value;
				}
			}
		}

		// Token: 0x04002F20 RID: 12064
		private GridColumn owner;
	}
}
