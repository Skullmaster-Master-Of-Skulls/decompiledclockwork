using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Reader for the JSON Lite format that supports look-ahead and re-ordering of payloads.
	/// </summary>
	// Token: 0x02000173 RID: 371
	internal sealed class ReorderingJsonReader : BufferingJsonReader
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="reader">The text reader to read input characters from.</param>
		/// <param name="maxInnerErrorDepth">The maximum number of recursive internalexception objects to allow when reading in-stream errors.</param>
		// Token: 0x06000A85 RID: 2693 RVA: 0x00022B2C File Offset: 0x00020D2C
		internal ReorderingJsonReader(TextReader reader, int maxInnerErrorDepth)
			: base(reader, "odata.error", maxInnerErrorDepth, ODataFormat.Json)
		{
		}

		/// <summary>
		/// Called whenever we find a new object value in the payload.
		/// Buffers and re-orders an object value for later consumption by the JsonLight reader.
		/// </summary>
		/// <remarks>
		/// This method is called when the reader is in the buffering mode and can read ahead (buffering) as much as it needs to
		/// once it returns the reader will be returned to the position before the method was called.
		/// The reader is always positioned on a start object when this method is called.
		/// </remarks>
		// Token: 0x06000A86 RID: 2694 RVA: 0x00022B40 File Offset: 0x00020D40
		protected override void ProcessObjectValue()
		{
			Stack<ReorderingJsonReader.BufferedObject> stack = new Stack<ReorderingJsonReader.BufferedObject>();
			for (;;)
			{
				switch (this.currentBufferedNode.NodeType)
				{
				case JsonNodeType.StartObject:
				{
					ReorderingJsonReader.BufferedObject bufferedObject = new ReorderingJsonReader.BufferedObject
					{
						ObjectStart = this.currentBufferedNode
					};
					stack.Push(bufferedObject);
					base.ProcessObjectValue();
					this.currentBufferedNode = bufferedObject.ObjectStart;
					base.ReadInternal();
					continue;
				}
				case JsonNodeType.EndObject:
				{
					ReorderingJsonReader.BufferedObject bufferedObject2 = stack.Pop();
					if (bufferedObject2.CurrentProperty != null)
					{
						bufferedObject2.CurrentProperty.EndOfPropertyValueNode = this.currentBufferedNode.Previous;
					}
					bufferedObject2.Reorder();
					if (stack.Count == 0)
					{
						return;
					}
					base.ReadInternal();
					continue;
				}
				case JsonNodeType.Property:
				{
					ReorderingJsonReader.BufferedObject bufferedObject3 = stack.Peek();
					if (bufferedObject3.CurrentProperty != null)
					{
						bufferedObject3.CurrentProperty.EndOfPropertyValueNode = this.currentBufferedNode.Previous;
					}
					ReorderingJsonReader.BufferedProperty bufferedProperty = new ReorderingJsonReader.BufferedProperty();
					bufferedProperty.PropertyNameNode = this.currentBufferedNode;
					string text;
					string text2;
					this.ReadPropertyName(out text, out text2);
					bufferedProperty.PropertyAnnotationName = text2;
					bufferedObject3.AddBufferedProperty(text, text2, bufferedProperty);
					if (text2 != null)
					{
						this.BufferValue();
						continue;
					}
					continue;
				}
				}
				base.ReadInternal();
			}
		}

		/// <summary>
		/// Reads a property name from the JSON reader and determines if it's a regular property, an instance annotation or a property annotation.
		/// </summary>
		/// <param name="propertyName">The name of the regular property which the reader is positioned on or which a property annotation belongs to.</param>
		/// <param name="annotationName">The name of the instance or property annotation, or null if the reader is on a regular property.</param>
		// Token: 0x06000A87 RID: 2695 RVA: 0x00022C74 File Offset: 0x00020E74
		private void ReadPropertyName(out string propertyName, out string annotationName)
		{
			string propertyName2 = this.GetPropertyName();
			base.ReadInternal();
			int num = propertyName2.IndexOf('@');
			if (num >= 0)
			{
				propertyName = propertyName2.Substring(0, num);
				annotationName = propertyName2.Substring(num + 1);
				return;
			}
			int num2 = propertyName2.IndexOf('.');
			if (num2 < 0)
			{
				propertyName = propertyName2;
				annotationName = null;
				return;
			}
			propertyName = null;
			annotationName = propertyName2;
		}

		/// <summary>
		/// Reads over a value buffering it.
		/// </summary>
		// Token: 0x06000A88 RID: 2696 RVA: 0x00022CCC File Offset: 0x00020ECC
		private void BufferValue()
		{
			int num = 0;
			do
			{
				switch (this.NodeType)
				{
				case JsonNodeType.StartObject:
				case JsonNodeType.StartArray:
					num++;
					break;
				case JsonNodeType.EndObject:
				case JsonNodeType.EndArray:
					num--;
					break;
				}
				base.ReadInternal();
			}
			while (num > 0);
		}

		/// <summary>
		/// A data structure to represent the buffered object with information about its properties,
		/// their order and annotations.
		/// </summary>
		// Token: 0x02000174 RID: 372
		private sealed class BufferedObject
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			// Token: 0x06000A89 RID: 2697 RVA: 0x00022D19 File Offset: 0x00020F19
			internal BufferedObject()
			{
				this.propertyNamesWithAnnotations = new List<KeyValuePair<string, string>>();
				this.dataProperties = new HashSet<string>(StringComparer.Ordinal);
				this.propertyCache = new Dictionary<string, object>(StringComparer.Ordinal);
			}

			/// <summary>
			/// The node in the linked list of buffered nodes where this object starts.
			/// </summary>
			// Token: 0x1700027C RID: 636
			// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00022D4C File Offset: 0x00020F4C
			// (set) Token: 0x06000A8B RID: 2699 RVA: 0x00022D54 File Offset: 0x00020F54
			internal BufferingJsonReader.BufferedNode ObjectStart { get; set; }

			/// <summary>
			/// The current buffered property being processed.
			/// </summary>
			// Token: 0x1700027D RID: 637
			// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00022D5D File Offset: 0x00020F5D
			// (set) Token: 0x06000A8D RID: 2701 RVA: 0x00022D65 File Offset: 0x00020F65
			internal ReorderingJsonReader.BufferedProperty CurrentProperty { get; private set; }

			/// <summary>
			/// Adds a new buffered property to the list of buffered properties for this object.
			/// </summary>
			/// <param name="propertyName">The name of the data property (null for instance annotations).</param>
			/// <param name="annotationName">The name of the annotation (null for data properties).</param>
			/// <param name="bufferedProperty">The buffered property to add.</param>
			// Token: 0x06000A8E RID: 2702 RVA: 0x00022D70 File Offset: 0x00020F70
			internal void AddBufferedProperty(string propertyName, string annotationName, ReorderingJsonReader.BufferedProperty bufferedProperty)
			{
				this.CurrentProperty = bufferedProperty;
				string text = propertyName ?? annotationName;
				if (propertyName == null)
				{
					this.propertyNamesWithAnnotations.Add(new KeyValuePair<string, string>(annotationName, null));
				}
				else if (!this.dataProperties.Contains(propertyName))
				{
					if (annotationName == null)
					{
						this.dataProperties.Add(propertyName);
					}
					this.propertyNamesWithAnnotations.Add(new KeyValuePair<string, string>(propertyName, annotationName));
				}
				object obj;
				if (this.propertyCache.TryGetValue(text, out obj))
				{
					ReorderingJsonReader.BufferedProperty bufferedProperty2 = obj as ReorderingJsonReader.BufferedProperty;
					List<ReorderingJsonReader.BufferedProperty> list;
					if (bufferedProperty2 != null)
					{
						list = new List<ReorderingJsonReader.BufferedProperty>(4);
						list.Add(bufferedProperty2);
						this.propertyCache[text] = list;
					}
					else
					{
						list = (List<ReorderingJsonReader.BufferedProperty>)obj;
					}
					list.Add(bufferedProperty);
					return;
				}
				this.propertyCache.Add(text, bufferedProperty);
			}

			/// <summary>
			/// Reorders the buffered properties to conform to the required payload order.
			/// </summary>
			/// <remarks>The required order is: odata.metadata comes first, odata.type comes next, then all odata.* property annotations
			/// and finally, we preserve the relative order of custom annotations and data properties.</remarks>
			// Token: 0x06000A8F RID: 2703 RVA: 0x00022E28 File Offset: 0x00021028
			internal void Reorder()
			{
				BufferingJsonReader.BufferedNode bufferedNode = this.ObjectStart;
				IEnumerable<string> enumerable = this.SortPropertyNames();
				foreach (string text in enumerable)
				{
					object obj = this.propertyCache[text];
					ReorderingJsonReader.BufferedProperty bufferedProperty = obj as ReorderingJsonReader.BufferedProperty;
					if (bufferedProperty != null)
					{
						bufferedProperty.InsertAfter(bufferedNode);
						bufferedNode = bufferedProperty.EndOfPropertyValueNode;
					}
					else
					{
						IEnumerable<ReorderingJsonReader.BufferedProperty> enumerable2 = ReorderingJsonReader.BufferedObject.SortBufferedProperties((IList<ReorderingJsonReader.BufferedProperty>)obj);
						foreach (ReorderingJsonReader.BufferedProperty bufferedProperty2 in enumerable2)
						{
							bufferedProperty2.InsertAfter(bufferedNode);
							bufferedNode = bufferedProperty2.EndOfPropertyValueNode;
						}
					}
				}
			}

			/// <summary>
			/// Sort the data properties and property annotations stored for a particular property name.
			/// </summary>
			/// <param name="bufferedProperties">The list of buffered properties to sort.</param>
			/// <returns>The sorted enumerable of buffered properties.</returns>
			/// <remarks>The sort order is for all odata.* property annotations to come before the data property
			/// but otherwise preserve the relative order of custom property annotations with regard to the position of the data property.</remarks>
			// Token: 0x06000A90 RID: 2704 RVA: 0x000230CC File Offset: 0x000212CC
			private static IEnumerable<ReorderingJsonReader.BufferedProperty> SortBufferedProperties(IList<ReorderingJsonReader.BufferedProperty> bufferedProperties)
			{
				List<ReorderingJsonReader.BufferedProperty> delayedProperties = null;
				for (int i = 0; i < bufferedProperties.Count; i++)
				{
					ReorderingJsonReader.BufferedProperty bufferedProperty = bufferedProperties[i];
					string annotationName = bufferedProperty.PropertyAnnotationName;
					if (annotationName == null || !ReorderingJsonReader.BufferedObject.IsODataInstanceAnnotation(annotationName))
					{
						if (delayedProperties == null)
						{
							delayedProperties = new List<ReorderingJsonReader.BufferedProperty>();
						}
						delayedProperties.Add(bufferedProperty);
					}
					else
					{
						yield return bufferedProperty;
					}
				}
				if (delayedProperties != null)
				{
					for (int j = 0; j < delayedProperties.Count; j++)
					{
						yield return delayedProperties[j];
					}
				}
				yield break;
			}

			/// <summary>
			/// Checks whether an annotation name is an odata.* annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.* annotation; otherwise false.</returns>
			// Token: 0x06000A91 RID: 2705 RVA: 0x000230E9 File Offset: 0x000212E9
			private static bool IsODataInstanceAnnotation(string annotationName)
			{
				return annotationName.StartsWith("odata.", StringComparison.Ordinal);
			}

			/// <summary>
			/// Checks whether an annotation name is a odata.metadata annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.metadata annotation; otherwise false.</returns>
			// Token: 0x06000A92 RID: 2706 RVA: 0x000230F7 File Offset: 0x000212F7
			private static bool IsODataMetadataAnnotation(string annotationName)
			{
				return string.CompareOrdinal("odata.metadata", annotationName) == 0;
			}

			/// <summary>
			/// Checks whether an annotation name is a odata.annotationGroup annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.annotationGroup annotation; otherwise false.</returns>
			// Token: 0x06000A93 RID: 2707 RVA: 0x00023107 File Offset: 0x00021307
			private static bool IsODataAnnotationGroupReferenceAnnotation(string annotationName)
			{
				return string.CompareOrdinal("odata.annotationGroupReference", annotationName) == 0;
			}

			/// <summary>
			/// Checks whether an annotation name is a odata.annotationGroupReference annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.annotationGroupReference annotation; otherwise false.</returns>
			// Token: 0x06000A94 RID: 2708 RVA: 0x00023117 File Offset: 0x00021317
			private static bool IsODataAnnotationGroupAnnotation(string annotationName)
			{
				return string.CompareOrdinal("odata.annotationGroup", annotationName) == 0;
			}

			/// <summary>
			/// Checks whether an annotation name is a odata.type annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.type annotation; otherwise false.</returns>
			// Token: 0x06000A95 RID: 2709 RVA: 0x00023127 File Offset: 0x00021327
			private static bool IsODataTypeAnnotation(string annotationName)
			{
				return string.CompareOrdinal("odata.type", annotationName) == 0;
			}

			/// <summary>
			/// Checks whether an annotation name is a odata.id annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.id annotation; otherwise false.</returns>
			// Token: 0x06000A96 RID: 2710 RVA: 0x00023137 File Offset: 0x00021337
			private static bool IsODataIdAnnotation(string annotationName)
			{
				return string.CompareOrdinal("odata.id", annotationName) == 0;
			}

			/// <summary>
			/// Checks whether an annotation name is a odata.etag annotation.
			/// </summary>
			/// <param name="annotationName">The annotation name to check.</param>
			/// <returns>true if the annotation name represents an odata.etag annotation; otherwise false.</returns>
			// Token: 0x06000A97 RID: 2711 RVA: 0x00023147 File Offset: 0x00021347
			private static bool IsODataETagAnnotation(string annotationName)
			{
				return string.CompareOrdinal("odata.etag", annotationName) == 0;
			}

			/// <summary>
			/// Sorts the property names for an object.
			/// </summary>
			/// <returns>The sorted enumerable of property names.</returns>
			/// <remarks>The sort order is to put odata.metadata first, then odata.type, odata.id, and odata.etag, followed by all other odata.* instance annotations.
			/// For the rest, we preserve the relative order of custom annotations with regard to the data property.
			/// Note that we choose the position of the first property annotation in cases where no data property for a set of 
			/// property annotations exists.</remarks>
			// Token: 0x06000A98 RID: 2712 RVA: 0x00023640 File Offset: 0x00021840
			private IEnumerable<string> SortPropertyNames()
			{
				string metadataAnnotationName = null;
				string typeAnnotationName = null;
				string idAnnotationName = null;
				string etagAnnotationName = null;
				string annotationGroupDeclarationName = null;
				string annotationGroupReferenceName = null;
				List<string> odataAnnotationNames = null;
				List<string> otherNames = null;
				foreach (KeyValuePair<string, string> keyValuePair in this.propertyNamesWithAnnotations)
				{
					string key = keyValuePair.Key;
					if (keyValuePair.Value == null || !this.dataProperties.Contains(key))
					{
						this.dataProperties.Add(key);
						if (ReorderingJsonReader.BufferedObject.IsODataMetadataAnnotation(key))
						{
							metadataAnnotationName = key;
						}
						else if (ReorderingJsonReader.BufferedObject.IsODataAnnotationGroupAnnotation(key))
						{
							annotationGroupDeclarationName = key;
						}
						else if (ReorderingJsonReader.BufferedObject.IsODataAnnotationGroupReferenceAnnotation(key))
						{
							annotationGroupReferenceName = key;
						}
						else if (ReorderingJsonReader.BufferedObject.IsODataTypeAnnotation(key))
						{
							typeAnnotationName = key;
						}
						else if (ReorderingJsonReader.BufferedObject.IsODataIdAnnotation(key))
						{
							idAnnotationName = key;
						}
						else if (ReorderingJsonReader.BufferedObject.IsODataETagAnnotation(key))
						{
							etagAnnotationName = key;
						}
						else if (ReorderingJsonReader.BufferedObject.IsODataInstanceAnnotation(key))
						{
							if (odataAnnotationNames == null)
							{
								odataAnnotationNames = new List<string>();
							}
							odataAnnotationNames.Add(key);
						}
						else
						{
							if (otherNames == null)
							{
								otherNames = new List<string>();
							}
							otherNames.Add(key);
						}
					}
				}
				if (metadataAnnotationName != null)
				{
					yield return metadataAnnotationName;
				}
				if (annotationGroupDeclarationName != null)
				{
					yield return annotationGroupDeclarationName;
				}
				if (annotationGroupReferenceName != null)
				{
					yield return annotationGroupReferenceName;
				}
				if (typeAnnotationName != null)
				{
					yield return typeAnnotationName;
				}
				if (idAnnotationName != null)
				{
					yield return idAnnotationName;
				}
				if (etagAnnotationName != null)
				{
					yield return etagAnnotationName;
				}
				if (odataAnnotationNames != null)
				{
					foreach (string propertyName in odataAnnotationNames)
					{
						yield return propertyName;
					}
				}
				if (otherNames != null)
				{
					foreach (string propertyName2 in otherNames)
					{
						yield return propertyName2;
					}
				}
				yield break;
			}

			/// <summary>The cache for properties.</summary>
			/// <remarks>The key is the property or instance annotation name, 
			/// the value are the buffered properties grouped by property name (incl. annotation properties).</remarks>
			// Token: 0x040003EB RID: 1003
			private readonly Dictionary<string, object> propertyCache;

			/// <summary>The set of data property names.</summary>
			/// <remarks>Data properties are the properties that are neither an instance annotation property nor a property annotation.</remarks>
			// Token: 0x040003EC RID: 1004
			private readonly HashSet<string> dataProperties;

			/// <summary>A list of property names with their annotation name.</summary>
			/// <remarks>This is needed to properly maintain the relative order of annotation properties if no data
			/// property for the annotation property exists in the object.</remarks>
			// Token: 0x040003ED RID: 1005
			private readonly List<KeyValuePair<string, string>> propertyNamesWithAnnotations;
		}

		/// <summary>
		/// A data structure to represent a buffered property.
		/// </summary>
		// Token: 0x02000175 RID: 373
		private sealed class BufferedProperty
		{
			/// <summary>
			/// The annotation name for this buffered property (either instance annotation or property annotation).
			/// </summary>
			// Token: 0x1700027E RID: 638
			// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0002365D File Offset: 0x0002185D
			// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00023665 File Offset: 0x00021865
			internal string PropertyAnnotationName { get; set; }

			/// <summary>
			/// The node in the linked list of buffered nodes that represents the property name of the buffered property.
			/// </summary>
			// Token: 0x1700027F RID: 639
			// (get) Token: 0x06000A9B RID: 2715 RVA: 0x0002366E File Offset: 0x0002186E
			// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00023676 File Offset: 0x00021876
			internal BufferingJsonReader.BufferedNode PropertyNameNode { get; set; }

			/// <summary>
			/// The node in the linked list of buffered nodes that represents the end of the property value of the buffered property.
			/// </summary>
			// Token: 0x17000280 RID: 640
			// (get) Token: 0x06000A9D RID: 2717 RVA: 0x0002367F File Offset: 0x0002187F
			// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00023687 File Offset: 0x00021887
			internal BufferingJsonReader.BufferedNode EndOfPropertyValueNode { get; set; }

			/// <summary>
			/// Reorders the buffered property to be positioned after the <paramref name="node" /> node.
			/// </summary>
			/// <param name="node">The node after which to insert this buffered property.</param>
			// Token: 0x06000A9F RID: 2719 RVA: 0x00023690 File Offset: 0x00021890
			internal void InsertAfter(BufferingJsonReader.BufferedNode node)
			{
				BufferingJsonReader.BufferedNode previous = this.PropertyNameNode.Previous;
				BufferingJsonReader.BufferedNode bufferedNode = this.EndOfPropertyValueNode.Next;
				previous.Next = bufferedNode;
				bufferedNode.Previous = previous;
				bufferedNode = node.Next;
				node.Next = this.PropertyNameNode;
				this.PropertyNameNode.Previous = node;
				this.EndOfPropertyValueNode.Next = bufferedNode;
				if (bufferedNode != null)
				{
					bufferedNode.Previous = this.EndOfPropertyValueNode;
				}
			}
		}
	}
}
