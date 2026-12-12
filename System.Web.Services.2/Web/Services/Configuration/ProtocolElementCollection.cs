using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;

namespace System.Web.Services.Configuration
{
	/// <summary>Contains a strongly typed collection of <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> objects.</summary>
	// Token: 0x02000022 RID: 34
	[ConfigurationCollection(typeof(ProtocolElement))]
	public sealed class ProtocolElementCollection : ConfigurationElementCollection
	{
		/// <summary>Adds a <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to the collection.</summary>
		/// <param name="element">The <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to add.</param>
		// Token: 0x060000E1 RID: 225 RVA: 0x00003093 File Offset: 0x00001293
		public void Add(ProtocolElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			this.BaseAdd(element);
		}

		/// <summary>Removes all <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> objects from the collection.</summary>
		// Token: 0x060000E2 RID: 226 RVA: 0x000030AA File Offset: 0x000012AA
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Returns a <see cref="T:System.Boolean" /> that indicates whether a <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> with the specified key exists in the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to find in the collection.</param>
		/// <returns>
		///     <see langword="true" /> if the collection contains a <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> with the specified key; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000E3 RID: 227 RVA: 0x000030B2 File Offset: 0x000012B2
		public bool ContainsKey(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return base.BaseGet(key) != null;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004A11 File Offset: 0x00002C11
		protected override ConfigurationElement CreateNewElement()
		{
			return new ProtocolElement();
		}

		/// <summary>Copies the elements from the collection to an array, starting at a particular index of the array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to which to copy the contents of the collection.</param>
		/// <param name="index">The zero-based index in <paramref name="Array" /> at which copying begins.</param>
		// Token: 0x060000E5 RID: 229 RVA: 0x000030D3 File Offset: 0x000012D3
		public void CopyTo(ProtocolElement[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004A18 File Offset: 0x00002C18
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ProtocolElement protocolElement = (ProtocolElement)element;
			return protocolElement.Name.ToString();
		}

		/// <summary>Returns the zero-based index of a specified <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> in the collection.</summary>
		/// <param name="element">The <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to find in the collection.</param>
		/// <returns>The zero-based index of the specified <see cref="T:System.Web.Services.Configuration.ProtocolElement" />, or -1 if the element was not found in the collection.</returns>
		// Token: 0x060000E7 RID: 231 RVA: 0x000030FC File Offset: 0x000012FC
		public int IndexOf(ProtocolElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return base.BaseIndexOf(element);
		}

		/// <summary>Removes a specified <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> from the collection.</summary>
		/// <param name="element">The <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to remove from the collection.</param>
		// Token: 0x060000E8 RID: 232 RVA: 0x00003113 File Offset: 0x00001313
		public void Remove(ProtocolElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			base.BaseRemove(this.GetElementKey(element));
		}

		/// <summary>Removes the <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> with the specified key from the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to be removed from the collection.</param>
		// Token: 0x060000E9 RID: 233 RVA: 0x00003130 File Offset: 0x00001330
		public void RemoveAt(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			base.BaseRemove(key);
		}

		/// <summary>Removes the element at the specified index in the collection.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to remove from the collection.</param>
		// Token: 0x060000EA RID: 234 RVA: 0x00003147 File Offset: 0x00001347
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00004A50 File Offset: 0x00002C50
		internal void SetDefaults()
		{
			ProtocolElement protocolElement = new ProtocolElement(WebServiceProtocols.HttpSoap12);
			ProtocolElement protocolElement2 = new ProtocolElement(WebServiceProtocols.HttpSoap);
			ProtocolElement protocolElement3 = new ProtocolElement(WebServiceProtocols.HttpPostLocalhost);
			ProtocolElement protocolElement4 = new ProtocolElement(WebServiceProtocols.Documentation);
			this.Add(protocolElement);
			this.Add(protocolElement2);
			this.Add(protocolElement3);
			this.Add(protocolElement4);
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> that has the specified key in the collection.</summary>
		/// <param name="key">The key of the <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> to get or set in the collection.</param>
		/// <returns>The <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> with the specified key.</returns>
		/// <exception cref="T:System.Collections.Generic.KeyNotFoundException">The <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> with the specified key was not found in the collection.</exception>
		// Token: 0x17000051 RID: 81
		public ProtocolElement this[object key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				ProtocolElement protocolElement = (ProtocolElement)base.BaseGet(key);
				if (protocolElement == null)
				{
					throw new KeyNotFoundException(string.Format(CultureInfo.InvariantCulture, Res.GetString("ConfigKeyNotFoundInElementCollection"), new object[] { key.ToString() }));
				}
				return protocolElement;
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
		/// <returns>The <see cref="T:System.Web.Services.Configuration.ProtocolElement" /> that exists at the specified index.</returns>
		// Token: 0x17000052 RID: 82
		public ProtocolElement this[int index]
		{
			get
			{
				return (ProtocolElement)base.BaseGet(index);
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
