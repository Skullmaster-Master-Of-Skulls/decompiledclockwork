using System;
using System.Collections.ObjectModel;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace System.Data.Entity.Core.Common
{
	/// <summary>
	/// Metadata Interface for all CLR types types
	/// </summary>
	// Token: 0x02000208 RID: 520
	public abstract class DbProviderManifest
	{
		/// <summary>Gets the namespace used by this provider manifest.</summary>
		/// <returns>The namespace used by this provider manifest.</returns>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060012C7 RID: 4807
		public abstract string NamespaceName { get; }

		/// <summary>When overridden in a derived class, returns the set of primitive types supported by the data source.</summary>
		/// <returns>The set of types supported by the data source.</returns>
		// Token: 0x060012C8 RID: 4808
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public abstract ReadOnlyCollection<PrimitiveType> GetStoreTypes();

		/// <summary>When overridden in a derived class, returns a collection of EDM functions supported by the provider manifest.</summary>
		/// <returns>A collection of EDM functions.</returns>
		// Token: 0x060012C9 RID: 4809
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		public abstract ReadOnlyCollection<EdmFunction> GetStoreFunctions();

		/// <summary>Returns the FacetDescription objects for a particular type.</summary>
		/// <returns>The FacetDescription objects for the specified EDM type.</returns>
		/// <param name="edmType">The EDM type to return the facet description for.</param>
		// Token: 0x060012CA RID: 4810
		public abstract ReadOnlyCollection<FacetDescription> GetFacetDescriptions(EdmType edmType);

		/// <summary>When overridden in a derived class, this method maps the specified storage type and a set of facets for that type to an EDM type.</summary>
		/// <returns>
		/// The <see cref="T:System.Data.Entity.Core.Metadata.Edm.TypeUsage" /> instance that describes an EDM type and a set of facets for that type.
		/// </returns>
		/// <param name="storeType">The TypeUsage instance that describes a storage type and a set of facets for that type to be mapped to the EDM type.</param>
		// Token: 0x060012CB RID: 4811
		public abstract TypeUsage GetEdmType(TypeUsage storeType);

		/// <summary>When overridden in a derived class, this method maps the specified EDM type and a set of facets for that type to a storage type.</summary>
		/// <returns>The TypeUsage instance that describes a storage type and a set of facets for that type.</returns>
		/// <param name="edmType">The TypeUsage instance that describes the EDM type and a set of facets for that type to be mapped to a storage type.</param>
		// Token: 0x060012CC RID: 4812
		public abstract TypeUsage GetStoreType(TypeUsage edmType);

		/// <summary>When overridden in a derived class, this method returns provider-specific information.</summary>
		/// <returns>The XmlReader object that represents the mapping to the underlying data store catalog.</returns>
		/// <param name="informationType">The type of the information to return.</param>
		// Token: 0x060012CD RID: 4813
		protected abstract XmlReader GetDbInformation(string informationType);

		/// <summary>Gets the provider-specific information.</summary>
		/// <returns>The provider-specific information.</returns>
		/// <param name="informationType">The type of the information to return.</param>
		// Token: 0x060012CE RID: 4814 RVA: 0x0004ED18 File Offset: 0x0004CF18
		public XmlReader GetInformation(string informationType)
		{
			XmlReader xmlReader = null;
			try
			{
				xmlReader = this.GetDbInformation(informationType);
			}
			catch (Exception ex)
			{
				if (ex.IsCatchableExceptionType())
				{
					throw new ProviderIncompatibleException(Strings.EntityClient_FailedToGetInformation(informationType), ex);
				}
				throw;
			}
			if (xmlReader != null)
			{
				return xmlReader;
			}
			if (informationType == "ConceptualSchemaDefinitionVersion3" || informationType == "ConceptualSchemaDefinition")
			{
				return DbProviderServices.GetConceptualSchemaDefinition(informationType);
			}
			throw new ProviderIncompatibleException(Strings.ProviderReturnedNullForGetDbInformation(informationType));
		}

		/// <summary>Indicates if the provider supports escaping strings to be used as patterns in a Like expression.</summary>
		/// <returns>True if this provider supports escaping strings to be used as patterns in a Like expression; otherwise, false.</returns>
		/// <param name="escapeCharacter">If the provider supports escaping, the character that would be used as the escape character.</param>
		// Token: 0x060012CF RID: 4815 RVA: 0x0004ED8C File Offset: 0x0004CF8C
		[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "0#")]
		public virtual bool SupportsEscapingLikeArgument(out char escapeCharacter)
		{
			escapeCharacter = '\0';
			return false;
		}

		/// <summary>Provider writers should override this method to return the argument with the wildcards and the escape character escaped. This method is only used if SupportsEscapingLikeArgument returns true.</summary>
		/// <returns>The argument with the wildcards and the escape character escaped.</returns>
		/// <param name="argument">The argument to be escaped.</param>
		// Token: 0x060012D0 RID: 4816 RVA: 0x0004ED92 File Offset: 0x0004CF92
		public virtual string EscapeLikeArgument(string argument)
		{
			Check.NotNull<string>(argument, "argument");
			throw new ProviderIncompatibleException(Strings.ProviderShouldOverrideEscapeLikeArgument);
		}

		/// <summary>
		/// Returns a boolean that specifies whether the provider can handle expression trees
		/// containing instances of DbInExpression.
		/// The default implementation returns <c>false</c> for backwards compatibility. Derived classes can override this method.
		/// </summary>
		/// <returns>
		/// <c>false</c>
		/// </returns>
		// Token: 0x060012D1 RID: 4817 RVA: 0x0004EDAA File Offset: 0x0004CFAA
		public virtual bool SupportsInExpression()
		{
			return false;
		}

		/// <summary>
		/// Returns a boolean that specifies whether the provider can process expression trees not having DbProjectExpression 
		/// nodes directly under both Left and Right sides of DbUnionAllExpression and DbIntersectExpression
		/// </summary>
		/// <returns> 
		/// <c>false</c>
		/// </returns>
		// Token: 0x060012D2 RID: 4818 RVA: 0x0004EDAD File Offset: 0x0004CFAD
		public virtual bool SupportsIntersectAndUnionAllFlattening()
		{
			return false;
		}

		/// <summary>
		/// Value to pass to GetInformation to get the StoreSchemaDefinition
		/// </summary>
		// Token: 0x04000577 RID: 1399
		public const string StoreSchemaDefinition = "StoreSchemaDefinition";

		/// <summary>
		/// Value to pass to GetInformation to get the StoreSchemaMapping
		/// </summary>
		// Token: 0x04000578 RID: 1400
		public const string StoreSchemaMapping = "StoreSchemaMapping";

		/// <summary>
		/// Value to pass to GetInformation to get the ConceptualSchemaDefinition
		/// </summary>
		// Token: 0x04000579 RID: 1401
		public const string ConceptualSchemaDefinition = "ConceptualSchemaDefinition";

		/// <summary>
		/// Value to pass to GetInformation to get the StoreSchemaDefinitionVersion3
		/// </summary>
		// Token: 0x0400057A RID: 1402
		public const string StoreSchemaDefinitionVersion3 = "StoreSchemaDefinitionVersion3";

		/// <summary>
		/// Value to pass to GetInformation to get the StoreSchemaMappingVersion3
		/// </summary>
		// Token: 0x0400057B RID: 1403
		public const string StoreSchemaMappingVersion3 = "StoreSchemaMappingVersion3";

		/// <summary>
		/// Value to pass to GetInformation to get the ConceptualSchemaDefinitionVersion3
		/// </summary>
		// Token: 0x0400057C RID: 1404
		public const string ConceptualSchemaDefinitionVersion3 = "ConceptualSchemaDefinitionVersion3";

		/// <summary>
		/// Name of the MaxLength Facet
		/// </summary>
		// Token: 0x0400057D RID: 1405
		public const string MaxLengthFacetName = "MaxLength";

		/// <summary>
		/// Name of the Unicode Facet
		/// </summary>
		// Token: 0x0400057E RID: 1406
		public const string UnicodeFacetName = "Unicode";

		/// <summary>
		/// Name of the FixedLength Facet
		/// </summary>
		// Token: 0x0400057F RID: 1407
		public const string FixedLengthFacetName = "FixedLength";

		/// <summary>
		/// Name of the Precision Facet
		/// </summary>
		// Token: 0x04000580 RID: 1408
		public const string PrecisionFacetName = "Precision";

		/// <summary>
		/// Name of the Scale Facet
		/// </summary>
		// Token: 0x04000581 RID: 1409
		public const string ScaleFacetName = "Scale";

		/// <summary>
		/// Name of the Nullable Facet
		/// </summary>
		// Token: 0x04000582 RID: 1410
		public const string NullableFacetName = "Nullable";

		/// <summary>
		/// Name of the DefaultValue Facet
		/// </summary>
		// Token: 0x04000583 RID: 1411
		public const string DefaultValueFacetName = "DefaultValue";

		/// <summary>
		/// Name of the Collation Facet
		/// </summary>
		// Token: 0x04000584 RID: 1412
		public const string CollationFacetName = "Collation";

		/// <summary>
		/// Name of the SRID Facet
		/// </summary>
		// Token: 0x04000585 RID: 1413
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Srid")]
		public const string SridFacetName = "SRID";

		/// <summary>
		/// Name of the IsStrict Facet
		/// </summary>
		// Token: 0x04000586 RID: 1414
		public const string IsStrictFacetName = "IsStrict";
	}
}
