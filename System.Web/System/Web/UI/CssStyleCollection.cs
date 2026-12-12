using System;
using System.Collections;
using System.Collections.Specialized;
using System.IO;
using System.Text.RegularExpressions;

namespace System.Web.UI
{
	/// <summary>Contains the HTML cascading-style sheets (CSS) inline style attributes for a specified HTML server control. This class cannot be inherited.</summary>
	// Token: 0x0200026A RID: 618
	public sealed class CssStyleCollection
	{
		// Token: 0x06001D4A RID: 7498 RVA: 0x0005EFCF File Offset: 0x0005D1CF
		internal CssStyleCollection()
			: this(null)
		{
		}

		// Token: 0x06001D4B RID: 7499 RVA: 0x0005EFD8 File Offset: 0x0005D1D8
		internal CssStyleCollection(StateBag state)
		{
			this._state = state;
		}

		/// <summary>Gets or sets the specified CSS value for the HTML server control.</summary>
		/// <param name="key">The index to the CSS attribute. </param>
		/// <returns>The value of <paramref name="key" />.</returns>
		// Token: 0x17000849 RID: 2121
		public string this[string key]
		{
			get
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				string text = (string)this._table[key];
				if (text == null)
				{
					HtmlTextWriterStyle styleKey = CssTextWriter.GetStyleKey(key);
					if (styleKey != (HtmlTextWriterStyle)(-1))
					{
						text = this[styleKey];
					}
				}
				return text;
			}
			set
			{
				this.Add(key, value);
			}
		}

		/// <summary>Gets or sets the specified <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> value for the HTML server control.</summary>
		/// <param name="key">An <see cref="T:System.Web.UI.HtmlTextWriterStyle" />.</param>
		/// <returns>The value <paramref name="key" />; otherwise, <see langword="null" />, if <paramref name="key" /> is not in the server control's collection.</returns>
		// Token: 0x1700084A RID: 2122
		public string this[HtmlTextWriterStyle key]
		{
			get
			{
				if (this._intTable == null)
				{
					return null;
				}
				return (string)this._intTable[(int)key];
			}
			set
			{
				this.Add(key, value);
			}
		}

