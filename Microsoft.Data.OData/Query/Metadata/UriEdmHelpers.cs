using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query.Metadata
{
	/// <summary>
	/// Class to provide methods that wrap EdmLib calls that are normally not allows in ODataLib, but
	/// are OK in the Uri Parser. These are OK to suppress because the Uri Parser
	/// does not need to go through the behavior knob that the ODL reader/writer does.
	/// This should only be used by the Uri Parser.
	/// </summary>
	// Token: 0x0200003F RID: 63
	internal static class UriEdmHelpers
	{
		/// <summary>
		/// Wraps a call to IEdmModel.FindType.
		/// </summary>
		/// <param name="model">The model to search.</param>
		/// <param name="qualifiedName">The qualified name of the type to find within the model.</param>
		/// <returns>The requested type, or null if no such type exists.</returns>
		// Token: 0x0600018D RID: 397 RVA: 0x00006F18 File Offset: 0x00005118
		public static IEdmSchemaType FindTypeFromModel(IEdmModel model, string qualifiedName)
		{
			return model.FindType(qualifiedName);
		}

		/// <summary>
		/// Wraps call to FindTypeFromModel for a Collection type.
		/// </summary>
		/// <param name="model">the model to search</param>
		/// <param name="qualifiedName">the name to find within the model</param>
		/// <returns>a type reference to the collection type, or null if no such type exists.</returns>
		// Token: 0x0600018E RID: 398 RVA: 0x00006F24 File Offset: 0x00005124
		public static IEdmTypeReference FindCollectionTypeFromModel(IEdmModel model, string qualifiedName)
		{
			if (qualifiedName.StartsWith("Collection", StringComparison.Ordinal))
			{
				string[] array = qualifiedName.Split(new char[] { '(' });
				string text = array[1].Split(new char[] { ')' })[0];
				return EdmCoreModel.GetCollection(UriEdmHelpers.FindTypeFromModel(model, text).ToTypeReference());
			}
			return null;
		}

		/// <summary>
		/// Wraps a call to IEdmFunctionImport.ReturnType.
		/// </summary>
		/// <param name="serviceOperation">The function import containing the return type.</param>
		/// <returns>Gets the return type of this function.</returns>
		// Token: 0x0600018F RID: 399 RVA: 0x00006F7E File Offset: 0x0000517E
		public static IEdmTypeReference GetFunctionReturnType(IEdmFunctionImport serviceOperation)
		{
			return serviceOperation.ReturnType;
		}

		/// <summary>
		/// Wraps a call to IEdmEntitySet.ElementType.
		/// </summary>
		/// <param name="entitySet">The EntitySet to containing the element type.</param>
		/// <returns>The entity type contained in this entity set.</returns>
		// Token: 0x06000190 RID: 400 RVA: 0x00006F86 File Offset: 0x00005186
		public static IEdmEntityType GetEntitySetElementType(IEdmEntitySet entitySet)
		{
			return entitySet.ElementType;
		}

		/// <summary>
		/// Wraps a call to IEdmFunctionParameter.Type.
		/// </summary>
		/// <param name="serviceOperationParameter">The IEdmFunctionParameter containing the typ[e.</param>
		/// <returns>The type of this function parameter.</returns>
		// Token: 0x06000191 RID: 401 RVA: 0x00006F8E File Offset: 0x0000518E
		public static IEdmTypeReference GetOperationParameterType(IEdmFunctionParameter serviceOperationParameter)
		{
			return serviceOperationParameter.Type;
		}

		/// <summary>
		/// Check whether the parent and child are properly related types
		/// </summary>
		/// <param name="parentType">the parent type</param>
		/// <param name="childType">the child type</param>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the two types are not related.</exception>
		// Token: 0x06000192 RID: 402 RVA: 0x00006F98 File Offset: 0x00005198
		public static void CheckRelatedTo(IEdmType parentType, IEdmType childType)
		{
			IEdmEntityType edmEntityType = childType as IEdmEntityType;
			if (!edmEntityType.IsOrInheritsFrom(parentType) && !parentType.IsOrInheritsFrom(edmEntityType))
			{
				string text = ((parentType != null) ? parentType.ODataFullName() : "<null>");
				throw new ODataException(Strings.MetadataBinder_HierarchyNotFollowed(edmEntityType.FullName(), text));
			}
		}

		/// <summary>
		/// Follow an ODataPath from an Expand to get the Final Nav Prop
		/// </summary>
		/// <param name="path">the path to follow</param>
		/// <returns>the navigation property at the end of that path.</returns>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the last segment in the path is not a nav prop.</exception>
		// Token: 0x06000193 RID: 403 RVA: 0x00006FE4 File Offset: 0x000051E4
		public static IEdmNavigationProperty GetNavigationPropertyFromExpandPath(ODataPath path)
		{
			NavigationPropertySegment navigationPropertySegment = null;
			foreach (ODataPathSegment odataPathSegment in path)
			{
				TypeSegment typeSegment = odataPathSegment as TypeSegment;
				navigationPropertySegment = odataPathSegment as NavigationPropertySegment;
				if (typeSegment == null && navigationPropertySegment == null)
				{
					throw new ODataException(Strings.ExpandItemBinder_TypeSegmentNotFollowedByPath);
				}
			}
			if (navigationPropertySegment == null)
			{
				throw new ODataException(Strings.ExpandItemBinder_TypeSegmentNotFollowedByPath);
			}
			return navigationPropertySegment.NavigationProperty;
		}

		/// <summary>
		/// Follow an ODataPath from to get the most derived type
		/// </summary>
		/// <param name="path">the path to follow</param>
		/// <param name="startingType">the starting type before beginning to walk the path.</param>
		/// <returns>the most derived type in the path.</returns>
		// Token: 0x06000194 RID: 404 RVA: 0x0000705C File Offset: 0x0000525C
		public static IEdmType GetMostDerivedTypeFromPath(ODataPath path, IEdmType startingType)
		{
			IEdmType edmType = startingType;
			foreach (ODataPathSegment odataPathSegment in path)
			{
				TypeSegment typeSegment = odataPathSegment as TypeSegment;
				if (typeSegment != null && typeSegment.EdmType.IsOrInheritsFrom(edmType))
				{
					edmType = typeSegment.EdmType;
				}
			}
			return edmType;
		}

		/// <summary>
		/// Is this token a container
		/// </summary>
		/// <param name="containerIdentifier">the containerIdentifier of the container to find</param>
		/// <param name="model">which model to search</param>
		/// <param name="entityContainer">the container we found, if we found one</param>
		/// <returns>true if we find a container, false otherwise</returns>
		// Token: 0x06000195 RID: 405 RVA: 0x000070C0 File Offset: 0x000052C0
		public static bool TryGetEntityContainer(string containerIdentifier, IEdmModel model, out IEdmEntityContainer entityContainer)
		{
			entityContainer = model.FindEntityContainer(containerIdentifier);
			return entityContainer != null;
		}

		/// <summary>
		/// Returns true if this type is an EntityCollection
		/// </summary>
		/// <param name="type">The type to check</param>
		/// <returns>true if the type is an entity collection</returns>
		// Token: 0x06000196 RID: 406 RVA: 0x000070D4 File Offset: 0x000052D4
		public static bool IsEntityCollection(this IEdmTypeReference type)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(type, "type");
			IEdmCollectionTypeReference edmCollectionTypeReference = type as IEdmCollectionTypeReference;
			return edmCollectionTypeReference != null && edmCollectionTypeReference.ElementType().IsEntity();
		}

		/// <summary>
		/// Checks whether all function imports have the same return type 
		/// </summary>
		/// <param name="functionImports">the list to check</param>
		/// <returns>true if the list of function imports all have the same return type</returns>
		// Token: 0x06000197 RID: 407 RVA: 0x00007104 File Offset: 0x00005304
		public static bool AllHaveEqualReturnTypeAndAttributes(this IList<IEdmFunctionImport> functionImports)
		{
			if (!functionImports.Any<IEdmFunctionImport>())
			{
				return true;
			}
			IEdmType edmType = ((functionImports[0].ReturnType == null) ? null : functionImports[0].ReturnType.Definition);
			bool isComposable = functionImports[0].IsComposable;
			bool isSideEffecting = functionImports[0].IsSideEffecting;
			foreach (IEdmFunctionImport edmFunctionImport in functionImports)
			{
				if (edmFunctionImport.IsComposable != isComposable)
				{
					return false;
				}
				if (edmFunctionImport.IsSideEffecting != isSideEffecting)
				{
					return false;
				}
				if (edmType != null)
				{
					if (edmFunctionImport.ReturnType.Definition.ODataFullName() != edmType.ODataFullName())
					{
						return false;
					}
				}
				else if (edmFunctionImport.ReturnType != null)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Is this a valid binding type. i.e. is this an entity, entity colleciton, or complex type.
		/// </summary>
		/// <param name="bindingType">the binding type</param>
		/// <returns>true if this binding type is valid</returns>
		// Token: 0x06000198 RID: 408 RVA: 0x000071E4 File Offset: 0x000053E4
		public static bool IsBindingTypeValid(IEdmType bindingType)
		{
			return bindingType == null || bindingType.IsEntityOrEntityCollectionType() || bindingType.IsODataComplexTypeKind();
		}
	}
}
