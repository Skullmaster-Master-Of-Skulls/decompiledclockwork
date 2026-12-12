using System;
using System.Collections;
using System.Globalization;
using System.IO;

namespace System.Web.UI
{
	/// <summary>Writes Extensible Hypertext Markup Language (XHTML)-specific characters, including all variations of XHTML modules that derive from XTHML, to the output stream for an ASP.NET server control for mobile devices. Override the <see cref="T:System.Web.UI.XhtmlTextWriter" /> class to provide custom XHTML rendering for ASP.NET pages and server controls.</summary>
	// Token: 0x02000333 RID: 819
	public class XhtmlTextWriter : HtmlTextWriter
	{
		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x060025F2 RID: 9714 RVA: 0x00007722 File Offset: 0x00005922
		internal override bool RenderDivAroundHiddenInputs
		{
			get
			{
				return false;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.XhtmlTextWriter" /> class that uses the line indentation that is specified in the <see cref="F:System.Web.UI.HtmlTextWriter.DefaultTabString" /> field. Use the <see cref="M:System.Web.UI.XhtmlTextWriter.#ctor(System.IO.TextWriter)" /> constructor if you do not want to change the default line indentation.</summary>
		/// <param name="writer">A <see cref="T:System.IO.TextWriter" /> instance that renders the XHTML content. </param>
		// Token: 0x060025F3 RID: 9715 RVA: 0x0007CA8B File Offset: 0x0007AC8B
		public XhtmlTextWriter(TextWriter writer)
			: this(writer, "\t")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.XhtmlTextWriter" /> class with the specified line indentation.</summary>
		/// <param name="writer">A <see cref="T:System.IO.TextWriter" /> instance that renders the XHTML content. </param>
		/// <param name="tabString">The string used to render a line indentation.</param>
		// Token: 0x060025F4 RID: 9716 RVA: 0x0007CA9C File Offset: 0x0007AC9C
		public XhtmlTextWriter(TextWriter writer, string tabString)
			: base(writer, tabString)
		{
			this._commonAttributes.Add("class", true);
			this._commonAttributes.Add("id", true);
			this._commonAttributes.Add("title", true);
			this._commonAttributes.Add("xml:lang", true);
			this.AddRecognizedAttributes("head", new string[] { "xml:lang" });
			this._suppressCommonAttributes["head"] = true;
			this.AddRecognizedAttributes("html", new string[] { "xml:lang", "version", "xmlns" });
			this._suppressCommonAttributes["html"] = true;
			this.AddRecognizedAttributes("title", new string[] { "xml:lang" });
			this._suppressCommonAttributes["title"] = true;
			this.AddRecognizedAttributes("blockquote", new string[] { "cite" });
			this.AddRecognizedAttributes("br", new string[] { "class", "id", "title" });
			this._suppressCommonAttributes["br"] = true;
			this.AddRecognizedAttributes("pre", new string[] { "xml:space" });
			this.AddRecognizedAttributes("q", new string[] { "cite" });
			this.AddRecognizedAttributes("a", new string[] { "accesskey", "charset", "href", "hreflang", "rel", "rev", "tabindex", "type", "title" });
			this.AddRecognizedAttributes("form", new string[] { "action", "method", "enctype" });
			this.AddRecognizedAttributes("input", new string[]
			{
				"accesskey", "checked", "maxlength", "name", "size", "src", "tabindex", "type", "value", "title",
				"disabled"
			});
			this.AddRecognizedAttributes("label", new string[] { "accesskey" });
			this.AddRecognizedAttributes("label", new string[] { "for" });
			this.AddRecognizedAttributes("select", new string[] { "multiple", "name", "size", "tabindex", "disabled" });
			this.AddRecognizedAttributes("option", new string[] { "selected", "value" });
			this.AddRecognizedAttributes("textarea", new string[] { "accesskey", "cols", "name", "rows", "tabindex" });
			this.AddRecognizedAttributes("table", new string[] { "summary", "width" });
			this.AddRecognizedAttributes("td", new string[] { "abbr", "align", "axis", "colspan", "headers", "rowspan", "scope", "valign" });
			this.AddRecognizedAttributes("th", new string[] { "abbr", "align", "axis", "colspan", "headers", "rowspan", "scope", "valign" });
			this.AddRecognizedAttributes("tr", new string[] { "align", "valign" });
			this.AddRecognizedAttributes("img", new string[] { "alt", "height", "longdesc", "src", "width" });
			this.AddRecognizedAttributes("object", new string[]
			{
				"archive", "classid", "codebase", "codetype", "data", "declare", "height", "name", "standby", "tabindex",
				"type", "width"
			});
			this.AddRecognizedAttributes("param", new string[] { "id", "name", "type", "value", "valuetype" });
			this.AddRecognizedAttributes("meta", new string[] { "xml:lang", "content", "http-equiv", "name", "scheme" });
			this._suppressCommonAttributes["meta"] = true;
			this.AddRecognizedAttributes("link", new string[] { "charset", "href", "hreflang", "media", "rel", "rev", "type" });
			this.AddRecognizedAttributes("base", new string[] { "href" });
			this._suppressCommonAttributes["base"] = true;
			this.AddRecognizedAttributes("optgroup", new string[] { "disabled", "label" });
			this.AddRecognizedAttributes("ol", new string[] { "start" });
			this.AddRecognizedAttributes("li", new string[] { "value" });
			this.AddRecognizedAttributes("style", new string[] { "xml:lang", "media", "title", "type", "xml:space" });
			this._suppressCommonAttributes["style"] = true;
		}

		/// <summary>Adds an attribute to an XHTML element. The collection of element-specific attributes for the <see cref="T:System.Web.UI.XhtmlTextWriter" /> object is referenced by the <see cref="P:System.Web.UI.XhtmlTextWriter.ElementSpecificAttributes" /> property.</summary>
		/// <param name="elementName">The XHTML element to add the attribute to.</param>
		/// <param name="attributeName">The attribute to add.</param>
		// Token: 0x060025F5 RID: 9717 RVA: 0x0007D143 File Offset: 0x0007B343
		public virtual void AddRecognizedAttribute(string elementName, string attributeName)
		{
			this.AddRecognizedAttributes(elementName, new string[] { attributeName });
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x0007D158 File Offset: 0x0007B358
		private void AddRecognizedAttributes(string elementName, params string[] attributes)
		{
			Hashtable hashtable = (Hashtable)this._elementSpecificAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._elementSpecificAttributes[elementName] = hashtable;
			}
			foreach (string text in attributes)
			{
				hashtable.Add(text, true);
			}
		}

		/// <summary>Checks an XHTML attribute to ensure that it can be rendered in the opening tag of a <see langword="&lt;form&gt;" /> element.</summary>
		/// <param name="attributeName">The attribute name to check. </param>
		/// <returns>
		///     <see langword="true" /> if the attribute can be applied to a <see langword="&lt;form&gt;" /> element; otherwise, <see langword="false" />.</returns>
		// Token: 0x060025F7 RID: 9719 RVA: 0x0007D1B4 File Offset: 0x0007B3B4
		public override bool IsValidFormAttribute(string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._elementSpecificAttributes["form"];
			return hashtable != null && hashtable[attributeName] != null;
		}

		/// <summary>Determines whether the specified XHTML attribute and its value can be rendered to the current markup element.</summary>
		/// <param name="name">The XHTML attribute to render. </param>
		/// <param name="value">The value assigned to the XHTML attribute. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> enumeration value associated with the XHTML attribute. </param>
		/// <returns>
		///     <see langword="true" /> if the attribute is rendered to the page; otherwise, <see langword="false" />.</returns>
		// Token: 0x060025F8 RID: 9720 RVA: 0x0007D1E8 File Offset: 0x0007B3E8
		protected override bool OnAttributeRender(string name, string value, HtmlTextWriterAttribute key)
		{
			return (this._commonAttributes[name] != null && this._suppressCommonAttributes[base.TagName] == null) || (this._elementSpecificAttributes[base.TagName] != null && ((Hashtable)this._elementSpecificAttributes[base.TagName])[name] != null);
		}

		/// <summary>Determines whether the specified XHTML style attribute and its value can be rendered to the current markup element.</summary>
		/// <param name="name">The XHTML style attribute to render. </param>
		/// <param name="value">The value assigned to the XHTML style attribute. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value associated with the XHTML style attribute. </param>
		/// <returns>
		///     <see langword="true" /> if the style attribute is rendered; otherwise, <see langword="false" />.</returns>
		// Token: 0x060025F9 RID: 9721 RVA: 0x0007D24C File Offset: 0x0007B44C
		protected override bool OnStyleAttributeRender(string name, string value, HtmlTextWriterStyle key)
		{
			return this._docType != XhtmlMobileDocType.XhtmlBasic && (!base.TagName.ToLower(CultureInfo.InvariantCulture).Equals("div") || !name.ToLower(CultureInfo.InvariantCulture).Equals("border-collapse"));
		}

		/// <summary>Removes an attribute from the <see cref="P:System.Web.UI.XhtmlTextWriter.ElementSpecificAttributes" /> collection of an element.</summary>
		/// <param name="elementName">The XHTML element to remove an attribute from.</param>
		/// <param name="attributeName">The attribute to remove from the specified XHTML element.</param>
		// Token: 0x060025FA RID: 9722 RVA: 0x0007D29C File Offset: 0x0007B49C
		public virtual void RemoveRecognizedAttribute(string elementName, string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._elementSpecificAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._elementSpecificAttributes[elementName] = hashtable;
			}
			if (this._commonAttributes[attributeName] == null || this._suppressCommonAttributes[elementName] != null)
			{
				hashtable.Remove(attributeName);
				return;
			}
			this._suppressCommonAttributes[elementName] = true;
			foreach (object obj in this._commonAttributes.Keys)
			{
				string text = (string)obj;
				if (text != attributeName)
				{
					hashtable.Add(attributeName, true);
				}
			}
		}

		/// <summary>Specifies the XHTML document type for the text writer to render to the page or control.</summary>
		/// <param name="docType">One of the <see cref="T:System.Web.UI.XhtmlMobileDocType" /> enumeration values. </param>
		// Token: 0x060025FB RID: 9723 RVA: 0x0007D36C File Offset: 0x0007B56C
		public virtual void SetDocType(XhtmlMobileDocType docType)
		{
			this._docType = docType;
			if (docType != XhtmlMobileDocType.XhtmlBasic && this._commonAttributes["style"] == null)
			{
				this._commonAttributes.Add("style", true);
			}
		}

		/// <summary>Writes a <see langword="&lt;br/&gt;" /> element to the XHTML output stream.</summary>
		// Token: 0x060025FC RID: 9724 RVA: 0x0007D3A0 File Offset: 0x0007B5A0
		public override void WriteBreak()
		{
			this.WriteFullBeginTag("br/");
		}

		/// <summary>Gets a <see cref="T:System.Collections.Hashtable" /> object containing common attributes of the markup tags for the <see cref="T:System.Web.UI.XhtmlTextWriter" /> object.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> object containing common attributes.</returns>
		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x0007D3AD File Offset: 0x0007B5AD
		protected Hashtable CommonAttributes
		{
			get
			{
				return this._commonAttributes;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Hashtable" /> object containing element-specific attributes.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> object containing element-specific attributes.</returns>
		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x0007D3B5 File Offset: 0x0007B5B5
		protected Hashtable ElementSpecificAttributes
		{
			get
			{
				return this._elementSpecificAttributes;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Hashtable" /> object of elements for which <see cref="P:System.Web.UI.XhtmlTextWriter.CommonAttributes" /> attributes are suppressed.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> of elements containing a collection of <see cref="P:System.Web.UI.XhtmlTextWriter.CommonAttributes" /> that are not rendered.</returns>
		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x060025FF RID: 9727 RVA: 0x0007D3BD File Offset: 0x0007B5BD
		protected Hashtable SuppressCommonAttributes
		{
			get
			{
				return this._suppressCommonAttributes;
			}
		}

		// Token: 0x04001DA8 RID: 7592
		private Hashtable _commonAttributes = new Hashtable();

		// Token: 0x04001DA9 RID: 7593
		private Hashtable _elementSpecificAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001DAA RID: 7594
		private Hashtable _suppressCommonAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001DAB RID: 7595
		private XhtmlMobileDocType _docType;
	}
}
