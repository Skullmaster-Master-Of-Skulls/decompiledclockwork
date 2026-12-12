using System;
using System.Collections.Generic;
using System.Data.Services.Common;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Annotations;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.Edm.Library.Annotations;
using Microsoft.Data.Edm.Library.Values;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Extension methods to make it easier to work with EPM.
	/// </summary>
	// Token: 0x0200020F RID: 527
	internal static class EpmExtensionMethods
	{
		/// <summary>
		/// Ensures that an up-to-date EPM cache exists for the specified <paramref name="entityType" />. 
		/// If no cache exists, a new one will be created based on the public mappings (if any).
		/// If the public mappings have changed (and the cache is thus dirty), the method re-constructs the cache.
		/// If all public mappings have been removed, the method also removes the EPM cache.
		/// </summary>
		/// <param name="model">IEdmModel containing the annotations.</param>
		/// <param name="entityType">IEdmEntityType instance for which to ensure the EPM cache.</param>
		/// <param name="maxMappingCount">The maximum allowed number of entity property mappings 
		/// for a given entity type (on the type itself and all its base types).</param>
		/// <returns>An instance of <see cref="T:Microsoft.Data.OData.Metadata.ODataEntityPropertyMappingCache" />, if there are any EPM mappings for the given entity type, otherwise returns null.</returns>
		// Token: 0x06001026 RID: 4134 RVA: 0x0003B080 File Offset: 0x00039280
		internal static ODataEntityPropertyMappingCache EnsureEpmCache(this IEdmModel model, IEdmEntityType entityType, int maxMappingCount)
		{
			bool flag;
			return EpmExtensionMethods.EnsureEpmCacheInternal(model, entityType, maxMappingCount, out flag);
		}

		/// <summary>
		/// Determines if the <paramref name="entityType" /> has any EPM defined on it (or its base types).
		/// </summary>
		/// <param name="model">The model containing the annotations.</param>
		/// <param name="entityType">The entity type to test for presence of EPM.</param>
		/// <returns>true if the <paramref name="entityType" /> has EPM; false otherwise.</returns>
		// Token: 0x06001027 RID: 4135 RVA: 0x0003B098 File Offset: 0x00039298
		internal static bool HasEntityPropertyMappings(this IEdmModel model, IEdmEntityType entityType)
		{
			for (IEdmEntityType edmEntityType = entityType; edmEntityType != null; edmEntityType = edmEntityType.BaseEntityType())
			{
				if (model.GetEntityPropertyMappings(edmEntityType) != null)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Returns the EPM information for an entity type.
		/// </summary>
		/// <param name="model">The model containing the annotations.</param>
		/// <param name="entityType">The entity type to get the EPM information for.</param>
		/// <returns>Returns the EPM information for an entity type. If there's no such information, this returns null.</returns>
		// Token: 0x06001028 RID: 4136 RVA: 0x0003B0BF File Offset: 0x000392BF
		internal static ODataEntityPropertyMappingCollection GetEntityPropertyMappings(this IEdmModel model, IEdmEntityType entityType)
		{
			return model.GetAnnotationValue<ODataEntityPropertyMappingCollection>(entityType);
		}

		/// <summary>
		/// Returns the cached EPM information for an entity type.
		/// </summary>
		/// <param name="model">The model containing the annotations.</param>
		/// <param name="entityType">The entity type to get the cached EPM information for.</param>
		/// <returns>Returns the cached EPM information for an entity type. If there's no cached information, this returns null.</returns>
		// Token: 0x06001029 RID: 4137 RVA: 0x0003B0C8 File Offset: 0x000392C8
		internal static ODataEntityPropertyMappingCache GetEpmCache(this IEdmModel model, IEdmEntityType entityType)
		{
			return model.GetAnnotationValue<ODataEntityPropertyMappingCache>(entityType);
		}

		/// <summary>
		/// Gets all the annotations bindings in order to remove all EPM related annotations from a given <see cref="T:Microsoft.Data.Edm.IEdmElement" />.
		/// </summary>
		/// <param name="model">The model containing the annotations.</param>
		/// <param name="annotatable">The annotatable to get the EPM annotations for.</param>
		/// <returns>A dictionary of local annotation name to annotation binding mappings for all serializable EPM annotations on <paramref name="annotatable" />.</returns>
		// Token: 0x0600102A RID: 4138 RVA: 0x0003B0D4 File Offset: 0x000392D4
		internal static Dictionary<string, IEdmDirectValueAnnotationBinding> GetAnnotationBindingsToRemoveSerializableEpmAnnotations(this IEdmModel model, IEdmElement annotatable)
		{
			Dictionary<string, IEdmDirectValueAnnotationBinding> dictionary = new Dictionary<string, IEdmDirectValueAnnotationBinding>(StringComparer.Ordinal);
			IEnumerable<IEdmDirectValueAnnotation> odataAnnotations = model.GetODataAnnotations(annotatable);
			if (odataAnnotations != null)
			{
				foreach (IEdmDirectValueAnnotation edmDirectValueAnnotation in odataAnnotations)
				{
					if (edmDirectValueAnnotation.IsEpmAnnotation())
					{
						dictionary.Add(edmDirectValueAnnotation.Name, new EdmDirectValueAnnotationBinding(annotatable, edmDirectValueAnnotation.NamespaceUri, edmDirectValueAnnotation.Name, null));
					}
				}
			}
			return dictionary;
		}

		/// <summary>
		/// Removes the in-memory EPM annotations from an entity type; potentially also drops an existing EPM cache.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to remove the EPM annotation from.</param>
		// Token: 0x0600102B RID: 4139 RVA: 0x0003B154 File Offset: 0x00039354
		internal static void ClearInMemoryEpmAnnotations(this IEdmModel model, IEdmElement annotatable)
		{
			model.SetAnnotationValues(new IEdmDirectValueAnnotationBinding[]
			{
				new EdmTypedDirectValueAnnotationBinding<ODataEntityPropertyMappingCollection>(annotatable, null),
				new EdmTypedDirectValueAnnotationBinding<ODataEntityPropertyMappingCache>(annotatable, null)
			});
		}

		/// <summary>
		/// Saves the EPM annotations on the given <paramref name="property" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> to save the EPM annotations for.</param>
		/// <param name="epmCache">The EPM cache for the owning entity type.</param>
		// Token: 0x0600102C RID: 4140 RVA: 0x0003B1F8 File Offset: 0x000393F8
		internal static void SaveEpmAnnotationsForProperty(this IEdmModel model, IEdmProperty property, ODataEntityPropertyMappingCache epmCache)
		{
			string propertyName = property.Name;
			IEnumerable<EntityPropertyMappingAttribute> enumerable = epmCache.MappingsForDeclaredProperties.Where<EntityPropertyMappingAttribute>((EntityPropertyMappingAttribute m) => m.SourcePath.StartsWith(propertyName, StringComparison.Ordinal) && (m.SourcePath.Length == propertyName.Length || m.SourcePath[propertyName.Length] == '/'));
			bool flag;
			bool flag2;
			if (property.Type.IsODataPrimitiveTypeKind())
			{
				flag = true;
				flag2 = false;
			}
			else
			{
				flag2 = true;
				flag = enumerable.Any<EntityPropertyMappingAttribute>((EntityPropertyMappingAttribute m) => m.SourcePath == propertyName);
			}
			model.SaveEpmAnnotations(property, enumerable, flag, flag2);
		}

		/// <summary>
		/// Saves the EPM annotations on the given <paramref name="annotatable" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to save the EPM annotations on.</param>
		/// <param name="mappings">All the EPM annotations to be saved.</param>
		/// <param name="skipSourcePath">true if the source path should be saved explicitly; otherwise false.</param>
		/// <param name="removePrefix">true if the prefix of the source path should be removed; otherwise false.</param>
		// Token: 0x0600102D RID: 4141 RVA: 0x0003B26C File Offset: 0x0003946C
		internal static void SaveEpmAnnotations(this IEdmModel model, IEdmElement annotatable, IEnumerable<EntityPropertyMappingAttribute> mappings, bool skipSourcePath, bool removePrefix)
		{
			EpmAttributeNameBuilder epmAttributeNameBuilder = new EpmAttributeNameBuilder();
			Dictionary<string, IEdmDirectValueAnnotationBinding> annotationBindingsToRemoveSerializableEpmAnnotations = model.GetAnnotationBindingsToRemoveSerializableEpmAnnotations(annotatable);
			foreach (EntityPropertyMappingAttribute entityPropertyMappingAttribute in mappings)
			{
				string text;
				if (entityPropertyMappingAttribute.TargetSyndicationItem == SyndicationItemProperty.CustomProperty)
				{
					text = epmAttributeNameBuilder.EpmTargetPath;
					annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, entityPropertyMappingAttribute.TargetPath);
					text = epmAttributeNameBuilder.EpmNsUri;
					annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, entityPropertyMappingAttribute.TargetNamespaceUri);
					string targetNamespacePrefix = entityPropertyMappingAttribute.TargetNamespacePrefix;
					if (!string.IsNullOrEmpty(targetNamespacePrefix))
					{
						text = epmAttributeNameBuilder.EpmNsPrefix;
						annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, targetNamespacePrefix);
					}
				}
				else
				{
					text = epmAttributeNameBuilder.EpmTargetPath;
					annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, entityPropertyMappingAttribute.TargetSyndicationItem.ToAttributeValue());
					text = epmAttributeNameBuilder.EpmContentKind;
					annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, entityPropertyMappingAttribute.TargetTextContentKind.ToAttributeValue());
				}
				if (!skipSourcePath)
				{
					string text2 = entityPropertyMappingAttribute.SourcePath;
					if (removePrefix)
					{
						text2 = text2.Substring(text2.IndexOf('/') + 1);
					}
					text = epmAttributeNameBuilder.EpmSourcePath;
					annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, text2);
				}
				string text3 = (entityPropertyMappingAttribute.KeepInContent ? "true" : "false");
				text = epmAttributeNameBuilder.EpmKeepInContent;
				annotationBindingsToRemoveSerializableEpmAnnotations[text] = EpmExtensionMethods.GetODataAnnotationBinding(annotatable, text, text3);
				epmAttributeNameBuilder.MoveNext();
			}
			model.SetAnnotationValues(annotationBindingsToRemoveSerializableEpmAnnotations.Values);
		}

		/// <summary>
		/// Returns the cached keep-in-content annotation for the primitive properties of a complex type.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="complexType">The complex type to get the cached keep-in-content annotation for.</param>
		/// <returns>Returns the keep-in-content annotation for a type. If there's no such annotation this returns null.</returns>
		// Token: 0x0600102E RID: 4142 RVA: 0x0003B3F4 File Offset: 0x000395F4
		internal static CachedPrimitiveKeepInContentAnnotation EpmCachedKeepPrimitiveInContent(this IEdmModel model, IEdmComplexType complexType)
		{
			return model.GetAnnotationValue<CachedPrimitiveKeepInContentAnnotation>(complexType);
		}

		/// <summary>
		/// Maps the enumeration of allowed <see cref="T:System.Data.Services.Common.SyndicationItemProperty" /> values to their string representations.
		/// </summary>
		/// <param name="targetSyndicationItem">Value of the <see cref="T:System.Data.Services.Common.SyndicationItemProperty" /> given in 
		/// the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> contstructor.</param>
		/// <returns>String representing the xml element path in the syndication property.</returns>
		// Token: 0x0600102F RID: 4143 RVA: 0x0003B400 File Offset: 0x00039600
		internal static string ToTargetPath(this SyndicationItemProperty targetSyndicationItem)
		{
			switch (targetSyndicationItem)
			{
			case SyndicationItemProperty.AuthorEmail:
				return "author/email";
			case SyndicationItemProperty.AuthorName:
				return "author/name";
			case SyndicationItemProperty.AuthorUri:
				return "author/uri";
			case SyndicationItemProperty.ContributorEmail:
				return "contributor/email";
			case SyndicationItemProperty.ContributorName:
				return "contributor/name";
			case SyndicationItemProperty.ContributorUri:
				return "contributor/uri";
			case SyndicationItemProperty.Updated:
				return "updated";
			case SyndicationItemProperty.Published:
				return "published";
			case SyndicationItemProperty.Rights:
				return "rights";
			case SyndicationItemProperty.Summary:
				return "summary";
			case SyndicationItemProperty.Title:
				return "title";
			default:
				throw new ArgumentException(Strings.EntityPropertyMapping_EpmAttribute("targetSyndicationItem"));
			}
		}

		/// <summary>
		/// Loads the serializable EPM annotations on the given <paramref name="entityType" /> into their in-memory representation.
		/// </summary>
		/// <param name="model">The model the entity type belongs to.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to load the EPM annotations for.</param>
		// Token: 0x06001030 RID: 4144 RVA: 0x0003B498 File Offset: 0x00039698
		private static void LoadEpmAnnotations(IEdmModel model, IEdmEntityType entityType)
		{
			string text = entityType.ODataFullName();
			ODataEntityPropertyMappingCollection odataEntityPropertyMappingCollection = new ODataEntityPropertyMappingCollection();
			model.LoadEpmAnnotations(entityType, odataEntityPropertyMappingCollection, text, null);
			IEnumerable<IEdmProperty> declaredProperties = entityType.DeclaredProperties;
			if (declaredProperties != null)
			{
				foreach (IEdmProperty edmProperty in declaredProperties)
				{
					model.LoadEpmAnnotations(edmProperty, odataEntityPropertyMappingCollection, text, edmProperty);
				}
			}
			model.SetAnnotationValue(entityType, odataEntityPropertyMappingCollection);
		}

		/// <summary>
		/// Loads the serializable EPM annotations on the given <paramref name="annotatable" /> into their in-memory representation.
		/// </summary>
		/// <param name="model">The model the annotatable belongs to.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to load the EPM annotations for.</param>
		/// <param name="mappings">The collection of EPM annotations to add newly loaded annotations to.</param>
		/// <param name="typeName">The name of the type for which to load the annotations or that declares the <paramref name="property" />. Only used in error messages.</param>
		/// <param name="property">The property to parse the EPM annotations for.</param>
		// Token: 0x06001031 RID: 4145 RVA: 0x0003B514 File Offset: 0x00039714
		private static void LoadEpmAnnotations(this IEdmModel model, IEdmElement annotatable, ODataEntityPropertyMappingCollection mappings, string typeName, IEdmProperty property)
		{
			IEnumerable<EpmExtensionMethods.EpmAnnotationValues> enumerable = model.ParseSerializableEpmAnnotations(annotatable, typeName, property);
			if (enumerable != null)
			{
				foreach (EpmExtensionMethods.EpmAnnotationValues epmAnnotationValues in enumerable)
				{
					EntityPropertyMappingAttribute entityPropertyMappingAttribute = EpmExtensionMethods.ValidateAnnotationValues(epmAnnotationValues, typeName, property);
					mappings.Add(entityPropertyMappingAttribute);
				}
			}
		}

		/// <summary>
		/// Given a <paramref name="targetPath" /> gets the corresponding syndication property.
		/// </summary>
		/// <param name="targetPath">Target path in the form of a syndication property name.</param>
		/// <returns>
		/// Enumeration value of a <see cref="T:System.Data.Services.Common.SyndicationItemProperty" /> or SyndicationItemProperty.CustomProperty 
		/// if the <paramref name="targetPath" /> does not map to any syndication property name.
		/// </returns>
		// Token: 0x06001032 RID: 4146 RVA: 0x0003B574 File Offset: 0x00039774
		private static SyndicationItemProperty MapTargetPathToSyndicationProperty(string targetPath)
		{
			SyndicationItemProperty syndicationItemProperty;
			if (!EpmExtensionMethods.TargetPathToSyndicationItemMap.TryGetValue(targetPath, out syndicationItemProperty))
			{
				return SyndicationItemProperty.CustomProperty;
			}
			return syndicationItemProperty;
		}

		/// <summary>
		/// Translates a content kind enumeration value to the corresponding string attribute value for serialization to CSDL.
		/// </summary>
		/// <param name="contentKind">The content kind to translate.</param>
		/// <returns>A string corresponding to the <paramref name="contentKind" /> value.</returns>
		// Token: 0x06001033 RID: 4147 RVA: 0x0003B594 File Offset: 0x00039794
		private static string ToAttributeValue(this SyndicationTextContentKind contentKind)
		{
			switch (contentKind)
			{
			case SyndicationTextContentKind.Html:
				return "html";
			case SyndicationTextContentKind.Xhtml:
				return "xhtml";
			default:
				return "text";
			}
		}

		/// <summary>
		/// Translates a syndication item property enumeration value to the corresponding string attribute value for serialization to CSDL.
		/// </summary>
		/// <param name="syndicationItemProperty">The syndication item property to translate.</param>
		/// <returns>A string corresponding to the <paramref name="syndicationItemProperty" /> value.</returns>
		// Token: 0x06001034 RID: 4148 RVA: 0x0003B5C8 File Offset: 0x000397C8
		private static string ToAttributeValue(this SyndicationItemProperty syndicationItemProperty)
		{
			switch (syndicationItemProperty)
			{
			case SyndicationItemProperty.AuthorEmail:
				return "SyndicationAuthorEmail";
			case SyndicationItemProperty.AuthorName:
				return "SyndicationAuthorName";
			case SyndicationItemProperty.AuthorUri:
				return "SyndicationAuthorUri";
			case SyndicationItemProperty.ContributorEmail:
				return "SyndicationContributorEmail";
			case SyndicationItemProperty.ContributorName:
				return "SyndicationContributorName";
			case SyndicationItemProperty.ContributorUri:
				return "SyndicationContributorUri";
			case SyndicationItemProperty.Updated:
				return "SyndicationUpdated";
			case SyndicationItemProperty.Published:
				return "SyndicationPublished";
			case SyndicationItemProperty.Rights:
				return "SyndicationRights";
			case SyndicationItemProperty.Summary:
				return "SyndicationSummary";
			case SyndicationItemProperty.Title:
				return "SyndicationTitle";
			}
			throw new ODataException(Strings.General_InternalError(InternalErrorCodes.EpmExtensionMethods_ToAttributeValue_SyndicationItemProperty));
		}

		/// <summary>
		/// Maps the <paramref name="contentKind" /> string to an enumeration value of the <see cref="T:System.Data.Services.Common.SyndicationTextContentKind" /> enumeration.
		/// </summary>
		/// <param name="contentKind">The content kind string to map.</param>
		/// <param name="attributeSuffix">The suffix of the attribute name currently being parsed or validated.Only used in error messages.</param>
		/// <param name="typeName">The name of the type for which to load the annotations or that declares the <paramref name="propertyName" />. Only used in error messages.</param>
		/// <param name="propertyName">The name of the property to parse the EPM annotations for. Only used in error messages.</param>
		/// <returns>An <see cref="T:System.Data.Services.Common.SyndicationTextContentKind" /> value if the <paramref name="contentKind" /> could be successfully mapped; otherwise throws.</returns>
		// Token: 0x06001035 RID: 4149 RVA: 0x0003B664 File Offset: 0x00039864
		private static SyndicationTextContentKind MapContentKindToSyndicationTextContentKind(string contentKind, string attributeSuffix, string typeName, string propertyName)
		{
			if (contentKind != null)
			{
				if (contentKind == "text")
				{
					return SyndicationTextContentKind.Plaintext;
				}
				if (contentKind == "html")
				{
					return SyndicationTextContentKind.Html;
				}
				if (contentKind == "xhtml")
				{
					return SyndicationTextContentKind.Xhtml;
				}
			}
			string text = ((propertyName == null) ? Strings.EpmExtensionMethods_InvalidTargetTextContentKindOnType("FC_ContentKind" + attributeSuffix, typeName) : Strings.EpmExtensionMethods_InvalidTargetTextContentKindOnProperty("FC_ContentKind" + attributeSuffix, propertyName, typeName));
			throw new ODataException(text);
		}

		/// <summary>
		/// Parses the serializable EPM annotations of the <paramref name="annotatable" />, groups them by suffix
		/// and translates them into a set of structs.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to parse the EPM annotations for.</param>
		/// <param name="typeName">The name of the type for which the annotations are parsed or that declares the <paramref name="property" />. Only used in error messages.</param>
		/// <param name="property">The property to parse the EPM annotations for.</param>
		/// <returns>An enumerable of <see cref="T:Microsoft.Data.OData.Metadata.EpmExtensionMethods.EpmAnnotationValues" /> that represents all the parsed annotations grouped by their suffix.</returns>
		// Token: 0x06001036 RID: 4150 RVA: 0x0003B6D4 File Offset: 0x000398D4
		private static IEnumerable<EpmExtensionMethods.EpmAnnotationValues> ParseSerializableEpmAnnotations(this IEdmModel model, IEdmElement annotatable, string typeName, IEdmProperty property)
		{
			Dictionary<string, EpmExtensionMethods.EpmAnnotationValues> dictionary = null;
			IEnumerable<IEdmDirectValueAnnotation> odataAnnotations = model.GetODataAnnotations(annotatable);
			if (odataAnnotations != null)
			{
				foreach (IEdmDirectValueAnnotation edmDirectValueAnnotation in odataAnnotations)
				{
					string text;
					string text2;
					if (edmDirectValueAnnotation.IsEpmAnnotation(out text, out text2))
					{
						string text3 = EpmExtensionMethods.ConvertEdmAnnotationValue(edmDirectValueAnnotation);
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, EpmExtensionMethods.EpmAnnotationValues>(StringComparer.Ordinal);
						}
						EpmExtensionMethods.EpmAnnotationValues epmAnnotationValues;
						if (!dictionary.TryGetValue(text2, out epmAnnotationValues))
						{
							epmAnnotationValues = new EpmExtensionMethods.EpmAnnotationValues
							{
								AttributeSuffix = text2
							};
							dictionary[text2] = epmAnnotationValues;
						}
						if (EpmExtensionMethods.NamesMatchByReference("FC_TargetPath", text))
						{
							epmAnnotationValues.TargetPath = text3;
						}
						else if (EpmExtensionMethods.NamesMatchByReference("FC_SourcePath", text))
						{
							epmAnnotationValues.SourcePath = text3;
						}
						else if (EpmExtensionMethods.NamesMatchByReference("FC_KeepInContent", text))
						{
							epmAnnotationValues.KeepInContent = text3;
						}
						else if (EpmExtensionMethods.NamesMatchByReference("FC_ContentKind", text))
						{
							epmAnnotationValues.ContentKind = text3;
						}
						else if (EpmExtensionMethods.NamesMatchByReference("FC_NsUri", text))
						{
							epmAnnotationValues.NamespaceUri = text3;
						}
						else
						{
							if (!EpmExtensionMethods.NamesMatchByReference("FC_NsPrefix", text))
							{
								throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataUtils_ParseSerializableEpmAnnotations_UnreachableCodePath));
							}
							epmAnnotationValues.NamespacePrefix = text3;
						}
					}
				}
				if (dictionary != null)
				{
					foreach (EpmExtensionMethods.EpmAnnotationValues epmAnnotationValues2 in dictionary.Values)
					{
						string sourcePath = epmAnnotationValues2.SourcePath;
						if (sourcePath == null)
						{
							if (property == null)
							{
								string text4 = "FC_SourcePath" + epmAnnotationValues2.AttributeSuffix;
								throw new ODataException(Strings.EpmExtensionMethods_MissingAttributeOnType(text4, typeName));
							}
							epmAnnotationValues2.SourcePath = property.Name;
						}
						else if (property != null && !property.Type.IsODataPrimitiveTypeKind())
						{
							epmAnnotationValues2.SourcePath = property.Name + "/" + sourcePath;
						}
					}
				}
			}
			if (dictionary != null)
			{
				return dictionary.Values;
			}
			return null;
		}

		/// <summary>
		/// Validates the annotation values parsed for an EPM mapping.
		/// </summary>
		/// <param name="annotationValues">The <see cref="T:Microsoft.Data.OData.Metadata.EpmExtensionMethods.EpmAnnotationValues" /> to validate.</param>
		/// <param name="typeName">The name of the type for which the annotations are validated or that declares the <paramref name="property" />. Only used in error messages.</param>
		/// <param name="property">The property for which the annotations are validated; null if the annotations are for a type.</param>
		/// <returns>An <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> instance that represents the mapping created from the <paramref name="annotationValues" />.</returns>
		// Token: 0x06001037 RID: 4151 RVA: 0x0003B8F8 File Offset: 0x00039AF8
		private static EntityPropertyMappingAttribute ValidateAnnotationValues(EpmExtensionMethods.EpmAnnotationValues annotationValues, string typeName, IEdmProperty property)
		{
			if (annotationValues.TargetPath == null)
			{
				string text = "FC_TargetPath" + annotationValues.AttributeSuffix;
				string text2 = ((property == null) ? Strings.EpmExtensionMethods_MissingAttributeOnType(text, typeName) : Strings.EpmExtensionMethods_MissingAttributeOnProperty(text, property.Name, typeName));
				throw new ODataException(text2);
			}
			bool flag = true;
			if (annotationValues.KeepInContent != null && !bool.TryParse(annotationValues.KeepInContent, out flag))
			{
				string text3 = "FC_KeepInContent" + annotationValues.AttributeSuffix;
				throw new InvalidOperationException((property == null) ? Strings.EpmExtensionMethods_InvalidKeepInContentOnType(text3, typeName) : Strings.EpmExtensionMethods_InvalidKeepInContentOnProperty(text3, property.Name, typeName));
			}
			SyndicationItemProperty syndicationItemProperty = EpmExtensionMethods.MapTargetPathToSyndicationProperty(annotationValues.TargetPath);
			EntityPropertyMappingAttribute entityPropertyMappingAttribute;
			if (syndicationItemProperty == SyndicationItemProperty.CustomProperty)
			{
				if (annotationValues.ContentKind != null)
				{
					string text4 = "FC_ContentKind" + annotationValues.AttributeSuffix;
					string text5 = ((property == null) ? Strings.EpmExtensionMethods_AttributeNotAllowedForCustomMappingOnType(text4, typeName) : Strings.EpmExtensionMethods_AttributeNotAllowedForCustomMappingOnProperty(text4, property.Name, typeName));
					throw new ODataException(text5);
				}
				entityPropertyMappingAttribute = new EntityPropertyMappingAttribute(annotationValues.SourcePath, annotationValues.TargetPath, annotationValues.NamespacePrefix, annotationValues.NamespaceUri, flag);
			}
			else
			{
				if (annotationValues.NamespaceUri != null)
				{
					string text6 = "FC_NsUri" + annotationValues.AttributeSuffix;
					string text7 = ((property == null) ? Strings.EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnType(text6, typeName) : Strings.EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnProperty(text6, property.Name, typeName));
					throw new ODataException(text7);
				}
				if (annotationValues.NamespacePrefix != null)
				{
					string text8 = "FC_NsPrefix" + annotationValues.AttributeSuffix;
					string text9 = ((property == null) ? Strings.EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnType(text8, typeName) : Strings.EpmExtensionMethods_AttributeNotAllowedForAtomPubMappingOnProperty(text8, property.Name, typeName));
					throw new ODataException(text9);
				}
				SyndicationTextContentKind syndicationTextContentKind = SyndicationTextContentKind.Plaintext;
				if (annotationValues.ContentKind != null)
				{
					syndicationTextContentKind = EpmExtensionMethods.MapContentKindToSyndicationTextContentKind(annotationValues.ContentKind, annotationValues.AttributeSuffix, typeName, (property == null) ? null : property.Name);
				}
				entityPropertyMappingAttribute = new EntityPropertyMappingAttribute(annotationValues.SourcePath, syndicationItemProperty, syndicationTextContentKind, flag);
			}
			return entityPropertyMappingAttribute;
		}

		/// <summary>
		/// Removes an existing EPM cache annotation.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to remove the EPM cache from.</param>
		// Token: 0x06001038 RID: 4152 RVA: 0x0003BABA File Offset: 0x00039CBA
		private static void RemoveEpmCache(this IEdmModel model, IEdmEntityType entityType)
		{
			model.SetAnnotationValue(entityType, null);
		}

		/// <summary>
		/// Checks whether a given OData annotation is an EPM related annotation.
		/// </summary>
		/// <param name="annotation">The <see cref="T:Microsoft.Data.Edm.Annotations.IEdmDirectValueAnnotation" /> instance to check.</param>
		/// <returns>true if the annotation is EPM related; otherwise false.</returns>
		// Token: 0x06001039 RID: 4153 RVA: 0x0003BAC4 File Offset: 0x00039CC4
		private static bool IsEpmAnnotation(this IEdmDirectValueAnnotation annotation)
		{
			string text;
			string text2;
			return annotation.IsEpmAnnotation(out text, out text2);
		}

		/// <summary>
		/// Checks whether a given serializable annotation represents part of an EPM mapping.
		/// </summary>
		/// <param name="annotation">The annotation to check.</param>
		/// <param name="baseName">The base name of the EPM annotation.</param>
		/// <param name="suffix">The suffix of the EPM annotation or null if not an EPM annotation.</param>
		/// <returns>true if the <paramref name="annotation" /> is an EPM annotation; otherwise false.</returns>
		// Token: 0x0600103A RID: 4154 RVA: 0x0003BADC File Offset: 0x00039CDC
		private static bool IsEpmAnnotation(this IEdmDirectValueAnnotation annotation, out string baseName, out string suffix)
		{
			string name = annotation.Name;
			for (int i = 0; i < EpmExtensionMethods.EpmAnnotationBaseNames.Length; i++)
			{
				string text = EpmExtensionMethods.EpmAnnotationBaseNames[i];
				if (name.StartsWith(text, StringComparison.Ordinal))
				{
					baseName = text;
					suffix = name.Substring(text.Length);
					return true;
				}
			}
			baseName = null;
			suffix = null;
			return false;
		}

		/// <summary>
		/// Converts the value of the <paramref name="annotation" /> to a string.
		/// </summary>
		/// <param name="annotation">The <see cref="T:Microsoft.Data.Edm.Annotations.IEdmDirectValueAnnotation" /> to convert.</param>
		/// <returns>The string representation of the converted annotation value.</returns>
		// Token: 0x0600103B RID: 4155 RVA: 0x0003BB30 File Offset: 0x00039D30
		private static string ConvertEdmAnnotationValue(IEdmDirectValueAnnotation annotation)
		{
			object value = annotation.Value;
			if (value == null)
			{
				return null;
			}
			IEdmStringValue edmStringValue = value as IEdmStringValue;
			if (edmStringValue != null)
			{
				return edmStringValue.Value;
			}
			throw new ODataException(Strings.EpmExtensionMethods_CannotConvertEdmAnnotationValue(annotation.NamespaceUri, annotation.Name, annotation.GetType().FullName));
		}

		/// <summary>
		/// Checks that two strings are the same references (and asserts that if they are not they also
		/// don't have the same value).
		/// </summary>
		/// <param name="first">The first string to compare.</param>
		/// <param name="second">The second string to compare.</param>
		/// <returns>true if the <paramref name="first" /> and <paramref name="second" /> are the same reference; otherwise false;</returns>
		// Token: 0x0600103C RID: 4156 RVA: 0x0003BB7B File Offset: 0x00039D7B
		private static bool NamesMatchByReference(string first, string second)
		{
			return object.ReferenceEquals(first, second);
		}

		/// <summary>
		/// Checks whether the <paramref name="entityType" /> has EPM defined for it (either directly
		/// on the type or on one of the base types).
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to check.</param>
		/// <returns>true if the <paramref name="entityType" /> has EPM defined; otherwise false.</returns>
		// Token: 0x0600103D RID: 4157 RVA: 0x0003BB84 File Offset: 0x00039D84
		private static bool HasOwnOrInheritedEpm(this IEdmModel model, IEdmEntityType entityType)
		{
			if (entityType == null)
			{
				return false;
			}
			if (model.GetAnnotationValue<ODataEntityPropertyMappingCollection>(entityType) != null)
			{
				return true;
			}
			EpmExtensionMethods.LoadEpmAnnotations(model, entityType);
			return model.GetAnnotationValue<ODataEntityPropertyMappingCollection>(entityType) != null || model.HasOwnOrInheritedEpm(entityType.BaseEntityType());
		}

		/// <summary>
		/// Gets the annotation binding with the OData metadata namespace and the specified <paramref name="localName" /> for the <paramref name="annotatable" />.
		/// </summary>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to set the annotation on.</param>
		/// <param name="localName">The local name of the annotation to set.</param>
		/// <param name="value">The value of the annotation to set.</param>
		/// <returns>An <see cref="T:Microsoft.Data.Edm.Annotations.IEdmDirectValueAnnotationBinding" /> instance that represnets the annotation with the specified name and value.</returns>
		// Token: 0x0600103E RID: 4158 RVA: 0x0003BBB4 File Offset: 0x00039DB4
		private static IEdmDirectValueAnnotationBinding GetODataAnnotationBinding(IEdmElement annotatable, string localName, string value)
		{
			IEdmStringValue edmStringValue = null;
			if (value != null)
			{
				IEdmStringTypeReference @string = EdmCoreModel.Instance.GetString(true);
				edmStringValue = new EdmStringConstant(@string, value);
			}
			return new EdmDirectValueAnnotationBinding(annotatable, "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", localName, edmStringValue);
		}

		/// <summary>
		/// Ensures that an up-to-date EPM cache exists for the specified <paramref name="entityType" />. 
		/// If no cache exists, a new one will be created based on the public mappings (if any).
		/// If the public mappings have changed (and the cache is thus dirty), the method re-constructs the cache.
		/// If all public mappings have been removed, the method also removes the EPM cache.
		/// </summary>
		/// <param name="model">IEdmModel instance containing the annotations.</param>
		/// <param name="entityType">IEdmEntityType instance for which to ensure the EPM cache.</param>
		/// <param name="maxMappingCount">The maximum allowed number of entity property mappings 
		/// for a given entity type (on the type itself and all its base types).</param>
		/// <param name="cacheModified">true if the cache was modified; otherwise false.</param>
		/// <returns>An instance of <see cref="T:Microsoft.Data.OData.Metadata.ODataEntityPropertyMappingCache" />, if there are any EPM mappings for the given entity type, otherwise returns null.</returns>
		// Token: 0x0600103F RID: 4159 RVA: 0x0003BBE8 File Offset: 0x00039DE8
		private static ODataEntityPropertyMappingCache EnsureEpmCacheInternal(IEdmModel model, IEdmEntityType entityType, int maxMappingCount, out bool cacheModified)
		{
			cacheModified = false;
			if (entityType == null)
			{
				return null;
			}
			IEdmEntityType edmEntityType = entityType.BaseEntityType();
			ODataEntityPropertyMappingCache odataEntityPropertyMappingCache = null;
			if (edmEntityType != null)
			{
				odataEntityPropertyMappingCache = EpmExtensionMethods.EnsureEpmCacheInternal(model, edmEntityType, maxMappingCount, out cacheModified);
			}
			ODataEntityPropertyMappingCache odataEntityPropertyMappingCache2 = model.GetEpmCache(entityType);
			if (model.HasOwnOrInheritedEpm(entityType))
			{
				ODataEntityPropertyMappingCollection entityPropertyMappings = model.GetEntityPropertyMappings(entityType);
				bool flag = odataEntityPropertyMappingCache2 == null || cacheModified || odataEntityPropertyMappingCache2.IsDirty(entityPropertyMappings);
				if (!flag)
				{
					return odataEntityPropertyMappingCache2;
				}
				cacheModified = true;
				int num = ValidationUtils.ValidateTotalEntityPropertyMappingCount(odataEntityPropertyMappingCache, entityPropertyMappings, maxMappingCount);
				odataEntityPropertyMappingCache2 = new ODataEntityPropertyMappingCache(entityPropertyMappings, model, num);
				try
				{
					odataEntityPropertyMappingCache2.BuildEpmForType(entityType, entityType);
					odataEntityPropertyMappingCache2.EpmSourceTree.Validate(entityType);
					model.SetAnnotationValue(entityType, odataEntityPropertyMappingCache2);
					return odataEntityPropertyMappingCache2;
				}
				catch
				{
					model.RemoveEpmCache(entityType);
					throw;
				}
			}
			if (odataEntityPropertyMappingCache2 != null)
			{
				cacheModified = true;
				model.RemoveEpmCache(entityType);
			}
			return odataEntityPropertyMappingCache2;
		}

		/// <summary>
		/// All supported base names for serializable EPM annotations.
		/// </summary>
		// Token: 0x040005EE RID: 1518
		private static readonly string[] EpmAnnotationBaseNames = new string[] { "FC_TargetPath", "FC_SourcePath", "FC_KeepInContent", "FC_ContentKind", "FC_NsUri", "FC_NsPrefix" };

		/// <summary>
		/// FC_TargetPath to <see cref="T:System.Data.Services.Common.SyndicationItemProperty" /> enum mapping.
		/// </summary>
		// Token: 0x040005EF RID: 1519
		private static readonly Dictionary<string, SyndicationItemProperty> TargetPathToSyndicationItemMap = new Dictionary<string, SyndicationItemProperty>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"SyndicationAuthorEmail",
				SyndicationItemProperty.AuthorEmail
			},
			{
				"SyndicationAuthorName",
				SyndicationItemProperty.AuthorName
			},
			{
				"SyndicationAuthorUri",
				SyndicationItemProperty.AuthorUri
			},
			{
				"SyndicationContributorEmail",
				SyndicationItemProperty.ContributorEmail
			},
			{
				"SyndicationContributorName",
				SyndicationItemProperty.ContributorName
			},
			{
				"SyndicationContributorUri",
				SyndicationItemProperty.ContributorUri
			},
			{
				"SyndicationUpdated",
				SyndicationItemProperty.Updated
			},
			{
				"SyndicationPublished",
				SyndicationItemProperty.Published
			},
			{
				"SyndicationRights",
				SyndicationItemProperty.Rights
			},
			{
				"SyndicationSummary",
				SyndicationItemProperty.Summary
			},
			{
				"SyndicationTitle",
				SyndicationItemProperty.Title
			}
		};

		/// <summary>
		/// Private struct to store the values of the serializable EPM annotations during loading.
		/// </summary>
		// Token: 0x02000210 RID: 528
		private sealed class EpmAnnotationValues
		{
			/// <summary>The string value of the FC_SourcePath attribute (or null if not present).</summary>
			// Token: 0x17000365 RID: 869
			// (get) Token: 0x06001041 RID: 4161 RVA: 0x0003BD82 File Offset: 0x00039F82
			// (set) Token: 0x06001042 RID: 4162 RVA: 0x0003BD8A File Offset: 0x00039F8A
			internal string SourcePath { get; set; }

			/// <summary>The string value of the FC_TargetPath attribute (or null if not present).</summary>
			// Token: 0x17000366 RID: 870
			// (get) Token: 0x06001043 RID: 4163 RVA: 0x0003BD93 File Offset: 0x00039F93
			// (set) Token: 0x06001044 RID: 4164 RVA: 0x0003BD9B File Offset: 0x00039F9B
			internal string TargetPath { get; set; }

			/// <summary>The string value of the FC_KeepInContent attribute (or null if not present).</summary>
			// Token: 0x17000367 RID: 871
			// (get) Token: 0x06001045 RID: 4165 RVA: 0x0003BDA4 File Offset: 0x00039FA4
			// (set) Token: 0x06001046 RID: 4166 RVA: 0x0003BDAC File Offset: 0x00039FAC
			internal string KeepInContent { get; set; }

			/// <summary>The string value of the FC_ContentKind attribute (or null if not present).</summary>
			// Token: 0x17000368 RID: 872
			// (get) Token: 0x06001047 RID: 4167 RVA: 0x0003BDB5 File Offset: 0x00039FB5
			// (set) Token: 0x06001048 RID: 4168 RVA: 0x0003BDBD File Offset: 0x00039FBD
			internal string ContentKind { get; set; }

			/// <summary>The string value of the FC_NsUri attribute (or null if not present).</summary>
			// Token: 0x17000369 RID: 873
			// (get) Token: 0x06001049 RID: 4169 RVA: 0x0003BDC6 File Offset: 0x00039FC6
			// (set) Token: 0x0600104A RID: 4170 RVA: 0x0003BDCE File Offset: 0x00039FCE
			internal string NamespaceUri { get; set; }

			/// <summary>The string value of the FC_NsPrefix attribute (or null if not present).</summary>
			// Token: 0x1700036A RID: 874
			// (get) Token: 0x0600104B RID: 4171 RVA: 0x0003BDD7 File Offset: 0x00039FD7
			// (set) Token: 0x0600104C RID: 4172 RVA: 0x0003BDDF File Offset: 0x00039FDF
			internal string NamespacePrefix { get; set; }

			/// <summary>The attribute suffix used for the attribute names.</summary>
			// Token: 0x1700036B RID: 875
			// (get) Token: 0x0600104D RID: 4173 RVA: 0x0003BDE8 File Offset: 0x00039FE8
			// (set) Token: 0x0600104E RID: 4174 RVA: 0x0003BDF0 File Offset: 0x00039FF0
			internal string AttributeSuffix { get; set; }
		}
	}
}
