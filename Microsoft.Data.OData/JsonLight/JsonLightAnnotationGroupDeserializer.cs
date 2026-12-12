using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Responsible for reading annotation groups (both declarations and references) in JSON Light.
	/// </summary>
	// Token: 0x02000140 RID: 320
	internal sealed class JsonLightAnnotationGroupDeserializer : ODataJsonLightDeserializer
	{
		/// <summary>
		/// Initializes a new <see cref="T:Microsoft.Data.OData.JsonLight.JsonLightAnnotationGroupDeserializer" />.
		/// </summary>
		/// <param name="inputContext">The JSON light input context.</param>
		// Token: 0x06000887 RID: 2183 RVA: 0x0001B9FF File Offset: 0x00019BFF
		internal JsonLightAnnotationGroupDeserializer(ODataJsonLightInputContext inputContext)
			: base(inputContext)
		{
			this.annotationGroups = new Dictionary<string, ODataJsonLightAnnotationGroup>(EqualityComparer<string>.Default);
		}

		/// <summary>
		/// Reads the current property node as an annotaion group, if the property name matches. Otherwise, it does not move the reader.
		/// </summary>
		/// <param name="readPropertyAnnotationValue">Fired whenever an OData property annotation is seen. Takes the name of the property annotation and should read and return the annotation's value.</param>
		/// <param name="readInstanceAnnotationValue">Fired whenever an OData instance annotation is seen. Takes the name of the instance annotation and should read and return the annotation's value.</param>
		/// <returns>The annotation group which was read, or null if we did not encounter an annotation group.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.Property:     The property to consider as an annotion group.
		/// Post-Condition: JsonNodeType.Property:     If the property is not an annotation group, the reader will not move.
		///                 Any:          The node after the annotation group property, if one was read.
		/// </remarks>
		// Token: 0x06000888 RID: 2184 RVA: 0x0001BA18 File Offset: 0x00019C18
		internal ODataJsonLightAnnotationGroup ReadAnnotationGroup(Func<string, object> readPropertyAnnotationValue, Func<string, DuplicatePropertyNamesChecker, object> readInstanceAnnotationValue)
		{
			string propertyName = base.JsonReader.GetPropertyName();
			if (string.CompareOrdinal(propertyName, "odata.annotationGroup") == 0)
			{
				base.JsonReader.ReadPropertyName();
				return this.ReadAnnotationGroupDeclaration(readPropertyAnnotationValue, readInstanceAnnotationValue);
			}
			if (string.CompareOrdinal(propertyName, "odata.annotationGroupReference") == 0)
			{
				base.JsonReader.ReadPropertyName();
				return this.ReadAnnotationGroupReference();
			}
			return null;
		}

		/// <summary>
		/// Adds the given annotation group to the set of groups which can be retrieved by annotation group references.
		/// </summary>
		/// <param name="annotationGroup">The annotation group to add.</param>
		// Token: 0x06000889 RID: 2185 RVA: 0x0001BA74 File Offset: 0x00019C74
		internal void AddAnnotationGroup(ODataJsonLightAnnotationGroup annotationGroup)
		{
			if (this.annotationGroups.ContainsKey(annotationGroup.Name))
			{
				throw new ODataException(Strings.JsonLightAnnotationGroupDeserializer_MultipleAnnotationGroupsWithSameName(annotationGroup.Name));
			}
			this.annotationGroups.Add(annotationGroup.Name, annotationGroup);
		}

		/// <summary>
		/// Checks to see that the name of the given annotation group has not yet been set. Throws otherwise.
		/// </summary>
		/// <param name="annotationGroup">The annotation group to check.</param>
		// Token: 0x0600088A RID: 2186 RVA: 0x0001BAAC File Offset: 0x00019CAC
		private static void VerifyAnnotationGroupNameNotYetFound(ODataJsonLightAnnotationGroup annotationGroup)
		{
			if (!string.IsNullOrEmpty(annotationGroup.Name))
			{
				throw new ODataException(Strings.JsonLightAnnotationGroupDeserializer_EncounteredMultipleNameProperties);
			}
		}

		/// <summary>
		/// Returns whether the given property name indicates this property contains the name of the annotation group.
		/// </summary>
		/// <param name="propertyName">The property name to check.</param>
		/// <returns>true if the property name is annotation group name property, false otherwise.</returns>
		// Token: 0x0600088B RID: 2187 RVA: 0x0001BAC6 File Offset: 0x00019CC6
		private static bool IsAnnotationGroupName(string propertyName)
		{
			return string.CompareOrdinal(propertyName, "name") == 0;
		}

		/// <summary>
		/// Verifies that the name of the given annotation group was set, and throws otherwise.
		/// </summary>
		/// <param name="annotationGroup">The annnotation group to check.</param>
		// Token: 0x0600088C RID: 2188 RVA: 0x0001BAD6 File Offset: 0x00019CD6
		private static void VerifyAnnotationGroupNameFound(ODataJsonLightAnnotationGroup annotationGroup)
		{
			if (string.IsNullOrEmpty(annotationGroup.Name))
			{
				throw new ODataException(Strings.JsonLightAnnotationGroupDeserializer_AnnotationGroupDeclarationWithoutName);
			}
		}

		/// <summary>
		/// Verifies that the given property name is a valid annotation name, and throws if not.
		/// </summary>
		/// <param name="propertyName">The property name to check.</param>
		/// <param name="annotationGroup">The annotation group which this property would be added to.</param>
		// Token: 0x0600088D RID: 2189 RVA: 0x0001BAF0 File Offset: 0x00019CF0
		private static void VerifyDataPropertyIsAnnotationName(string propertyName, ODataJsonLightAnnotationGroup annotationGroup)
		{
			if (!JsonLightAnnotationGroupDeserializer.IsAnnotationGroupName(propertyName))
			{
				throw JsonLightAnnotationGroupDeserializer.CreateExceptionForInvalidAnnotationInsideAnnotationGroup(propertyName, annotationGroup);
			}
		}

		/// <summary>
		/// Creates an ODataException to throw when a non-annotation property is found inside an annotation group.
		/// </summary>
		/// <param name="propertyName">The name of the property found inside an annotation group.</param>
		/// <param name="annotationGroup">The annotation group it was found in.</param>
		/// <returns>An ODataException with an appropriate message, including the annotation group name if one is available.</returns>
		// Token: 0x0600088E RID: 2190 RVA: 0x0001BB02 File Offset: 0x00019D02
		private static ODataException CreateExceptionForInvalidAnnotationInsideAnnotationGroup(string propertyName, ODataJsonLightAnnotationGroup annotationGroup)
		{
			if (string.IsNullOrEmpty(annotationGroup.Name))
			{
				return new ODataException(Strings.JsonLightAnnotationGroupDeserializer_InvalidAnnotationFoundInsideAnnotationGroup(propertyName));
			}
			return new ODataException(Strings.JsonLightAnnotationGroupDeserializer_InvalidAnnotationFoundInsideNamedAnnotationGroup(annotationGroup.Name, propertyName));
		}

		/// <summary>
		/// Reads an annotation group reference and returns the existing annotation group instance with that name.
		/// </summary>
		/// <returns>The annotation group which was referenced.</returns>
		/// <remarks>This method will throw if no matching annotation group is found.</remarks>
		// Token: 0x0600088F RID: 2191 RVA: 0x0001BB30 File Offset: 0x00019D30
		private ODataJsonLightAnnotationGroup ReadAnnotationGroupReference()
		{
			string text = base.JsonReader.ReadStringValue("odata.annotationGroupReference");
			ODataJsonLightAnnotationGroup odataJsonLightAnnotationGroup;
			if (this.annotationGroups.TryGetValue(text, out odataJsonLightAnnotationGroup))
			{
				return odataJsonLightAnnotationGroup;
			}
			throw new ODataException(Strings.JsonLightAnnotationGroupDeserializer_UndefinedAnnotationGroupReference(text));
		}

		/// <summary>
		/// Reads an annotation group declaration and returns a newly created annotation group instance.
		/// </summary>
		/// <param name="readPropertyAnnotationValue">Function which takes the name of an OData property annotation and reads and returns the value of the annotation.</param>
		/// <param name="readInstanceAnnotationValue">Function which takes the name of an OData instance annotation and reads and returns the value of the annotation.</param>
		/// <returns>The annotation group which was read.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.StartObject:     The property to consider as an annotion group declaration or reference.
		///                 Any:                          Any other node type will throw an exception.
		/// Post-Condition: Any:                          The node after the annotation group property value.
		/// </remarks>
		// Token: 0x06000890 RID: 2192 RVA: 0x0001BCA8 File Offset: 0x00019EA8
		private ODataJsonLightAnnotationGroup ReadAnnotationGroupDeclaration(Func<string, object> readPropertyAnnotationValue, Func<string, DuplicatePropertyNamesChecker, object> readInstanceAnnotationValue)
		{
			ODataJsonLightAnnotationGroup annotationGroup = new ODataJsonLightAnnotationGroup
			{
				Annotations = new Dictionary<string, object>(EqualityComparer<string>.Default)
			};
			base.JsonReader.ReadStartObject();
			DuplicatePropertyNamesChecker duplicatePropertyNamesChecker = base.CreateDuplicatePropertyNamesChecker();
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				base.ProcessProperty(duplicatePropertyNamesChecker, readPropertyAnnotationValue, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string propertyName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
						JsonLightAnnotationGroupDeserializer.VerifyDataPropertyIsAnnotationName(propertyName, annotationGroup);
						JsonLightAnnotationGroupDeserializer.VerifyAnnotationGroupNameNotYetFound(annotationGroup);
						annotationGroup.Name = this.JsonReader.ReadStringValue(propertyName);
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
					{
						Dictionary<string, object> odataPropertyAnnotations = duplicatePropertyNamesChecker.GetODataPropertyAnnotations(propertyName);
						if (odataPropertyAnnotations == null)
						{
							return;
						}
						using (Dictionary<string, object>.Enumerator enumerator = odataPropertyAnnotations.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<string, object> keyValuePair = enumerator.Current;
								annotationGroup.Annotations.Add(propertyName + '@' + keyValuePair.Key, keyValuePair.Value);
							}
							return;
						}
						break;
					}
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						break;
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						this.JsonReader.SkipValue();
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw JsonLightAnnotationGroupDeserializer.CreateExceptionForInvalidAnnotationInsideAnnotationGroup(propertyName, annotationGroup);
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightAnnotationGroupDeserializer_ReadAnnotationGroupDeclaration));
					}
					annotationGroup.Annotations.Add(propertyName, readInstanceAnnotationValue(propertyName, duplicatePropertyNamesChecker));
				});
			}
			JsonLightAnnotationGroupDeserializer.VerifyAnnotationGroupNameFound(annotationGroup);
			base.JsonReader.ReadEndObject();
			this.AddAnnotationGroup(annotationGroup);
			return annotationGroup;
		}

		/// <summary>
		/// Mapping of all the annotation groups encountered so far, keyed by name.
		/// </summary>
		// Token: 0x0400034B RID: 843
		private readonly Dictionary<string, ODataJsonLightAnnotationGroup> annotationGroups;
	}
}
