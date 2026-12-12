using System;
using System.Collections.Generic;
using System.Data.Services.Client.Serializers;
using System.Data.Services.Common;
using System.Diagnostics;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData;
using Microsoft.Data.OData.Metadata;

namespace System.Data.Services.Client.Metadata
{
	/// <summary>
	/// Annotates a type on the client.
	/// </summary>
	// Token: 0x02000106 RID: 262
	[DebuggerDisplay("{ElementTypeName}")]
	internal sealed class ClientTypeAnnotation
	{
		/// <summary>
		/// discover and prepare properties for usage
		/// </summary>
		/// <param name="edmType">Back reference to the EdmType this annotation is part of.</param>
		/// <param name="type">type being processed</param>
		/// <param name="qualifiedName">the qualified name of the type being processed</param>
		/// <param name="model">The client model.</param>
		// Token: 0x06000887 RID: 2183 RVA: 0x000238C8 File Offset: 0x00021AC8
		internal ClientTypeAnnotation(IEdmType edmType, Type type, string qualifiedName, ClientEdmModel model)
		{
			this.EdmType = edmType;
			this.EdmTypeReference = this.EdmType.ToEdmTypeReference(Util.IsNullableType(type));
			this.ElementTypeName = qualifiedName;
			this.ElementType = Nullable.GetUnderlyingType(type) ?? type;
			this.model = model;
			this.epmLazyLoader = new ClientTypeAnnotation.EpmLazyLoader(this);
		}

		/// <summary>if true then EntityType else if !KnownType then ComplexType else PrimitiveType</summary>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00023925 File Offset: 0x00021B25
		internal bool IsEntityType
		{
			get
			{
				return this.EdmType.TypeKind == EdmTypeKind.Entity;
			}
		}

		/// <summary>Property that holds data for ATOM-style media link entries</summary>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x00023935 File Offset: 0x00021B35
		internal ClientPropertyAnnotation MediaDataMember
		{
			get
			{
				if (this.isMediaLinkEntry == null)
				{
					this.CheckMediaLinkEntry();
				}
				return this.mediaDataMember;
			}
		}

		/// <summary>Returns true if the type is marked as ATOM-style media link entry</summary>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00023950 File Offset: 0x00021B50
		internal bool IsMediaLinkEntry
		{
			get
			{
				if (this.isMediaLinkEntry == null)
				{
					this.CheckMediaLinkEntry();
				}
				return this.isMediaLinkEntry.Value;
			}
		}

		/// <summary>
		/// Target tree for <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" />s on this type
		/// </summary>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00023970 File Offset: 0x00021B70
		internal EpmTargetTree EpmTargetTree
		{
			get
			{
				return this.epmLazyLoader.EpmTargetTree;
			}
		}

		/// <summary>Are there any entity property mappings on this type</summary>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0002397D File Offset: 0x00021B7D
		internal bool HasEntityPropertyMappings
		{
			get
			{
				return this.epmLazyLoader.EpmSourceTree.Root.SubProperties.Count > 0;
			}
		}

		/// <summary>The minimum DSVP required for EPM mappings</summary>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0002399C File Offset: 0x00021B9C
		internal DataServiceProtocolVersion EpmMinimumDataServiceProtocolVersion
		{
			get
			{
				if (!this.HasEntityPropertyMappings)
				{
					return DataServiceProtocolVersion.V1;
				}
				return this.EpmTargetTree.MinimumDataServiceProtocolVersion;
			}
		}

		/// <summary> Gets the EdmTypeReference for the client Type annotation. </summary>
		// Token: 0x170001FA RID: 506
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x000239B3 File Offset: 0x00021BB3
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x000239BB File Offset: 0x00021BBB
		internal IEdmTypeReference EdmTypeReference { get; private set; }

		/// <summary> Ensures that EPM is loaded </summary>
		// Token: 0x06000890 RID: 2192 RVA: 0x000239C4 File Offset: 0x00021BC4
		internal void EnsureEPMLoaded()
		{
			this.epmLazyLoader.EnsureEPMLoaded();
		}

