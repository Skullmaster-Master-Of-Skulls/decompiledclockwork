using System;
using System.Collections.Generic;
using System.Data.Services.Client.Metadata;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Class which contains all the logic for resolving the type from the wire name.
	/// </summary>
	// Token: 0x02000125 RID: 293
	internal class TypeResolver
	{
		/// <summary>
		/// Creates an instance of TypeResolver class.
		/// </summary>
		/// <param name="model">The client model.</param>
		/// <param name="resolveTypeFromName">The callback to resolve client CLR types.</param>
		/// <param name="resolveNameFromType">The callback for resolving server type names.</param>
		/// <param name="serviceModel">The service model.</param>
		// Token: 0x060009CD RID: 2509 RVA: 0x00027E39 File Offset: 0x00026039
		internal TypeResolver(ClientEdmModel model, Func<string, Type> resolveTypeFromName, Func<Type, string> resolveNameFromType, IEdmModel serviceModel)
		{
			this.resolveTypeFromName = resolveTypeFromName;
			this.resolveNameFromType = resolveNameFromType;
			this.clientEdmModel = model;
			this.serviceModel = serviceModel;
		}

		/// <summary>
		/// Gets the reader model.
		/// </summary>
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x00027E6E File Offset: 0x0002606E
		internal IEdmModel ReaderModel
		{
			get
			{
				if (this.serviceModel != null)
				{
					return this.serviceModel;
				}
				return this.clientEdmModel;
			}
		}

		/// <summary>
		/// In V2, in projection path, we do not use to check for assignability between the expected type
		/// and the type returned by the type resolver. This variable is used to track that scenario.
		/// If this is true, the current request is a projection request otherwise not.
		/// </summary>
		// Token: 0x060009CF RID: 2511 RVA: 0x00027E85 File Offset: 0x00026085
		internal void IsProjectionRequest()
		{
			this.skipTypeAssignabilityCheck = true;
		}

		/// <summary>
		/// Resolves the client type that should be used for materialization.
		/// </summary>
		/// <param name="expectedType">Expected client clr type based on the API called.</param>
		/// <param name="readerTypeName">
		/// The name surfaced by the ODataLib reader. 
		/// If we have a server model, this will be a server type name that needs to be resolved. 
		/// If not, then this will already be a client type name.</param>
		/// <returns>The resolved annotation for the client type to materialize into.</returns>
		// Token: 0x060009D0 RID: 2512 RVA: 0x00027E90 File Offset: 0x00026090
		internal ClientTypeAnnotation ResolveTypeForMaterialization(Type expectedType, string readerTypeName)
		{
			string collectionItemWireTypeName = WebUtil.GetCollectionItemWireTypeName(readerTypeName);
			if (collectionItemWireTypeName != null)
			{
				Type implementationType = ClientTypeUtil.GetImplementationType(expectedType, typeof(ICollection<>));
				Type type = implementationType.GetGenericArguments()[0];
				if (!PrimitiveType.IsKnownType(type))
				{
					type = this.ResolveTypeForMaterialization(type, collectionItemWireTypeName).ElementType;
				}
				Type backingTypeForCollectionProperty = WebUtil.GetBackingTypeForCollectionProperty(expectedType, type);
				return this.clientEdmModel.GetClientTypeAnnotation(backingTypeForCollectionProperty);
			}
			PrimitiveType primitiveType;
			if (PrimitiveType.TryGetPrimitiveType(readerTypeName, out primitiveType))
			{
				return this.clientEdmModel.GetClientTypeAnnotation(primitiveType.ClrType);
			}
			ClientTypeAnnotation clientTypeAnnotation;
			if (this.edmTypeNameMap.TryGetValue(readerTypeName, out clientTypeAnnotation))
			{
				return clientTypeAnnotation;
			}
			if (this.serviceModel != null)
			{
				Type type2 = this.ResolveTypeFromName(readerTypeName, expectedType);
				return this.clientEdmModel.GetClientTypeAnnotation(type2);
			}
			return this.clientEdmModel.GetClientTypeAnnotation(readerTypeName);
		}

		/// <summary>
		/// ODL callback for client type resolution
		/// </summary>
		/// <param name="expectedEdmType">The expected type for the given wire name</param>
		/// <param name="wireName">The name of the type from the payload</param>
		/// <returns>An IEdmType</returns>
		// Token: 0x060009D1 RID: 2513 RVA: 0x00027F50 File Offset: 0x00026150
		internal IEdmType ResolveWireTypeName(IEdmType expectedEdmType, string wireName)
		{
			if (expectedEdmType != null && expectedEdmType.TypeKind == EdmTypeKind.Primitive)
			{
				return expectedEdmType;
			}
			Type type;
			if (expectedEdmType != null)
			{
				ClientTypeAnnotation clientTypeAnnotation = this.clientEdmModel.GetClientTypeAnnotation(expectedEdmType);
				type = clientTypeAnnotation.ElementType;
			}
			else
			{
				type = typeof(object);
			}
			Type type2 = this.ResolveTypeFromName(wireName, type);
			ClientTypeAnnotation clientTypeAnnotation2 = this.clientEdmModel.GetClientTypeAnnotation(this.clientEdmModel.GetOrCreateEdmType(type2));
			if (clientTypeAnnotation2.IsEntityType)
			{
				clientTypeAnnotation2.EnsureEPMLoaded();
			}
			IEdmType edmType = clientTypeAnnotation2.EdmType;
			EdmTypeKind typeKind = edmType.TypeKind;
			if (typeKind == EdmTypeKind.Entity || typeKind == EdmTypeKind.Complex)
			{
				string text = edmType.FullName();
				if (!this.edmTypeNameMap.ContainsKey(text))
				{
					this.edmTypeNameMap.Add(text, clientTypeAnnotation2);
				}
			}
			return edmType;
		}

		/// <summary>
		/// Resolves the expected EDM type to give to the ODataLib reader based on a client CLR type.
		/// </summary>
		/// <param name="clientClrType">The client side CLR type.</param>
		/// <returns>The resolved EDM type to provide to ODataLib.</returns>
		// Token: 0x060009D2 RID: 2514 RVA: 0x00028004 File Offset: 0x00026204
		internal IEdmType ResolveExpectedTypeForReading(Type clientClrType)
		{
			ClientTypeAnnotation clientTypeAnnotation = this.clientEdmModel.GetClientTypeAnnotation(clientClrType);
			clientTypeAnnotation.EnsureEPMLoaded();
			IEdmType edmType = clientTypeAnnotation.EdmType;
			if (this.serviceModel == null)
			{
				return edmType;
			}
			if (edmType.TypeKind == EdmTypeKind.Primitive)
			{
				return edmType;
			}
			if (edmType.TypeKind == EdmTypeKind.Collection)
			{
				IEdmTypeReference elementType = ((IEdmCollectionType)edmType).ElementType;
				if (elementType.IsPrimitive())
				{
					return edmType;
				}
				Type type = clientClrType.GetGenericArguments()[0];
				IEdmType edmType2 = this.ResolveExpectedTypeForReading(type);
				if (edmType2 == null)
				{
					return null;
				}
				return new EdmCollectionType(edmType2.ToEdmTypeReference(elementType.IsNullable));
			}
			else
			{
				IEdmStructuredType edmStructuredType;
				if (!this.TryToResolveServerType(clientTypeAnnotation, out edmStructuredType))
				{
					return null;
				}
				return edmStructuredType;
			}
		}

		/// <summary>
		/// Determines whether or not the client type should be written for a property that is not defined on the server.
		/// DEVNOTE: If there is no server model, the declaring type is complex, or the server type cannot be
		/// found then the server type will be assumed to match the client type.
		/// This is done this way to prevent getting this wrong if the server property is defined, but we cannot find it for some reason.
		/// So if the types do not match, or we aren't able to align them, we will not write the type name, allowing the server to interpret it as the correct type.
		/// </summary>
		/// <param name="clientProperty">The client-side property.</param>
		/// <param name="serverTypeName">The server type name of the current entity.</param>
		/// <returns>True if the client property type should be written because the property definitely not defined on the server type.</returns>
		// Token: 0x060009D3 RID: 2515 RVA: 0x0002809C File Offset: 0x0002629C
		internal bool ShouldWriteClientTypeForOpenServerProperty(IEdmProperty clientProperty, string serverTypeName)
		{
			if (serverTypeName == null)
			{
				return false;
			}
			if (this.serviceModel == null)
			{
				return false;
			}
			if (clientProperty.DeclaringType.TypeKind != EdmTypeKind.Entity)
			{
				return false;
			}
			IEdmStructuredType edmStructuredType = this.serviceModel.FindType(serverTypeName) as IEdmStructuredType;
			return edmStructuredType != null && edmStructuredType.FindProperty(clientProperty.Name) == null;
		}

		/// <summary>
		/// Tries to resolve the name of the base type of the given entity set if a server model has been provided.
		/// </summary>
		/// <param name="entitySetName">The name of the entity set.</param>
		/// <param name="serverTypeName">The server type name if one could be found.</param>
		/// <returns>Whether the type name could be found.</returns>
		// Token: 0x060009D4 RID: 2516 RVA: 0x000280F0 File Offset: 0x000262F0
		internal bool TryResolveEntitySetBaseTypeName(string entitySetName, out string serverTypeName)
		{
			serverTypeName = null;
			if (this.serviceModel == null)
			{
				return false;
			}
			IEdmEntitySet edmEntitySet = this.serviceModel.ResolveEntitySet(entitySetName);
			if (edmEntitySet != null)
			{
				serverTypeName = edmEntitySet.ElementType.FullName();
				return true;
			}
			return false;
		}

		/// <summary>
		/// Tries to resolve the name of a navigation property's target if a server model has been provided.
		/// </summary>
		/// <param name="serverSourceTypeName">The name of the server side source type.</param>
		/// <param name="navigationPropertyName">The name of the navigation property.</param>
		/// <param name="serverTypeName">The server type name if one could be found.</param>
		/// <returns>Whether the type name could be found.</returns>
		// Token: 0x060009D5 RID: 2517 RVA: 0x0002812C File Offset: 0x0002632C
		internal bool TryResolveNavigationTargetTypeName(string serverSourceTypeName, string navigationPropertyName, out string serverTypeName)
		{
			serverTypeName = null;
			if (this.serviceModel == null || serverSourceTypeName == null)
			{
				return false;
			}
			IEdmEntityType edmEntityType = this.serviceModel.FindType(serverSourceTypeName) as IEdmEntityType;
			if (edmEntityType == null)
			{
				return false;
			}
			IEdmNavigationProperty edmNavigationProperty = edmEntityType.FindProperty(navigationPropertyName) as IEdmNavigationProperty;
			if (edmNavigationProperty == null)
			{
				return false;
			}
			IEdmTypeReference edmTypeReference = edmNavigationProperty.Type;
			if (edmTypeReference.IsCollection())
			{
				edmTypeReference = edmTypeReference.AsCollection().ElementType();
			}
			serverTypeName = edmTypeReference.FullName();
			return true;
		}

		/// <summary>
		/// Tries to resolve the server type corresponding to the client type.
		/// </summary>
		/// <param name="clientTypeAnnotation">The client type annotation.</param>
		/// <param name="serverType">The server type, if the server type could be resolved.</param>
		/// <returns>Whether or not the server type could be resolved.</returns>
		// Token: 0x060009D6 RID: 2518 RVA: 0x00028198 File Offset: 0x00026398
		private bool TryToResolveServerType(ClientTypeAnnotation clientTypeAnnotation, out IEdmStructuredType serverType)
		{
			string text = this.resolveNameFromType(clientTypeAnnotation.ElementType);
			if (text == null)
			{
				serverType = null;
				return false;
			}
			serverType = this.serviceModel.FindType(text) as IEdmStructuredType;
			return serverType != null;
		}

		/// <summary>
		/// User hook to resolve name into a type.
		/// </summary>
		/// <param name="wireName">Name to resolve.</param>
		/// <param name="expectedType">Expected type for the name.</param>
		/// <returns>the type as returned by the resolver. If no resolver is registered or resolver returns null, expected type is returned.</returns>
		/// <exception cref="T:System.InvalidOperationException">if ResolveType function returns a type not assignable to the userType</exception>
		// Token: 0x060009D7 RID: 2519 RVA: 0x000281DC File Offset: 0x000263DC
		private Type ResolveTypeFromName(string wireName, Type expectedType)
		{
			Type type;
			if (!ClientConvert.ToNamedType(wireName, out type))
			{
				type = this.resolveTypeFromName(wireName);
				if (type == null)
				{
					type = ClientTypeCache.ResolveFromName(wireName, expectedType);
				}
				if (!this.skipTypeAssignabilityCheck && type != null && !expectedType.IsAssignableFrom(type))
				{
					throw Error.InvalidOperation(Strings.Deserialize_Current(expectedType, type));
				}
			}
			return type ?? expectedType;
		}

		/// <summary>
		/// Dictionary instance to map the edm type name to the client type annotation.
		/// In V1/V2, we never used to cache this and call this during materialization. Hence 2 different contexts can resolve the same wire type
		/// differently and that would have been fine. Also, someone could have written a logic that might differ based on queries within the same context.
		/// For e.g. before executing a projection query, the user can set a flag so that the resolver behaves differently.
		/// Hence caching this locally for every request to simulate that behavior.</summary>
		// Token: 0x040005A0 RID: 1440
		private readonly IDictionary<string, ClientTypeAnnotation> edmTypeNameMap = new Dictionary<string, ClientTypeAnnotation>(StringComparer.Ordinal);

		/// <summary>The callback for resolving client CLR types.</summary>
		// Token: 0x040005A1 RID: 1441
		private readonly Func<string, Type> resolveTypeFromName;

		/// <summary>The callback for resolving server type names.</summary>
		// Token: 0x040005A2 RID: 1442
		private readonly Func<Type, string> resolveNameFromType;

		/// <summary>The client model.</summary>
		// Token: 0x040005A3 RID: 1443
		private readonly ClientEdmModel clientEdmModel;

		/// <summary>The service model, or null if one has not been provided.</summary>
		// Token: 0x040005A4 RID: 1444
		private readonly IEdmModel serviceModel;

		/// <summary>Indicates whether or not to skip the type assignability check.</summary>
		// Token: 0x040005A5 RID: 1445
		private bool skipTypeAssignabilityCheck;
	}
}
