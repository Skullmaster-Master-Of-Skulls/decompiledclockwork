using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI
{
	/// <summary>Represents the base class for a page theme, which is a collection of resources that are used to define a consistent look across pages and controls in a Web site. The page theme can be set through configuration or the page directive.</summary>
	// Token: 0x020002DF RID: 735
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public abstract class PageTheme
	{
		/// <summary>When overridden in a derived class, gets an array of style sheets that are linked to this page.</summary>
		/// <returns>A string array of style sheets linked to this page.</returns>
		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002234 RID: 8756
		protected abstract string[] LinkedStyleSheets { get; }

		/// <summary>When overridden in a derived class, gets an <see cref="T:System.Collections.IDictionary" /> interface of the names of all default skins that are available for the current page theme, indexed by control type.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionary" /> that represents the control skins associated with the current page theme.</returns>
		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002235 RID: 8757
		protected abstract IDictionary ControlSkins { get; }

		/// <summary>When overridden a derived class, gets the relative URL of the directory for the <see cref="T:System.Web.UI.PageTheme" /> object.</summary>
		/// <returns>A string value containing the relative URL of the <see cref="T:System.Web.UI.PageTheme" /> directory.</returns>
		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06002236 RID: 8758
		protected abstract string AppRelativeTemplateSourceDirectory { get; }

		/// <summary>Gets the <see cref="T:System.Web.UI.Page" /> object that is associated with the instance of the <see cref="T:System.Web.UI.PageTheme" /> class.</summary>
		/// <returns>The <see cref="T:System.Web.UI.Page" /> associated with the <see cref="T:System.Web.UI.PageTheme" />.</returns>
		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x0006FDAB File Offset: 0x0006DFAB
		protected Page Page
		{
			get
			{
				return this._page;
			}
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x0006FDB3 File Offset: 0x0006DFB3
		internal void Initialize(Page page, bool styleSheetTheme)
		{
			this._page = page;
			this._styleSheetTheme = styleSheetTheme;
		}

		/// <summary>Uses the <see cref="M:System.Web.UI.DataBinder.Eval(System.Object,System.String)" /> method of the <see cref="P:System.Web.UI.PageTheme.Page" /> property that the instance of the <see cref="T:System.Web.UI.PageTheme" /> class is associated with to evaluate a data-binding expression.</summary>
		/// <param name="expression">The navigation path from the container to the public property value. For details, see <see cref="T:System.Web.UI.DataBinder" />.</param>
		/// <returns>An object that results from the evaluation of the data-binding expression.</returns>
		// Token: 0x06002239 RID: 8761 RVA: 0x0006FDC3 File Offset: 0x0006DFC3
		protected object Eval(string expression)
		{
			return this.Page.Eval(expression);
		}

		/// <summary>Uses the <see cref="M:System.Web.UI.DataBinder.Eval(System.Object,System.String,System.String)" /> method of the <see cref="P:System.Web.UI.PageTheme.Page" /> property that the instance of the <see cref="T:System.Web.UI.PageTheme" /> class is associated with to evaluate a data-binding expression.</summary>
		/// <param name="expression">The navigation path from the container to the public property value. For details, see <see cref="T:System.Web.UI.DataBinder" />.</param>
		/// <param name="format">A .NET Framework format string. For details, see <see cref="T:System.Web.UI.DataBinder" />.</param>
		/// <returns>A string that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		// Token: 0x0600223A RID: 8762 RVA: 0x0006FDD1 File Offset: 0x0006DFD1
		protected string Eval(string expression, string format)
		{
			return this.Page.Eval(expression, format);
		}

		/// <summary>Creates a lookup key object for a particular control type and skin ID. </summary>
		/// <param name="controlType">The <see cref="T:System.Type" /> of control to which a control skin applies, which is passed typically from the <see cref="P:System.Web.UI.ControlBuilder.ControlType" />.</param>
		/// <param name="skinID">The name of the control skin for which to create a key. </param>
		/// <returns>An object that can be used as a lookup key in a dictionary-style collection, which contains the control type and skin ID information.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="controlType" /> is <see langword="null" />.</exception>
		// Token: 0x0600223B RID: 8763 RVA: 0x0006FDE0 File Offset: 0x0006DFE0
		public static object CreateSkinKey(Type controlType, string skinID)
		{
			if (controlType == null)
			{
				throw new ArgumentNullException("controlType");
			}
			return new PageTheme.SkinKey(controlType.ToString(), skinID);
		}

		// Token: 0x0600223C RID: 8764 RVA: 0x0006FE04 File Offset: 0x0006E004
		internal void ApplyControlSkin(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			string skinID = control.SkinID;
			ControlSkin controlSkin = (ControlSkin)this.ControlSkins[PageTheme.CreateSkinKey(control.GetType(), skinID)];
			if (controlSkin != null)
			{
				controlSkin.ApplySkin(control);
			}
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0006FE50 File Offset: 0x0006E050
		internal void SetStyleSheet()
		{
			if (this.LinkedStyleSheets != null && this.LinkedStyleSheets.Length != 0)
			{
				if (this.Page.Header == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_theme_requires_page_header"));
				}
				int num = 0;
				foreach (string text in this.LinkedStyleSheets)
				{
					HtmlLink htmlLink = new HtmlLink();
					htmlLink.Href = text;
					htmlLink.Attributes["type"] = "text/css";
					htmlLink.Attributes["rel"] = "stylesheet";
					if (this._styleSheetTheme)
					{
						this.Page.Header.Controls.AddAt(num++, htmlLink);
					}
					else
					{
						this.Page.Header.Controls.Add(htmlLink);
					}
				}
			}
		}

		/// <summary>Tests whether a device filter applies to the <see cref="T:System.Web.UI.Page" /> control that the instance of the <see cref="T:System.Web.UI.PageTheme" /> class is associated with.</summary>
		/// <param name="deviceFilterName">The string name of the device filter to check. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="deviceFilterName" /> applies to the page; otherwise; <see langword="false" />.</returns>
		// Token: 0x0600223E RID: 8766 RVA: 0x0006FF2A File Offset: 0x0006E12A
		public bool TestDeviceFilter(string deviceFilterName)
		{
			return this.Page.TestDeviceFilter(deviceFilterName);
		}

		/// <summary>Evaluates an XPath data-binding expression.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For details, see <see cref="T:System.Web.UI.XPathBinder" />.</param>
		/// <returns>An object that results from the evaluation of the data-binding <paramref name="xPathExpression" />.</returns>
		// Token: 0x0600223F RID: 8767 RVA: 0x0006FF38 File Offset: 0x0006E138
		protected object XPath(string xPathExpression)
		{
			return this.Page.XPath(xPathExpression);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified prefix and namespace mappings for namespace resolution. </summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For details, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="resolver">A set of prefix and namespace mappings used for namespace resolution.</param>
		/// <returns>An object that results from the evaluation of the data-binding <paramref name="xPathExpression" />.</returns>
		// Token: 0x06002240 RID: 8768 RVA: 0x0006FF46 File Offset: 0x0006E146
		protected object XPath(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			return this.Page.XPath(xPathExpression, resolver);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified format string to display the result.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For details, see <see cref="T:System.Web.UI.XPathBinder" />.</param>
		/// <param name="format">A .NET Framework format string to apply to the result. </param>
		/// <returns>A string that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		// Token: 0x06002241 RID: 8769 RVA: 0x0006FF55 File Offset: 0x0006E155
		protected string XPath(string xPathExpression, string format)
		{
			return this.Page.XPath(xPathExpression, format);
		}

		/// <summary>Uses the <see cref="M:System.Web.UI.TemplateControl.XPath(System.String,System.String,System.Xml.IXmlNamespaceResolver)" /> method of the <see cref="P:System.Web.UI.PageTheme.Page" /> control that the instance of the <see cref="T:System.Web.UI.PageTheme" /> class is associated with to evaluate an XPath data-binding expression.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For details, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="format">A .NET Framework format string to apply to the result. </param>
		/// <param name="resolver">A set of prefix and namespace mappings used for namespace resolution.</param>
		/// <returns>A string that results from the evaluation of the data-binding expression and conversion to a string type.</returns>
		// Token: 0x06002242 RID: 8770 RVA: 0x0006FF64 File Offset: 0x0006E164
		protected string XPath(string xPathExpression, string format, IXmlNamespaceResolver resolver)
		{
			return this.Page.XPath(xPathExpression, format, resolver);
		}

		/// <summary>Evaluates an XPath data-binding expression and returns a node collection that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For details, see <see cref="T:System.Web.UI.XPathBinder" />.</param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of nodes.</returns>
		// Token: 0x06002243 RID: 8771 RVA: 0x0006FF74 File Offset: 0x0006E174
		protected IEnumerable XPathSelect(string xPathExpression)
		{
			return this.Page.XPathSelect(xPathExpression);
		}

		/// <summary>Evaluates an XPath data-binding expression using the specified prefix and namespace mappings for namespace resolution and returns a node collection that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
		/// <param name="xPathExpression">The XPath expression to evaluate. For details, see <see cref="T:System.Web.UI.XPathBinder" />. </param>
		/// <param name="resolver">A set of prefix and namespace mappings used to for namespace resolution. </param>
		/// <returns>An <see cref="T:System.Collections.IEnumerable" /> list of nodes. </returns>
		// Token: 0x06002244 RID: 8772 RVA: 0x0006FF82 File Offset: 0x0006E182
		protected IEnumerable XPathSelect(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			return this.Page.XPathSelect(xPathExpression, resolver);
		}

		// Token: 0x04001C2C RID: 7212
		private Page _page;

		// Token: 0x04001C2D RID: 7213
		private bool _styleSheetTheme;

		// Token: 0x0200097E RID: 2430
		private class SkinKey
		{
			// Token: 0x06006A28 RID: 27176 RVA: 0x0017B1A6 File Offset: 0x001793A6
			internal SkinKey(string typeName, string skinID)
			{
				this._typeName = typeName;
				if (string.IsNullOrEmpty(skinID))
				{
					this._skinID = null;
					return;
				}
				this._skinID = skinID.ToLower(CultureInfo.InvariantCulture);
			}

			// Token: 0x06006A29 RID: 27177 RVA: 0x0017B1D6 File Offset: 0x001793D6
			public override int GetHashCode()
			{
				if (this._skinID == null)
				{
					return this._typeName.GetHashCode();
				}
				return HashCodeCombiner.CombineHashCodes(this._typeName.GetHashCode(), this._skinID.GetHashCode());
			}

			// Token: 0x06006A2A RID: 27178 RVA: 0x0017B208 File Offset: 0x00179408
			public override bool Equals(object o)
			{
				PageTheme.SkinKey skinKey = (PageTheme.SkinKey)o;
				return this._typeName == skinKey._typeName && this._skinID == skinKey._skinID;
			}

			// Token: 0x040038AF RID: 14511
			private string _skinID;

			// Token: 0x040038B0 RID: 14512
			private string _typeName;
		}
	}
}
