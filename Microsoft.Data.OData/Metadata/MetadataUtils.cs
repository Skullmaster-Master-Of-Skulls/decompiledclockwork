using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Class with utility methods for dealing with OData metadata.
	/// </summary>
	// Token: 0x02000257 RID: 599
	internal static class MetadataUtils
	{
		/// <summary>
		/// Returns the annotation in the OData metadata namespace with the specified <paramref name="localName" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to get the annotation from.</param>
		/// <param name="localName">The local name of the annotation to find.</param>
		/// <param name="value">The value of the annotation in the OData metadata namespace and with the specified <paramref name="localName" />.</param>
		/// <returns>true if an annotation with the specified local name was found; otherwise false.</returns>
		// Token: 0x060013A8 RID: 5032 RVA: 0x0004A118 File Offset: 0x00048318
		internal static bool TryGetODataAnnotation(this IEdmModel model, IEdmElement annotatable, string localName, out string value)
		{
			object annotationValue = model.GetAnnotationValue(annotatable, "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", localName);
			if (annotationValue == null)
			{
				value = null;
				return false;
			}
			IEdmStringValue edmStringValue = annotationValue as IEdmStringValue;
			if (edmStringValue == null)
			{
				throw new ODataException(Strings.ODataAtomWriterMetadataUtils_InvalidAnnotationValue(localName, annotationValue.GetType().FullName));
			}
			value = edmStringValue.Value;
			return true;
		}

		/// <summary>
		/// Sets the annotation with the OData metadata namespace and the specified <paramref name="localName" /> on the <paramref name="annotatable" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations."/&gt;</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to set the annotation on.</param>
		/// <param name="localName">The local name of the annotation to set.</param>
		/// <param name="value">The value of the annotation to set.</param>
		// Token: 0x060013A9 RID: 5033 RVA: 0x0004A168 File Offset: 0x00048368
		internal static void SetODataAnnotation(this IEdmModel model, IEdmElement annotatable, string localName, string value)
		{
			IEdmStringValue edmStringValue = null;
			if (value != null)
			{
				IEdmStringTypeReference @string = EdmCoreModel.Instance.GetString(true);
				edmStringValue = new EdmStringConstant(@string, value);
			}
			model.SetAnnotationValue(annotatable, "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", localName, edmStringValue);
		}

		/// <summary>
		/// Gets all the serializable annotations in the OData metadata namespace on the <paramref name="annotatable" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations."/&gt;</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to get the annotations from.</param>
		/// <returns>All annotations in the OData metadata namespace; or null if no annotations are found.</returns>
		// Token: 0x060013AA RID: 5034 RVA: 0x0004A1B0 File Offset: 0x000483B0
		internal static IEnumerable<IEdmDirectValueAnnotation> GetODataAnnotations(this IEdmModel model, IEdmElement annotatable)
		{
			IEnumerable<IEdmDirectValueAnnotation> enumerable = model.DirectValueAnnotations(annotatable);
			if (enumerable == null)
			{
				return null;
			}
			return enumerable.Where<IEdmDirectValueAnnotation>((IEdmDirectValueAnnotation a) => a.NamespaceUri == "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
		}

		/// <summary>
		/// Gets the EDM type of an OData instance from the <see cref="T:Microsoft.Data.OData.ODataTypeAnnotation" /> of the instance (if available).
		/// </summary>
		/// <param name="annotatable">The OData instance to get the EDM type for.</param>
		/// <returns>The EDM type of the <paramref name="annotatable" /> if available in the <see cref="T:Microsoft.Data.OData.ODataTypeAnnotation" /> annotation.</returns>
		// Token: 0x060013AB RID: 5035 RVA: 0x0004A1F0 File Offset: 0x000483F0
		internal static IEdmTypeReference GetEdmType(this ODataAnnotatable annotatable)
		{
			if (annotatable == null)
			{
				return null;
			}
			ODataTypeAnnotation annotation = annotatable.GetAnnotation<ODataTypeAnnotation>();
			if (annotation != null)
			{
				return annotation.Type;
			}
			return null;
		}

		/// <summary>
		/// Resolves the name of a primitive, complex, entity or collection type to the respective type. Uses the semantics used by writers.
		/// Thus it implements the strict speced behavior.
		/// </summary>
		/// <param name="model">The model to use.</param>
		/// <param name="typeName">The name of the type to resolve.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the type specified by the <paramref name="typeName" />;
		/// or null if no such type could be found.</returns>
		// Token: 0x060013AC RID: 5036 RVA: 0x0004A214 File Offset: 0x00048414
		internal static IEdmType ResolveTypeNameForWrite(IEdmModel model, string typeName)
		{
			EdmTypeKind edmTypeKind;
			return MetadataUtils.ResolveTypeName(model, null, typeName, null, ODataVersion.V3, out edmTypeKind);
		}

		/// <summary>
		/// Resolves the name of a primitive, complex, entity or collection type to the respective type. Uses the semantics used be readers.
		/// Thus it can be a bit looser.
		/// </summary>
		/// <param name="model">The model to use.</param>
		/// <param name="expectedType">The expected type for the type name being resolved, or null if none is available.</param>
		/// <param name="typeName">The name of the type to resolve.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <param name="typeKind">The type kind of the type, if it could be determined. This will be None if we couldn't tell. It might be filled
		/// even if the method returns null, for example for Collection types with item types which are not recognized.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the type specified by the <paramref name="typeName" />;
		/// or null if no such type could be found.</returns>
		// Token: 0x060013AD RID: 5037 RVA: 0x0004A230 File Offset: 0x00048430
		internal static IEdmType ResolveTypeNameForRead(IEdmModel model, IEdmType expectedType, string typeName, ODataReaderBehavior readerBehavior, ODataVersion version, out EdmTypeKind typeKind)
		{
			Func<IEdmType, string, IEdmType> func = ((readerBehavior == null) ? null : readerBehavior.TypeResolver);
			return MetadataUtils.ResolveTypeName(model, expectedType, typeName, func, version, out typeKind);
		}

		/// <summary>
		/// Resolves the name of a primitive, complex, entity or collection type to the respective type.
		/// </summary>
		/// <param name="model">The model to use.</param>
		/// <param name="expectedType">The expected type for the type name being resolved, or null if none is available.</param>
		/// <param name="typeName">The name of the type to resolve.</param>
		/// <param name="customTypeResolver">Custom type resolver to use, if null the model is used directly.</param>
		/// <param name="version">The version to use when resolving the type name.</param>
		/// <param name="typeKind">The type kind of the type, if it could be determined. This will be None if we couldn't tell. It might be filled
		/// even if the method returns null, for example for Collection types with item types which are not recognized.</param>
		/// <returns>The <see cref="T:Microsoft.Data.Edm.IEdmType" /> representing the type specified by the <paramref name="typeName" />;
		/// or null if no such type could be found.</returns>
		// Token: 0x060013AE RID: 5038 RVA: 0x0004A258 File Offset: 0x00048458
		internal static IEdmType ResolveTypeName(IEdmModel model, IEdmType expectedType, string typeName, Func<IEdmType, string, IEdmType> customTypeResolver, ODataVersion version, out EdmTypeKind typeKind)
		{
			IEdmType edmType = null;
			string text = ((version >= ODataVersion.V3) ? EdmLibraryExtensions.GetCollectionItemTypeName(typeName) : null);
			if (text == null)
			{
				if (customTypeResolver != null && model.IsUserModel())
				{
					edmType = customTypeResolver(expectedType, typeName);
					if (edmType == null)
					{
						throw new ODataException(Strings.MetadataUtils_ResolveTypeName(typeName));
					}
				}
				else
				{
					edmType = model.FindType(typeName);
				}
				if (version < ODataVersion.V3 && edmType != null && edmType.IsSpatial())
				{
					edmType = null;
				}
				typeKind = ((edmType == null) ? EdmTypeKind.None : edmType.TypeKind);
			}
			else
			{
				typeKind = EdmTypeKind.Collection;
				IEdmType edmType2 = null;
				if (customTypeResolver != null && expectedType != null && expectedType.TypeKind == EdmTypeKind.Collection)
				{
					edmType2 = ((IEdmCollectionType)expectedType).ElementType.Definition;
				}
				EdmTypeKind edmTypeKind;
				IEdmType edmType3 = MetadataUtils.ResolveTypeName(model, edmType2, text, customTypeResolver, version, out edmTypeKind);
				if (edmType3 != null)
				{
					edmType = EdmLibraryExtensions.GetCollectionType(edmType3);
				}
			}
			return edmType;
		}

		/// <summary>
		/// Calculates the operations that are always bindable to the given type.
		/// </summary>
		/// <param name="bindingType">The binding type in question.</param>
		/// <param name="model">The model to search for operations.</param>
		/// <param name="edmTypeResolver">The edm type resolver to get the parameter type.</param>
		/// <returns>An enumeration of operations that are always bindable to the given type.</returns>
		// Token: 0x060013AF RID: 5039 RVA: 0x0004A30C File Offset: 0x0004850C
		internal static IEdmFunctionImport[] CalculateAlwaysBindableOperationsForType(IEdmType bindingType, IEdmModel model, EdmTypeResolver edmTypeResolver)
		{
			List<IEdmFunctionImport> list = new List<IEdmFunctionImport>();
			foreach (IEdmEntityContainer edmEntityContainer in model.EntityContainers())
			{
				foreach (IEdmFunctionImport edmFunctionImport in edmEntityContainer.FunctionImports())
				{
					if (edmFunctionImport.IsBindable && model.IsAlwaysBindable(edmFunctionImport))
					{
						IEdmFunctionParameter edmFunctionParameter = edmFunctionImport.Parameters.FirstOrDefault<IEdmFunctionParameter>();
						if (edmFunctionParameter != null)
						{
							IEdmType definition = edmTypeResolver.GetParameterType(edmFunctionParameter).Definition;
							if (definition.IsAssignableFrom(bindingType))
							{
								list.Add(edmFunctionImport);
							}
						}
					}
				}
			}
			return list.ToArray();
		}

		/// <summary>
		/// Looks up the given term name in the given model, and returns the term's type if a matching term was found.
		/// </summary>
		/// <param name="qualifiedTermName">The name of the term to lookup, including the namespace.</param>
		/// <param name="model">The model to look in.</param>
		/// <returns>The type of the term in the model, or null if no matching term was found.</returns>
		// Token: 0x060013B0 RID: 5040 RVA: 0x0004A3DC File Offset: 0x000485DC
		internal static IEdmTypeReference LookupTypeOfValueTerm(string qualifiedTermName, IEdmModel model)
		{
			IEdmTypeReference edmTypeReference = null;
			IEdmValueTerm edmValueTerm = model.FindValueTerm(qualifiedTermName);
			if (edmValueTerm != null)
			{
				edmTypeReference = edmValueTerm.Type;
			}
			return edmTypeReference;
		}

		/// <summary>
		/// Gets the nullable type reference for a payload type; if the payload type is null, uses Edm.String.
		/// </summary>
		/// <param name="payloadType">The payload type to get the type reference for.</param>
		/// <returns>The nullable <see cref="T:Microsoft.Data.Edm.IEdmTypeReference" /> for the <paramref name="payloadType" />.</returns>
		// Token: 0x060013B1 RID: 5041 RVA: 0x0004A3FE File Offset: 0x000485FE
		internal static IEdmTypeReference GetNullablePayloadTypeReference(IEdmType payloadType)
		{
			if (payloadType != null)
			{
				return payloadType.ToTypeReference(true);
			}
			return null;
		}
	}
}