		/// <summary>Gets a collection of keys to all the styles in the <see cref="T:System.Web.UI.CssStyleCollection" /> object for a specific HTML server control.</summary>
		/// <returns>A collection of keys contained in the <see cref="T:System.Web.UI.CssStyleCollection" /> for the specified HTML server control.</returns>
		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x0005F064 File Offset: 0x0005D264
		public ICollection Keys
		{
			get
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				if (this._intTable != null)
				{
					string[] array = new string[this._table.Count + this._intTable.Count];
					int num = 0;
					foreach (object obj in this._table.Keys)
					{
						string text = (string)obj;
						array[num] = text;
						num++;
					}
					foreach (object obj2 in this._intTable.Keys)
					{
						HtmlTextWriterStyle htmlTextWriterStyle = (HtmlTextWriterStyle)obj2;
						array[num] = CssTextWriter.GetStyleName(htmlTextWriterStyle);
						num++;
					}
					return array;
				}
				return this._table.Keys;
			}
		}

		/// <summary>Gets the number of items in the <see cref="T:System.Web.UI.CssStyleCollection" /> object.</summary>
		/// <returns>The number of items in the <see cref="T:System.Web.UI.CssStyleCollection" /> object.</returns>
		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06001D51 RID: 7505 RVA: 0x0005F168 File Offset: 0x0005D368
		public int Count
		{
			get
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				return this._table.Count + ((this._intTable != null) ? this._intTable.Count : 0);
			}
		}

		/// <summary>Gets or sets the value of the <see langword="style" /> attribute of the HTML server control.</summary>
		/// <returns>The style string literal.</returns>
		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x0005F19A File Offset: 0x0005D39A
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x0005F1D4 File Offset: 0x0005D3D4
		public string Value
		{
			get
			{
				if (this._state == null)
				{
					if (this._style == null)
					{
						this._style = this.BuildString();
					}
					return this._style;
				}
				return (string)this._state["style"];
			}
			set
			{
				if (this._state == null)
				{
					this._style = value;
				}
				else
				{
					this._state["style"] = value;
				}
				this._table = null;
			}
		}

		/// <summary>Adds a style item to the <see cref="T:System.Web.UI.CssStyleCollection" /> of a control using the specified name/value pair.</summary>
		/// <param name="key">The name of the new style attribute to add to the collection. </param>
		/// <param name="value">The value of the style attribute to add to the collection. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="key" /> is <see langword="null" />.</exception>
		// Token: 0x06001D54 RID: 7508 RVA: 0x0005F200 File Offset: 0x0005D400
		public void Add(string key, string value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentNullException("key");
			}
			if (this._table == null)
			{
				this.ParseString();
			}
			this._table[key] = value;
			if (this._intTable != null)
			{
				HtmlTextWriterStyle styleKey = CssTextWriter.GetStyleKey(key);
				if (styleKey != (HtmlTextWriterStyle)(-1))
				{
					this._intTable.Remove(styleKey);
				}
			}
			if (this._state != null)
			{
				this._state["style"] = this.BuildString();
			}
			this._style = null;
		}

		/// <summary>Adds a style item to the <see cref="T:System.Web.UI.CssStyleCollection" /> collection of a control using the specified <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value and corresponding value.</summary>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value to add to the collection.</param>
		/// <param name="value">The value of the style attribute to add to the collection.</param>
		// Token: 0x06001D55 RID: 7509 RVA: 0x0005F284 File Offset: 0x0005D484
		public void Add(HtmlTextWriterStyle key, string value)
		{
			if (this._intTable == null)
			{
				this._intTable = new HybridDictionary();
			}
			this._intTable[(int)key] = value;
			string styleName = CssTextWriter.GetStyleName(key);
			if (styleName.Length != 0)
			{
				if (this._table == null)
				{
					this.ParseString();
				}
				this._table.Remove(styleName);
			}
			if (this._state != null)
			{
				this._state["style"] = this.BuildString();
			}
			this._style = null;
		}

		/// <summary>Removes a style item from the <see cref="T:System.Web.UI.CssStyleCollection" /> of a control using the specified style key.</summary>
		/// <param name="key">The string literal of the style item to remove. </param>
		// Token: 0x06001D56 RID: 7510 RVA: 0x0005F304 File Offset: 0x0005D504
		public void Remove(string key)
		{
			if (this._table == null)
			{
				this.ParseString();
			}
			if (this._table[key] != null)
			{
				this._table.Remove(key);
				if (this._state != null)
				{
					this._state["style"] = this.BuildString();
				}
				this._style = null;
			}
		}

		/// <summary>Removes a style item from the <see cref="T:System.Web.UI.CssStyleCollection" /> collection of a control using the specified <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value.</summary>
		/// <param name="key">The <see cref="T:System.Web.UI.HtmlTextWriterStyle" /> enumeration value to remove.</param>
		// Token: 0x06001D57 RID: 7511 RVA: 0x0005F360 File Offset: 0x0005D560
		public void Remove(HtmlTextWriterStyle key)
		{
			if (this._intTable == null)
			{
				return;
			}
			this._intTable.Remove((int)key);
			if (this._state != null)
			{
				this._state["style"] = this.BuildString();
			}
			this._style = null;
		}

		/// <summary>Removes all style items from the <see cref="T:System.Web.UI.CssStyleCollection" /> object.</summary>
		// Token: 0x06001D58 RID: 7512 RVA: 0x0005F3AC File Offset: 0x0005D5AC
		public void Clear()
		{
			this._table = null;
			this._intTable = null;
			if (this._state != null)
			{
				this._state.Remove("style");
			}
			this._style = null;
		}

		// Token: 0x06001D59 RID: 7513 RVA: 0x0005F3DC File Offset: 0x0005D5DC
		private string BuildString()
		{
			if ((this._table == null || this._table.Count == 0) && (this._intTable == null || this._intTable.Count == 0))
			{
				return null;
			}
			StringWriter stringWriter = new StringWriter();
			CssTextWriter cssTextWriter = new CssTextWriter(stringWriter);
			this.Render(cssTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x06001D5A RID: 7514 RVA: 0x0005F430 File Offset: 0x0005D630
		private void ParseString()
		{
			this._table = new HybridDictionary(true);
			string text = ((this._state == null) ? this._style : ((string)this._state["style"]));
			Match match;
			if (text != null && (match = CssStyleCollection._styleAttribRegex.Match(text, 0)).Success)
			{
				CaptureCollection captures = match.Groups["stylename"].Captures;
				CaptureCollection captures2 = match.Groups["styleval"].Captures;
				for (int i = 0; i < captures.Count; i++)
				{
					string text2 = captures[i].ToString();
					string text3 = captures2[i].ToString();
					this._table[text2] = text3;
				}
			}
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0005F4F8 File Offset: 0x0005D6F8
		internal void Render(CssTextWriter writer)
		{
			if (this._table != null && this._table.Count > 0)
			{
				foreach (object obj in this._table)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					writer.WriteAttribute((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
			if (this._intTable != null && this._intTable.Count > 0)
			{
				foreach (object obj2 in this._intTable)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					writer.WriteAttribute((HtmlTextWriterStyle)dictionaryEntry2.Key, (string)dictionaryEntry2.Value);
				}
			}
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0005F5F4 File Offset: 0x0005D7F4
		internal void Render(HtmlTextWriter writer)
		{
			if (this._table != null && this._table.Count > 0)
			{
				foreach (object obj in this._table)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					writer.AddStyleAttribute((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
				}
			}
			if (this._intTable != null && this._intTable.Count > 0)
			{
				foreach (object obj2 in this._intTable)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					writer.AddStyleAttribute((HtmlTextWriterStyle)dictionaryEntry2.Key, (string)dictionaryEntry2.Value);
				}
			}
		}

		// Token: 0x0400194E RID: 6478
		private static readonly Regex _styleAttribRegex = new Regex("\\G(\\s*(;\\s*)*(?<stylename>[^:]+?)\\s*:\\s*(?<styleval>[^;]*))*\\s*(;\\s*)*$", RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.Singleline);

		// Token: 0x0400194F RID: 6479
		private StateBag _state;

		// Token: 0x04001950 RID: 6480
		private string _style;

		// Token: 0x04001951 RID: 6481
		private IDictionary _table;

		// Token: 0x04001952 RID: 6482
		private IDictionary _intTable;
	}
}