		/// <summary>
		/// Returns the list of EdmProperties for this type.
		/// </summary>
		/// <returns>Returns the list of EdmProperties for this type.</returns>
		// Token: 0x06000891 RID: 2193 RVA: 0x000239D1 File Offset: 0x00021BD1
		internal IEnumerable<IEdmProperty> EdmProperties()
		{
			if (this.edmPropertyCache == null)
			{
				this.edmPropertyCache = this.DiscoverEdmProperties().ToArray<IEdmProperty>();
			}
			return this.edmPropertyCache;
		}

		/// <summary>Returns the list of properties from this type.</summary>
		/// <returns>Returns the list of properties from this type.</returns>
		// Token: 0x06000892 RID: 2194 RVA: 0x000239F2 File Offset: 0x00021BF2
		internal IEnumerable<ClientPropertyAnnotation> Properties()
		{
			if (this.clientPropertyCache == null)
			{
				this.BuildPropertyCache();
			}
			return this.clientPropertyCache.Values;
		}

		/// <summary>
		/// Gets the set of properties on this type that should be serialized into insert/update payloads.
		/// </summary>
		/// <returns>The properties to serialize.</returns>
		// Token: 0x06000893 RID: 2195 RVA: 0x00023A1E File Offset: 0x00021C1E
		internal IEnumerable<ClientPropertyAnnotation> PropertiesToSerialize()
		{
			return from p in this.Properties()
				where ClientTypeAnnotation.ShouldSerializeProperty(this, p)
				orderby p.PropertyName
				select p;
		}

		/// <summary>
		/// get property wrapper for a property name, might be method around open types for otherwise unknown properties
		/// </summary>
		/// <param name="propertyName">property name</param>
		/// <param name="ignoreMissingProperties">are missing properties ignored</param>
		/// <returns>property wrapper</returns>
		/// <exception cref="T:System.InvalidOperationException">for unknown properties on closed types</exception>
		// Token: 0x06000894 RID: 2196 RVA: 0x00023A5C File Offset: 0x00021C5C
		internal ClientPropertyAnnotation GetProperty(string propertyName, bool ignoreMissingProperties)
		{
			if (this.clientPropertyCache == null)
			{
				this.BuildPropertyCache();
			}
			ClientPropertyAnnotation clientPropertyAnnotation;
			if (!this.clientPropertyCache.TryGetValue(propertyName, out clientPropertyAnnotation) && !ignoreMissingProperties)
			{
				throw Error.InvalidOperation(Strings.ClientType_MissingProperty(this.ElementTypeName, propertyName));
			}
			return clientPropertyAnnotation;
		}

		/// <summary>
		/// Checks if any of the properties (including properties of descendant types) is a collection of primitive or complex types.
		/// </summary>
		/// <returns>true if any if any of the properties (including properties of descendant types) is a collection of primitive or complex types. Otherwise false.</returns>
		// Token: 0x06000895 RID: 2197 RVA: 0x00023AA0 File Offset: 0x00021CA0
		internal Version GetMetadataVersion()
		{
			if (this.metadataVersion == null)
			{
				Version dataServiceVersion = Util.DataServiceVersion1;
				WebUtil.RaiseVersion(ref dataServiceVersion, this.ComputeVersionForPropertyCollection(this.EdmProperties(), null));
				this.metadataVersion = dataServiceVersion;
			}
			return this.metadataVersion;
		}

		/// <summary>
		/// Determines whether a given property should be serialized into an insert or update payload.
		/// </summary>
		/// <param name="type">The declaring type of the property.</param>
		/// <param name="property">The property.</param>
		/// <returns>Whether or not the property should be serialized.</returns>
		// Token: 0x06000896 RID: 2198 RVA: 0x00023AE2 File Offset: 0x00021CE2
		private static bool ShouldSerializeProperty(ClientTypeAnnotation type, ClientPropertyAnnotation property)
		{
			return !property.IsDictionary && property != type.MediaDataMember && !property.IsStreamLinkProperty && (type.MediaDataMember == null || type.MediaDataMember.MimeTypeProperty != property) && !property.IsEntityCollection;
		}

