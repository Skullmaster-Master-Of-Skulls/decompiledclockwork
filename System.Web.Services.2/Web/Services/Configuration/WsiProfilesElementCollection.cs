using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;

namespace System.Web.Services.Configuration
{
	/// <summary>Contains a strongly typed collection of <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> objects.</summary>
	// Token: 0x02000025 RID: 37
	[ConfigurationCollection(typeof(WsiProfilesElement))]
	public sealed class WsiProfilesElementCollection : ConfigurationElementCollection
	{
		/// <summary>Adds a <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to the collection.</summary>
		/// <param name="element">The <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to add.</param>
		// Token: 0x060000F7 RID: 247 RVA: 0x00003093 File Offset: 0x00001293
		public void Add(WsiProfilesElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		/// <summary>Removes all <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> objects from the collection.</summary>
		// Token: 0x060000F8 RID: 248 RVA: 0x000030AA File Offset: 0x000012AA
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Returns a <see cref="T:System.Boolean" /> that indicates whether a <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> with the specified key exists in the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to find in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the collection contains a <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> with the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000F9 RID: 249 RVA: 0x000030B2 File Offset: 0x000012B2
		public bool ContainsKey(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return base.BaseGet(key) != null;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004C41 File Offset: 0x00002E41
		protected override ConfigurationElement CreateNewElement()
		{
			return new WsiProfilesElement();
		}

		/// <summary>Copies the elements from the collection to an array, starting at a specified index of the array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to which to copy the contents of the collection.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060000FB RID: 251 RVA: 0x000030D3 File Offset: 0x000012D3
		public void CopyTo(WsiProfilesElement[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004C48 File Offset: 0x00002E48
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			WsiProfilesElement wsiProfilesElement = (WsiProfilesElement)element;
			return wsiProfilesElement.Name.ToString();
		}

		/// <summary>Returns the zero-based index of a specified <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> in the collection.</summary>
		/// <param name="element">The <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to find in the collection.</param>
		/// <returns>The zero-based index of the specified <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" />, or -1 if the element was not found in the collection.</returns>
		// Token: 0x060000FD RID: 253 RVA: 0x000030FC File Offset: 0x000012FC
		public int IndexOf(WsiProfilesElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return base.BaseIndexOf(element);
		}

		/// <summary>Removes a specified <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> from the collection.</summary>
		/// <param name="element">The <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to remove from the collection.</param>
		// Token: 0x060000FE RID: 254 RVA: 0x00003113 File Offset: 0x00001313
		public void Remove(WsiProfilesElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(this.GetElementKey(element));
		}

		/// <summary>Removes the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> with the specified key from the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to be removed from the collection.</param>
		// Token: 0x060000FF RID: 255 RVA: 0x00003130 File Offset: 0x00001330
		public void RemoveAt(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			base.BaseRemove(key);
		}

		/// <summary>Removes the element at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to remove from the collection.</param>
		// Token: 0x06000100 RID: 256 RVA: 0x00003147 File Offset: 0x00001347
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00004C80 File Offset: 0x00002E80
		internal void SetDefaults()
		{
			WsiProfilesElement wsiProfilesElement = new WsiProfilesElement(WsiProfiles.BasicProfile1_1);
			this.Add(wsiProfilesElement);
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> that has the specified key in the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> to get or set in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> with the specified key.</returns>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> with the specified key was not found in the collection.</exception>
		// Token: 0x17000055 RID: 85
		public WsiProfilesElement this[object key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				WsiProfilesElement wsiProfilesElement = (WsiProfilesElement)base.BaseGet(key);
				if (wsiProfilesElement == null)
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, Res.GetString("ConfigKeyNotFoundInElementCollection"), new object[] { key.ToString() }));
				}
				return wsiProfilesElement;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				if (this.GetElementKey(value).Equals(key))
				{
					if (base.BaseGet(key) != null)
					{
						base.BaseRemove(key);
					}
					this.Add(value);
					return;
				}
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Res.GetString("ConfigKeysDoNotMatch"), new object[]
				{
					this.GetElementKey(value).ToString(),
					key.ToString()
				}));
			}
		}

		/// <summary>Gets or sets the element at a specified index in the collection.</summary>
		/// <param name="index">The zero-based index into the collection.</param>
		/// <returns>The <see cref="T:System.Web.Services.Configuration.WsiProfilesElement" /> that exists at the specified index.</returns>
		// Token: 0x17000056 RID: 86
		public WsiProfilesElement this[int index]
		{
			get
			{
				return (WsiProfilesElement)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}
	}
}
