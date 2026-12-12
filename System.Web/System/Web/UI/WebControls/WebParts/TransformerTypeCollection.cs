using System;
using System.Collections;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides a read-only collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</summary>
	// Token: 0x02000570 RID: 1392
	public sealed class TransformerTypeCollection : ReadOnlyCollectionBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.TransformerTypeCollection" /> class with no members in the collection. </summary>
		// Token: 0x060046AC RID: 18092 RVA: 0x000DCB5E File Offset: 0x000DAD5E
		public TransformerTypeCollection()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.TransformerTypeCollection" /> class containing the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</summary>
		/// <param name="transformerTypes">A collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="transformerTypes" /> contains objects that are not transformers.</exception>
		// Token: 0x060046AD RID: 18093 RVA: 0x000E9A01 File Offset: 0x000E7C01
		public TransformerTypeCollection(ICollection transformerTypes)
		{
			this.Initialize(null, transformerTypes);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.TransformerTypeCollection" /> class by combining an existing <see cref="T:System.Web.UI.WebControls.WebParts.TransformerTypeCollection" /> collection with the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</summary>
		/// <param name="existingTransformerTypes">A collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects already contained in a <see cref="T:System.Web.UI.WebControls.WebParts.TransformerTypeCollection" />. </param>
		/// <param name="transformerTypes">A collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects to combine with the collection in the <paramref name="existingTransformerTypes" /> parameter.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="transformerTypes" /> contains objects that are not transformers.</exception>
		// Token: 0x060046AE RID: 18094 RVA: 0x000E9A11 File Offset: 0x000E7C11
		public TransformerTypeCollection(TransformerTypeCollection existingTransformerTypes, ICollection transformerTypes)
		{
			this.Initialize(existingTransformerTypes, transformerTypes);
		}

		// Token: 0x060046AF RID: 18095 RVA: 0x000E9A21 File Offset: 0x000E7C21
		internal int Add(Type value)
		{
			if (!value.IsSubclassOf(typeof(WebPartTransformer)))
			{
				throw new InvalidOperationException(SR.GetString("WebPartTransformerAttribute_NotTransformer", new object[] { value.Name }));
			}
			return base.InnerList.Add(value);
		}

		// Token: 0x060046B0 RID: 18096 RVA: 0x000E9A60 File Offset: 0x000E7C60
		private void Initialize(TransformerTypeCollection existingTransformerTypes, ICollection transformerTypes)
		{
			if (existingTransformerTypes != null)
			{
				foreach (object obj in existingTransformerTypes)
				{
					Type type = (Type)obj;
					base.InnerList.Add(type);
				}
			}
			if (transformerTypes != null)
			{
				foreach (object obj2 in transformerTypes)
				{
					if (obj2 == null)
					{
						throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "transformerTypes");
					}
					if (!(obj2 is Type))
					{
						throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "Type" }), "transformerTypes");
					}
					if (!((Type)obj2).IsSubclassOf(typeof(WebPartTransformer)))
					{
						throw new ArgumentException(SR.GetString("WebPartTransformerAttribute_NotTransformer", new object[] { ((Type)obj2).Name }), "transformerTypes");
					}
					base.InnerList.Add(obj2);
				}
			}
		}

		/// <summary>Returns a value indicating whether a particular transformer exists in the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> that is checked to determine whether it is in the collection. </param>
		/// <returns>A Boolean value that indicates whether a particular transformer is in the collection.</returns>
		// Token: 0x060046B1 RID: 18097 RVA: 0x00043A98 File Offset: 0x00041C98
		public bool Contains(Type value)
		{
			return base.InnerList.Contains(value);
		}

		/// <summary>Returns the position of a particular member in the collection.</summary>
		/// <param name="value">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> that is a member of the collection.</param>
		/// <returns>An integer that indicates the position of a particular object in the collection.</returns>
		// Token: 0x060046B2 RID: 18098 RVA: 0x00043A8A File Offset: 0x00041C8A
		public int IndexOf(Type value)
		{
			return base.InnerList.IndexOf(value);
		}

		/// <summary>Gets a member of the collection based on its position in the collection.</summary>
		/// <param name="index">The index of a particular <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> in a collection. </param>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> located at <paramref name="index" />.</returns>
		// Token: 0x170014CA RID: 5322
		public Type this[int index]
		{
			get
			{
				return (Type)base.InnerList[index];
			}
		}

		/// <summary>Copies the collection to an array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects.</summary>
		/// <param name="array">An array of <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> objects to contain the copied collection. </param>
		/// <param name="index">The starting point in the array at which to place the collection contents. </param>
		// Token: 0x060046B4 RID: 18100 RVA: 0x000DCC12 File Offset: 0x000DAE12
		public void CopyTo(Type[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		/// <summary>Creates a collection for storing transformers. </summary>
		// Token: 0x040026B6 RID: 9910
		public static readonly TransformerTypeCollection Empty = new TransformerTypeCollection();
	}
}
