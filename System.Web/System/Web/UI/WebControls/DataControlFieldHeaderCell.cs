using System;

namespace System.Web.UI.WebControls
{
	/// <summary>In accessibility scenarios, represents a header cell in the rendered table of a tabular ASP.NET data-bound control, such as <see cref="T:System.Web.UI.WebControls.GridView" />.</summary>
	// Token: 0x020003B5 RID: 949
	public class DataControlFieldHeaderCell : DataControlFieldCell
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.DataControlFieldHeaderCell" /> class, setting the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object as the cell's container.</summary>
		/// <param name="containingField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> that contains the current cell.</param>
		// Token: 0x06002DE1 RID: 11745 RVA: 0x00095C6B File Offset: 0x00093E6B
		public DataControlFieldHeaderCell(DataControlField containingField)
			: base(HtmlTextWriterTag.Th, containingField)
		{
		}

		/// <summary>Gets or sets abbreviated text, which is rendered in an HTML <see langword="abbr" /> attribute and is used by screen readers.</summary>
		/// <returns>A shortened version of the table header text, which is read by screen readers. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06002DE2 RID: 11746 RVA: 0x00095C78 File Offset: 0x00093E78
		// (set) Token: 0x06002DE3 RID: 11747 RVA: 0x00095CA5 File Offset: 0x00093EA5
		public virtual string AbbreviatedText
		{
			get
			{
				object obj = this.ViewState["AbbrText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["AbbrText"] = value;
			}
		}

		/// <summary>Gets or sets the header cell's scope within an HTML table.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.TableHeaderScope" /> values. The default is <see cref="F:System.Web.UI.WebControls.TableHeaderScope.NotSet" />.</returns>
		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002DE4 RID: 11748 RVA: 0x00095CB8 File Offset: 0x00093EB8
		// (set) Token: 0x06002DE5 RID: 11749 RVA: 0x00095CE1 File Offset: 0x00093EE1
		public virtual TableHeaderScope Scope
		{
			get
			{
				object obj = this.ViewState["Scope"];
				if (obj != null)
				{
					return (TableHeaderScope)obj;
				}
				return TableHeaderScope.NotSet;
			}
			set
			{
				this.ViewState["Scope"] = value;
			}
		}

		/// <summary>Adds information about the table cell to the list of attributes to render.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream that renders HTML content to the client.</param>
		// Token: 0x06002DE6 RID: 11750 RVA: 0x00095CFC File Offset: 0x00093EFC
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			TableHeaderScope scope = this.Scope;
			if (scope != TableHeaderScope.NotSet)
			{
				if (scope == TableHeaderScope.Column)
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
				}
				else
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Scope, "row");
				}
			}
			string abbreviatedText = this.AbbreviatedText;
			if (!string.IsNullOrEmpty(abbreviatedText))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Abbr, abbreviatedText);
			}
		}
	}
}