		/// <summary>
		/// build the clientPropertyCache from EdmProperties
		/// </summary>
		// Token: 0x06000897 RID: 2199 RVA: 0x00023B20 File Offset: 0x00021D20
		private void BuildPropertyCache()
		{
			lock (this)
			{
				if (this.clientPropertyCache == null)
				{
					Dictionary<string, ClientPropertyAnnotation> dictionary = new Dictionary<string, ClientPropertyAnnotation>(StringComparer.Ordinal);
					foreach (IEdmProperty edmProperty in this.EdmProperties())
					{
						dictionary.Add(edmProperty.Name, this.model.GetClientPropertyAnnotation(edmProperty));
					}
					this.clientPropertyCache = dictionary;
				}
			}
		}

		/// <summary>
		/// Check if this type represents an ATOM-style media link entry and
		/// if so mark the ClientType as such
		/// </summary>
		// Token: 0x06000898 RID: 2200 RVA: 0x00023BE4 File Offset: 0x00021DE4
		private void CheckMediaLinkEntry()
		{
			this.isMediaLinkEntry = new bool?(false);
			MediaEntryAttribute mediaEntryAttribute = (MediaEntryAttribute)this.ElementType.GetCustomAttributes(typeof(MediaEntryAttribute), true).SingleOrDefault<object>();
			if (mediaEntryAttribute != null)
			{
				this.isMediaLinkEntry = new bool?(true);
				ClientPropertyAnnotation clientPropertyAnnotation = this.Properties().SingleOrDefault<ClientPropertyAnnotation>((ClientPropertyAnnotation p) => p.PropertyName == mediaEntryAttribute.MediaMemberName);
				if (clientPropertyAnnotation == null)
				{
					throw Error.InvalidOperation(Strings.ClientType_MissingMediaEntryProperty(this.ElementTypeName, mediaEntryAttribute.MediaMemberName));
				}
				this.mediaDataMember = clientPropertyAnnotation;
			}
			bool flag = this.ElementType.GetCustomAttributes(typeof(HasStreamAttribute), true).Any<object>();
			if (flag)
			{
				this.isMediaLinkEntry = new bool?(true);
			}
			if (this.isMediaLinkEntry != null && this.isMediaLinkEntry.Value)
			{
				this.SetMediaLinkEntryAnnotation();
			}
		}

		/// <summary>
		/// Set the HasStream boolean annotation in the EdmType to true.
		/// </summary>
		// Token: 0x06000899 RID: 2201 RVA: 0x00023CCD File Offset: 0x00021ECD
		private void SetMediaLinkEntryAnnotation()
		{
			this.model.SetHasDefaultStream((IEdmEntityType)this.EdmType, true);
		}

		/// <summary>
		/// Computes the metadata version of the property.
		/// </summary>
		/// <param name="propertyCollection">List of properties for which metadata version needs to be computed.</param>
		/// <param name="visitedComplexTypes">List of complex type already visited.</param>
		/// <returns>the metadata version of the property collection.</returns>
		// Token: 0x0600089A RID: 2202 RVA: 0x00023CE8 File Offset: 0x00021EE8
		private Version ComputeVersionForPropertyCollection(IEnumerable<IEdmProperty> propertyCollection, HashSet<IEdmType> visitedComplexTypes)
		{
			Version dataServiceVersion = Util.DataServiceVersion1;
			foreach (IEdmProperty edmProperty in propertyCollection)
			{
				ClientPropertyAnnotation clientPropertyAnnotation = this.model.GetClientPropertyAnnotation(edmProperty);
				if (clientPropertyAnnotation.IsPrimitiveOrComplexCollection || clientPropertyAnnotation.IsSpatialType)
				{
					WebUtil.RaiseVersion(ref dataServiceVersion, Util.DataServiceVersion3);
				}
				else if (edmProperty.Type.TypeKind() == EdmTypeKind.Complex && !clientPropertyAnnotation.IsDictionary)
				{
					if (visitedComplexTypes == null)
					{
						visitedComplexTypes = new HashSet<IEdmType>(EqualityComparer<IEdmType>.Default);
					}
					else if (visitedComplexTypes.Contains(edmProperty.Type.Definition))
					{
						continue;
					}
					visitedComplexTypes.Add(edmProperty.Type.Definition);
					WebUtil.RaiseVersion(ref dataServiceVersion, this.ComputeVersionForPropertyCollection(this.model.GetClientTypeAnnotation(edmProperty).EdmProperties(), visitedComplexTypes));
				}
			}
			return dataServiceVersion;
		}

