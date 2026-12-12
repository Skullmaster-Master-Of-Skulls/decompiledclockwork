using System;
using System.Collections;
using System.IO;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Writes a series of cHTML-specific characters and text to the output stream of an ASP.NET server control. The <see cref="T:System.Web.UI.ChtmlTextWriter" /> class provides formatting capabilities that ASP.NET server controls use when rendering cHTML content to clients.</summary>
	// Token: 0x0200024F RID: 591
	public class ChtmlTextWriter : Html32TextWriter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ChtmlTextWriter" /> class that uses the <see cref="F:System.Web.UI.HtmlTextWriter.DefaultTabString" /> constant to indent lines.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> that renders the markup content. </param>
		// Token: 0x06001B38 RID: 6968 RVA: 0x000550E9 File Offset: 0x000532E9
		public ChtmlTextWriter(TextWriter writer)
			: this(writer, "\t")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.ChtmlTextWriter" /> class with the specified line indentation.</summary>
		/// <param name="writer">The <see cref="T:System.IO.TextWriter" /> that renders the markup content. </param>
		/// <param name="tabString">The number of spaces defined in the <see cref="P:System.Web.UI.HtmlTextWriter.Indent" />. </param>
		// Token: 0x06001B39 RID: 6969 RVA: 0x000550F8 File Offset: 0x000532F8
		public ChtmlTextWriter(TextWriter writer, string tabString)
			: base(writer, tabString)
		{
			this._globalSuppressedAttributes["onclick"] = true;
			this._globalSuppressedAttributes["ondblclick"] = true;
			this._globalSuppressedAttributes["onmousedown"] = true;
			this._globalSuppressedAttributes["onmouseup"] = true;
			this._globalSuppressedAttributes["onmouseover"] = true;
			this._globalSuppressedAttributes["onmousemove"] = true;
			this._globalSuppressedAttributes["onmouseout"] = true;
			this._globalSuppressedAttributes["onkeypress"] = true;
			this._globalSuppressedAttributes["onkeydown"] = true;
			this._globalSuppressedAttributes["onkeyup"] = true;
			this.RemoveRecognizedAttributeInternal("div", "accesskey");
			this.RemoveRecognizedAttributeInternal("div", "cellspacing");
			this.RemoveRecognizedAttributeInternal("div", "cellpadding");
			this.RemoveRecognizedAttributeInternal("div", "gridlines");
			this.RemoveRecognizedAttributeInternal("div", "rules");
			this.RemoveRecognizedAttributeInternal("span", "cellspacing");
			this.RemoveRecognizedAttributeInternal("span", "cellpadding");
			this.RemoveRecognizedAttributeInternal("span", "gridlines");
			this.RemoveRecognizedAttributeInternal("span", "rules");
		}

		/// <summary>Adds an attribute to a cHTML element of the <see cref="T:System.Web.UI.ChtmlTextWriter" /> object.</summary>
		/// <param name="elementName">The cHTML element to add the attribute to.</param>
		/// <param name="attributeName">The attribute to add to <paramref name="elementName" />.</param>
		// Token: 0x06001B3A RID: 6970 RVA: 0x000552AC File Offset: 0x000534AC
		public virtual void AddRecognizedAttribute(string elementName, string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._recognizedAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._recognizedAttributes[elementName] = hashtable;
			}
			hashtable.Add(attributeName, true);
		}

		/// <summary>Determines whether the specified cHTML attribute and its value are rendered to the requesting page. You can override the <see cref="M:System.Web.UI.ChtmlTextWriter.OnAttributeRender(System.String,System.String,System.Web.UI.HtmlTextWriterAttribute)" /> method in classes that derive from the <see cref="T:System.Web.UI.ChtmlTextWriter" /> class to filter out attributes that you do not want to render on devices that support cHTML.</summary>
		/// <param name="name">The cHTML attribute to render. </param>
		/// <param name="value">The value assigned to <paramref name="name" />. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterAttribute" /> associated with <paramref name="name" />. </param>
		/// <returns>
		///     <see langword="true" /> to write the attribute and its value to the <see cref="T:System.Web.UI.ChtmlTextWriter" /> output stream; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B3B RID: 6971 RVA: 0x000552F4 File Offset: 0x000534F4
		protected override bool OnAttributeRender(string name, string value, HtmlTextWriterAttribute key)
		{
			Hashtable hashtable = (Hashtable)this._recognizedAttributes[base.TagName];
			if (hashtable != null && hashtable[name] != null)
			{
				return true;
			}
			if (this._globalSuppressedAttributes[name] != null)
			{
				return false;
			}
			Hashtable hashtable2 = (Hashtable)this._suppressedAttributes[base.TagName];
			return hashtable2 == null || hashtable2[name] == null;
		}

		/// <summary>Determines whether the specified cHTML markup style attribute and its value can be rendered to the current markup element.</summary>
		/// <param name="name">A string containing the name of the style attribute to render. </param>
		/// <param name="value">A string containing the value that is assigned to <paramref name="name" />. </param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> associated with <paramref name="name" />.</param>
		/// <returns>
		///     <see langword="true" /> if the style can be rendered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B3C RID: 6972 RVA: 0x0005535C File Offset: 0x0005355C
		protected override bool OnStyleAttributeRender(string name, string value, HtmlTextWriterStyle key)
		{
			return (key != HtmlTextWriterStyle.TextDecoration || !StringUtil.EqualsIgnoreCase("line-through", value)) && base.OnStyleAttributeRender(name, value, key);
		}

		/// <summary>Determines whether the specified cHTML markup element is rendered to the requesting page. </summary>
		/// <param name="name">A string containing the name of the cHTML element to render.</param>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> associated with <paramref name="name" />.</param>
		/// <returns>
		///     <see langword="true" /> if the specified cHTML markup element can be rendered; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001B3D RID: 6973 RVA: 0x0005537B File Offset: 0x0005357B
		protected override bool OnTagRender(string name, HtmlTextWriterTag key)
		{
			return base.OnTagRender(name, key) && key != HtmlTextWriterTag.Span;
		}

		/// <summary>Removes an attribute of a cHTML element of the <see cref="T:System.Web.UI.ChtmlTextWriter" /> object.</summary>
		/// <param name="elementName">The cHTML element to remove an attribute from.</param>
		/// <param name="attributeName">The attribute to remove from <paramref name="elementName" />.</param>
		// Token: 0x06001B3E RID: 6974 RVA: 0x00055391 File Offset: 0x00053591
		public virtual void RemoveRecognizedAttribute(string elementName, string attributeName)
		{
			this.RemoveRecognizedAttributeInternal(elementName, attributeName);
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x0005539C File Offset: 0x0005359C
		private void RemoveRecognizedAttributeInternal(string elementName, string attributeName)
		{
			Hashtable hashtable = (Hashtable)this._suppressedAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._suppressedAttributes[elementName] = hashtable;
			}
			hashtable.Add(attributeName, true);
			hashtable = (Hashtable)this._recognizedAttributes[elementName];
			if (hashtable == null)
			{
				hashtable = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
				this._recognizedAttributes[elementName] = hashtable;
			}
			hashtable.Remove(attributeName);
		}

		/// <summary>Writes a <see langword="br" /> element to the cHTML output stream.</summary>
		// Token: 0x06001B40 RID: 6976 RVA: 0x00055417 File Offset: 0x00053617
		public override void WriteBreak()
		{
			this.Write("<br>");
		}

		/// <summary>Encodes the specified text for the requesting device, and then writes it to the output stream. </summary>
		/// <param name="text">The text string to encode and write to the output stream. </param>
		// Token: 0x06001B41 RID: 6977 RVA: 0x00055424 File Offset: 0x00053624
		public override void WriteEncodedText(string text)
		{
			if (text == null || text.Length == 0)
			{
				return;
			}
			int length = text.Length;
			int num = -1;
			for (int i = 0; i < length; i++)
			{
				int num2 = (int)text[i];
				if (num2 > 160 && num2 < 256)
				{
					if (num != -1)
					{
						base.WriteEncodedText(text.Substring(num, i - num));
						num = -1;
					}
					base.Write(text[i]);
				}
				else if (num == -1)
				{
					num = i;
				}
			}
			if (num != -1)
			{
				if (num == 0)
				{
					base.WriteEncodedText(text);
					return;
				}
				base.WriteEncodedText(text.Substring(num, length - num));
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Hashtable" /> object of recognized attributes that could be rendered on cHTML elements.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> of recognized cHTML attributes.</returns>
		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001B42 RID: 6978 RVA: 0x000554B4 File Offset: 0x000536B4
		protected Hashtable RecognizedAttributes
		{
			get
			{
				return this._recognizedAttributes;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Hashtable" /> object of user-specified suppressed attributes that are not rendered on cHTML elements.</summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> of suppressed cHTML attributes.</returns>
		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001B43 RID: 6979 RVA: 0x000554BC File Offset: 0x000536BC
		protected Hashtable SuppressedAttributes
		{
			get
			{
				return this._suppressedAttributes;
			}
		}

		/// <summary>Gets a <see cref="T:System.Collections.Hashtable" /> object of globally suppressed attributes that cannot be rendered on cHTML elements. </summary>
		/// <returns>A <see cref="T:System.Collections.Hashtable" /> of globally suppressed cHTML attributes.</returns>
		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001B44 RID: 6980 RVA: 0x000554C4 File Offset: 0x000536C4
		protected Hashtable GlobalSuppressedAttributes
		{
			get
			{
				return this._globalSuppressedAttributes;
			}
		}

		// Token: 0x0400188E RID: 6286
		private Hashtable _recognizedAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x0400188F RID: 6287
		private Hashtable _suppressedAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x04001890 RID: 6288
		private Hashtable _globalSuppressedAttributes = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
	}
}
