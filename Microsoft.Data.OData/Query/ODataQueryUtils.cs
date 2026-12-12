using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.Metadata;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Utility methods used with the OData Query library.
	/// </summary>
	// Token: 0x020000A5 RID: 165
	internal static class ODataQueryUtils
	{
		/// <summary>
		/// Checks whether reflection over the property is allowed or not.
		/// </summary>
		/// <param name="property">The property to check.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <returns>true if reflection over the property is allowed; otherwise false.</returns>
		// Token: 0x060003D0 RID: 976 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		public static bool GetCanReflectOnInstanceTypeProperty(this IEdmProperty property, IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ODataQueryEdmPropertyAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmPropertyAnnotation>(property);
			return annotationValue != null && annotationValue.CanReflectOnProperty;
		}

		/// <summary>
		/// Sets whether reflection over the property is allowed or not.
		/// </summary>
		/// <param name="property">The property to check.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <param name="canReflect">true if reflection over the property is allowed; otherwise false.</param>
		// Token: 0x060003D1 RID: 977 RVA: 0x0000BED8 File Offset: 0x0000A0D8
		public static void SetCanReflectOnInstanceTypeProperty(this IEdmProperty property, IEdmModel model, bool canReflect)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ODataQueryEdmPropertyAnnotation odataQueryEdmPropertyAnnotation = model.GetAnnotationValue<ODataQueryEdmPropertyAnnotation>(property);
			if (odataQueryEdmPropertyAnnotation == null)
			{
				if (canReflect)
				{
					odataQueryEdmPropertyAnnotation = new ODataQueryEdmPropertyAnnotation
					{
						CanReflectOnProperty = true
					};
					model.SetAnnotationValue(property, odataQueryEdmPropertyAnnotation);
					return;
				}
			}
			else
			{
				odataQueryEdmPropertyAnnotation.CanReflectOnProperty = canReflect;
			}
		}

		/// <summary>
		/// Gets the result kind of the <paramref name="serviceOperation" />.
		/// </summary>
		/// <param name="serviceOperation">The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> to check.</param>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <returns>The result kind of the <paramref name="serviceOperation" /> or null if no result kind annotation exists.</returns>
		// Token: 0x060003D2 RID: 978 RVA: 0x0000BF28 File Offset: 0x0000A128
		public static ODataServiceOperationResultKind? GetServiceOperationResultKind(this IEdmFunctionImport serviceOperation, IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmFunctionImport>(serviceOperation, "functionImport");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ODataQueryEdmServiceOperationAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmServiceOperationAnnotation>(serviceOperation);
			if (annotationValue != null)
			{
				return new ODataServiceOperationResultKind?(annotationValue.ResultKind);
			}
			return null;
		}

		/// <summary>
		/// Sets the result kind of the <paramref name="serviceOperation" />.
		/// </summary>
		/// <param name="serviceOperation">The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> to check.</param>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="resultKind">The result kind to set.</param>
		// Token: 0x060003D3 RID: 979 RVA: 0x0000BF6C File Offset: 0x0000A16C
		public static void SetServiceOperationResultKind(this IEdmFunctionImport serviceOperation, IEdmModel model, ODataServiceOperationResultKind resultKind)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmFunctionImport>(serviceOperation, "serviceOperation");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ODataQueryEdmServiceOperationAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmServiceOperationAnnotation>(serviceOperation);
			if (annotationValue == null)
			{
				ODataQueryEdmServiceOperationAnnotation odataQueryEdmServiceOperationAnnotation = new ODataQueryEdmServiceOperationAnnotation
				{
					ResultKind = resultKind
				};
				model.SetAnnotationValue(serviceOperation, odataQueryEdmServiceOperationAnnotation);
				return;
			}
			annotationValue.ResultKind = resultKind;
		}

		/// <summary>
		/// Resolves a name to an <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> instance.
		/// </summary>
		/// <param name="model">The model to resolve the name against.</param>
		/// <param name="operationName">The name of the service operation to look up.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> instance with the specified <paramref name="operationName" />; if no such service operation exists the method throws.</returns>
		// Token: 0x060003D4 RID: 980 RVA: 0x0000BFBC File Offset: 0x0000A1BC
		public static IEdmFunctionImport ResolveServiceOperation(this IEdmModel model, string operationName)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			IEdmFunctionImport edmFunctionImport = model.TryResolveServiceOperation(operationName);
			if (edmFunctionImport == null)
			{
				throw new ODataException(Strings.ODataQueryUtils_DidNotFindServiceOperation(operationName));
			}
			return edmFunctionImport;
		}

		/// <summary>
		/// Resolves a name to an <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> instance.
		/// </summary>
		/// <param name="model">The model to resolve the name against.</param>
		/// <param name="operationName">The name of the service operation to look up.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> instance with the specified <paramref name="operationName" /> or null if no such service operation exists.</returns>
		// Token: 0x060003D5 RID: 981 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		public static IEdmFunctionImport TryResolveServiceOperation(this IEdmModel model, string operationName)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(operationName, "operationName");
			IEdmFunctionImport edmFunctionImport = null;
			foreach (IEdmFunctionImport edmFunctionImport2 in model.ResolveFunctionImports(operationName))
			{
				if (model.IsServiceOperation(edmFunctionImport2))
				{
					if (edmFunctionImport != null)
					{
						throw new ODataException(Strings.ODataQueryUtils_FoundMultipleServiceOperations(operationName));
					}
					edmFunctionImport = edmFunctionImport2;
				}
			}
			return edmFunctionImport;
		}

		/// <summary>
		/// Returns the instance type for the specified <paramref name="typeReference" /> or null if none exists.
		/// </summary>
		/// <param name="typeReference">The type reference to get the instance type for.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <returns>The instance type for the <paramref name="typeReference" /> or null if no instance type exists.</returns>
		/// <remarks>All primitive type references are guaranteed to have an instance type.</remarks>
		// Token: 0x060003D6 RID: 982 RVA: 0x0000C074 File Offset: 0x0000A274
		public static Type GetInstanceType(this IEdmTypeReference typeReference, IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (typeReference.TypeKind() == EdmTypeKind.Primitive)
			{
				IEdmPrimitiveTypeReference edmPrimitiveTypeReference = typeReference.AsPrimitive();
				return EdmLibraryExtensions.GetPrimitiveClrType(edmPrimitiveTypeReference);
			}
			ODataQueryEdmTypeAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmTypeAnnotation>(typeReference.Definition);
			if (annotationValue != null)
			{
				return annotationValue.InstanceType;
			}
			return null;
		}

		/// <summary>
		/// Returns the instance type for the specified <paramref name="type" /> or null if none exists.
		/// </summary>
		/// <param name="type">The type to get the instance type for.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <returns>The instance type for the <paramref name="type" /> or null if no instance type exists.</returns>
		// Token: 0x060003D7 RID: 983 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		public static Type GetInstanceType(this IEdmType type, IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (type.TypeKind == EdmTypeKind.Primitive)
			{
				return EdmLibraryExtensions.GetPrimitiveClrType((IEdmPrimitiveTypeReference)type.ToTypeReference(false));
			}
			ODataQueryEdmTypeAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmTypeAnnotation>(type);
			if (annotationValue != null)
			{
				return annotationValue.InstanceType;
			}
			return null;
		}

		/// <summary>
		/// Sets the instance type for the specified <paramref name="type" />; if null is specified an existing instance type will be removed.
		/// </summary>
		/// <param name="type">The type to get the instance type for.</param>
		/// <param name="model">Model containing annotations.</param>
		/// <param name="instanceType">The instance type for the <paramref name="type" /> or null to remove an existing instance type.</param>
		// Token: 0x060003D8 RID: 984 RVA: 0x0000C11C File Offset: 0x0000A31C
		public static void SetInstanceType(this IEdmType type, IEdmModel model, Type instanceType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (type.TypeKind == EdmTypeKind.Primitive)
			{
				throw new ODataException(Strings.ODataQueryUtils_CannotSetMetadataAnnotationOnPrimitiveType);
			}
			ODataQueryEdmTypeAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmTypeAnnotation>(type);
			if (annotationValue == null)
			{
				if (instanceType != null)
				{
					ODataQueryEdmTypeAnnotation odataQueryEdmTypeAnnotation = new ODataQueryEdmTypeAnnotation
					{
						InstanceType = instanceType
					};
					model.SetAnnotationValue(type, odataQueryEdmTypeAnnotation);
					return;
				}
			}
			else
			{
				annotationValue.InstanceType = instanceType;
			}
		}

		/// <summary>
		/// Checks whether reflection over the instance type is allowed or not.
		/// </summary>
		/// <param name="typeReference">The type reference to check.</param>
		/// <param name="model">Model containing annotations.</param>
		/// <returns>true if reflection over the instance type is allowed; otherwise false.</returns>
		// Token: 0x060003D9 RID: 985 RVA: 0x0000C188 File Offset: 0x0000A388
		public static bool GetCanReflectOnInstanceType(this IEdmTypeReference typeReference, IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (typeReference.TypeKind() == EdmTypeKind.Primitive)
			{
				return true;
			}
			ODataQueryEdmTypeAnnotation annotationValue = model.GetAnnotationValue<ODataQueryEdmTypeAnnotation>(typeReference.Definition);
			return annotationValue != null && annotationValue.CanReflectOnInstanceType;
		}

		/// <summary>
		/// Sets whether reflection over the instance type is allowed or not.
		/// </summary>
		/// <param name="typeReference">The type reference to check.</param>
		/// <param name="model">The model containing annotations.</param>
		/// <param name="canReflect">true if reflection over the instance type is allowed; otherwise false.</param>
		// Token: 0x060003DA RID: 986 RVA: 0x0000C1CE File Offset: 0x0000A3CE
		public static void SetCanReflectOnInstanceType(this IEdmTypeReference typeReference, IEdmModel model, bool canReflect)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmTypeReference>(typeReference, "typeReference");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			typeReference.Definition.SetCanReflectOnInstanceType(model, canReflect);
		}

		/// <summary>
		/// Sets whether reflection over the instance type is allowed or not.
		/// </summary>
		/// <param name="type">The type to check.</param>
		/// <param name="model">Model containing annotations.</param>
		/// <param name="canReflect">true if reflection over the instance type is allowed; otherwise false.</param>
		// Token: 0x060003DB RID: 987 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		public static void SetCanReflectOnInstanceType(this IEdmType type, IEdmModel model, bool canReflect)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmType>(type, "type");
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (type.TypeKind == EdmTypeKind.Primitive)
			{
				throw new ODataException(Strings.ODataQueryUtils_CannotSetMetadataAnnotationOnPrimitiveType);
			}
			ODataQueryEdmTypeAnnotation odataQueryEdmTypeAnnotation = model.GetAnnotationValue<ODataQueryEdmTypeAnnotation>(type);
			if (odataQueryEdmTypeAnnotation == null)
			{
				if (canReflect)
				{
					odataQueryEdmTypeAnnotation = new ODataQueryEdmTypeAnnotation
					{
						CanReflectOnInstanceType = true
					};
					model.SetAnnotationValue(type, odataQueryEdmTypeAnnotation);
					return;
				}
			}
			else
			{
				odataQueryEdmTypeAnnotation.CanReflectOnInstanceType = canReflect;
			}
		}

		/// <summary>
		/// Resolves a name to an <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> instance.
		/// </summary>
		/// <param name="model">The model to resolve the name against.</param>
		/// <param name="entitySetName">The name of the entity set to look up.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> instance with the specified <paramref name="entitySetName" />; if no such entity set exists the method throws.</returns>
		// Token: 0x060003DC RID: 988 RVA: 0x0000C258 File Offset: 0x0000A458
		public static IEdmEntitySet ResolveEntitySet(this IEdmModel model, string entitySetName)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entitySetName, "entitySetName");
			IEdmEntitySet edmEntitySet = model.TryResolveEntitySet(entitySetName);
			if (edmEntitySet == null)
			{
				throw new ODataException(Strings.ODataQueryUtils_DidNotFindEntitySet(entitySetName));
			}
			return edmEntitySet;
		}

		/// <summary>
		/// Resolves a name to an <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> instance.
		/// </summary>
		/// <param name="model">The model to resolve the name against.</param>
		/// <param name="entitySetName">The name of the entity set to look up.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.IEdmEntitySet" /> instance with the specified <paramref name="entitySetName" /> or null if no such entity set exists.</returns>
		// Token: 0x060003DD RID: 989 RVA: 0x0000C294 File Offset: 0x0000A494
		public static IEdmEntitySet TryResolveEntitySet(this IEdmModel model, string entitySetName)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(entitySetName, "entitySetName");
			IEnumerable<IEdmEntityContainer> enumerable = model.EntityContainers();
			if (enumerable == null)
			{
				return null;
			}
			IEdmEntitySet edmEntitySet = null;
			foreach (IEdmEntityContainer edmEntityContainer in enumerable)
			{
				edmEntitySet = edmEntityContainer.FindEntitySet(entitySetName);
				if (edmEntitySet != null)
				{
					break;
				}
			}
			return edmEntitySet;
		}

		/// <summary>
		/// Method that checks whether a function import is a service operation.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing annotations.</param>
		/// <param name="functionImport">The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> to check.</param>
		/// <returns>true if the <paramref name="functionImport" /> represents a service operation; otherwise false.</returns>
		/// <remarks>
		/// A <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> is considered a service operation if it is annotated with an m:HttpMethod attribute.
		/// </remarks>
		// Token: 0x060003DE RID: 990 RVA: 0x0000C308 File Offset: 0x0000A508
		internal static bool IsServiceOperation(this IEdmModel model, IEdmFunctionImport functionImport)
		{
			return model.GetHttpMethod(functionImport) != null;
		}

		/// <summary>
		/// Method that checks whether a function import is an action.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing annotations.</param>
		/// <param name="functionImport">The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> to check.</param>
		/// <returns>true if the <paramref name="functionImport" /> represents an action; otherwise false.</returns>
		/// <remarks>
		/// A <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> is considered an action if it is side-effecting but not annotated with an m:HttpMethod attribute.
		/// </remarks>
		// Token: 0x060003DF RID: 991 RVA: 0x0000C317 File Offset: 0x0000A517
		internal static bool IsAction(this IEdmModel model, IEdmFunctionImport functionImport)
		{
			return !functionImport.IsComposable && functionImport.IsSideEffecting && !model.IsServiceOperation(functionImport);
		}
	}
}
