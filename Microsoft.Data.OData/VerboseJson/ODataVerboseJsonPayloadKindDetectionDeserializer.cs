using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Json;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.VerboseJson
{
	/// <summary>
	/// OData Verbose JSON deserializer for detecting the payload kind of a JSON payload.
	/// </summary>
	// Token: 0x020001BA RID: 442
	internal sealed class ODataVerboseJsonPayloadKindDetectionDeserializer : ODataVerboseJsonPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="verboseJsonInputContext">The Verbose JSON input context to read from.</param>
		// Token: 0x06000DC3 RID: 3523 RVA: 0x0003025F File Offset: 0x0002E45F
		internal ODataVerboseJsonPayloadKindDetectionDeserializer(ODataVerboseJsonInputContext verboseJsonInputContext)
			: base(verboseJsonInputContext)
		{
		}

		/// <summary>
		/// Detects the payload kind(s).
		/// </summary>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000DC4 RID: 3524 RVA: 0x00030278 File Offset: 0x0002E478
		internal IEnumerable<ODataPayloadKind> DetectPayloadKind()
		{
			this.detectedPayloadKinds.Clear();
			base.JsonReader.DisableInStreamErrorDetection = true;
			IEnumerable<ODataPayloadKind> enumerable;
			try
			{
				base.ReadPayloadStart(false);
				JsonNodeType nodeType = base.JsonReader.NodeType;
				if (nodeType == JsonNodeType.StartObject)
				{
					base.JsonReader.ReadStartObject();
					int num = 0;
					while (base.JsonReader.NodeType == JsonNodeType.Property)
					{
						string text = base.JsonReader.ReadPropertyName();
						num++;
						if (string.CompareOrdinal("__metadata", text) == 0)
						{
							this.ProcessMetadataPropertyValue();
							break;
						}
						if (num == 1)
						{
							this.AddPayloadKinds(new ODataPayloadKind[]
							{
								ODataPayloadKind.Property,
								ODataPayloadKind.Entry,
								ODataPayloadKind.Parameter
							});
							ODataError odataError;
							if (string.CompareOrdinal("uri", text) == 0 && base.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
							{
								this.AddPayloadKinds(new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLink });
							}
							else if (string.CompareOrdinal("error", text) == 0 && base.JsonReader.StartBufferingAndTryToReadInStreamErrorPropertyValue(out odataError))
							{
								this.AddPayloadKinds(new ODataPayloadKind[] { ODataPayloadKind.Error });
							}
						}
						else if (num == 2)
						{
							this.RemovePayloadKinds(new ODataPayloadKind[]
							{
								ODataPayloadKind.Property,
								ODataPayloadKind.EntityReferenceLink,
								ODataPayloadKind.Error
							});
						}
						if (string.CompareOrdinal("results", text) == 0 && base.JsonReader.NodeType == JsonNodeType.StartArray)
						{
							this.DetectStartArrayPayloadKind(false);
						}
						else if (base.ReadingResponse && string.CompareOrdinal("EntitySets", text) == 0 && base.JsonReader.NodeType == JsonNodeType.StartArray)
						{
							this.ProcessEntitySetsArray();
						}
						base.JsonReader.SkipValue();
					}
					if (num == 0)
					{
						this.AddPayloadKinds(new ODataPayloadKind[]
						{
							ODataPayloadKind.Entry,
							ODataPayloadKind.Parameter
						});
					}
				}
				else if (nodeType == JsonNodeType.StartArray)
				{
					this.DetectStartArrayPayloadKind(true);
				}
				enumerable = this.detectedPayloadKinds;
			}
			catch (ODataException)
			{
				enumerable = Enumerable.Empty<ODataPayloadKind>();
			}
			finally
			{
				base.JsonReader.DisableInStreamErrorDetection = false;
			}
			return enumerable;
		}

		/// <summary>
		/// Detects whether a JSON payload where the current node is a start array node represents
		/// a feed, a set of entity reference links, a collection or a combination of them.
		/// </summary>
		/// <param name="isTopLevel">true if the array is a top-level array; if it is a property value false.</param>
		/// <remarks>
		/// This method does not move the reader.
		/// Pre-Condition:  JsonNodeType.StartArray         The StartArray node of the feed or entity reference links array (if at the top-level)
		/// Post-Condition: JsonNodeType.StartArray         The StartArray node of the feed or entity reference links array (if at the top-level)
		/// </remarks>
		// Token: 0x06000DC5 RID: 3525 RVA: 0x0003048C File Offset: 0x0002E68C
		private void DetectStartArrayPayloadKind(bool isTopLevel)
		{
			if (!isTopLevel)
			{
				this.AddPayloadKinds(new ODataPayloadKind[] { ODataPayloadKind.Property });
			}
			base.JsonReader.StartBuffering();
			try
			{
				base.JsonReader.ReadStartArray();
				JsonNodeType nodeType = base.JsonReader.NodeType;
				if (nodeType != JsonNodeType.StartObject)
				{
					switch (nodeType)
					{
					case JsonNodeType.EndArray:
						this.AddPayloadKinds(new ODataPayloadKind[]
						{
							ODataPayloadKind.Feed,
							ODataPayloadKind.Collection,
							ODataPayloadKind.EntityReferenceLinks
						});
						break;
					case JsonNodeType.PrimitiveValue:
						this.AddPayloadKinds(new ODataPayloadKind[] { ODataPayloadKind.Collection });
						break;
					}
				}
				else
				{
					base.JsonReader.ReadStartObject();
					bool flag = false;
					int num = 0;
					while (base.JsonReader.NodeType == JsonNodeType.Property)
					{
						string text = base.JsonReader.ReadPropertyName();
						num++;
						if (num > 1)
						{
							break;
						}
						if (string.CompareOrdinal("uri", text) == 0 && base.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
						{
							flag = true;
						}
						base.JsonReader.SkipValue();
					}
					this.AddPayloadKinds(new ODataPayloadKind[]
					{
						ODataPayloadKind.Feed,
						ODataPayloadKind.Collection
					});
					if (flag && num == 1)
					{
						this.AddPayloadKinds(new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLinks });
					}
				}
			}
			finally
			{
				base.JsonReader.StopBuffering();
			}
		}

		/// <summary>
		/// Read the value of the __metadata property and compute the payload kind based on the type name.
		/// </summary>
		/// <remarks>This method checks whether it can determine the type kind from the type name; if we
		/// find a primitive or collection type we set the result to empty since such payloads are not supported.
		/// Otherwise we'll treat the payload as an entry since top-level complex values are not supported either.
		/// Pre-Condition:  Any                             The first node of the __metadata property value
		/// Post-Condition: Property or EndObject           This method reads the entire value of the __metadata object and positions
		///                                                 the reader on the next property or on the EndObject node if this is the last property.
		/// </remarks>
		// Token: 0x06000DC6 RID: 3526 RVA: 0x000305E4 File Offset: 0x0002E7E4
		private void ProcessMetadataPropertyValue()
		{
			this.detectedPayloadKinds.Clear();
			string text = base.ReadTypeNameFromMetadataPropertyValue();
			EdmTypeKind edmTypeKind = EdmTypeKind.None;
			if (text != null)
			{
				MetadataUtils.ResolveTypeNameForRead(EdmCoreModel.Instance, null, text, base.MessageReaderSettings.ReaderBehavior, base.Version, out edmTypeKind);
			}
			if (edmTypeKind == EdmTypeKind.Primitive || edmTypeKind == EdmTypeKind.Collection)
			{
				return;
			}
			this.detectedPayloadKinds.Add(ODataPayloadKind.Entry);
		}

		/// <summary>
		/// Process the array value of an 'EntitySets' property to determine whether it should be treated as service document payload.
		/// </summary>
		/// <remarks>
		/// This method does not move the Json reader.
		/// Pre-Condition:  StartArray                      The start of the array value of the 'EntitySets' property
		/// Post-Condition: StartArray                      The start of the array value of the 'EntitySets' property
		/// </remarks>
		// Token: 0x06000DC7 RID: 3527 RVA: 0x00030640 File Offset: 0x0002E840
		private void ProcessEntitySetsArray()
		{
			base.JsonReader.StartBuffering();
			try
			{
				base.JsonReader.ReadStartArray();
				if (base.JsonReader.NodeType == JsonNodeType.EndArray || base.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
				{
					this.AddPayloadKinds(new ODataPayloadKind[] { ODataPayloadKind.ServiceDocument });
				}
			}
			finally
			{
				base.JsonReader.StopBuffering();
			}
		}

		/// <summary>
		/// Adds the set of specified payload kinds to the detected payload kinds (if the specified 
		/// payload kinds are valid for the current request/response).
		/// </summary>
		/// <param name="payloadKinds">The payload kinds to add.</param>
		// Token: 0x06000DC8 RID: 3528 RVA: 0x000306B0 File Offset: 0x0002E8B0
		private void AddPayloadKinds(params ODataPayloadKind[] payloadKinds)
		{
			this.AddOrRemovePayloadKinds(new Func<ODataPayloadKind, bool>(this.detectedPayloadKinds.Add), payloadKinds);
		}

		/// <summary>
		/// Removes the set of specified payload kinds from the detected payload kinds (if the specified 
		/// payload kinds are valid for the current request/response).
		/// </summary>
		/// <param name="payloadKinds">The payload kinds to remove.</param>
		// Token: 0x06000DC9 RID: 3529 RVA: 0x000306CA File Offset: 0x0002E8CA
		private void RemovePayloadKinds(params ODataPayloadKind[] payloadKinds)
		{
			this.AddOrRemovePayloadKinds(new Func<ODataPayloadKind, bool>(this.detectedPayloadKinds.Remove), payloadKinds);
		}

		/// <summary>
		/// Adds or removes the set of specified payload kinds to/from the detected payload kinds (if the specified 
		/// payload kinds are valid for the current request/response).
		/// </summary>
		/// <param name="addOrRemoveAction">The function that implements the 'Add' or 'Remove' action.</param>
		/// <param name="payloadKinds">The payload kinds to add/remove.</param>
		// Token: 0x06000DCA RID: 3530 RVA: 0x000306E4 File Offset: 0x0002E8E4
		private void AddOrRemovePayloadKinds(Func<ODataPayloadKind, bool> addOrRemoveAction, params ODataPayloadKind[] payloadKinds)
		{
			foreach (ODataPayloadKind odataPayloadKind in payloadKinds)
			{
				if (ODataUtilsInternal.IsPayloadKindSupported(odataPayloadKind, !base.ReadingResponse))
				{
					addOrRemoveAction(odataPayloadKind);
				}
			}
		}

		/// <summary>The set of detected payload kinds.</summary>
		// Token: 0x04000495 RID: 1173
		private readonly HashSet<ODataPayloadKind> detectedPayloadKinds = new HashSet<ODataPayloadKind>(EqualityComparer<ODataPayloadKind>.Default);
	}
}
