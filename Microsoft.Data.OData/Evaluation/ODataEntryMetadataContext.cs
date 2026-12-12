using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Evaluation
{
	/// <summary>
	/// Default implementation of <see cref="T:Microsoft.Data.OData.Evaluation.IODataEntryMetadataContext" />
	/// </summary>
	// Token: 0x02000105 RID: 261
	internal abstract class ODataEntryMetadataContext : IODataEntryMetadataContext
	{
		/// <summary>
		/// Constructs an instance of <see cref="T:Microsoft.Data.OData.Evaluation.ODataEntryMetadataContext" />.
		/// </summary>
		/// <param name="entry">The entry instance.</param>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
		// Token: 0x06000706 RID: 1798 RVA: 0x000183DA File Offset: 0x000165DA
		protected ODataEntryMetadataContext(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext)
		{
			this.entry = entry;
			this.typeContext = typeContext;
		}

		/// <summary>
		/// The entry instance.
		/// </summary>
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x000183F0 File Offset: 0x000165F0
		public ODataEntry Entry
		{
			get
			{
				return this.entry;
			}
		}

		/// <summary>
		/// The context object to answer basic questions regarding the type of the entry.
		/// </summary>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000183F8 File Offset: 0x000165F8
		public IODataFeedAndEntryTypeContext TypeContext
		{
			get
			{
				return this.typeContext;
			}
		}

		/// <summary>
		/// The actual entity type of the entry, i.e. ODataEntry.TypeName.
		/// </summary>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000709 RID: 1801
		public abstract string ActualEntityTypeName { get; }

		/// <summary>
		/// The key property name and value pairs of the entry.
		/// </summary>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600070A RID: 1802
		public abstract ICollection<KeyValuePair<string, object>> KeyProperties { get; }

		/// <summary>
		/// The ETag property name and value pairs of the entry.
		/// </summary>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600070B RID: 1803
		public abstract IEnumerable<KeyValuePair<string, object>> ETagProperties { get; }

		/// <summary>
		/// The selected navigation properties.
		/// </summary>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600070C RID: 1804
		public abstract IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties { get; }

		/// <summary>
		/// The selected stream properties.
		/// </summary>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600070D RID: 1805
		public abstract IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties { get; }

		/// <summary>
		/// The selected always bindable operations.
		/// </summary>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600070E RID: 1806
		public abstract IEnumerable<IEdmFunctionImport> SelectedAlwaysBindableOperations { get; }

		/// <summary>
		/// Creates an instance of <see cref="T:Microsoft.Data.OData.Evaluation.ODataEntryMetadataContext" />.
		/// </summary>
		/// <param name="entry">The entry instance.</param>
		/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
		/// <param name="serializationInfo">The serialization info of the entry for writing without model.</param>
		/// <param name="actualEntityType">The entity type of the entry.</param>
		/// <param name="metadataContext">The metadata context to use.</param>
		/// <param name="selectedProperties">The selected properties.</param>
		/// <returns>A new instance of <see cref="T:Microsoft.Data.OData.Evaluation.ODataEntryMetadataContext" />.</returns>
		// Token: 0x0600070F RID: 1807 RVA: 0x00018400 File Offset: 0x00016600
		internal static ODataEntryMetadataContext Create(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, ODataFeedAndEntrySerializationInfo serializationInfo, IEdmEntityType actualEntityType, IODataMetadataContext metadataContext, SelectedPropertiesNode selectedProperties)
		{
			if (serializationInfo != null)
			{
				return new ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel(entry, typeContext, serializationInfo);
			}
			return new ODataEntryMetadataContext.ODataEntryMetadataContextWithModel(entry, typeContext, actualEntityType, metadataContext, selectedProperties);
		}

		/// <summary>
		/// Gets the the CLR value for a primitive property.
		/// </summary>
		/// <param name="entry">The entry to get the property value.</param>
		/// <param name="propertyName">Name of the property.</param>
		/// <param name="entityTypeName">The name of the entity type to get the property value.</param>
		/// <param name="isKeyProperty">true if the property is a key property, false otherwise.</param>
		/// <returns>The clr value of the property.</returns>
		// Token: 0x06000710 RID: 1808 RVA: 0x00018438 File Offset: 0x00016638
		private static object GetPrimitivePropertyClrValue(ODataEntry entry, string propertyName, string entityTypeName, bool isKeyProperty)
		{
			ODataProperty odataProperty = ((entry.NonComputedProperties == null) ? null : entry.NonComputedProperties.SingleOrDefault<ODataProperty>((ODataProperty p) => p.Name == propertyName));
			if (odataProperty == null)
			{
				throw new ODataException(Strings.EdmValueUtils_PropertyDoesntExist(entry.TypeName, propertyName));
			}
			return ODataEntryMetadataContext.GetPrimitivePropertyClrValue(entityTypeName, odataProperty, isKeyProperty);
		}

		/// <summary>
		/// Gets the CLR value for a primitive property.
		/// </summary>
		/// <param name="entityTypeName">The name of the entity type to get the property value.</param>
		/// <param name="property">The ODataProperty to get the value from.</param>
		/// <param name="isKeyProperty">true if the property is a key property, false otherwise.</param>
		/// <returns>The clr value of the property.</returns>
		// Token: 0x06000711 RID: 1809 RVA: 0x00018498 File Offset: 0x00016698
		private static object GetPrimitivePropertyClrValue(string entityTypeName, ODataProperty property, bool isKeyProperty)
		{
			object value = property.Value;
			if (value == null && isKeyProperty)
			{
				throw new ODataException(Strings.ODataEntryMetadataContext_NullKeyValue(property.Name, entityTypeName));
			}
			if (value is ODataValue)
			{
				throw new ODataException(Strings.ODataEntryMetadataContext_KeyOrETagValuesMustBePrimitiveValues(property.Name, entityTypeName));
			}
			return value;
		}

		/// <summary>
		/// Validates that the entry has key properties.
		/// </summary>
		/// <param name="keyProperties">Key properties of the entry.</param>
		/// <param name="actualEntityTypeName">The entity type name of the entry.</param>
		// Token: 0x06000712 RID: 1810 RVA: 0x000184DF File Offset: 0x000166DF
		private static void ValidateEntityTypeHasKeyProperties(KeyValuePair<string, object>[] keyProperties, string actualEntityTypeName)
		{
			if (keyProperties == null || keyProperties.Length == 0)
			{
				throw new ODataException(Strings.ODataEntryMetadataContext_EntityTypeWithNoKeyProperties(actualEntityTypeName));
			}
		}

		/// <summary>
		/// Empty array of properties.
		/// </summary>
		// Token: 0x040002A7 RID: 679
		private static readonly KeyValuePair<string, object>[] EmptyProperties = new KeyValuePair<string, object>[0];

		/// <summary>
		/// The entry instance.
		/// </summary>
		// Token: 0x040002A8 RID: 680
		private readonly ODataEntry entry;

		/// <summary>
		/// The context object to answer basic questions regarding the type of the entry.
		/// </summary>
		// Token: 0x040002A9 RID: 681
		private readonly IODataFeedAndEntryTypeContext typeContext;

		/// <summary>
		/// The key property name and value pairs of the entry.
		/// </summary>
		// Token: 0x040002AA RID: 682
		private KeyValuePair<string, object>[] keyProperties;

		/// <summary>
		/// The ETag property name and value pairs of the entry.
		/// </summary>
		// Token: 0x040002AB RID: 683
		private IEnumerable<KeyValuePair<string, object>> etagProperties;

		/// <summary>
		/// The selected navigation properties.
		/// </summary>
		// Token: 0x040002AC RID: 684
		private IEnumerable<IEdmNavigationProperty> selectedNavigationProperties;

		/// <summary>
		/// The selected stream properties.
		/// </summary>
		// Token: 0x040002AD RID: 685
		private IDictionary<string, IEdmStructuralProperty> selectedStreamProperties;

		/// <summary>
		/// The selected always bindable operations.
		/// </summary>
		// Token: 0x040002AE RID: 686
		private IEnumerable<IEdmFunctionImport> selectedAlwaysBindableOperations;

		/// <summary>
		/// Implementation of <see cref="T:Microsoft.Data.OData.Evaluation.IODataEntryMetadataContext" /> based on serialization info.
		/// </summary>
		// Token: 0x02000106 RID: 262
		private sealed class ODataEntryMetadataContextWithoutModel : ODataEntryMetadataContext
		{
			/// <summary>
			/// Constructs an instance of <see cref="T:Microsoft.Data.OData.Evaluation.ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel" />.
			/// </summary>
			/// <param name="entry">The entry instance.</param>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
			/// <param name="serializationInfo">The serialization info of the entry for writing without model.</param>
			// Token: 0x06000714 RID: 1812 RVA: 0x00018502 File Offset: 0x00016702
			internal ODataEntryMetadataContextWithoutModel(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, ODataFeedAndEntrySerializationInfo serializationInfo)
				: base(entry, typeContext)
			{
				this.serializationInfo = serializationInfo;
			}

			/// <summary>
			/// The key property name and value pairs of the entry.
			/// </summary>
			// Token: 0x170001BB RID: 443
			// (get) Token: 0x06000715 RID: 1813 RVA: 0x00018513 File Offset: 0x00016713
			public override ICollection<KeyValuePair<string, object>> KeyProperties
			{
				get
				{
					if (this.keyProperties == null)
					{
						this.keyProperties = ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel.GetPropertiesBySerializationInfoPropertyKind(this.entry, ODataPropertyKind.Key, this.ActualEntityTypeName);
						ODataEntryMetadataContext.ValidateEntityTypeHasKeyProperties(this.keyProperties, this.ActualEntityTypeName);
					}
					return this.keyProperties;
				}
			}

			/// <summary>
			/// The ETag property name and value pairs of the entry.
			/// </summary>
			// Token: 0x170001BC RID: 444
			// (get) Token: 0x06000716 RID: 1814 RVA: 0x0001854C File Offset: 0x0001674C
			public override IEnumerable<KeyValuePair<string, object>> ETagProperties
			{
				get
				{
					IEnumerable<KeyValuePair<string, object>> enumerable;
					if ((enumerable = this.etagProperties) == null)
					{
						enumerable = (this.etagProperties = ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel.GetPropertiesBySerializationInfoPropertyKind(this.entry, ODataPropertyKind.ETag, this.ActualEntityTypeName));
					}
					return enumerable;
				}
			}

			/// <summary>
			/// The actual entity type of the entry, i.e. ODataEntry.TypeName.
			/// </summary>
			// Token: 0x170001BD RID: 445
			// (get) Token: 0x06000717 RID: 1815 RVA: 0x0001857E File Offset: 0x0001677E
			public override string ActualEntityTypeName
			{
				get
				{
					if (string.IsNullOrEmpty(base.Entry.TypeName))
					{
						throw new ODataException(Strings.ODataFeedAndEntryTypeContext_ODataEntryTypeNameMissing);
					}
					return base.Entry.TypeName;
				}
			}

			/// <summary>
			/// The selected navigation properties.
			/// </summary>
			// Token: 0x170001BE RID: 446
			// (get) Token: 0x06000718 RID: 1816 RVA: 0x000185A8 File Offset: 0x000167A8
			public override IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties
			{
				get
				{
					return ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel.EmptyNavigationProperties;
				}
			}

			/// <summary>
			/// The selected stream properties.
			/// </summary>
			// Token: 0x170001BF RID: 447
			// (get) Token: 0x06000719 RID: 1817 RVA: 0x000185AF File Offset: 0x000167AF
			public override IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties
			{
				get
				{
					return ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel.EmptyStreamProperties;
				}
			}

			/// <summary>
			/// The selected always bindable operations.
			/// </summary>
			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x0600071A RID: 1818 RVA: 0x000185B6 File Offset: 0x000167B6
			public override IEnumerable<IEdmFunctionImport> SelectedAlwaysBindableOperations
			{
				get
				{
					return ODataEntryMetadataContext.ODataEntryMetadataContextWithoutModel.EmptyOperations;
				}
			}

			/// <summary>
			/// Gets the property name value pairs filtered by serialization property kind.
			/// </summary>
			/// <param name="entry">The entry to get the properties from.</param>
			/// <param name="propertyKind">The serialization info property kind.</param>
			/// <param name="actualEntityTypeName">The entity type name of the entry.</param>
			/// <returns>The property name value pairs filtered by serialization property kind.</returns>
			// Token: 0x0600071B RID: 1819 RVA: 0x00018608 File Offset: 0x00016808
			private static KeyValuePair<string, object>[] GetPropertiesBySerializationInfoPropertyKind(ODataEntry entry, ODataPropertyKind propertyKind, string actualEntityTypeName)
			{
				KeyValuePair<string, object>[] array = ODataEntryMetadataContext.EmptyProperties;
				if (entry.NonComputedProperties != null)
				{
					array = (from p in entry.NonComputedProperties
						where p.SerializationInfo != null && p.SerializationInfo.PropertyKind == propertyKind
						select new KeyValuePair<string, object>(p.Name, ODataEntryMetadataContext.GetPrimitivePropertyClrValue(actualEntityTypeName, p, propertyKind == ODataPropertyKind.Key))).ToArray<KeyValuePair<string, object>>();
				}
				return array;
			}

			/// <summary>
			/// Empty array of navigation properties.
			/// </summary>
			// Token: 0x040002AF RID: 687
			private static readonly IEdmNavigationProperty[] EmptyNavigationProperties = new IEdmNavigationProperty[0];

			/// <summary>
			/// Empty dictionary of stream properties.
			/// </summary>
			// Token: 0x040002B0 RID: 688
			private static readonly Dictionary<string, IEdmStructuralProperty> EmptyStreamProperties = new Dictionary<string, IEdmStructuralProperty>(StringComparer.Ordinal);

			/// <summary>
			/// Empty array of operations.
			/// </summary>
			// Token: 0x040002B1 RID: 689
			private static readonly IEdmFunctionImport[] EmptyOperations = new IEdmFunctionImport[0];

			/// <summary>
			/// The serialization info of the entry for writing without model.
			/// </summary>
			// Token: 0x040002B2 RID: 690
			private readonly ODataFeedAndEntrySerializationInfo serializationInfo;
		}

		/// <summary>
		/// Implementation of <see cref="T:Microsoft.Data.OData.Evaluation.IODataEntryMetadataContext" /> based on the given model.
		/// </summary>
		// Token: 0x02000107 RID: 263
		private sealed class ODataEntryMetadataContextWithModel : ODataEntryMetadataContext
		{
			/// <summary>
			/// Constructs an instance of <see cref="T:Microsoft.Data.OData.Evaluation.ODataEntryMetadataContext.ODataEntryMetadataContextWithModel" />.
			/// </summary>
			/// <param name="entry">The entry instance.</param>
			/// <param name="typeContext">The context object to answer basic questions regarding the type of the entry.</param>
			/// <param name="actualEntityType">The entity type of the entry.</param>
			/// <param name="metadataContext">The metadata context to use.</param>
			/// <param name="selectedProperties">The selected properties.</param>
			// Token: 0x0600071D RID: 1821 RVA: 0x0001869B File Offset: 0x0001689B
			internal ODataEntryMetadataContextWithModel(ODataEntry entry, IODataFeedAndEntryTypeContext typeContext, IEdmEntityType actualEntityType, IODataMetadataContext metadataContext, SelectedPropertiesNode selectedProperties)
				: base(entry, typeContext)
			{
				this.actualEntityType = actualEntityType;
				this.metadataContext = metadataContext;
				this.selectedProperties = selectedProperties;
			}

			/// <summary>
			/// The key property name and value pairs of the entry.
			/// </summary>
			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x0600071E RID: 1822 RVA: 0x000186E4 File Offset: 0x000168E4
			public override ICollection<KeyValuePair<string, object>> KeyProperties
			{
				get
				{
					if (this.keyProperties == null)
					{
						IEnumerable<IEdmStructuralProperty> enumerable = this.actualEntityType.Key();
						if (enumerable != null)
						{
							this.keyProperties = enumerable.Select<IEdmStructuralProperty, KeyValuePair<string, object>>((IEdmStructuralProperty p) => new KeyValuePair<string, object>(p.Name, ODataEntryMetadataContext.GetPrimitivePropertyClrValue(this.entry, p.Name, this.ActualEntityTypeName, true))).ToArray<KeyValuePair<string, object>>();
						}
						ODataEntryMetadataContext.ValidateEntityTypeHasKeyProperties(this.keyProperties, this.ActualEntityTypeName);
					}
					return this.keyProperties;
				}
			}

			/// <summary>
			/// The ETag property name and value pairs of the entry.
			/// </summary>
			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x0600071F RID: 1823 RVA: 0x00018774 File Offset: 0x00016974
			public override IEnumerable<KeyValuePair<string, object>> ETagProperties
			{
				get
				{
					if (this.etagProperties == null)
					{
						IEnumerable<IEdmStructuralProperty> enumerable = this.actualEntityType.StructuralProperties();
						IEnumerable<KeyValuePair<string, object>> enumerable2;
						if (enumerable == null)
						{
							enumerable2 = ODataEntryMetadataContext.EmptyProperties;
						}
						else
						{
							enumerable2 = (from p in enumerable
								where p.ConcurrencyMode == EdmConcurrencyMode.Fixed
								select new KeyValuePair<string, object>(p.Name, ODataEntryMetadataContext.GetPrimitivePropertyClrValue(this.entry, p.Name, this.ActualEntityTypeName, false))).ToArray<KeyValuePair<string, object>>();
						}
						this.etagProperties = enumerable2;
					}
					return this.etagProperties;
				}
			}

			/// <summary>
			/// The actual entity type name of the entry.
			/// </summary>
			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x06000720 RID: 1824 RVA: 0x000187EB File Offset: 0x000169EB
			public override string ActualEntityTypeName
			{
				get
				{
					return this.actualEntityType.FullName();
				}
			}

			/// <summary>
			/// The selected navigation properties.
			/// </summary>
			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x06000721 RID: 1825 RVA: 0x000187F8 File Offset: 0x000169F8
			public override IEnumerable<IEdmNavigationProperty> SelectedNavigationProperties
			{
				get
				{
					IEnumerable<IEdmNavigationProperty> enumerable;
					if ((enumerable = this.selectedNavigationProperties) == null)
					{
						enumerable = (this.selectedNavigationProperties = this.selectedProperties.GetSelectedNavigationProperties(this.actualEntityType));
					}
					return enumerable;
				}
			}

			/// <summary>
			/// The selected stream properties.
			/// </summary>
			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x06000722 RID: 1826 RVA: 0x0001882C File Offset: 0x00016A2C
			public override IDictionary<string, IEdmStructuralProperty> SelectedStreamProperties
			{
				get
				{
					IDictionary<string, IEdmStructuralProperty> dictionary;
					if ((dictionary = this.selectedStreamProperties) == null)
					{
						dictionary = (this.selectedStreamProperties = this.selectedProperties.GetSelectedStreamProperties(this.actualEntityType));
					}
					return dictionary;
				}
			}

			/// <summary>
			/// The selected always bindable operations.
			/// </summary>
			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x06000723 RID: 1827 RVA: 0x0001888C File Offset: 0x00016A8C
			public override IEnumerable<IEdmFunctionImport> SelectedAlwaysBindableOperations
			{
				get
				{
					if (this.selectedAlwaysBindableOperations == null)
					{
						bool mustBeContainerQualified = this.metadataContext.OperationsBoundToEntityTypeMustBeContainerQualified(this.actualEntityType);
						this.selectedAlwaysBindableOperations = (from operation in this.metadataContext.GetAlwaysBindableOperationsForType(this.actualEntityType)
							where this.selectedProperties.IsOperationSelected(this.actualEntityType, operation, mustBeContainerQualified)
							select operation).ToArray<IEdmFunctionImport>();
					}
					return this.selectedAlwaysBindableOperations;
				}
			}

			/// <summary>
			/// The entity type of the entry.
			/// </summary>
			// Token: 0x040002B3 RID: 691
			private readonly IEdmEntityType actualEntityType;

			/// <summary>
			/// The metadata context to use.
			/// </summary>
			// Token: 0x040002B4 RID: 692
			private readonly IODataMetadataContext metadataContext;

			/// <summary>
			/// The selected properties.
			/// </summary>
			// Token: 0x040002B5 RID: 693
			private readonly SelectedPropertiesNode selectedProperties;
		}
	}
}