		/// <summary>
		/// Discovers and returns edm properties for this type.
		/// </summary>
		/// <returns>Edm properties on this type.</returns>
		// Token: 0x0600089B RID: 2203 RVA: 0x00023FF0 File Offset: 0x000221F0
		private IEnumerable<IEdmProperty> DiscoverEdmProperties()
		{
			IEdmStructuredType edmStructuredType = this.EdmType as IEdmStructuredType;
			if (edmStructuredType != null)
			{
				HashSet<string> propertyNames = new HashSet<string>(StringComparer.Ordinal);
				do
				{
					foreach (IEdmProperty property in edmStructuredType.DeclaredProperties)
					{
						string propertyName = property.Name;
						if (!propertyNames.Contains(propertyName))
						{
							propertyNames.Add(propertyName);
							yield return property;
						}
					}
					edmStructuredType = edmStructuredType.BaseType;
				}
				while (edmStructuredType != null);
			}
			yield break;
		}

		/// <summary>Back reference to the EdmType this annotation is part of.</summary>
		// Token: 0x040004FD RID: 1277
		internal readonly IEdmType EdmType;

		/// <summary>what is the clr full name using ToString for generic name expansion</summary>
		// Token: 0x040004FE RID: 1278
		internal readonly string ElementTypeName;

		/// <summary>what clr type does this represent</summary>
		// Token: 0x040004FF RID: 1279
		internal readonly Type ElementType;

		/// <summary>Storage for the client model.</summary>
		// Token: 0x04000500 RID: 1280
		private readonly ClientEdmModel model;

		/// <summary>Set to true if the type is marked as ATOM-style media link entry</summary>
		// Token: 0x04000501 RID: 1281
		private bool? isMediaLinkEntry;

		/// <summary>Property that holds data for ATOM-style media link entries</summary>
		// Token: 0x04000502 RID: 1282
		private ClientPropertyAnnotation mediaDataMember;

		/// <summary>Whether any property (including properties on descendant types) of this type is a collection of primitive or complex types.</summary>
		// Token: 0x04000503 RID: 1283
		private Version metadataVersion;

		/// <summary>object to manage and encapsulate the lazy loading of the EPM data.</summary>
		// Token: 0x04000504 RID: 1284
		private ClientTypeAnnotation.EpmLazyLoader epmLazyLoader;

		/// <summary>Cached client properties.</summary>
		// Token: 0x04000505 RID: 1285
		private Dictionary<string, ClientPropertyAnnotation> clientPropertyCache;

		/// <summary>Cached Edm properties</summary>
		// Token: 0x04000506 RID: 1286
		private IEdmProperty[] edmPropertyCache;

		/// <summary>
		/// Class to encpsulate the lazy loading logic for EPM data
		/// </summary>
		// Token: 0x02000107 RID: 263
		private class EpmLazyLoader
		{
			/// <summary>
			/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Metadata.ClientTypeAnnotation.EpmLazyLoader" /> class.
			/// </summary>
			/// <param name="clientTypeAnnotation">The client type annotation.</param>
			// Token: 0x0600089E RID: 2206 RVA: 0x0002400D File Offset: 0x0002220D
			internal EpmLazyLoader(ClientTypeAnnotation clientTypeAnnotation)
			{
				this.clientTypeAnnotation = clientTypeAnnotation;
			}

