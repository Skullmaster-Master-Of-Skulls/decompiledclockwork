using System;
using System.Drawing;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Enables developers to override the rendering for only the selected sections of <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls in an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone.</summary>
	// Token: 0x02000538 RID: 1336
	public class EditorPartChrome
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" /> class. </summary>
		/// <param name="zone">The associated <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> that <paramref name="zone" /> refers to is <see langword="null" />.</exception>
		// Token: 0x0600443E RID: 17470 RVA: 0x000E1E62 File Offset: 0x000E0062
		public EditorPartChrome(EditorZoneBase zone)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			this._zone = zone;
		}

		/// <summary>Gets a reference to the associated <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> zone.</summary>
		/// <returns>A reference to an <see cref="T:System.Web.UI.WebControls.WebParts.EditorZoneBase" /> that is associated with the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" />.</returns>
		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x0600443F RID: 17471 RVA: 0x000E1E7F File Offset: 0x000E007F
		protected EditorZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		/// <summary>Creates the style object that supplies style attributes for each <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control rendered by the <see cref="T:System.Web.UI.WebControls.WebParts.EditorPartChrome" /> object.</summary>
		/// <param name="editorPart">The control that is currently being rendered.</param>
		/// <param name="chromeType">The type of chrome for a particular control; one of the <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" /> enumeration values.</param>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.Style" /> that contains style attributes for <paramref name="editorPart" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The control that <paramref name="editorPart" /> refers to is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="chromeType" /> is not a <see cref="T:System.Web.UI.WebControls.WebParts.PartChromeType" />.</exception>
		// Token: 0x06004440 RID: 17472 RVA: 0x000E1E88 File Offset: 0x000E0088
		protected virtual Style CreateEditorPartChromeStyle(EditorPart editorPart, PartChromeType chromeType)
		{
			if (editorPart == null)
			{
				throw new ArgumentNullException("editorPart");
			}
			if (chromeType < PartChromeType.Default || chromeType > PartChromeType.BorderOnly)
			{
				throw new ArgumentOutOfRangeException("chromeType");
			}
			if (chromeType == PartChromeType.BorderOnly || chromeType == PartChromeType.TitleAndBorder)
			{
				return this.Zone.PartChromeStyle;
			}
			if (this._chromeStyleNoBorder == null)
			{
				Style style = new Style();
				style.CopyFrom(this.Zone.PartChromeStyle);
				if (style.BorderStyle != BorderStyle.None)
				{
					style.BorderStyle = BorderStyle.None;
				}
				if (style.BorderWidth != Unit.Empty)
				{
					style.BorderWidth = Unit.Empty;
				}
				if (style.BorderColor != Color.Empty)
				{
					style.BorderColor = Color.Empty;
				}
				this._chromeStyleNoBorder = style;
			}
			return this._chromeStyleNoBorder;
		}

		/// <summary>Performs tasks that must be done prior to rendering <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> controls.</summary>
		// Token: 0x06004441 RID: 17473 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void PerformPreRender()
		{
		}

		/// <summary>Renders a complete <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control with all its sections.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <paramref name="editorPart" /> content.</param>
		/// <param name="editorPart">The control currently being rendered.</param>
		/// <exception cref="T:System.ArgumentNullException">The control that <paramref name="editorPart" /> refers to is <see langword="null" />.</exception>
		// Token: 0x06004442 RID: 17474 RVA: 0x000E1F40 File Offset: 0x000E0140
		public virtual void RenderEditorPart(HtmlTextWriter writer, EditorPart editorPart)
		{
			if (editorPart == null)
			{
				throw new ArgumentNullException("editorPart");
			}
			PartChromeType effectiveChromeType = this.Zone.GetEffectiveChromeType(editorPart);
			Style style = this.CreateEditorPartChromeStyle(editorPart, effectiveChromeType);
			if (!style.IsEmpty)
			{
				style.AddAttributesToRender(writer, this.Zone);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Fieldset);
			if (effectiveChromeType == PartChromeType.TitleAndBorder || effectiveChromeType == PartChromeType.TitleOnly)
			{
				this.RenderTitle(writer, editorPart);
			}
			if (editorPart.ChromeState != PartChromeState.Minimized)
			{
				Style partStyle = this.Zone.PartStyle;
				if (!partStyle.IsEmpty)
				{
					partStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.RenderPartContents(writer, editorPart);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		/// <summary>Renders the main content area of an <see cref="T:System.Web.UI.WebControls.WebParts.EditorPart" /> control, excluding the header and footer.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the <paramref name="editorPart" /> content.</param>
		/// <param name="editorPart">The control currently being rendered.</param>
		// Token: 0x06004443 RID: 17475 RVA: 0x000E1FE4 File Offset: 0x000E01E4
		protected virtual void RenderPartContents(HtmlTextWriter writer, EditorPart editorPart)
		{
			string accessKey = editorPart.AccessKey;
			if (!string.IsNullOrEmpty(accessKey))
			{
				editorPart.AccessKey = string.Empty;
			}
			editorPart.RenderControl(writer);
			if (!string.IsNullOrEmpty(accessKey))
			{
				editorPart.AccessKey = accessKey;
			}
		}

		// Token: 0x06004444 RID: 17476 RVA: 0x000E2024 File Offset: 0x000E0224
		private void RenderTitle(HtmlTextWriter writer, EditorPart editorPart)
		{
			string displayTitle = editorPart.DisplayTitle;
			if (string.IsNullOrEmpty(displayTitle))
			{
				return;
			}
			TableItemStyle partTitleStyle = this.Zone.PartTitleStyle;
			if (this._titleTextStyle == null)
			{
				Style style = new Style();
				style.CopyFrom(partTitleStyle);
				this._titleTextStyle = style;
			}
			if (!this._titleTextStyle.IsEmpty)
			{
				this._titleTextStyle.AddAttributesToRender(writer, this.Zone);
			}
			string description = editorPart.Description;
			if (!string.IsNullOrEmpty(description))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Title, description);
			}
			string accessKey = editorPart.AccessKey;
			if (!string.IsNullOrEmpty(accessKey))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Legend);
			writer.Write(displayTitle);
			writer.RenderEndTag();
		}

		// Token: 0x0400261F RID: 9759
		private EditorZoneBase _zone;

		// Token: 0x04002620 RID: 9760
		private Style _chromeStyleNoBorder;

		// Token: 0x04002621 RID: 9761
		private Style _titleTextStyle;
	}
}
