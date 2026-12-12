using System;
using System.Collections;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Provides object-model access to all attributes declared in the opening tag of an ASP.NET server control element. This class cannot be inherited.</summary>
	// Token: 0x0200023D RID: 573
	public sealed class AttributeCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.AttributeCollection" /> class.</summary>
		/// <param name="bag">An object that contains the attribute keys and their values from the opening tag of the server control. </param>
		// Token: 0x06001AC0 RID: 6848 RVA: 0x00053D06 File Offset: 0x00051F06
		public AttributeCollection(StateBag bag)
		{
			this._bag = bag;
		}

		/// <summary>Gets or sets a specified attribute value for a server control.</summary>
		/// <param name="key">The location of the attribute in the collection. </param>
		/// <returns>The attribute value.</returns>
		// Token: 0x17000783 RID: 1923
		public string this[string key]
		{
			get
			{
				if (this._styleColl != null && StringUtil.EqualsIgnoreCase(key, "style"))
				{
					return this._styleColl.Value;
				}
				return this._bag[key] as string;
			}
			set
			{
				this.Add(key, value);
			}
		}

		/// <summary>Gets a collection of keys to all attributes in the server control's <see cref="T:System.Web.UI.AttributeCollection" /> object.</summary>
		/// <returns>The collection of keys.</returns>
		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001AC3 RID: 6851 RVA: 0x00053D53 File Offset: 0x00051F53
		public ICollection Keys
		{
			get
			{
				return this._bag.Keys;
			}
		}

		/// <summary>Gets the number of attributes in the <see cref="T:System.Web.UI.AttributeCollection" /> object.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x00053D60 File Offset: 0x00051F60
		public int Count
		{
			get
			{
				return this._bag.Count;
			}
		}

		/// <summary>Gets a collection of styles for the ASP.NET server control to which the current <see cref="T:System.Web.UI.AttributeCollection" /> object belongs.</summary>
		/// <returns>A collection that contains the styles for the current server control.</returns>
		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001AC5 RID: 6853 RVA: 0x00053D6D File Offset: 0x00051F6D
		public CssStyleCollection CssStyle
		{
			get
			{
				if (this._styleColl == null)
				{
					this._styleColl = new CssStyleCollection(this._bag);
				}
				return this._styleColl;
			}
		}

		/// <summary>Adds an attribute to a server control's <see cref="T:System.Web.UI.AttributeCollection" /> object.</summary>
		/// <param name="key">The attribute name. </param>
		/// <param name="value">The attribute value. </param>
		// Token: 0x06001AC6 RID: 6854 RVA: 0x00053D8E File Offset: 0x00051F8E
		public void Add(string key, string value)
		{
			if (this._styleColl != null && StringUtil.EqualsIgnoreCase(key, "style"))
			{
				this._styleColl.Value = value;
				return;
			}
			this._bag[key] = value;
		}

		/// <summary>Determines whether the current instance of the <see cref="T:System.Web.UI.AttributeCollection" /> object is equal to the specified object.</summary>
		/// <param name="o">The object instance to compare with this instance.</param>
		/// <returns>
		///     <see langword="true" /> if the object that is contained in the <paramref name="o" /> parameter is equal to the current instance of <see cref="T:System.Web.UI.AttributeCollection" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06001AC7 RID: 6855 RVA: 0x00053DC0 File Offset: 0x00051FC0
		public override bool Equals(object o)
		{
			AttributeCollection attributeCollection = o as AttributeCollection;
			if (attributeCollection == null)
			{
				return false;
			}
			if (attributeCollection.Count != this._bag.Count)
			{
				return false;
			}
			foreach (object obj in this._bag)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (this[(string)dictionaryEntry.Key] != attributeCollection[(string)dictionaryEntry.Key])
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06001AC8 RID: 6856 RVA: 0x00053E68 File Offset: 0x00052068
		public override int GetHashCode()
		{
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			foreach (object obj in this._bag)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				hashCodeCombiner.AddObject(dictionaryEntry.Key);
				hashCodeCombiner.AddObject(dictionaryEntry.Value);
			}
			return hashCodeCombiner.CombinedHash32;
		}

		/// <summary>Removes an attribute from a server control's <see cref="T:System.Web.UI.AttributeCollection" /> object.</summary>
		/// <param name="key">The name of the attribute to remove. </param>
		// Token: 0x06001AC9 RID: 6857 RVA: 0x00053EE0 File Offset: 0x000520E0
		public void Remove(string key)
		{
			if (this._styleColl != null && StringUtil.EqualsIgnoreCase(key, "style"))
			{
				this._styleColl.Clear();
				return;
			}
			this._bag.Remove(key);
		}

		/// <summary>Removes all attributes from a server control's <see cref="T:System.Web.UI.AttributeCollection" /> object.</summary>
		// Token: 0x06001ACA RID: 6858 RVA: 0x00053F0F File Offset: 0x0005210F
		public void Clear()
		{
			this._bag.Clear();
			if (this._styleColl != null)
			{
				this._styleColl.Clear();
			}
		}

		/// <summary>Writes the collection of attributes to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> output stream for the control to which the collection belongs.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that writes the attribute collection to the current output stream. </param>
		// Token: 0x06001ACB RID: 6859 RVA: 0x00053F30 File Offset: 0x00052130
		public void Render(HtmlTextWriter writer)
		{
			if (this._bag.Count > 0)
			{
				IDictionaryEnumerator enumerator = this._bag.GetEnumerator();
				while (enumerator.MoveNext())
				{
					StateItem stateItem = enumerator.Value as StateItem;
					if (stateItem != null)
					{
						string text = stateItem.Value as string;
						string text2 = enumerator.Key as string;
						if (text2 != null && text != null)
						{
							writer.WriteAttribute(text2, text, true);
						}
					}
				}
			}
		}

		/// <summary>Adds attributes from the <see cref="T:System.Web.UI.AttributeCollection" /> class to the <see cref="T:System.Web.UI.HtmlTextWriter" /> object that is responsible for rendering the attributes as markup.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> instance that writes the attribute to the opening tag of an ASP.NET server control. </param>
		// Token: 0x06001ACC RID: 6860 RVA: 0x00053F98 File Offset: 0x00052198
		public void AddAttributes(HtmlTextWriter writer)
		{
			if (this._bag.Count > 0)
			{
				IDictionaryEnumerator enumerator = this._bag.GetEnumerator();
				while (enumerator.MoveNext())
				{
					StateItem stateItem = enumerator.Value as StateItem;
					if (stateItem != null)
					{
						string text = stateItem.Value as string;
						string text2 = enumerator.Key as string;
						if (text2 != null && text != null)
						{
							writer.AddAttribute(text2, text, true);
						}
					}
				}
			}
		}

		// Token: 0x0400185A RID: 6234
		private StateBag _bag;

		// Token: 0x0400185B RID: 6235
		private CssStyleCollection _styleColl;
	}
}
