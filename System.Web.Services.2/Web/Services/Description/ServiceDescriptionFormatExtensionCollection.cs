using System;
using System.Collections;
using System.Xml;

namespace System.Web.Services.Description
{
	/// <summary>Represents the collection of extensibility elements used by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000066 RID: 102
	public sealed class ServiceDescriptionFormatExtensionCollection : ServiceDescriptionBaseCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> class.</summary>
		/// <param name="parent">The object of which this collection is a member.</param>
		// Token: 0x060002E5 RID: 741 RVA: 0x0000B151 File Offset: 0x00009351
		public ServiceDescriptionFormatExtensionCollection(object parent)
			: base(parent)
		{
		}

		/// <summary>Gets or sets the value of a member of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</summary>
		/// <param name="index">The zero-based index of the member whose value is modified or returned.</param>
		/// <returns>The value of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />.</returns>
		// Token: 0x17000106 RID: 262
		public object this[int index]
		{
			get
			{
				return base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> to the end of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</summary>
		/// <param name="extension">The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />, passed by reference, to add to the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</param>
		/// <returns>The zero-based index where the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> has been added.</returns>
		// Token: 0x060002E8 RID: 744 RVA: 0x00006F45 File Offset: 0x00005145
		public int Add(object extension)
		{
			return base.List.Add(extension);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> to the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> at the specified zero-based index.</summary>
		/// <param name="index">The zero-based index at which to insert the <paramref name="extension" /> parameter.</param>
		/// <param name="extension">The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> to add to the collection.</param>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="index" /> parameter is less than zero.- or - The <paramref name="index" /> parameter is greater than <see cref="P:System.Collections.CollectionBase.Count" />. </exception>
		// Token: 0x060002E9 RID: 745 RVA: 0x00006F53 File Offset: 0x00005153
		public void Insert(int index, object extension)
		{
			base.List.Insert(index, extension);
		}

		/// <summary>Searches for the specified <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> and returns the zero-based index of the first instance with the collection.</summary>
		/// <param name="extension">The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> for which to search in the collection.</param>
		/// <returns>The zero-based index of the specified <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />, or -1 if the element was not found in the collection.</returns>
		// Token: 0x060002EA RID: 746 RVA: 0x00006F62 File Offset: 0x00005162
		public int IndexOf(object extension)
		{
			return base.List.IndexOf(extension);
		}

		/// <summary>Returns a value indicating whether the specified <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> is a member of the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</summary>
		/// <param name="extension">The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> for which to check collection membership.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> is a member of the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002EB RID: 747 RVA: 0x00006F70 File Offset: 0x00005170
		public bool Contains(object extension)
		{
			return base.List.Contains(extension);
		}

		/// <summary>Removes the first occurrence of the specified <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> from the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</summary>
		/// <param name="extension">The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> to remove from the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</param>
		// Token: 0x060002EC RID: 748 RVA: 0x00006F7E File Offset: 0x0000517E
		public void Remove(object extension)
		{
			base.List.Remove(extension);
		}

		/// <summary>Copies the entire <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> into a one-dimensional array of type <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />, starting at the specified zero-based index of the target array.</summary>
		/// <param name="array">An array of type <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> serving as the destination of the copy action.</param>
		/// <param name="index">The zero-based index at which to start placing the copied collection.</param>
		// Token: 0x060002ED RID: 749 RVA: 0x00006F8C File Offset: 0x0000518C
		public void CopyTo(object[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		/// <summary>Searches the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> and returns the first element of the specified derived <see cref="T:System.Type" />.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> for which to search the collection.</param>
		/// <returns>If the search is successful, an object of the specified <see cref="T:System.Type" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x060002EE RID: 750 RVA: 0x0000B168 File Offset: 0x00009368
		public object Find(Type type)
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				object obj = base.List[i];
				if (type.IsAssignableFrom(obj.GetType()))
				{
					((ServiceDescriptionFormatExtension)obj).Handled = true;
					return obj;
				}
			}
			return null;
		}

		/// <summary>Searches the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> and returns an array of all elements of the specified <see cref="T:System.Type" />.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> for which to search the collection.</param>
		/// <returns>An array of <see cref="T:System.Object" /> instances representing all collection members of the specified type.</returns>
		// Token: 0x060002EF RID: 751 RVA: 0x0000B1B8 File Offset: 0x000093B8
		public object[] FindAll(Type type)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < base.List.Count; i++)
			{
				object obj = base.List[i];
				if (type.IsAssignableFrom(obj.GetType()))
				{
					((ServiceDescriptionFormatExtension)obj).Handled = true;
					arrayList.Add(obj);
				}
			}
			return (object[])arrayList.ToArray(type);
		}