			/// <summary>
			/// Target tree for <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" />s on this type
			/// </summary>
			// Token: 0x170001FB RID: 507
			// (get) Token: 0x0600089F RID: 2207 RVA: 0x00024027 File Offset: 0x00022227
			internal EpmTargetTree EpmTargetTree
			{
				get
				{
					if (this.EpmNeedsInitializing)
					{
						this.InitializeAndBuildTree();
					}
					return this.epmTargetTree;
				}
			}

			/// <summary>
			/// Source tree for <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" />s on this type
			/// </summary>
			// Token: 0x170001FC RID: 508
			// (get) Token: 0x060008A0 RID: 2208 RVA: 0x0002403D File Offset: 0x0002223D
			internal EpmSourceTree EpmSourceTree
			{
				get
				{
					if (this.EpmNeedsInitializing)
					{
						this.InitializeAndBuildTree();
					}
					return this.epmSourceTree;
				}
			}

			/// <summary>
			/// Determines if the Epm fields need initializing
			/// </summary>
			// Token: 0x170001FD RID: 509
			// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00024053 File Offset: 0x00022253
			private bool EpmNeedsInitializing
			{
				get
				{
					return this.epmSourceTree == null || this.epmTargetTree == null;
				}
			}

			/// <summary>
			/// Ensures that the EPM data is loaded.
			/// </summary>
			// Token: 0x060008A2 RID: 2210 RVA: 0x00024068 File Offset: 0x00022268
			internal void EnsureEPMLoaded()
			{
				if (this.EpmNeedsInitializing)
				{
					this.InitializeAndBuildTree();
				}
			}

			/// <summary>
			/// By going over EntityPropertyMappingInfoAttribute(s) defined on the ElementType
			/// builds the corresponding EntityPropertyMappingInfo
			/// </summary>
			/// <param name="clientTypeAnnotation">The ClientTypeAnnotation to refer to</param>
			/// <param name="sourceTree">The source tree to populate.</param>
			/// <remarks>This method should be called after all properties are set on the edm type.</remarks>
			// Token: 0x060008A3 RID: 2211 RVA: 0x00024078 File Offset: 0x00022278
			private static void BuildEpmInfo(ClientTypeAnnotation clientTypeAnnotation, EpmSourceTree sourceTree)
			{
				ClientTypeAnnotation.EpmLazyLoader.BuildEpmInfo(clientTypeAnnotation.ElementType, clientTypeAnnotation, sourceTree);
			}

