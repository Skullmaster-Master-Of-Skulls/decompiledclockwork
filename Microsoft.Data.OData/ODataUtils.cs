using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Utility methods used with the OData library.
	/// </summary>
	// Token: 0x02000252 RID: 594
	public static class ODataUtils
	{
		/// <summary>Sets the content-type and data service version headers on the message used by the message writer.</summary>
		/// <returns>The content-type and data service version headers on the message used by the message writer.</returns>
		/// <param name="messageWriter">The message writer to set the headers for.</param>
		/// <param name="payloadKind">The kind of payload to be written with the message writer.</param>
		/// <remarks>
		/// This method can be called if it is important to set all the message headers before calling any of the
		/// write methods on the <paramref name="messageWriter" />.
		/// If it is sufficient to set the headers when the write methods on the <paramref name="messageWriter" /> 
		/// are called, you don't have to call this method and setting the headers will happen automatically.
		/// </remarks>
		// Token: 0x06001370 RID: 4976 RVA: 0x0004951D File Offset: 0x0004771D
		public static ODataFormat SetHeadersForPayload(ODataMessageWriter messageWriter, ODataPayloadKind payloadKind)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessageWriter>(messageWriter, "messageWriter");
			if (payloadKind == ODataPayloadKind.Unsupported)
			{
				throw new ArgumentException(Strings.ODataMessageWriter_CannotSetHeadersWithInvalidPayloadKind(payloadKind), "payloadKind");
			}
			return messageWriter.SetHeaders(payloadKind);
		}

		/// <summary>Returns the format used by the message reader for reading the payload.</summary>
		/// <returns>The format used by the messageReader for reading the payload.</returns>
		/// <param name="messageReader">The <see cref="T:Microsoft.Data.OData.ODataMessageReader" /> to get the read format from.</param>
		/// <remarks>This method must only be called once reading has started.
		/// This means that a read method has been called on the <paramref name="messageReader" /> or that a reader (for entries, feeds, collections, etc.) has been created.
		/// If the method is called prior to that it will throw.</remarks>
		// Token: 0x06001371 RID: 4977 RVA: 0x0004954F File Offset: 0x0004774F
		public static ODataFormat GetReadFormat(ODataMessageReader messageReader)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataMessageReader>(messageReader, "messageReader");
			return messageReader.GetFormat();
		}

		/// <summary>
		/// Loads the supported, OData-specific serializable annotations into their in-memory representations.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> to process.</param>
		// Token: 0x06001372 RID: 4978 RVA: 0x00049562 File Offset: 0x00047762
		public static void LoadODataAnnotations(this IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			model.LoadODataAnnotations(100);
		}

		/// <summary>
		/// Loads the supported, OData-specific serializable annotations into their in-memory representations.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> to process.</param>
		/// <param name="maxEntityPropertyMappingsPerType">The maximum number of entity mapping attributes to be found 
		/// for an entity type (on the type itself and all its base types).</param>
		// Token: 0x06001373 RID: 4979 RVA: 0x00049578 File Offset: 0x00047778
		public static void LoadODataAnnotations(this IEdmModel model, int maxEntityPropertyMappingsPerType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			foreach (IEdmEntityType edmEntityType in model.EntityTypes())
			{
				model.LoadODataAnnotations(edmEntityType, maxEntityPropertyMappingsPerType);
			}
		}

		/// <summary>
		/// Loads the supported, OData-specific serializable annotations into their in-memory representations.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to process.</param>
		// Token: 0x06001374 RID: 4980 RVA: 0x000495D4 File Offset: 0x000477D4
		public static void LoadODataAnnotations(this IEdmModel model, IEdmEntityType entityType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			model.LoadODataAnnotations(entityType, 100);
		}

		/// <summary>
		/// Loads the supported, OData-specific serializable annotations into their in-memory representations.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to process.</param>
		/// <param name="maxEntityPropertyMappingsPerType">The maximum number of entity mapping attributes to be found 
		/// for an entity type (on the type itself and all its base types).</param>
		// Token: 0x06001375 RID: 4981 RVA: 0x000495F5 File Offset: 0x000477F5
		public static void LoadODataAnnotations(this IEdmModel model, IEdmEntityType entityType, int maxEntityPropertyMappingsPerType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			model.ClearInMemoryEpmAnnotations(entityType);
			model.EnsureEpmCache(entityType, maxEntityPropertyMappingsPerType);
		}

		/// <summary>
		/// Turns the in-memory representations of the supported, OData-specific annotations into their serializable form.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> to process.</param>
		// Token: 0x06001376 RID: 4982 RVA: 0x00049620 File Offset: 0x00047820
		public static void SaveODataAnnotations(this IEdmModel model)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			if (!model.IsUserModel())
			{
				throw new ODataException(Strings.ODataUtils_CannotSaveAnnotationsToBuiltInModel);
			}
			foreach (IEdmEntityType edmEntityType in model.EntityTypes())
			{
				ODataUtils.SaveODataAnnotationsImplementation(model, edmEntityType);
			}
		}

		/// <summary>
		/// Turns the in-memory representations of the supported, OData-specific annotations into their serializable form.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to process.</param>
		// Token: 0x06001377 RID: 4983 RVA: 0x0004968C File Offset: 0x0004788C
		public static void SaveODataAnnotations(this IEdmModel model, IEdmEntityType entityType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			ODataUtils.SaveODataAnnotationsImplementation(model, entityType);
		}

		/// <summary>
		/// Checks whether the <paramref name="entityType" /> has a default stream.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to check.</param>
		/// <returns>true if the entity type has a default stream; otherwise false.</returns>
		// Token: 0x06001378 RID: 4984 RVA: 0x000496AC File Offset: 0x000478AC
		public static bool HasDefaultStream(this IEdmModel model, IEdmEntityType entityType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			bool flag;
			return ODataUtils.TryGetBooleanAnnotation(model, entityType, "HasStream", true, out flag) && flag;
		}

		/// <summary>
		/// Adds or removes a default stream to/from the <paramref name="entityType" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to modify.</param>
		/// <param name="hasStream">true to add a default stream to the entity type; false to remove an existing default stream (if any).</param>
		// Token: 0x06001379 RID: 4985 RVA: 0x000496E3 File Offset: 0x000478E3
		public static void SetHasDefaultStream(this IEdmModel model, IEdmEntityType entityType, bool hasStream)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			ODataUtils.SetBooleanAnnotation(model, entityType, "HasStream", hasStream);
		}

		/// <summary>
		/// Checks whether the <paramref name="entityContainer" /> is the default entity container.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="entityContainer">The <see cref="T:Microsoft.Data.Edm.IEdmEntityContainer" /> to check.</param>
		/// <returns>true if the <paramref name="entityContainer" /> is the default container; otherwise false.</returns>
		// Token: 0x0600137A RID: 4986 RVA: 0x00049708 File Offset: 0x00047908
		public static bool IsDefaultEntityContainer(this IEdmModel model, IEdmEntityContainer entityContainer)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityContainer>(entityContainer, "entityContainer");
			bool flag;
			return ODataUtils.TryGetBooleanAnnotation(model, entityContainer, "IsDefaultEntityContainer", out flag) && flag;
		}

		/// <summary>
		/// Adds or removes a default stream to/from the <paramref name="entityContainer" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="entityContainer">The <see cref="T:Microsoft.Data.Edm.IEdmEntityContainer" /> to modify.</param>
		/// <param name="isDefaultContainer">true to set the <paramref name="entityContainer" /> as the default container; false to remove an existing default container annotation (if any).</param>
		// Token: 0x0600137B RID: 4987 RVA: 0x0004973E File Offset: 0x0004793E
		public static void SetIsDefaultEntityContainer(this IEdmModel model, IEdmEntityContainer entityContainer, bool isDefaultContainer)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityContainer>(entityContainer, "entityContainer");
			ODataUtils.SetBooleanAnnotation(model, entityContainer, "IsDefaultEntityContainer", isDefaultContainer);
		}

		/// <summary>
		/// Checks whether the <paramref name="annotatable" /> has a MIME type annotation.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to check.</param>
		/// <returns>The (non-null) value of the MIME type annotation of the <paramref name="annotatable" /> or null if no MIME type annotation exists.</returns>
		// Token: 0x0600137C RID: 4988 RVA: 0x00049764 File Offset: 0x00047964
		public static string GetMimeType(this IEdmModel model, IEdmElement annotatable)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmElement>(annotatable, "annotatable");
			string text;
			if (!model.TryGetODataAnnotation(annotatable, "MimeType", out text))
			{
				return null;
			}
			if (text == null)
			{
				throw new ODataException(Strings.ODataUtils_NullValueForMimeTypeAnnotation);
			}
			return text;
		}

		/// <summary>
		/// Sets the MIME type annotation of the <paramref name="annotatable" /> to <paramref name="mimeType" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to modify.</param>
		/// <param name="mimeType">The MIME type value to set as annotation value; if null, an existing annotation will be removed.</param>
		/// <remarks>The MIME type annotation is only supported on service operations and primitive properties for serialization purposes.</remarks>
		// Token: 0x0600137D RID: 4989 RVA: 0x000497A8 File Offset: 0x000479A8
		public static void SetMimeType(this IEdmModel model, IEdmElement annotatable, string mimeType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmElement>(annotatable, "annotatable");
			model.SetODataAnnotation(annotatable, "MimeType", mimeType);
		}

		/// <summary>
		/// Checks whether the <paramref name="annotatable" /> has an HttpMethod annotation.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to check.</param>
		/// <returns>The (non-null) value of the HttpMethod annotation of the <paramref name="annotatable" /> or null if no such annotation exists.</returns>
		// Token: 0x0600137E RID: 4990 RVA: 0x000497D0 File Offset: 0x000479D0
		public static string GetHttpMethod(this IEdmModel model, IEdmElement annotatable)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmElement>(annotatable, "annotatable");
			string text;
			if (!model.TryGetODataAnnotation(annotatable, "HttpMethod", out text))
			{
				return null;
			}
			if (text == null)
			{
				throw new ODataException(Strings.ODataUtils_NullValueForHttpMethodAnnotation);
			}
			return text;
		}

		/// <summary>
		/// Sets the HttpMethod annotation of the <paramref name="annotatable" /> to <paramref name="httpMethod" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> contatining the annotation.</param>
		/// <param name="annotatable">The <see cref="T:Microsoft.Data.Edm.IEdmElement" /> to modify.</param>
		/// <param name="httpMethod">The HttpMethod value to set as annotation value; if null, an existing annotation will be removed.</param>
		/// <remarks>The HttpMethod annotation is only supported on service operations for serialization purposes.</remarks>
		// Token: 0x0600137F RID: 4991 RVA: 0x00049814 File Offset: 0x00047A14
		public static void SetHttpMethod(this IEdmModel model, IEdmElement annotatable, string httpMethod)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmElement>(annotatable, "annotatable");
			model.SetODataAnnotation(annotatable, "HttpMethod", httpMethod);
		}

		/// <summary>
		/// Gets the value of IsAlwaysBindable annotation on the <paramref name="functionImport" />.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="functionImport">The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> to get the annotation from.</param>
		/// <returns>The value of the annotation if it exists; false otherwise.</returns>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Thrown if the IsAlwaysBindable annotation is set to true for a non-bindable <paramref name="functionImport" />.</exception>
		// Token: 0x06001380 RID: 4992 RVA: 0x0004983C File Offset: 0x00047A3C
		public static bool IsAlwaysBindable(this IEdmModel model, IEdmFunctionImport functionImport)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmFunctionImport>(functionImport, "functionImport");
			bool flag;
			if (!ODataUtils.TryGetBooleanAnnotation(model, functionImport, "IsAlwaysBindable", out flag))
			{
				return false;
			}
			if (!functionImport.IsBindable && flag)
			{
				throw new ODataException(Strings.ODataUtils_UnexpectedIsAlwaysBindableAnnotationInANonBindableFunctionImport);
			}
			return flag;
		}

		/// <summary>
		/// Sets the value of IsAlwaysBindable annotation of the <paramref name="functionImport" /> to <paramref name="isAlwaysBindable" />
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotation.</param>
		/// <param name="functionImport">The <see cref="T:Microsoft.Data.Edm.IEdmFunctionImport" /> to set the annotation on.</param>
		/// <param name="isAlwaysBindable">The value of the annotation to set.</param>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Thrown if IsAlwaysBindable is set to true for a non-bindable <paramref name="functionImport" />.</exception>
		// Token: 0x06001381 RID: 4993 RVA: 0x00049888 File Offset: 0x00047A88
		public static void SetIsAlwaysBindable(this IEdmModel model, IEdmFunctionImport functionImport, bool isAlwaysBindable)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmFunctionImport>(functionImport, "functionImport");
			if (!functionImport.IsBindable && isAlwaysBindable)
			{
				throw new ODataException(Strings.ODataUtils_IsAlwaysBindableAnnotationSetForANonBindableFunctionImport);
			}
			ODataUtils.SetBooleanAnnotation(model, functionImport, "IsAlwaysBindable", isAlwaysBindable);
		}

		/// <summary>
		/// Gets the reader behavior for null property value on the specified property.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="property">The property to check.</param>
		/// <returns>The behavior to use when reading null value for this property.</returns>
		// Token: 0x06001382 RID: 4994 RVA: 0x000498C4 File Offset: 0x00047AC4
		public static ODataNullValueBehaviorKind NullValueReadBehaviorKind(this IEdmModel model, IEdmProperty property)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
			ODataEdmPropertyAnnotation annotationValue = model.GetAnnotationValue<ODataEdmPropertyAnnotation>(property);
			if (annotationValue != null)
			{
				return annotationValue.NullValueReadBehaviorKind;
			}
			return ODataNullValueBehaviorKind.Default;
		}

		/// <summary>
		/// Adds a transient annotation to indicate how null values for the specified property should be read.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> to modify.</param>
		/// <param name="nullValueReadBehaviorKind">The new behavior for reading null values for this property.</param>
		// Token: 0x06001383 RID: 4995 RVA: 0x000498FC File Offset: 0x00047AFC
		public static void SetNullValueReaderBehavior(this IEdmModel model, IEdmProperty property, ODataNullValueBehaviorKind nullValueReadBehaviorKind)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "model");
			ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
			ODataEdmPropertyAnnotation odataEdmPropertyAnnotation = model.GetAnnotationValue<ODataEdmPropertyAnnotation>(property);
			if (odataEdmPropertyAnnotation == null)
			{
				if (nullValueReadBehaviorKind != ODataNullValueBehaviorKind.Default)
				{
					odataEdmPropertyAnnotation = new ODataEdmPropertyAnnotation
					{
						NullValueReadBehaviorKind = nullValueReadBehaviorKind
					};
					model.SetAnnotationValue(property, odataEdmPropertyAnnotation);
					return;
				}
			}
			else
			{
				odataEdmPropertyAnnotation.NullValueReadBehaviorKind = nullValueReadBehaviorKind;
			}
		}

		/// <summary>Displays the OData version to string representation.</summary>
		/// <returns>The OData version.</returns>
		/// <param name="version">The OData version.</param>
		// Token: 0x06001384 RID: 4996 RVA: 0x0004994C File Offset: 0x00047B4C
		public static string ODataVersionToString(ODataVersion version)
		{
			switch (version)
			{
			case ODataVersion.V1:
				return "1.0";
			case ODataVersion.V2:
				return "2.0";
			case ODataVersion.V3:
				return "3.0";
			default:
				throw new ODataException(Strings.ODataUtils_UnsupportedVersionNumber);
			}
		}

		/// <summary>Displays a string to OData version representation.</summary>
		/// <returns>The OData version.</returns>
		/// <param name="version">The OData version.</param>
		// Token: 0x06001385 RID: 4997 RVA: 0x0004998C File Offset: 0x00047B8C
		public static ODataVersion StringToODataVersion(string version)
		{
			string text = version;
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(version, "version");
			int num = text.IndexOf(';');
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			string text2;
			if ((text2 = text.Trim()) != null)
			{
				if (text2 == "1.0")
				{
					return ODataVersion.V1;
				}
				if (text2 == "2.0")
				{
					return ODataVersion.V2;
				}
				if (text2 == "3.0")
				{
					return ODataVersion.V3;
				}
			}
			throw new ODataException(Strings.ODataUtils_UnsupportedVersionHeader(version));
		}

		/// <summary>
		/// Translates the <paramref name="annotationFilter" /> to a func that would evalutate whether the filter would match a given annotation name.
		/// The func would evaluate to true if the <paramref name="annotationFilter" /> matches the annotation name that's passed to the it, and false otherwise.
		/// </summary>
		/// <param name="annotationFilter">
		/// The filter string may be a comma delimited list of any of the following supported patterns:
		///   "*"        -- Matches all annotation names.
		///   "ns.*"     -- Matches all annotation names under the namespace "ns".
		///   "ns.name"  -- Matches only the annotation name "ns.name".
		///   "-"        -- The exclude operator may be used with any of the supported pattern, for example:
		///                 "-ns.*"    -- Excludes all annotation names under the namespace "ns".
		///                 "-ns.name" -- Excludes only the annotation name "ns.name".
		/// Null or empty filter is equivalent to "-*".
		///
		/// The relative priority of the pattern is base on the relative specificity of the patterns being compared. If pattern1 is under the namespace pattern2,
		/// pattern1 is more specific than pattern2 because pattern1 matches a subset of what pattern2 matches. We give higher priority to the pattern that is more specific.
		/// For example:
		///  "ns.*" has higher priority than "*"
		///  "ns.name" has higher priority than "ns.*"
		///  "ns1.name" has same priority as "ns2.*"
		///
		/// Patterns with the exclude operator takes higher precedence than the same pattern without.
		/// For example: "-ns.name" has higher priority than "ns.name".
		///
		/// Examples:
		///   "ns1.*,ns.name"       -- Matches any annotation name under the "ns1" namespace and the "ns.name" annotation.
		///   "*,-ns.*,ns.name"     -- Matches any annotation name outside of the "ns" namespace and only "ns.name" under the "ns" namespace.
		/// </param>
		/// <returns>Returns a func which would evaluate to true if the <paramref name="annotationFilter" /> matches the annotation name that's passed to the it,
		/// and false otherwise.</returns>
		// Token: 0x06001386 RID: 4998 RVA: 0x00049A00 File Offset: 0x00047C00
		public static Func<string, bool> CreateAnnotationFilter(string annotationFilter)
		{
			AnnotationFilter annotationFilter2 = AnnotationFilter.Create(annotationFilter);
			return new Func<string, bool>(annotationFilter2.Matches);
		}

		/// <summary>
		/// Turns the in-memory representations of the supported, OData-specific annotations into their serializable form.
		/// Assumes that the entity type and the model have been validated.
		/// </summary>
		/// <param name="model">The <see cref="T:Microsoft.Data.Edm.IEdmModel" /> containing the annotations.</param>
		/// <param name="entityType">The <see cref="T:Microsoft.Data.Edm.IEdmEntityType" /> to process.</param>
		// Token: 0x06001387 RID: 4999 RVA: 0x00049A24 File Offset: 0x00047C24
		private static void SaveODataAnnotationsImplementation(IEdmModel model, IEdmEntityType entityType)
		{
			ODataEntityPropertyMappingCache odataEntityPropertyMappingCache = model.EnsureEpmCache(entityType, int.MaxValue);
			if (odataEntityPropertyMappingCache != null)
			{
				model.SaveEpmAnnotations(entityType, odataEntityPropertyMappingCache.MappingsForInheritedProperties, false, false);
				IEnumerable<IEdmProperty> declaredProperties = entityType.DeclaredProperties;
				if (declaredProperties != null)
				{
					foreach (IEdmProperty edmProperty in declaredProperties)
					{
						if (edmProperty.Type.IsODataPrimitiveTypeKind() || edmProperty.Type.IsODataComplexTypeKind())
						{
							model.SaveEpmAnnotationsForProperty(edmProperty, odataEntityPropertyMappingCache);
						}
						else if (edmProperty.Type.IsNonEntityCollectionType())
						{
							model.SaveEpmAnnotationsForProperty(edmProperty, odataEntityPropertyMappingCache);
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets a boolean value for the <paramref name="annotationLocalName" /> OData metadata annotation on 
		/// the <paramref name="structuredType" />.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="structuredType">The annotatable to get the annotation from.</param>
		/// <param name="annotationLocalName">The local name of the annotation to get.</param>
		/// <param name="recursive">true to search the base type hierarchy of the structured type for the annotation; otherwise false.</param>
		/// <param name="boolValue">true if the annotation exists and has the value 'true'; false if the annotation does not exist or has the value 'false'.</param>
		/// <returns>true if the annotation with the specified local names exists; otherwise false.</returns>
		/// <remarks>If the annotation exists but does not have a valid boolean value this method will throw.</remarks>
		// Token: 0x06001388 RID: 5000 RVA: 0x00049AC8 File Offset: 0x00047CC8
		private static bool TryGetBooleanAnnotation(IEdmModel model, IEdmStructuredType structuredType, string annotationLocalName, bool recursive, out bool boolValue)
		{
			string text = null;
			bool flag;
			do
			{
				flag = model.TryGetODataAnnotation(structuredType, annotationLocalName, out text);
				if (flag)
				{
					break;
				}
				structuredType = structuredType.BaseType;
			}
			while (recursive && structuredType != null);
			if (!flag)
			{
				boolValue = false;
				return false;
			}
			boolValue = XmlConvert.ToBoolean(text);
			return true;
		}

		/// <summary>
		/// Gets a boolean value for the <paramref name="annotationLocalName" /> OData metadata annotation on 
		/// the <paramref name="annotatable" />.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="annotatable">The annotatable to get the annotation from.</param>
		/// <param name="annotationLocalName">The local name of the annotation to get.</param>
		/// <param name="boolValue">true if the annotation exists and has the value 'true'; false if the annotation does not exist or has the value 'false'.</param>
		/// <returns>true if the annotation with the specified local names exists; otherwise false.</returns>
		/// <remarks>If the annotation exists but does not have a valid boolean value this method wil throw.</remarks>
		// Token: 0x06001389 RID: 5001 RVA: 0x00049B08 File Offset: 0x00047D08
		private static bool TryGetBooleanAnnotation(IEdmModel model, IEdmElement annotatable, string annotationLocalName, out bool boolValue)
		{
			string text;
			if (model.TryGetODataAnnotation(annotatable, annotationLocalName, out text))
			{
				boolValue = XmlConvert.ToBoolean(text);
				return true;
			}
			boolValue = false;
			return false;
		}

		/// <summary>
		/// Sets the <paramref name="boolValue " /> as value of the <paramref name="annotationLocalName" /> annotation
		/// on the <paramref name="annotatable" />.
		/// </summary>
		/// <param name="model">The model containing the annotation.</param>
		/// <param name="annotatable">The annotatable to set the annotation on.</param>
		/// <param name="annotationLocalName">The local name of the annotation to set.</param>
		/// <param name="boolValue">The value of the annotation to set.</param>
		// Token: 0x0600138A RID: 5002 RVA: 0x00049B2F File Offset: 0x00047D2F
		private static void SetBooleanAnnotation(IEdmModel model, IEdmElement annotatable, string annotationLocalName, bool boolValue)
		{
			model.SetODataAnnotation(annotatable, annotationLocalName, boolValue ? "true" : null);
		}

		/// <summary>String representation of the version 1.0 of the OData protocol.</summary>
		// Token: 0x040006FA RID: 1786
		private const string Version1NumberString = "1.0";

		/// <summary>String representation of the version 2.0 of the OData protocol.</summary>
		// Token: 0x040006FB RID: 1787
		private const string Version2NumberString = "2.0";

		/// <summary>String representation of the version 3.0 of the OData protocol.</summary>
		// Token: 0x040006FC RID: 1788
		private const string Version3NumberString = "3.0";
	}
}
