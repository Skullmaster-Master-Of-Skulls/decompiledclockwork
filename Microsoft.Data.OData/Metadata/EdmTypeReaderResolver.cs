using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Responsible for resolving the element type of an entity set with reader (i.e., looser) semantics.
	/// </summary>
	// Token: 0x02000149 RID: 329
	internal sealed class EdmTypeReaderResolver : EdmTypeResolver
	{
		/// <summary>Creates a new entity set element type resolver with all the information needed when resolving for reading scenarios.</summary>
		/// <param name="model">The model to use or null if no model is available.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The version of the payload being read.</param>
		// Token: 0x060008D8 RID: 2264 RVA: 0x0001C675 File Offset: 0x0001A875
		public EdmTypeReaderResolver(IEdmModel model, ODataReaderBehavior readerBehavior, ODataVersion version)
		{
			this.model = model;
			this.readerBehavior = readerBehavior;
			this.version = version;
		}

		/// <summary>Returns the element type of the given entity set.</summary>
		/// <param name="entitySet">The entity set to get the element type of.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> representing the element type of the <paramref name="entitySet" />.</returns>
		// Token: 0x060008D9 RID: 2265 RVA: 0x0001C692 File Offset: 0x0001A892
		internal override IEdmEntityType GetElementType(IEdmEntitySet entitySet)
		{
			if (entitySet != null)
			{
				return (IEdmEntityType)this.ResolveType(entitySet.ElementType);
			}
			return null;
		}

		/// <summary>
		/// Returns the return type of the given function import.
		/// </summary>
		/// <param name="functionImport">The function import to get the return type from.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the return type fo the <paramref name="functionImport" />.</returns>
		// Token: 0x060008DA RID: 2266 RVA: 0x0001C6AA File Offset: 0x0001A8AA
		internal override IEdmTypeReference GetReturnType(IEdmFunctionImport functionImport)
		{
			if (functionImport != null && functionImport.ReturnType != null)
			{
				return this.ResolveTypeReference(functionImport.ReturnType);
			}
			return null;
		}

		/// <summary>
		/// Returns the return type of the given function import group.
		/// </summary>
		/// <param name="functionImportGroup">The function import group to get the return type from.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the return type fo the <paramref name="functionImportGroup" />.</returns>
		// Token: 0x060008DB RID: 2267 RVA: 0x0001C6C8 File Offset: 0x0001A8C8
		internal override IEdmTypeReference GetReturnType(IEnumerable<IEdmFunctionImport> functionImportGroup)
		{
			IEdmFunctionImport edmFunctionImport = functionImportGroup.FirstOrDefault<IEdmFunctionImport>();
			return this.GetReturnType(edmFunctionImport);
		}

		/// <summary>
		/// Gets the function parameter type for read and calls the client type resolver to resolve type when it is specified.
		/// </summary>
		/// <param name="functionParameter">The function parameter to resolve the type for.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> representing the type on the function parameter; or null if no such type could be found.</returns>
		// Token: 0x060008DC RID: 2268 RVA: 0x0001C6E3 File Offset: 0x0001A8E3
		internal override IEdmTypeReference GetParameterType(IEdmFunctionParameter functionParameter)
		{
			if (functionParameter != null)
			{
				return this.ResolveTypeReference(functionParameter.Type);
			}
			return null;
		}

		/// <summary>
		/// Resolves the given type reference if a client type resolver is available.
		/// </summary>
		/// <param name="typeReferenceToResolve">Type reference to resolve.</param>
		/// <returns>The resolved type reference.</returns>
		// Token: 0x060008DD RID: 2269 RVA: 0x0001C6F8 File Offset: 0x0001A8F8
		private IEdmTypeReference ResolveTypeReference(IEdmTypeReference typeReferenceToResolve)
		{
			if (this.readerBehavior.TypeResolver == null)
			{
				return typeReferenceToResolve;
			}
			return this.ResolveType(typeReferenceToResolve.Definition).ToTypeReference(typeReferenceToResolve.IsNullable);
		}

		/// <summary>
		/// Resolves the given type if a client type resolver is available.
		/// </summary>
		/// <param name="typeToResolve">Type to resolve.</param>
		/// <returns>The resolved type.</returns>
		// Token: 0x060008DE RID: 2270 RVA: 0x0001C730 File Offset: 0x0001A930
		private IEdmType ResolveType(IEdmType typeToResolve)
		{
			Func<IEdmType, string, IEdmType> typeResolver = this.readerBehavior.TypeResolver;
			if (typeResolver == null)
			{
				return typeToResolve;
			}
			IEdmCollectionType edmCollectionType = typeToResolve as IEdmCollectionType;
			EdmTypeKind edmTypeKind;
			if (edmCollectionType != null && edmCollectionType.ElementType.IsEntity())
			{
				IEdmTypeReference elementType = edmCollectionType.ElementType;
				IEdmType edmType = MetadataUtils.ResolveTypeName(this.model, null, elementType.FullName(), typeResolver, this.version, out edmTypeKind);
				return new EdmCollectionType(edmType.ToTypeReference(elementType.IsNullable));
			}
			return MetadataUtils.ResolveTypeName(this.model, null, typeToResolve.ODataFullName(), typeResolver, this.version, out edmTypeKind);
		}

		/// <summary>The model to use or null if no model is available.</summary>
		// Token: 0x04000354 RID: 852
		private readonly IEdmModel model;

		/// <summary>Reader behavior if the caller is a reader, null if no reader behavior is available.</summary>
		// Token: 0x04000355 RID: 853
		private readonly ODataReaderBehavior readerBehavior;

		/// <summary>The version of the payload being read.</summary>
		// Token: 0x04000356 RID: 854
		private readonly ODataVersion version;
	}
}
