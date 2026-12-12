using System;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a cell in the rendered table of a tabular ASP.NET data-bound control, such as <see cref="T:System.Web.UI.WebControls.DetailsView" /> or <see cref="T:System.Web.UI.WebControls.GridView" />.</summary>
	// Token: 0x020003B3 RID: 947
	public class DataControlFieldCell : TableCell
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> class, setting the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object as the cell's container.</summary>
		/// <param name="containingField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> that contains the current cell.</param>
		// Token: 0x06002DC6 RID: 11718 RVA: 0x00095966 File Offset: 0x00093B66
		public DataControlFieldCell(DataControlField containingField)
		{
			this._containingField = containingField;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> class, setting the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object as the cell's container.</summary>
		/// <param name="tagKey">An <see cref="T:System.Web.UI.HtmlTextWriterTag" /> that specifies the HTML tag to render for the cell. The default tag used by the <see cref="T:System.Web.UI.WebControls.TableCell" /> class is <see cref="F:System.Web.UI.HtmlTextWriterTag.Td" />.</param>
		/// <param name="containingField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> that contains the current cell.</param>
		// Token: 0x06002DC7 RID: 11719 RVA: 0x00095975 File Offset: 0x00093B75
		protected DataControlFieldCell(HtmlTextWriterTag tagKey, DataControlField containingField)
			: base(tagKey)
		{
			this._containingField = containingField;
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.WebControls.DataControlField" /> object that contains the current cell.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.DataControlField" /> that contains the current cell, or <see langword="null" />, if no <see cref="T:System.Web.UI.WebControls.DataControlField" /> is passed to the class constructor.</returns>
		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x00095985 File Offset: 0x00093B85
		public DataControlField ContainingField
		{
			get
			{
				return this._containingField;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the control validates client input.</summary>
		/// <returns>
		///     <see langword="true" /> if the control validates client input; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x0009598D File Offset: 0x00093B8D
		// (set) Token: 0x06002DCA RID: 11722 RVA: 0x0009599A File Offset: 0x00093B9A
		public override ValidateRequestMode ValidateRequestMode
		{
			get
			{
				return this._containingField.ValidateRequestMode;
			}
			set
			{
				throw new InvalidOperationException(SR.GetString("DataControlFieldCell_ShouldNotSetValidateRequestMode"));
			}
		}

		// Token: 0x04001FAD RID: 8109
		private DataControlField _containingField;
	}
}