			/// <summary>
			/// By going over EntityPropertyMappingInfoAttribute(s) defined on <paramref name="type" />
			/// builds the corresponding EntityPropertyMappingInfo
			/// </summary>
			/// <param name="type">Type being looked at</param>
			/// <param name="clientTypeAnnotation">The ClientTypeAnnotation to refer to</param>
			/// <param name="sourceTree">The source tree to populate.</param>
			// Token: 0x060008A4 RID: 2212 RVA: 0x000240EC File Offset: 0x000222EC
			private static void BuildEpmInfo(Type type, ClientTypeAnnotation clientTypeAnnotation, EpmSourceTree sourceTree)
			{
				if (clientTypeAnnotation.IsEntityType)
				{
					Type baseType = type.GetBaseType();
					ClientEdmModel model = clientTypeAnnotation.model;
					ODataEntityPropertyMappingCollection mappings = null;
					if (baseType != null && baseType != typeof(object))
					{
						if (((EdmStructuredType)clientTypeAnnotation.EdmType).BaseType == null)
						{
							ClientTypeAnnotation.EpmLazyLoader.BuildEpmInfo(baseType, clientTypeAnnotation, sourceTree);
							mappings = model.GetAnnotationValue<ODataEntityPropertyMappingCollection>(clientTypeAnnotation.EdmType);
						}
						else
						{
							ClientTypeAnnotation clientTypeAnnotation2 = model.GetClientTypeAnnotation(baseType);
							ClientTypeAnnotation.EpmLazyLoader.BuildEpmInfo(baseType, clientTypeAnnotation2, sourceTree);
						}
					}
					foreach (EntityPropertyMappingAttribute entityPropertyMappingAttribute in type.GetCustomAttributes(typeof(EntityPropertyMappingAttribute), false))
					{
						ClientTypeAnnotation.EpmLazyLoader.BuildEpmInfo(entityPropertyMappingAttribute, type, clientTypeAnnotation, sourceTree);
						if (mappings == null)
						{
							mappings = new ODataEntityPropertyMappingCollection();
						}
						mappings.Add(entityPropertyMappingAttribute);
					}
					if (mappings != null)
					{
						ODataEntityPropertyMappingCollection annotationValue = model.GetAnnotationValue<ODataEntityPropertyMappingCollection>(clientTypeAnnotation.EdmType);
						if (annotationValue != null)
						{
							List<EntityPropertyMappingAttribute> list = annotationValue.Where<EntityPropertyMappingAttribute>((EntityPropertyMappingAttribute oldM) => !mappings.Any<EntityPropertyMappingAttribute>((EntityPropertyMappingAttribute newM) => oldM.SourcePath == newM.SourcePath)).ToList<EntityPropertyMappingAttribute>();
							foreach (EntityPropertyMappingAttribute entityPropertyMappingAttribute2 in list)
							{
								mappings.Add(entityPropertyMappingAttribute2);
							}
						}
						model.SetAnnotationValue(clientTypeAnnotation.EdmType, mappings);
					}
				}
			}

			/// <summary>
			/// Builds the EntityPropertyMappingInfo corresponding to an EntityPropertyMappingAttribute, also builds the delegate to
			/// be invoked in order to retrieve the property provided in the <paramref name="epmAttr" />
			/// </summary>
			/// <param name="epmAttr">Source EntityPropertyMappingAttribute</param>
			/// <param name="definingType">ResourceType on which to look for the property</param>
			/// <param name="clientTypeAnnotation">The ClientTypeAnnotation to refer to</param>
			/// <param name="sourceTree">The source tree to populate.</param>
			// Token: 0x060008A5 RID: 2213 RVA: 0x0002427C File Offset: 0x0002247C
			private static void BuildEpmInfo(EntityPropertyMappingAttribute epmAttr, Type definingType, ClientTypeAnnotation clientTypeAnnotation, EpmSourceTree sourceTree)
			{
				sourceTree.Add(new EntityPropertyMappingInfo(epmAttr, definingType, clientTypeAnnotation));
			}

			/// <summary>
			/// Initializes the epm fields and builds the information into the fields
			/// </summary>
			// Token: 0x060008A6 RID: 2214 RVA: 0x0002428C File Offset: 0x0002248C
			private void InitializeAndBuildTree()
			{
				lock (this.epmDataLock)
				{
					if (this.EpmNeedsInitializing)
					{
						EpmTargetTree epmTargetTree = new EpmTargetTree();
						EpmSourceTree epmSourceTree = new EpmSourceTree(epmTargetTree);
						ClientTypeAnnotation.EpmLazyLoader.BuildEpmInfo(this.clientTypeAnnotation, epmSourceTree);
						epmSourceTree.Validate(this.clientTypeAnnotation);
						this.epmTargetTree = epmTargetTree;
						this.epmSourceTree = epmSourceTree;
					}
				}
			}

			/// <summary>Souce Epm mappings</summary>
			// Token: 0x04000509 RID: 1289
			private EpmSourceTree epmSourceTree;

			/// <summary>Target Epm mappings</summary>
			// Token: 0x0400050A RID: 1290
			private EpmTargetTree epmTargetTree;

			/// <summary>object to lock on when building the epm info</summary>
			// Token: 0x0400050B RID: 1291
			private object epmDataLock = new object();

			/// <summary>the current client annotation that the mappings are for</summary>
			// Token: 0x0400050C RID: 1292
			private ClientTypeAnnotation clientTypeAnnotation;
		}
	}
}
