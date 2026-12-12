using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents an HTML attribute.
	/// </summary>
	// Token: 0x02000004 RID: 4
	[DebuggerDisplay("Name: {OriginalName}, Value: {Value}")]
	public class HtmlAttribute : IComparable
	{
		// Token: 0x0600000C RID: 12 RVA: 0x0000217E File Offset: 0x0000037E
		internal HtmlAttribute(HtmlDocument ownerdocument)
		{
			this._ownerdocument = ownerdocument;
		}

		/// <summary>
		/// Gets the line number of this attribute in the document.
		/// </summary>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002194 File Offset: 0x00000394
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000219C File Offset: 0x0000039C
		public int Line
		{
			get
			{
				return this._line;
			}
			internal set
			{
				this._line = value;
			}
		}

		/// <summary>
		/// Gets the column number of this attribute in the document.
		/// </summary>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000021A5 File Offset: 0x000003A5
		public int LinePosition
		{
			get
			{
				return this._lineposition;
			}
		}

		/// <summary>
		/// Gets the qualified name of the attribute.
		/// </summary>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000021AD File Offset: 0x000003AD
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000021E4 File Offset: 0x000003E4
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					this._name = this._ownerdocument.Text.Substring(this._namestartindex, this._namelength);
				}
				return this._name.ToLower();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._name = value;
				if (this._ownernode != null)
				{
					this._ownernode.SetChanged();
				}
			}
		}

		/// <summary>
		/// Name of attribute with original case
		/// </summary>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000220E File Offset: 0x0000040E
		public string OriginalName
		{
			get
			{
				return this._name;
			}
		}

		/// <summary>
		/// Gets the HTML document to which this attribute belongs.
		/// </summary>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002216 File Offset: 0x00000416
		public HtmlDocument OwnerDocument
		{
			get
			{
				return this._ownerdocument;
			}
		}

		/// <summary>
		/// Gets the HTML node to which this attribute belongs.
		/// </summary>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000014 RID: 20 RVA: 0x0000221E File Offset: 0x0000041E
		public HtmlNode OwnerNode
		{
			get
			{
				return this._ownernode;
			}
		}

		/// <summary>
		/// Specifies what type of quote the data should be wrapped in
		/// </summary>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002226 File Offset: 0x00000426
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000222E File Offset: 0x0000042E
		public AttributeValueQuote QuoteType
		{
			get
			{
				return this._quoteType;
			}
			set
			{
				this._quoteType = value;
			}
		}

		/// <summary>
		/// Gets the stream position of this attribute in the document, relative to the start of the document.
		/// </summary>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002237 File Offset: 0x00000437
		public int StreamPosition
		{
			get
			{
				return this._streamposition;
			}
		}

		/// <summary>
		/// Gets or sets the value of the attribute.
		/// </summary>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002240 File Offset: 0x00000440
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000022A4 File Offset: 0x000004A4
		public string Value
		{
			get
			{
				if (this._value == null && this._ownerdocument.Text == null && this._valuestartindex == 0 && this._valuelength == 0)
				{
					return null;
				}
				if (this._value == null)
				{
					this._value = this._ownerdocument.Text.Substring(this._valuestartindex, this._valuelength);
				}
				return this._value;
			}
			set
			{
				this._value = value;
				if (this._ownernode != null)
				{
					this._ownernode.SetChanged();
				}
			}
		}

		/// <summary>
		/// Gets the DeEntitized value of the attribute.
		/// </summary>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000022C0 File Offset: 0x000004C0
		public string DeEntitizeValue
		{
			get
			{
				return HtmlEntity.DeEntitize(this.Value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000022CD File Offset: 0x000004CD
		internal string XmlName
		{
			get
			{
				return HtmlDocument.GetXmlName(this.Name, true);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000022DB File Offset: 0x000004DB
		internal string XmlValue
		{
			get
			{
				return this.Value;
			}
		}

		/// <summary>
		/// Gets a valid XPath string that points to this Attribute
		/// </summary>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000022E3 File Offset: 0x000004E3
		public string XPath
		{
			get
			{
				return ((this.OwnerNode == null) ? "/" : (this.OwnerNode.XPath + "/")) + this.GetRelativeXpath();
			}
		}

		/// <summary>
		/// Compares the current instance with another attribute. Comparison is based on attributes' name.
		/// </summary>
		/// <param name="obj">An attribute to compare with this instance.</param>
		/// <returns>A 32-bit signed integer that indicates the relative order of the names comparison.</returns>
		// Token: 0x0600001E RID: 30 RVA: 0x00002314 File Offset: 0x00000514
		public int CompareTo(object obj)
		{
			HtmlAttribute htmlAttribute = obj as HtmlAttribute;
			if (htmlAttribute == null)
			{
				throw new ArgumentException("obj");
			}
			return this.Name.CompareTo(htmlAttribute.Name);
		}

		/// <summary>
		/// Creates a duplicate of this attribute.
		/// </summary>
		/// <returns>The cloned attribute.</returns>
		// Token: 0x0600001F RID: 31 RVA: 0x00002347 File Offset: 0x00000547
		public HtmlAttribute Clone()
		{
			return new HtmlAttribute(this._ownerdocument)
			{
				Name = this.Name,
				Value = this.Value,
				QuoteType = this.QuoteType
			};
		}

		/// <summary>
		/// Removes this attribute from it's parents collection
		/// </summary>
		// Token: 0x06000020 RID: 32 RVA: 0x00002378 File Offset: 0x00000578
		public void Remove()
		{
			this._ownernode.Attributes.Remove(this);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000238C File Offset: 0x0000058C
		private string GetRelativeXpath()
		{
			if (this.OwnerNode == null)
			{
				return this.Name;
			}
			int num = 1;
			foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)this.OwnerNode.Attributes))
			{
				if (!(htmlAttribute.Name != this.Name))
				{
					if (htmlAttribute == this)
					{
						break;
					}
					num++;
				}
			}
			return string.Concat(new object[] { "@", this.Name, "[", num, "]" });
		}

		// Token: 0x04000004 RID: 4
		private int _line;

		// Token: 0x04000005 RID: 5
		internal int _lineposition;

		// Token: 0x04000006 RID: 6
		internal string _name;

		// Token: 0x04000007 RID: 7
		internal int _namelength;

		// Token: 0x04000008 RID: 8
		internal int _namestartindex;

		// Token: 0x04000009 RID: 9
		internal HtmlDocument _ownerdocument;

		// Token: 0x0400000A RID: 10
		internal HtmlNode _ownernode;

		// Token: 0x0400000B RID: 11
		private AttributeValueQuote _quoteType = AttributeValueQuote.DoubleQuote;

		// Token: 0x0400000C RID: 12
		internal int _streamposition;

		// Token: 0x0400000D RID: 13
		internal string _value;

		// Token: 0x0400000E RID: 14
		internal int _valuelength;

		// Token: 0x0400000F RID: 15
		internal int _valuestartindex;
	}
}
