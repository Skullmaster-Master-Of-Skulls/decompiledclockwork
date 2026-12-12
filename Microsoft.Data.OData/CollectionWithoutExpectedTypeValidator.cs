using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper class to verify that all items of a collection are of the same kind and type.
	/// </summary>
	/// <remarks>This class is only used if no expected item type is specified for the collection; 
	/// otherwise all items are already validated against the expected item type.</remarks>
	// Token: 0x020000FD RID: 253
	internal sealed class CollectionWithoutExpectedTypeValidator
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="itemTypeNameFromCollection">The item type name extracted from the collection type name.</param>
		// Token: 0x060006BD RID: 1725 RVA: 0x00017E2D File Offset: 0x0001602D
		internal CollectionWithoutExpectedTypeValidator(string itemTypeNameFromCollection)
		{
			if (itemTypeNameFromCollection != null)
			{
				this.itemTypeName = itemTypeNameFromCollection;
				this.itemTypeKind = CollectionWithoutExpectedTypeValidator.ComputeExpectedTypeKind(this.itemTypeName, out this.primitiveItemType);
				this.itemTypeDerivedFromCollectionValue = true;
			}
		}

		/// <summary>
		/// If specified on a collection, returns the item type name that all items are expected to be compatible with; otherwise null.
		/// </summary>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00017E5D File Offset: 0x0001605D
		internal string ItemTypeNameFromCollection
		{
			get
			{
				if (!this.itemTypeDerivedFromCollectionValue)
				{
					return null;
				}
				return this.itemTypeName;
			}
		}

		/// <summary>
		/// If specified on a collection, returns the item type kind that all items are expected to be compatible with; otherwise EdmTypeKind.None.
		/// </summary>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00017E6F File Offset: 0x0001606F
		internal EdmTypeKind ItemTypeKindFromCollection
		{
			get
			{
				if (!this.itemTypeDerivedFromCollectionValue)
				{
					return EdmTypeKind.None;
				}
				return this.itemTypeKind;
			}
		}

		/// <summary>
		/// Validates a collection item that was read to make sure it is valid (i.e., has the correct
		/// type name and type kind) with respect to the other items in the collection.
		/// </summary>
		/// <param name="collectionItemTypeName">The type name of the item from the payload.</param>
		/// <param name="collectionItemTypeKind">The type kind of the item from the payload.</param>
		// Token: 0x060006C0 RID: 1728 RVA: 0x00017E84 File Offset: 0x00016084
		internal void ValidateCollectionItem(string collectionItemTypeName, EdmTypeKind collectionItemTypeKind)
		{
			if (collectionItemTypeKind != EdmTypeKind.Primitive && collectionItemTypeKind != EdmTypeKind.Complex)
			{
				throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_InvalidItemTypeKind(collectionItemTypeKind));
			}
			if (this.itemTypeDerivedFromCollectionValue)
			{
				collectionItemTypeName = collectionItemTypeName ?? this.itemTypeName;
				this.ValidateCollectionItemTypeNameAndKind(collectionItemTypeName, collectionItemTypeKind);
				return;
			}
			if (this.itemTypeKind == EdmTypeKind.None)
			{
				this.itemTypeKind = ((collectionItemTypeName == null) ? collectionItemTypeKind : CollectionWithoutExpectedTypeValidator.ComputeExpectedTypeKind(collectionItemTypeName, out this.primitiveItemType));
				if (collectionItemTypeName == null)
				{
					this.itemTypeKind = collectionItemTypeKind;
					if (this.itemTypeKind == EdmTypeKind.Primitive)
					{
						this.itemTypeName = "Edm.String";
						this.primitiveItemType = EdmCoreModel.Instance.GetString(false).PrimitiveDefinition();
					}
					else
					{
						this.itemTypeName = null;
						this.primitiveItemType = null;
					}
				}
				else
				{
					this.itemTypeKind = CollectionWithoutExpectedTypeValidator.ComputeExpectedTypeKind(collectionItemTypeName, out this.primitiveItemType);
					this.itemTypeName = collectionItemTypeName;
				}
			}
			if (collectionItemTypeName == null && collectionItemTypeKind == EdmTypeKind.Primitive)
			{
				collectionItemTypeName = "Edm.String";
			}
			this.ValidateCollectionItemTypeNameAndKind(collectionItemTypeName, collectionItemTypeKind);
		}

		/// <summary>
		/// Computes the expected type kind of an item from the type name read from the payload.
		/// </summary>
		/// <param name="typeName">The type name to compute the type kind from.</param>
		/// <param name="primitiveItemType">The primitive type for the specified type name or null if the type name is not a valid primitve type.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.EdmTypeKind" /> of the type with the specified <paramref name="typeName" />.</returns>
		// Token: 0x060006C1 RID: 1729 RVA: 0x00017F60 File Offset: 0x00016160
		private static EdmTypeKind ComputeExpectedTypeKind(string typeName, out IEdmPrimitiveType primitiveItemType)
		{
			IEdmSchemaType edmSchemaType = EdmCoreModel.Instance.FindDeclaredType(typeName);
			if (edmSchemaType != null)
			{
				primitiveItemType = (IEdmPrimitiveType)edmSchemaType;
				return EdmTypeKind.Primitive;
			}
			primitiveItemType = null;
			return EdmTypeKind.Complex;
		}

		/// <summary>
		/// Validate that the expected and actual type names and type kinds are compatible.
		/// </summary>
		/// <param name="collectionItemTypeName">The actual type name.</param>
		/// <param name="collectionItemTypeKind">The actual type kind.</param>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00017F8C File Offset: 0x0001618C
		private void ValidateCollectionItemTypeNameAndKind(string collectionItemTypeName, EdmTypeKind collectionItemTypeKind)
		{
			if (this.itemTypeKind != collectionItemTypeKind)
			{
				throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeKind(collectionItemTypeKind, this.itemTypeKind));
			}
			if (this.itemTypeKind == EdmTypeKind.Primitive)
			{
				if (string.CompareOrdinal(this.itemTypeName, collectionItemTypeName) == 0)
				{
					return;
				}
				if (this.primitiveItemType.IsSpatial())
				{
					EdmPrimitiveTypeKind primitiveTypeKind = EdmCoreModel.Instance.GetPrimitiveTypeKind(collectionItemTypeName);
					IEdmPrimitiveType primitiveType = EdmCoreModel.Instance.GetPrimitiveType(primitiveTypeKind);
					if (this.itemTypeDerivedFromCollectionValue)
					{
						if (this.primitiveItemType.IsAssignableFrom(primitiveType))
						{
							return;
						}
					}
					else
					{
						IEdmPrimitiveType commonBaseType = this.primitiveItemType.GetCommonBaseType(primitiveType);
						if (commonBaseType != null)
						{
							this.primitiveItemType = commonBaseType;
							this.itemTypeName = commonBaseType.ODataFullName();
							return;
						}
					}
				}
				throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeName(collectionItemTypeName, this.itemTypeName));
			}
			else
			{
				if (string.CompareOrdinal(this.itemTypeName, collectionItemTypeName) != 0)
				{
					throw new ODataException(Strings.CollectionWithoutExpectedTypeValidator_IncompatibleItemTypeName(collectionItemTypeName, this.itemTypeName));
				}
				return;
			}
		}

		/// <summary>true if the item type was derived from the collection value; otherwise false.</summary>
		// Token: 0x04000299 RID: 665
		private readonly bool itemTypeDerivedFromCollectionValue;

		/// <summary>The item type name extracted from the first non-null item.</summary>
		// Token: 0x0400029A RID: 666
		private string itemTypeName;

		/// <summary>
		/// The primitive type denoted by the item type name or null if the type name is not a valid primitive type name.
		/// </summary>
		// Token: 0x0400029B RID: 667
		private IEdmPrimitiveType primitiveItemType;

		/// <summary>The item type kind from the first non-null item.</summary>
		// Token: 0x0400029C RID: 668
		private EdmTypeKind itemTypeKind;
	}
}
