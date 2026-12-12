using System;
using System.Drawing;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Enables developers to override the rendering for only the selected sections of <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls in a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
	// Token: 0x0200052B RID: 1323
	public class CatalogPartChrome
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" /> class. </summary>
		/// <param name="zone">The associated <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" />. </param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> that <paramref name="zone" /> refers to is <see langword="null" />.</exception>
		// Token: 0x0600430F RID: 17167 RVA: 0x000DC679 File Offset: 0x000DA879
		public CatalogPartChrome(CatalogZoneBase zone)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			this._zone = zone;
			this._page = zone.Page;
		}

		/// <summary>Gets a reference to the associated <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> zone.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogZoneBase" /> that is associated with the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" />.</returns>
		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06004310 RID: 17168 RVA: 0x000DC6A2 File Offset: 0x000DA8A2
		protected CatalogZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		/// <summary>Creates the style object that supplies style attributes for each <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control rendered by the <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPartChrome" /> object.</summary>
		/// <param name="catalogPart">The control that is currently being rendered. </param>
		/// <param name="chromeType">The type of chrome for a particular control; one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> enumeration values. </param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for <paramref name="catalogPart" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The control that <paramref name="catalogPart" /> refers to is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="chromeType" /> is not a <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" />.</exception>
		// Token: 0x06004311 RID: 17169 RVA: 0x000DC6AC File Offset: 0x000DA8AC
		protected virtual Style CreateCatalogPartChromeStyle(CatalogPart catalogPart, PartChromeType chromeType)
		{
			if (catalogPart == null)
			{
				throw new ArgumentNullException("catalogPart");
			}
			if (chromeType < PartChromeType.Default || chromeType > PartChromeType.BorderOnly)
			{
				throw new ArgumentOutOfRangeException("chromeType");
			}
			if (chromeType == PartChromeType.BorderOnly || chromeType == PartChromeType.TitleAndBorder)
			{
				if (this._chromeStyleWithBorder == null)
				{
					Style style = new Style();
					style.CopyFrom(this.Zone.PartChromeStyle);
					if (style.BorderStyle == BorderStyle.NotSet)
					{
						style.BorderStyle = BorderStyle.Solid;
					}
					if (style.BorderWidth == Unit.Empty)
					{
						style.BorderWidth = Unit.Pixel(1);
					}
					if (style.BorderColor == Color.Empty)
					{
						style.BorderColor = Color.Black;
					}
					this._chromeStyleWithBorder = style;
				}
				return this._chromeStyleWithBorder;
			}
			if (this._chromeStyleNoBorder == null)
			{
				Style style2 = new Style();
				style2.CopyFrom(this.Zone.PartChromeStyle);
				if (style2.BorderStyle != BorderStyle.NotSet)
				{
					style2.BorderStyle = BorderStyle.NotSet;
				}
				if (style2.BorderWidth != Unit.Empty)
				{
					style2.BorderWidth = Unit.Empty;
				}
				if (style2.BorderColor != Color.Empty)
				{
					style2.BorderColor = Color.Empty;
				}
				this._chromeStyleNoBorder = style2;
			}
			return this._chromeStyleNoBorder;
		}

		/// <summary>Performs tasks that must be done prior to rendering <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> controls.</summary>
		// Token: 0x06004312 RID: 17170 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void PerformPreRender()
		{
		}

		/// <summary>Renders a complete <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control with all its sections.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <paramref name="catalogPart" /> content. </param>
		/// <param name="catalogPart">The control currently being rendered. </param>
		/// <exception cref="T:System.ArgumentNullException">The control that <paramref name="catalogPart" /> refers to is <see langword="null" />.</exception>
		// Token: 0x06004313 RID: 17171 RVA: 0x000DC7D0 File Offset: 0x000DA9D0
		public virtual void RenderCatalogPart(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			if (catalogPart == null)
			{
				throw new ArgumentNullException("catalogPart");
			}
			PartChromeType effectiveChromeType = this.Zone.GetEffectiveChromeType(catalogPart);
			Style style = this.CreateCatalogPartChromeStyle(catalogPart, effectiveChromeType);
			if (!style.IsEmpty)
			{
				style.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (effectiveChromeType == PartChromeType.TitleOnly || effectiveChromeType == PartChromeType.TitleAndBorder)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				Style partTitleStyle = this.Zone.PartTitleStyle;
				if (!partTitleStyle.IsEmpty)
				{
					partTitleStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderTitle(writer, catalogPart);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (catalogPart.ChromeState != PartChromeState.Minimized)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				Style partStyle = this.Zone.PartStyle;
				if (!partStyle.IsEmpty)
				{
					partStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderPartContents(writer, catalogPart);
				this.RenderItems(writer, catalogPart);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x000DC8F8 File Offset: 0x000DAAF8
		private void RenderItem(HtmlTextWriter writer, WebPartDescription webPartDescription)
		{
			string text = webPartDescription.Description;
			if (string.IsNullOrEmpty(text))
			{
				text = webPartDescription.Title;
			}
			this.RenderItemCheckBox(writer, webPartDescription.ID);
			writer.Write("&nbsp;");
			if (this.Zone.ShowCatalogIcons)
			{
				string catalogIconImageUrl = webPartDescription.CatalogIconImageUrl;
				if (!string.IsNullOrEmpty(catalogIconImageUrl))
				{
					this.RenderItemIcon(writer, catalogIconImageUrl, text);
					writer.Write("&nbsp;");
				}
			}
			this.RenderItemText(writer, webPartDescription.ID, webPartDescription.Title, text);
			writer.WriteBreak();
		}

		// Token: 0x06004315 RID: 17173 RVA: 0x000DC980 File Offset: 0x000DAB80
		private void RenderItemCheckBox(HtmlTextWriter writer, string value)
		{
			this.Zone.EditUIStyle.AddAttributesToRender(writer, this.Zone);
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.Zone.GetCheckBoxID(value));
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.Zone.CheckBoxName);
			writer.AddAttribute(HtmlTextWriterAttribute.Value, value);
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			if (this._page != null)
			{
				this._page.ClientScript.RegisterForEventValidation(this.Zone.CheckBoxName);
			}
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x000DCA14 File Offset: 0x000DAC14
		private void RenderItemIcon(HtmlTextWriter writer, string iconUrl, string description)
		{
			new Image
			{
				AlternateText = description,
				ImageUrl = iconUrl,
				BorderStyle = BorderStyle.None,
				Page = this._page
			}.RenderControl(writer);
		}

		// Token: 0x06004317 RID: 17175 RVA: 0x000DCA50 File Offset: 0x000DAC50
		private void RenderItemText(HtmlTextWriter writer, string value, string text, string description)
		{
			this.Zone.LabelStyle.AddAttributesToRender(writer, this.Zone);
			writer.AddAttribute(HtmlTextWriterAttribute.For, this.Zone.GetCheckBoxID(value));
			writer.AddAttribute(HtmlTextWriterAttribute.Title, description, true);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.WriteEncodedText(text);
			writer.RenderEndTag();
		}

		// Token: 0x06004318 RID: 17176 RVA: 0x000DCAA8 File Offset: 0x000DACA8
		private void RenderItems(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			WebPartDescriptionCollection availableWebPartDescriptions = catalogPart.GetAvailableWebPartDescriptions();
			if (availableWebPartDescriptions != null)
			{
				foreach (object obj in availableWebPartDescriptions)
				{
					WebPartDescription webPartDescription = (WebPartDescription)obj;
					this.RenderItem(writer, webPartDescription);
				}
			}
		}

		/// <summary>Renders the main content area of a <see cref="T:System.Web.UI.WebControls.WebParts.CatalogPart" /> control, excluding the header and footer.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <paramref name="catalogPart" /> content. </param>
		/// <param name="catalogPart">The control currently being rendered. </param>
		/// <exception cref="T:System.ArgumentNullException">The control that <paramref name="catalogPart" /> refers to is <see langword="null" />.</exception>
		// Token: 0x06004319 RID: 17177 RVA: 0x000DCB08 File Offset: 0x000DAD08
		protected virtual void RenderPartContents(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			if (catalogPart == null)
			{
				throw new ArgumentNullException("catalogPart");
			}
			catalogPart.RenderControl(writer);
		}

		// Token: 0x0600431A RID: 17178 RVA: 0x000DCB20 File Offset: 0x000DAD20
		private void RenderTitle(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			new Label
			{
				Text = catalogPart.DisplayTitle,
				ToolTip = catalogPart.Description,
				Page = this._page
			}.RenderControl(writer);
		}

		// Token: 0x040025BC RID: 9660
		private CatalogZoneBase _zone;

		// Token: 0x040025BD RID: 9661
		private Page _page;

		// Token: 0x040025BE RID: 9662
		private Style _chromeStyleWithBorder;

		// Token: 0x040025BF RID: 9663
		private Style _chromeStyleNoBorder;
	}
}
