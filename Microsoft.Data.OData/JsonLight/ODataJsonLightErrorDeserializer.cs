using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for errors.
	/// </summary>
	// Token: 0x02000191 RID: 401
	internal sealed class ODataJsonLightErrorDeserializer : ODataJsonLightDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000B88 RID: 2952 RVA: 0x00028980 File Offset: 0x00026B80
		internal ODataJsonLightErrorDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None       - The reader must not have been used yet.
		/// Post-Condition: JsonNodeType.EndOfInput
		/// </remarks>
		// Token: 0x06000B89 RID: 2953 RVA: 0x0002898C File Offset: 0x00026B8C
		internal ODataError ReadTopLevelError()
		{
			base.JsonReader.DisableInStreamErrorDetection = true;
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			ODataError odataError2;
			try
			{
				base.ReadPayloadStart(ODataPayloadKind.Error, duplicatePropertyNamesChecker, false, false);
				ODataError odataError = this.ReadTopLevelErrorImplementation();
				odataError2 = odataError;
			}
			finally
			{
				base.JsonReader.DisableInStreamErrorDetection = false;
			}
			return odataError2;
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>A task which returns an <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None       - The reader must not have been used yet.
		/// Post-Condition: JsonNodeType.EndOfInput
		/// </remarks>
		// Token: 0x06000B8A RID: 2954 RVA: 0x00028A04 File Offset: 0x00026C04
		internal Task<ODataError> ReadTopLevelErrorAsync()
		{
			base.JsonReader.DisableInStreamErrorDetection = true;
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			return base.ReadPayloadStartAsync(ODataPayloadKind.Error, duplicatePropertyNamesChecker, false, false).FollowOnSuccessWith<ODataError>((Task t) => this.ReadTopLevelErrorImplementation()).FollowAlwaysWith<ODataError>(delegate(Task<ODataError> t)
			{
				base.JsonReader.DisableInStreamErrorDetection = false;
			});
		}

		/// <summary>
		/// Read a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property       - The first property of the top level object.
		///                 JsonNodeType.EndObject      - If there are no properties in the top level object.
		///                 any                         - Will throw if anything else.
		/// Post-Condition: JsonNodeType.EndOfInput
		/// </remarks>
		// Token: 0x06000B8B RID: 2955 RVA: 0x00028A54 File Offset: 0x00026C54
		private ODataError ReadTopLevelErrorImplementation()
		{
			ODataError odataError = null;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (string.CompareOrdinal("odata.error", text) != 0)
				{
					throw new ODataException(Strings.ODataJsonErrorDeserializer_TopLevelErrorWithInvalidProperty(text));
				}
				if (odataError != null)
				{
					throw new ODataException(Strings.ODataJsonReaderUtils_MultipleErrorPropertiesWithSameName("odata.error"));
				}
				odataError = new ODataError();
				this.ReadODataErrorObject(odataError);
			}
			base.JsonReader.ReadEndObject();
			base.ReadPayloadEnd(false);
			return odataError;
		}

		/// <summary>
		/// Reads all the properties in a single JSON object scope, calling <paramref name="readPropertyWithValue" /> for each non-annotation property encountered.
		/// </summary>
		/// <param name="readPropertyWithValue">
		/// An action which takes the name of the current property and processes the property value as necessary.
		/// At the start of this action, the reader is positioned at the property value node.
		/// The action should leave the reader positioned on the node after the property value.
		/// </param>
		/// <remarks>
		///
		/// This method should only be used for scopes where we allow (and ignore) annotations in a custom namespace, i.e. scopes which directly correspond to a class in the OM.
		///
		/// Pre-Condition:  JsonNodeType.StartObject    - The start of the JSON object being processed.
		///                 any                         - Will throw if not StartObject.
		/// Post-Condition: any                         - The node after the EndObject node for the JSON object being processed.
		/// </remarks>
		// Token: 0x06000B8C RID: 2956 RVA: 0x00028B4C File Offset: 0x00026D4C
		private void ReadJsonObjectInErrorPayload(Action<string, DuplicatePropertyNamesChecker> readPropertyWithValue)
		{
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			base.JsonReader.ReadStartObject();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.ProcessProperty(duplicatePropertyNamesChecker, new Func<string, object>(this.ReadErrorPropertyAnnotationValue), delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
						readPropertyWithValue(propertyName, duplicatePropertyNamesChecker);
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightErrorDeserializer_PropertyAnnotationWithoutPropertyForError(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						throw new ODataException(Strings.ODataJsonLightErrorDeserializer_InstanceAnnotationNotAllowedInErrorPayload(propertyName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						readPropertyWithValue(propertyName, duplicatePropertyNamesChecker);
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(propertyName));
					default:
						return;
					}
				});
			}
			base.JsonReader.ReadEndObject();
		}

		/// <summary>
		/// Reads a value of property annotation on an error payload.
		/// </summary>
		/// <param name="propertyAnnotationName">The name of the property annotation to read.</param>
		/// <returns>The value of the property annotation.</returns>
		/// <remarks>
		/// This method should read the property annotation value and return a representation of the value which will be later
		/// consumed by the entry reading code, or throw if ther is something unexpected.
		///
		/// Pre-Condition:  JsonNodeType.PrimitiveValue         The value of the property annotation property
		///                 JsonNodeType.StartObject
		///                 JsonNodeType.StartArray
		/// Post-Condition: JsonNodeType.EndObject              The end of the error object
		///                 JsonNodeType.Property               The next property after the property annotation
		/// </remarks>
		// Token: 0x06000B8D RID: 2957 RVA: 0x00028BC4 File Offset: 0x00026DC4
		private object ReadErrorPropertyAnnotationValue(string propertyAnnotationName)
		{
			if (string.CompareOrdinal(propertyAnnotationName, "odata.type") != 0)
			{
				throw new ODataException(Strings.ODataJsonLightErrorDeserializer_PropertyAnnotationNotAllowedInErrorPayload(propertyAnnotationName));
			}
			string text = base.JsonReader.ReadStringValue();
			if (text == null)
			{
				throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_InvalidTypeName(propertyAnnotationName));
			}
			return text;
		}

		/// <summary>
		/// Reads the JSON object which is the value of the "odata.error" property.
		/// </summary>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> object to update with data from the payload.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject    - The start of the "odata.error" object.
		///                 any                         - Will throw if not StartObject.
		/// Post-Condition: any                         - The node after the "odata.error" object's EndNode.
		/// </remarks>
		// Token: 0x06000B8E RID: 2958 RVA: 0x00028C24 File Offset: 0x00026E24
		private void ReadODataErrorObject(ODataError error)
		{
			this.ReadJsonObjectInErrorPayload(delegate(string propertyName, DuplicatePropertyNamesChecker duplicationPropertyNameChecker)
			{
				this.ReadPropertyValueInODataErrorObject(error, propertyName, duplicationPropertyNameChecker);
			});
		}

		/// <summary>
		/// Reads the JSON object which is the value of the "message" property.
		/// </summary>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> object to update with data from the payload.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject    - The start of the "message" object.
		///                 any                         - Will throw if not StartObject.
		/// Post-Condition: any                         - The node after the "message" object's EndNode.
		/// </remarks>
		// Token: 0x06000B8F RID: 2959 RVA: 0x00028C74 File Offset: 0x00026E74
		private void ReadErrorMessageObject(ODataError error)
		{
			this.ReadJsonObjectInErrorPayload(delegate(string propertyName, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
			{
				this.ReadPropertyValueInMessageObject(error, propertyName);
			});
		}

		/// <summary>
		/// Reads an inner error payload.
		/// </summary>
		/// <param name="recursionDepth">The number of times this method has been called recursively.</param>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataInnerError" /> representing the read inner error.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject    - The start of the "innererror" object.
		///                 any                         - will throw if not StartObject.
		/// Post-Condition: any                         - The node after the "innererror" object's EndNode.
		/// </remarks>
		// Token: 0x06000B90 RID: 2960 RVA: 0x00028CCC File Offset: 0x00026ECC
		private ODataInnerError ReadInnerError(int recursionDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
			ODataInnerError innerError = new ODataInnerError();
			this.ReadJsonObjectInErrorPayload(delegate(string propertyName, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
			{
				this.ReadPropertyValueInInnerError(recursionDepth, innerError, propertyName);
			});
			return innerError;
		}

		/// <summary>
		/// Reads a property value which occurs in the "innererror" object scope.
		/// </summary>
		/// <param name="recursionDepth">The number of parent inner errors for this inner error.</param>
		/// <param name="innerError">The <see cref="T:Microsoft.Data.OData.ODataError" /> object to update with the data from this property value.</param>
		/// <param name="propertyName">The name of the property whose value is to be read.</param>
		/// <remarks>
		/// Pre-Condition:  any                         - The value of the property being read.
		/// Post-Condition: JsonNodeType.Property       - The property after the one being read.
		///                 JsonNodeType.EndObject      - The end of the "innererror" object.
		///                 any                         - Anything else after the property value is an invalid payload (but won't fail in this method).
		/// </remarks>
		// Token: 0x06000B91 RID: 2961 RVA: 0x00028D2C File Offset: 0x00026F2C
		private void ReadPropertyValueInInnerError(int recursionDepth, ODataInnerError innerError, string propertyName)
		{
			if (propertyName != null)
			{
				if (propertyName == "message")
				{
					innerError.Message = base.JsonReader.ReadStringValue("message");
					return;
				}
				if (propertyName == "type")
				{
					innerError.TypeName = base.JsonReader.ReadStringValue("type");
					return;
				}
				if (propertyName == "stacktrace")
				{
					innerError.StackTrace = base.JsonReader.ReadStringValue("stacktrace");
					return;
				}
				if (propertyName == "internalexception")
				{
					innerError.InnerError = this.ReadInnerError(recursionDepth);
					return;
				}
			}
			base.JsonReader.SkipValue();
		}

		/// <summary>
		/// Reads a property value which occurs in the "odata.error" object scope.
		/// </summary>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> object to update with the data from this property value.</param>
		/// <param name="propertyName">The name of the property whose value is to be read.</param>
		/// <param name="duplicationPropertyNameChecker">DuplicatePropertyNamesChecker to use for extracting property annotations
		/// targetting any custom instance annotations on the error.</param>
		/// <remarks>
		/// Pre-Condition:  any                         - The value of the property being read.
		/// Post-Condition: JsonNodeType.Property       - The property after the one being read.
		///                 JsonNodeType.EndObject      - The end of the "odata.error" object.
		///                 any                         - Anything else after the property value is an invalid payload (but won't fail in this method).
		/// </remarks>
		// Token: 0x06000B92 RID: 2962 RVA: 0x00028DD8 File Offset: 0x00026FD8
		private void ReadPropertyValueInODataErrorObject(ODataError error, string propertyName, DuplicatePropertyNamesChecker duplicationPropertyNameChecker)
		{
			if (propertyName != null)
			{
				if (propertyName == "code")
				{
					error.ErrorCode = base.JsonReader.ReadStringValue("code");
					return;
				}
				if (propertyName == "message")
				{
					this.ReadErrorMessageObject(error);
					return;
				}
				if (propertyName == "innererror")
				{
					error.InnerError = this.ReadInnerError(0);
					return;
				}
			}
			if (ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName))
			{
				ODataJsonLightPropertyAndValueDeserializer odataJsonLightPropertyAndValueDeserializer = new ODataJsonLightPropertyAndValueDeserializer(base.JsonLightInputContext);
				object obj = null;
				Dictionary<string, object> odataPropertyAnnotations = duplicationPropertyNameChecker.GetODataPropertyAnnotations(propertyName);
				if (odataPropertyAnnotations != null)
				{
					odataPropertyAnnotations.TryGetValue("odata.type", out obj);
				}
				object obj2 = odataJsonLightPropertyAndValueDeserializer.ReadNonEntityValue(obj as string, null, null, null, false, false, false, propertyName, true);
				error.AddInstanceAnnotationForReading(propertyName, obj2);
				return;
			}
			throw new ODataException(Strings.ODataJsonLightErrorDeserializer_TopLevelErrorValueWithInvalidProperty(propertyName));
		}

		/// <summary>
		/// Reads a property value which occurs in the "message" object scope. 
		/// </summary>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> object to update with the data from this property value.</param>
		/// <param name="propertyName">The name of the propety whose value is to be read.</param>
		/// <remarks>
		/// Pre-Condition:  any                         - The value of the property being read.
		/// Post-Condition: JsonNodeType.Property       - The property after the one being read.
		///                 JsonNodeType.EndObject      - The end of the "message" object.
		///                 any                         - Anything else after the property value is an invalid payload (but won't fail in this method).
		/// </remarks>
		// Token: 0x06000B93 RID: 2963 RVA: 0x00028E9C File Offset: 0x0002709C
		private void ReadPropertyValueInMessageObject(ODataError error, string propertyName)
		{
			if (propertyName != null)
			{
				if (propertyName == "lang")
				{
					error.MessageLanguage = base.JsonReader.ReadStringValue("lang");
					return;
				}
				if (propertyName == "value")
				{
					error.Message = base.JsonReader.ReadStringValue("value");
					return;
				}
			}
			if (ODataJsonLightReaderUtils.IsAnnotationProperty(propertyName))
			{
				base.JsonReader.SkipValue();
				return;
			}
			throw new ODataException(Strings.ODataJsonErrorDeserializer_TopLevelErrorMessageValueWithInvalidProperty(propertyName));
		}
	}
}
