using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Configuration
{
	/// <summary>Contains a collection of <see cref="T:System.Configuration.PropertyInformation" /> objects. This class cannot be inherited.</summary>
	// Token: 0x02000078 RID: 120
	[Serializable]
	public sealed class PropertyInformationCollection : NameObjectCollectionBase
	{
		// Token: 0x060004AA RID: 1194 RVA: 0x00019228 File Offset: 0x00017428
		internal PropertyInformationCollection(ConfigurationElement thisElement)
			: base(StringComparer.Ordinal)
		{
			this.ThisElement = thisElement;
			foreach (object obj in this.ThisElement.Properties)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
				if (configurationProperty.Name != this.ThisElement.ElementTagName)
				{
					base.BaseAdd(configurationProperty.Name, new PropertyInformation(thisElement, configurationProperty.Name));
				}
			}
			base.IsReadOnly = true;
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the data needed to serialize the <see cref="T:System.Configuration.PropertyInformationCollection" /> instance.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Configuration.PropertyInformationCollection" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Configuration.PropertyInformationCollection" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060004AB RID: 1195 RVA: 0x000118DC File Offset: 0x0000FADC
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		/// <summary>Gets the <see cref="T:System.Configuration.PropertyInformation" /> object in the collection, based on the specified property name.</summary>
		/// <param name="propertyName">The name of the configuration attribute contained in the <see cref="T:System.Configuration.PropertyInformationCollection" /> object.</param>
		/// <returns>A <see cref="T:System.Configuration.PropertyInformation" /> object.</returns>
		// Token: 0x1700015F RID: 351
		public PropertyInformation this[string propertyName]
		{
			get
			{
				PropertyInformation propertyInformation = (PropertyInformation)base.BaseGet(propertyName);
				if (propertyInformation == null)
				{
					PropertyInformation propertyInformation2 = (PropertyInformation)base.BaseGet(ConfigurationProperty.DefaultCollectionPropertyName);
					if (propertyInformation2 != null && propertyInformation2.ProvidedName == propertyName)
					{
						propertyInformation = propertyInformation2;
					}
				}
				return propertyInformation;
			}
		}

		// Token: 0x17000160 RID: 352
		internal PropertyInformation this[int index]
		{
			get
			{
				return (PropertyInformation)base.BaseGet(base.BaseGetKey(index));
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Configuration.PropertyInformationCollection" /> collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">A one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Configuration.PropertyInformationCollection" /> collection. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Array.Length" /> property of <paramref name="array" /> is less than <see cref="P:System.Collections.Specialized.NameObjectCollectionBase.Count" /> + <paramref name="index" />.</exception>
		// Token: 0x060004AE RID: 1198 RVA: 0x00019320 File Offset: 0x00017520
		public void CopyTo(PropertyInformation[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Length < this.Count + index)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			foreach (object obj in this)
			{
				PropertyInformation propertyInformation = (PropertyInformation)obj;
				array[index++] = propertyInformation;
			}
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> object, which is used to iterate through this <see cref="T:System.Configuration.PropertyInformationCollection" /> collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object, which is used to iterate through this <see cref="T:System.Configuration.PropertyInformationCollection" />.</returns>
		// Token: 0x060004AF RID: 1199 RVA: 0x0001939C File Offset: 0x0001759C
		public override IEnumerator GetEnumerator()
		{
			int c = this.Count;
			int num;
			for (int i = 0; i < c; i = num + 1)
			{
				yield return this[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x040002C4 RID: 708
		private ConfigurationElement ThisElement;
	}
}
