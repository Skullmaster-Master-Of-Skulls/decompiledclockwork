using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// An <see cref="T:Microsoft.Data.Edm.Values.IEdmCollectionValue" /> implementation of an OData collection value.
	/// </summary>
	// Token: 0x0200017D RID: 381
	internal sealed class ODataEdmCollectionValue : EdmValue, IEdmCollectionValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Creates a new instance of an <see cref="T:Microsoft.Data.OData.Evaluation.ODataEdmCollectionValue" />.
		/// </summary>
		/// <param name="collectionValue">The <see cref="T:Microsoft.Data.OData.ODataCollectionValue" /> to create the collection value for.</param>
		// Token: 0x06000AC0 RID: 2752 RVA: 0x00023DA3 File Offset: 0x00021FA3
		internal ODataEdmCollectionValue(ODataCollectionValue collectionValue)
			: base(collectionValue.GetEdmType())
		{
			this.collectionValue = collectionValue;
		}

		/// <summary>
		/// Gets the values stored in this collection.
		/// </summary>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00023FAC File Offset: 0x000221AC
		public IEnumerable<IEdmDelayedValue> Elements
		{
			get
			{
				if (this.collectionValue != null)
				{
					IEdmTypeReference itemType = ((base.Type == null) ? null : (base.Type.Definition as IEdmCollectionType).ElementType);
					foreach (object collectionItem in this.collectionValue.Items)
					{
						yield return ODataEdmValueUtils.ConvertValue(collectionItem, itemType);
					}
				}
				yield break;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00023FC9 File Offset: 0x000221C9
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Collection;
			}
		}

		/// <summary>
		/// The <see cref="T:Microsoft.Data.OData.ODataCollectionValue" /> to convert into an <see cref="T:Microsoft.Data.Edm.Values.IEdmCollectionValue" />.
		/// </summary>
		// Token: 0x040003FD RID: 1021
		private readonly ODataCollectionValue collectionValue;
	}
}