		/// <summary>Searches the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> for a member with the specified name and namespace URI.</summary>
		/// <param name="name">The name of the <see cref="T:System.Xml.XmlElement" /> to be found.</param>
		/// <param name="ns">The XML namespace URI of the <see cref="T:System.Xml.XmlElement" /> to be found.</param>
		/// <returns>If the search is successful, an <see cref="T:System.Xml.XmlElement" />; otherwise, <see langword="null" />.</returns>
		// Token: 0x060002F0 RID: 752 RVA: 0x0000B21C File Offset: 0x0000941C
		public XmlElement Find(string name, string ns)
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				XmlElement xmlElement = base.List[i] as XmlElement;
				if (xmlElement != null && xmlElement.LocalName == name && xmlElement.NamespaceURI == ns)
				{
					this.SetHandled(xmlElement);
					return xmlElement;
				}
			}
			return null;
		}

		/// <summary>Searches the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> and returns an array of all members with the specified name and namespace URI.</summary>
		/// <param name="name">The XML name attribute of the <see cref="T:System.Xml.XmlElement" /> objects to be found.</param>
		/// <param name="ns">The XML namespace URI attribute of the <see cref="T:System.Xml.XmlElement" /> objects to be found.</param>
		/// <returns>An array of <see cref="T:System.Xml.XmlElement" /> instances.</returns>
		// Token: 0x060002F1 RID: 753 RVA: 0x0000B27C File Offset: 0x0000947C
		public XmlElement[] FindAll(string name, string ns)
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < base.List.Count; i++)
			{
				XmlElement xmlElement = base.List[i] as XmlElement;
				if (xmlElement != null && xmlElement.LocalName == name && xmlElement.NamespaceURI == ns)
				{
					this.SetHandled(xmlElement);
					arrayList.Add(xmlElement);
				}
			}
			return (XmlElement[])arrayList.ToArray(typeof(XmlElement));
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000B2FA File Offset: 0x000094FA
		private void SetHandled(XmlElement element)
		{
			if (this.handledElements == null)
			{
				this.handledElements = new ArrayList();
			}
			if (!this.handledElements.Contains(element))
			{
				this.handledElements.Add(element);
			}
		}

		/// <summary>Returns a value indicating whether the specified object is used by the import process when the extensibility element is imported into the XML Web service.</summary>
		/// <param name="item">An object, either of type <see cref="T:System.Xml.XmlElement" /> or <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> to check for use by the import process.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="item" /> parameter is used; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002F3 RID: 755 RVA: 0x0000B32A File Offset: 0x0000952A
		public bool IsHandled(object item)
		{
			if (item is XmlElement)
			{
				return this.IsHandled((XmlElement)item);
			}
			return ((ServiceDescriptionFormatExtension)item).Handled;
		}

		/// <summary>Returns a value indicating whether the specified object is necessary for the operation of the XML Web service.</summary>
		/// <param name="item">An object, either of type <see cref="T:System.Xml.XmlElement" /> or <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" />, to check whether it is necessary.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="item" /> parameter is required; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002F4 RID: 756 RVA: 0x0000B34C File Offset: 0x0000954C
		public bool IsRequired(object item)
		{
			if (item is XmlElement)
			{
				return this.IsRequired((XmlElement)item);
			}
			return ((ServiceDescriptionFormatExtension)item).Required;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000B36E File Offset: 0x0000956E
		private bool IsHandled(XmlElement element)
		{
			return this.handledElements != null && this.handledElements.Contains(element);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000B388 File Offset: 0x00009588
		private bool IsRequired(XmlElement element)
		{
			XmlAttribute xmlAttribute = element.Attributes["required", "http://schemas.xmlsoap.org/wsdl/"];
			if (xmlAttribute == null || xmlAttribute.Value == null)
			{
				xmlAttribute = element.Attributes["required"];
				if (xmlAttribute == null || xmlAttribute.Value == null)
				{
					return false;
				}
			}
			return XmlConvert.ToBoolean(xmlAttribute.Value);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000B3DF File Offset: 0x000095DF
		protected override void SetParent(object value, object parent)
		{
			if (value is ServiceDescriptionFormatExtension)
			{
				((ServiceDescriptionFormatExtension)value).SetParent(parent);
			}
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000B3F5 File Offset: 0x000095F5
		protected override void OnValidate(object value)
		{
			if (!(value is XmlElement) && !(value is ServiceDescriptionFormatExtension))
			{
				throw new ArgumentException(Res.GetString("OnlyXmlElementsOrTypesDerivingFromServiceDescriptionFormatExtension0"), "value");
			}
			base.OnValidate(value);
		}

		// Token: 0x040002E5 RID: 741
		private ArrayList handledElements;
	}
}
