using System;
using System.Collections;
using System.Text;

namespace MailBee.Html
{
	/// <summary>
	/// Provides properties and methods for managing and examining the collection of <see cref="T:MailBee.Html.TagAttribute" /> objects.
	/// </summary>
	/// <remarks>
	/// <para>To access attributes of an HTML <see cref="T:MailBee.Html.Element" />, use <see cref="P:MailBee.Html.Element.Attributes" /> property.</para>
	/// <para>To define a list of HTML attributes (for instance, when creating an HTML processing rule using <see cref="T:MailBee.Html.RuleSet" />
	/// class methods), use <see cref="M:MailBee.Html.TagAttributeCollection.#ctor" /> constructor to create the collection,
	/// then create attributes using <see cref="M:MailBee.Html.TagAttribute.#ctor" /> constructor, set their definitions or names with
	/// <see cref="P:MailBee.Html.TagAttribute.Definition" /> or <see cref="P:MailBee.Html.TagAttribute.Name" /> properties, and add them to the collection
	/// using <see cref="M:MailBee.Html.TagAttributeCollection.Add(MailBee.Html.TagAttribute)" /> method.</para>
	/// </remarks>
	/// <example>The example is available in <see cref="M:MailBee.Html.RuleSet.AddTagProcessingRule(System.String,MailBee.Html.TagAttributeCollection,MailBee.Html.TagAttributeCollection,MailBee.Html.TagAttributeCollection,System.Boolean)" /> topic.</example>
	// Token: 0x02000010 RID: 16
	public class TagAttributeCollection : CollectionBase
	{
		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Html.TagAttribute" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the attribute in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.Html.TagAttribute" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000035 RID: 53
		public TagAttribute this[int index]
		{
			get
			{
				if (this.IsReparseNeeded)
				{
					this.d();
				}
				return (TagAttribute)base.List[index];
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				base.List[index] = value;
				this.IsRebuildNeeded = true;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005F71 File Offset: 0x00004F71
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00005F87 File Offset: 0x00004F87
		internal string Definition
		{
			get
			{
				if (this.IsRebuildNeeded)
				{
					this.e();
				}
				return this.a;
			}
			set
			{
				base.List.Clear();
				this.a = value;
				this.IsReparseNeeded = true;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00005FA2 File Offset: 0x00004FA2
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00005FAA File Offset: 0x00004FAA
		internal bool IsReparseNeeded
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!this.c)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005FBB File Offset: 0x00004FBB
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005FC3 File Offset: 0x00004FC3
		internal bool IsRebuildNeeded
		{
			get
			{
				return this.d;
			}
			set
			{
				if (!this.e)
				{
					this.d = value;
					if (this.d && this.ParentElement != null)
					{
						this.ParentElement.IsRebuildNeeded = value;
					}
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005FF0 File Offset: 0x00004FF0
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005FF8 File Offset: 0x00004FF8
		internal Element ParentElement
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00006001 File Offset: 0x00005001
		public TagAttributeCollection()
		{
			this.ParentElement = null;
			this.a = string.Empty;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00006022 File Offset: 0x00005022
		internal TagAttributeCollection(Element A_0)
		{
			this.ParentElement = A_0;
			this.a = string.Empty;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006043 File Offset: 0x00005043
		internal TagAttributeCollection(string A_0, Element A_1)
		{
			this.ParentElement = A_1;
			this.a = A_0;
		}

		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Html.TagAttribute" /> object to the collection.
		/// </summary>
		/// <param name="attr">The <see cref="T:MailBee.Html.TagAttribute" /> object to be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attr" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x060000AE RID: 174 RVA: 0x00006060 File Offset: 0x00005060
		public void Add(TagAttribute attr)
		{
			if (attr == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Add(attr);
			attr.ParentCollection = this;
			this.IsRebuildNeeded = true;
		}

		/// <summary>
		/// Adds the specified <see cref="T:MailBee.Html.TagAttribute" /> object to the collection at the specified index.
		/// </summary>
		/// <param name="attr">The <see cref="T:MailBee.Html.TagAttribute" /> object to be added to the collection.</param>
		/// <param name="index">The zero-based index where to insert the specified <see cref="T:MailBee.Html.TagAttribute" /> object in the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attr" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is not valid.</exception>
		// Token: 0x060000AF RID: 175 RVA: 0x00006088 File Offset: 0x00005088
		public void Add(TagAttribute attr, int index)
		{
			if (attr == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Insert(index, attr);
			attr.ParentCollection = this;
			this.IsRebuildNeeded = true;
		}

		/// <overloads> Adds multiple attributes to the collection.</overloads>
		/// <summary>
		/// Adds all attributes from the <see cref="T:MailBee.Html.TagAttributeCollection" /> object.
		/// </summary>
		/// <param name="attrs">The attributes from <see cref="T:MailBee.Html.TagAttributeCollection" /> object to be added.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attrs" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x060000B0 RID: 176 RVA: 0x000060B0 File Offset: 0x000050B0
		public void AddRange(TagAttributeCollection attrs)
		{
			if (attrs == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			for (int i = 0; i < attrs.Count; i++)
			{
				base.List.Add(attrs[i]);
				attrs[i].ParentCollection = this;
				this.IsRebuildNeeded = true;
			}
		}

		/// <summary>
		/// Adds elements from the <see cref="T:MailBee.Html.TagAttributeCollection" /> object with specified range.
		/// </summary>
		/// <param name="attrs">The source <see cref="T:MailBee.Html.TagAttributeCollection" /> to add elements from.</param>
		/// <param name="srcIndex">The zero-based index in <paramref name="attrs" /> collection from which to
		/// copy the attributes.</param>
		/// <param name="count">Number of attributes to be added from <paramref name="attrs" /> collection.</param>
		/// <param name="destIndex">The zero-based index in the current collection where to insert the first attribute
		/// from the copied range.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attrs" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index is not valid.</exception>
		// Token: 0x060000B1 RID: 177 RVA: 0x00006100 File Offset: 0x00005100
		public void AddRange(TagAttributeCollection attrs, int srcIndex, int count, int destIndex)
		{
			if (attrs == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			for (int i = 0; i < count; i++)
			{
				base.List.Insert(destIndex + i, attrs[srcIndex + i]);
				attrs[i].ParentCollection = this;
				this.IsRebuildNeeded = true;
			}
		}

		/// <summary>
		/// Removes the specified <see cref="T:MailBee.Html.TagAttribute" /> object from the collection.
		/// <seealso cref="M:MailBee.Html.TagAttributeCollection.RemoveAt(System.Int32)" />
		/// <seealso cref="M:MailBee.Html.TagAttributeCollection.RemoveByName(System.String)" />
		/// </summary>
		/// <param name="attr">The <see cref="T:MailBee.Html.TagAttribute" /> to be removed from the collection.</param>
		/// <returns><b>true</b> if the specified <see cref="T:MailBee.Html.TagAttribute" /> was found and removed; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attr" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x060000B2 RID: 178 RVA: 0x00006150 File Offset: 0x00005150
		public bool Remove(TagAttribute attr)
		{
			if (attr == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Remove(attr);
			this.IsRebuildNeeded = true;
			return true;
		}

		/// <summary>
		/// Removes the <see cref="T:MailBee.Html.TagAttribute" /> object having the the specified zero-based index from the collection.
		/// <seealso cref="M:MailBee.Html.TagAttributeCollection.Remove(MailBee.Html.TagAttribute)" />
		/// <seealso cref="M:MailBee.Html.TagAttributeCollection.RemoveByName(System.String)" />
		/// </summary>
		/// <param name="index">The zero-based index of <see cref="T:MailBee.Html.TagAttribute" /> to be removed from the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x060000B3 RID: 179 RVA: 0x00006171 File Offset: 0x00005171
		public new void RemoveAt(int index)
		{
			base.List.RemoveAt(index);
			this.IsRebuildNeeded = true;
		}

		/// <summary>
		/// Removes all attributes having the specified name from the collection.
		/// <seealso cref="M:MailBee.Html.TagAttributeCollection.Remove(MailBee.Html.TagAttribute)" />
		/// <seealso cref="M:MailBee.Html.TagAttributeCollection.RemoveAt(System.Int32)" />
		/// </summary>
		/// <param name="attrName">The name of the attribute (case-insensitive) to be removed from the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="attrName" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x060000B4 RID: 180 RVA: 0x00006188 File Offset: 0x00005188
		public void RemoveByName(string attrName)
		{
			if (attrName == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			bool flag = false;
			string text = attrName.ToLower();
			for (int i = base.List.Count - 1; i >= 0; i--)
			{
				TagAttribute tagAttribute = this[i];
				if (tagAttribute.Name.ToLower() == text)
				{
					base.List.Remove(tagAttribute);
					flag = true;
				}
			}
			if (flag)
			{
				this.IsRebuildNeeded = true;
			}
		}

		/// <summary>
		/// Removes all attributes from the collection.
		/// </summary>
		// Token: 0x060000B5 RID: 181 RVA: 0x000061F4 File Offset: 0x000051F4
		public void RemoveAll()
		{
			base.List.Clear();
			this.IsRebuildNeeded = true;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00006208 File Offset: 0x00005208
		internal void d()
		{
			this.e = true;
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			string text = null;
			int num = 0;
			for (int i = 0; i < this.a.Length; i++)
			{
				stringBuilder.Append(this.a[i]);
				switch (num)
				{
				case 0:
					if (stringBuilder.ToString().Replace(" ", string.Empty).Replace("\t", string.Empty)
						.Replace("\n", string.Empty)
						.Replace("\r", string.Empty) != string.Empty && this.a[i].ToString().IndexOfAny(TagAttributeCollection.h) != -1)
					{
						if (this.a[i] == '=')
						{
							num = 2;
						}
						else
						{
							num = 1;
						}
					}
					break;
				case 1:
					if (this.a[i] == '=')
					{
						num = 2;
					}
					else if (this.a[i].ToString().IndexOfAny(TagAttributeCollection.g) != -1)
					{
						num = 0;
						this.Add(new TagAttribute(stringBuilder.ToString(), this));
						stringBuilder = new StringBuilder();
					}
					break;
				case 2:
					if (text == null && this.a.Substring(i, 1).IndexOfAny(TagAttributeCollection.g) == -1)
					{
						text = ((this.a[i] == '"' || this.a[i] == '\'') ? this.a[i].ToString() : " ");
					}
					else if ((text == " " && this.a.Substring(i, 1).IndexOfAny(TagAttributeCollection.g) != -1) || ((text == "'" || text == "\"") && text == this.a[i].ToString() && this.a[i - 1] != '\\'))
					{
						num = 0;
						this.Add(new TagAttribute(stringBuilder.ToString().Trim(), this));
						stringBuilder = new StringBuilder(string.Empty);
						text = null;
					}
					break;
				}
				if (i == this.a.Length - 1 && stringBuilder.ToString().Trim() != string.Empty && stringBuilder.ToString().Replace(" ", string.Empty).Replace("\t", string.Empty)
					.Replace("\n", string.Empty)
					.Replace("\r", string.Empty) != string.Empty)
				{
					this.Add(new TagAttribute(stringBuilder.ToString(), this));
				}
			}
			this.IsReparseNeeded = false;
			this.e = false;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000064EC File Offset: 0x000054EC
		internal void e()
		{
			this.c = true;
			bool flag = false;
			StringBuilder stringBuilder = new StringBuilder(string.Empty);
			if (base.Count > 0)
			{
				foreach (object obj in base.List)
				{
					TagAttribute tagAttribute = (TagAttribute)obj;
					if (tagAttribute.Name == "/")
					{
						flag = true;
					}
					else
					{
						stringBuilder.Append(" ").Append(tagAttribute.Name);
						if (tagAttribute.Value != null)
						{
							stringBuilder.Append("=").Append(tagAttribute.Value);
						}
					}
				}
				if (flag)
				{
					stringBuilder.Append(" ").Append("/");
				}
			}
			this.Definition = stringBuilder.ToString();
			this.c = false;
			this.IsRebuildNeeded = false;
			this.IsReparseNeeded = false;
		}

		// Token: 0x04000054 RID: 84
		private string a;

		// Token: 0x04000055 RID: 85
		private bool b = true;

		// Token: 0x04000056 RID: 86
		private bool c;

		// Token: 0x04000057 RID: 87
		private bool d;

		// Token: 0x04000058 RID: 88
		private bool e;

		// Token: 0x04000059 RID: 89
		private Element f;

		// Token: 0x0400005A RID: 90
		private static readonly char[] g = " \t\r\n".ToCharArray();

		// Token: 0x0400005B RID: 91
		private static readonly char[] h = " \t\r\n=".ToCharArray();

		// Token: 0x02000011 RID: 17
		private enum a
		{
			// Token: 0x0400005D RID: 93
			a,
			// Token: 0x0400005E RID: 94
			b,
			// Token: 0x0400005F RID: 95
			c
		}
	}
}
