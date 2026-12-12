using System;
using System.ComponentModel;
using System.Text;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a heading cell within a <see cref="T:System.Web.UI.WebControls.Table" /> control.</summary>
	// Token: 0x020004E7 RID: 1255
	public class TableHeaderCell : TableCell
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> class.</summary>
		// Token: 0x06003EAC RID: 16044 RVA: 0x000C9952 File Offset: 0x000C7B52
		public TableHeaderCell()
			: base(HtmlTextWriterTag.Th)
		{
		}

		/// <summary>Gets or sets the <see langword="abbr" /> attribute of the HTML <see langword="th" /> element for the <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> control.</summary>
		/// <returns>A string representing the abbreviated text. The default is an empty string ("").</returns>
		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x000C995C File Offset: 0x000C7B5C
		// (set) Token: 0x06003EAE RID: 16046 RVA: 0x00095CA5 File Offset: 0x00093EA5
		[WebCategory("Accessibility")]
		[DefaultValue("")]
		[WebSysDescription("TableHeaderCell_AbbreviatedText")]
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

		/// <summary>Gets or sets the scope of the <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> control when it is rendered.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.TableHeaderScope" /> value. The default is <see cref="F:System.Web.UI.WebControls.TableHeaderScope.NotSet" />. </returns>
		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x000C998C File Offset: 0x000C7B8C
		// (set) Token: 0x06003EB0 RID: 16048 RVA: 0x00095CE1 File Offset: 0x00093EE1
		[WebCategory("Accessibility")]
		[DefaultValue(TableHeaderScope.NotSet)]
		[WebSysDescription("TableHeaderCell_Scope")]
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

		/// <summary>Gets or sets the <see langword="axis" /> attribute of the HTML <see langword="th" /> element for the <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> control.</summary>
		/// <returns>An array of string values representing the <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> categories. </returns>
		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x000C99B8 File Offset: 0x000C7BB8
		// (set) Token: 0x06003EB2 RID: 16050 RVA: 0x000C99F0 File Offset: 0x000C7BF0
		[DefaultValue(null)]
		[TypeConverter(typeof(StringArrayConverter))]
		[WebCategory("Accessibility")]
		[WebSysDescription("TableHeaderCell_CategoryText")]
		public virtual string[] CategoryText
		{
			get
			{
				object obj = this.ViewState["CategoryText"];
				if (obj == null)
				{
					return new string[0];
				}
				return (string[])((string[])obj).Clone();
			}
			set
			{
				if (value != null)
				{
					this.ViewState["CategoryText"] = (string[])value.Clone();
					return;
				}
				this.ViewState["CategoryText"] = null;
			}
		}

		/// <summary>Applies attributes to render to the <see cref="T:System.Web.UI.WebControls.TableHeaderCell" /> control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x06003EB3 RID: 16051 RVA: 0x000C9A24 File Offset: 0x000C7C24
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			TableHeaderScope scope = this.Scope;
			if (scope != TableHeaderScope.NotSet)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Scope, scope.ToString().ToLowerInvariant());
			}
			string abbreviatedText = this.AbbreviatedText;
			if (!string.IsNullOrEmpty(abbreviatedText))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Abbr, abbreviatedText);
			}
			string[] categoryText = this.CategoryText;
			if (categoryText.Length != 0)
			{
				bool flag = true;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in categoryText)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(",");
					}
					stringBuilder.Append(text);
				}
				string text2 = stringBuilder.ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					writer.AddAttribute(HtmlTextWriterAttribute.Axis, text2);
				}
			}
		}
	}
}
