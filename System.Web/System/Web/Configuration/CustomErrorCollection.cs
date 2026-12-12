using System;
using System.Configuration;
using System.Globalization;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.CustomError" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006CC RID: 1740
	[ConfigurationCollection(typeof(CustomError), AddItemName = "error", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class CustomErrorCollection : ConfigurationElementCollection
	{
		// Token: 0x170017E8 RID: 6120
		// (get) Token: 0x060053DD RID: 21469 RVA: 0x0012670C File Offset: 0x0012490C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomErrorCollection._properties;
			}
		}

		/// <summary>Returns an array of the keys for all of the configuration elements contained in this <see cref="T:System.Web.Configuration.CustomErrorCollection" />.</summary>
		/// <returns>An array containing the keys for all of the <see cref="T:System.Web.Configuration.CustomError" /> objects contained in this <see cref="T:System.Web.Configuration.CustomErrorCollection" />.</returns>
		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x060053DE RID: 21470 RVA: 0x00126714 File Offset: 0x00124914
		public string[] AllKeys
		{
			get
			{
				object[] array = base.BaseGetAllKeys();
				string[] array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = ((int)array[i]).ToString(CultureInfo.InvariantCulture);
				}
				return array2;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CustomError" /> with the specified status code.</summary>
		/// <param name="statusCode">The HTTP status code. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomError" /> with the specified status code.</returns>
		// Token: 0x170017EA RID: 6122
		public CustomError this[string statusCode]
		{
			get
			{
				return (CustomError)base.BaseGet(int.Parse(statusCode, CultureInfo.InvariantCulture));
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CustomError" /> with the specified index.</summary>
		/// <param name="index">The collection error's index. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomError" /> at the specified index.</returns>
		// Token: 0x170017EB RID: 6123
		public CustomError this[int index]
		{
			get
			{
				return (CustomError)base.BaseGet(index);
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

		// Token: 0x060053E2 RID: 21474 RVA: 0x00126783 File Offset: 0x00124983
		protected override ConfigurationElement CreateNewElement()
		{
			return new CustomError();
		}

		// Token: 0x060053E3 RID: 21475 RVA: 0x0012678A File Offset: 0x0012498A
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((CustomError)element).StatusCode;
		}

		// Token: 0x170017EC RID: 6124
		// (get) Token: 0x060053E4 RID: 21476 RVA: 0x0012679C File Offset: 0x0012499C
		protected override string ElementName
		{
			get
			{
				return "error";
			}
		}

		/// <summary>The type of the <see cref="T:System.Web.Configuration.CustomErrorCollection" />.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> of this collection.</returns>
		// Token: 0x170017ED RID: 6125
		// (get) Token: 0x060053E5 RID: 21477 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.CustomError" /> object to the collection.</summary>
		/// <param name="customError">The <see cref="T:System.Web.Configuration.CustomError" /> object to add already exists in the collection or the collection is read only.</param>
		// Token: 0x060053E6 RID: 21478 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(CustomError customError)
		{
			this.BaseAdd(customError);
		}

		/// <summary>Removes all <see cref="T:System.Web.Configuration.CustomError" /> objects from the collection.</summary>
		// Token: 0x060053E7 RID: 21479 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CustomError" /> object with the specified index.</summary>
		/// <param name="index">The collection index of the <see cref="T:System.Web.Configuration.CustomError" /> object. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomError" /> with the specified index.</returns>
		// Token: 0x060053E8 RID: 21480 RVA: 0x00126775 File Offset: 0x00124975
		public CustomError Get(int index)
		{
			return (CustomError)base.BaseGet(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CustomError" /> object with the specified status code.</summary>
		/// <param name="statusCode">The HTTP status code associated with the custom error. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomError" /> object with the specified status code.</returns>
		// Token: 0x060053E9 RID: 21481 RVA: 0x00126758 File Offset: 0x00124958
		public CustomError Get(string statusCode)
		{
			return (CustomError)base.BaseGet(int.Parse(statusCode, CultureInfo.InvariantCulture));
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CustomErrorCollection" /> key at the specified index.</summary>
		/// <param name="index">The collection key's index. </param>
		/// <returns>The <see cref="T:System.Web.Configuration.CustomErrorCollection" /> key at the specified index.</returns>
		// Token: 0x060053EA RID: 21482 RVA: 0x001267A4 File Offset: 0x001249A4
		public string GetKey(int index)
		{
			return ((int)base.BaseGetKey(index)).ToString(CultureInfo.InvariantCulture);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.CustomError" /> object from the collection.</summary>
		/// <param name="statusCode">The HTTP status code associated with the custom error.  </param>
		// Token: 0x060053EB RID: 21483 RVA: 0x001267CA File Offset: 0x001249CA
		public void Remove(string statusCode)
		{
			base.BaseRemove(int.Parse(statusCode, CultureInfo.InvariantCulture));
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.CustomError" /> object at the specified index location from the collection.</summary>
		/// <param name="index">The collection index of the <see cref="T:System.Web.Configuration.CustomError" /> object to remove. </param>
		// Token: 0x060053EC RID: 21484 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Adds the specified <see cref="T:System.Web.Configuration.CustomError" /> to the collection.</summary>
		/// <param name="customError">The <see cref="T:System.Web.Configuration.CustomError" /> to add to the collection. </param>
		// Token: 0x060053ED RID: 21485 RVA: 0x001267E2 File Offset: 0x001249E2
		public void Set(CustomError customError)
		{
			base.BaseAdd(customError, false);
		}

		// Token: 0x04002C20 RID: 11296
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
