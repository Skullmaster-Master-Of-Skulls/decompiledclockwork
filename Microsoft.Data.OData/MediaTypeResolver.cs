using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with the responsibility of resolving media types (MIME types) into formats and payload kinds.
	/// </summary>
	// Token: 0x020001B3 RID: 435
	internal sealed class MediaTypeResolver
	{
		/// <summary>
		/// Creates a new media type resolver for writers with the mappings for the specified version.
		/// </summary>
		/// <param name="version">The version used to write the payload.</param>
		// Token: 0x06000D76 RID: 3446 RVA: 0x0002E848 File Offset: 0x0002CA48
		private MediaTypeResolver(ODataVersion version)
		{
			this.version = version;
			this.mediaTypesForPayloadKind = MediaTypeResolver.CloneDefaultMediaTypes();
			if (this.version < ODataVersion.V3)
			{
				MediaTypeWithFormat mediaTypeWithFormat = new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonMediaType
				};
				this.AddForJsonPayloadKinds(mediaTypeWithFormat);
				return;
			}
			this.AddJsonLightMediaTypes();
		}

		/// <summary>
		/// Creates a new media type resolver for readers with the mappings for the specified version and behavior kind.
		/// </summary>
		/// <param name="version">The version used to read the payload.</param>
		/// <param name="formatBehaviorKind">The format behavior kind used.</param>
		// Token: 0x06000D77 RID: 3447 RVA: 0x0002E8A2 File Offset: 0x0002CAA2
		private MediaTypeResolver(ODataVersion version, ODataBehaviorKind formatBehaviorKind)
			: this(version)
		{
			if (this.version < ODataVersion.V3 && formatBehaviorKind == ODataBehaviorKind.WcfDataServicesClient)
			{
				this.AddV2ClientMediaTypes();
			}
		}

		/// <summary>
		/// Accesses the default media type resolver.
		/// </summary>
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x0002E8BE File Offset: 0x0002CABE
		public static MediaTypeResolver DefaultMediaTypeResolver
		{
			get
			{
				return MediaTypeResolver.MediaTypeResolverCache[ODataVersion.V1];
			}
		}

		/// <summary>
		/// Creates a new media type resolver for writers with the mappings for the specified version.
		/// </summary>
		/// <param name="version">The version used to write the payload.</param>
		/// <returns>A new media type resolver for readers with the mappings for the specified version and behavior kind.</returns>
		// Token: 0x06000D79 RID: 3449 RVA: 0x0002E8CB File Offset: 0x0002CACB
		internal static MediaTypeResolver GetWriterMediaTypeResolver(ODataVersion version)
		{
			return MediaTypeResolver.MediaTypeResolverCache[version];
		}

		/// <summary>
		/// Creates a new media type resolver for readers with the mappings for the specified version and behavior kind.
		/// </summary>
		/// <param name="version">The version used to read the payload.</param>
		/// <param name="formatBehaviorKind">The format behavior kind used.</param>
		/// <returns>A new media type resolver for readers with the mappings for the specified version and behavior kind.</returns>
		// Token: 0x06000D7A RID: 3450 RVA: 0x0002E8D8 File Offset: 0x0002CAD8
		internal static MediaTypeResolver CreateReaderMediaTypeResolver(ODataVersion version, ODataBehaviorKind formatBehaviorKind)
		{
			return new MediaTypeResolver(version, formatBehaviorKind);
		}

		/// <summary>
		/// Gets the supported media types and formats for the given payload kind.
		/// </summary>
		/// <param name="payloadKind">The payload kind to get media types for.</param>
		/// <returns>An array of media type / format pairs, sorted by priority.</returns>
		// Token: 0x06000D7B RID: 3451 RVA: 0x0002E8E1 File Offset: 0x0002CAE1
		internal IList<MediaTypeWithFormat> GetMediaTypesForPayloadKind(ODataPayloadKind payloadKind)
		{
			return this.mediaTypesForPayloadKind[(int)payloadKind];
		}

		/// <summary>
		/// Checks for an illegal media type that cannot be caught during content negotiation/resolution
		/// since it would match an unsupported media type.
		/// </summary>
		/// <param name="mediaType">The parsed media type to check.</param>
		/// <returns>true if the media type is illegal (and we should fail); otherwise false.</returns>
		// Token: 0x06000D7C RID: 3452 RVA: 0x0002E8EC File Offset: 0x0002CAEC
		internal bool IsIllegalMediaType(MediaType mediaType)
		{
			return this.version < ODataVersion.V3 && HttpUtils.CompareMediaTypeNames(mediaType.SubTypeName, "json") && HttpUtils.CompareMediaTypeNames(mediaType.TypeName, "application") && (mediaType.MediaTypeHasParameterWithValue("odata", "minimalmetadata") || mediaType.MediaTypeHasParameterWithValue("odata", "fullmetadata") || mediaType.MediaTypeHasParameterWithValue("odata", "nometadata"));
		}

		/// <summary>
		/// Clones the default media types.
		/// </summary>
		/// <returns>The cloned media type table.</returns>
		// Token: 0x06000D7D RID: 3453 RVA: 0x0002E960 File Offset: 0x0002CB60
		private static IList<MediaTypeWithFormat>[] CloneDefaultMediaTypes()
		{
			IList<MediaTypeWithFormat>[] array = new IList<MediaTypeWithFormat>[MediaTypeResolver.defaultMediaTypes.Length];
			for (int i = 0; i < MediaTypeResolver.defaultMediaTypes.Length; i++)
			{
				array[i] = new List<MediaTypeWithFormat>(MediaTypeResolver.defaultMediaTypes[i]);
			}
			return array;
		}

		/// <summary>
		/// Inserts the specified media type before the first occurrence of <paramref name="beforeFormat" />.
		/// </summary>
		/// <param name="mediaTypeList">The media type list to insert into.</param>
		/// <param name="mediaTypeToInsert">The media type to insert.</param>
		/// <param name="beforeFormat">The format of the media type before which <paramref name="mediaTypeToInsert" /> should be inserted.</param>
		// Token: 0x06000D7E RID: 3454 RVA: 0x0002E99C File Offset: 0x0002CB9C
		private static void AddMediaTypeEntryOrdered(IList<MediaTypeWithFormat> mediaTypeList, MediaTypeWithFormat mediaTypeToInsert, ODataFormat beforeFormat)
		{
			for (int i = 0; i < mediaTypeList.Count; i++)
			{
				if (mediaTypeList[i].Format == beforeFormat)
				{
					mediaTypeList.Insert(i, mediaTypeToInsert);
					return;
				}
			}
			mediaTypeList.Add(mediaTypeToInsert);
		}

		/// <summary>
		/// Configure the media type tables so that Json Light is the first JSON format in the table.
		/// </summary>
		/// <remarks>
		/// This is only used in V3 and beyond.
		/// </remarks>
		// Token: 0x06000D7F RID: 3455 RVA: 0x0002EAF4 File Offset: 0x0002CCF4
		private void AddJsonLightMediaTypes()
		{
			var anon = new <>f__AnonymousType0<string, string[]>[]
			{
				new
				{
					ParameterName = "odata",
					Values = new string[] { "minimalmetadata", "fullmetadata", "nometadata" }
				},
				new
				{
					ParameterName = "streaming",
					Values = new string[] { "true", "false" }
				}
			};
			LinkedList<MediaType> linkedList = new LinkedList<MediaType>();
			linkedList.AddFirst(MediaTypeResolver.ApplicationJsonMediaType);
			var anon2 = anon;
			for (int i = 0; i < anon2.Length; i++)
			{
				var anon3 = anon2[i];
				for (LinkedListNode<MediaType> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
				{
					MediaType value = linkedListNode.Value;
					foreach (string text in anon3.Values)
					{
						List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(value.Parameters ?? Enumerable.Empty<KeyValuePair<string, string>>())
						{
							new KeyValuePair<string, string>(anon3.ParameterName, text)
						};
						MediaType mediaType = new MediaType(value.TypeName, value.SubTypeName, list);
						linkedList.AddBefore(linkedListNode, mediaType);
					}
				}
			}
			foreach (MediaType mediaType2 in linkedList)
			{
				MediaTypeWithFormat mediaTypeWithFormat = new MediaTypeWithFormat
				{
					Format = ODataFormat.Json,
					MediaType = mediaType2
				};
				if (mediaType2 == MediaTypeResolver.ApplicationJsonMediaType)
				{
					this.AddForJsonPayloadKinds(mediaTypeWithFormat);
				}
				else
				{
					this.InsertForJsonPayloadKinds(mediaTypeWithFormat, ODataFormat.VerboseJson);
				}
			}
		}

		/// <summary>
		/// Adds the given media type/format for all the payload kinds which support JSON.
		/// </summary>
		/// <param name="mediaTypeWithFormat">The media type/format pair to add.</param>
		// Token: 0x06000D80 RID: 3456 RVA: 0x0002ECAC File Offset: 0x0002CEAC
		private void AddForJsonPayloadKinds(MediaTypeWithFormat mediaTypeWithFormat)
		{
			foreach (ODataPayloadKind odataPayloadKind in MediaTypeResolver.JsonPayloadKinds)
			{
				this.mediaTypesForPayloadKind[(int)odataPayloadKind].Add(mediaTypeWithFormat);
			}
		}

		/// <summary>
		/// Inserts the given media type/format for all the payload kinds which support JSON before the first media type with the given format.
		/// </summary>
		/// <param name="mediaTypeWithFormat">The media type/format pair to add.</param>
		/// <param name="beforeFormat">The format of the media type before which <paramref name="mediaTypeWithFormat" /> should be inserted.</param>
		// Token: 0x06000D81 RID: 3457 RVA: 0x0002ECE0 File Offset: 0x0002CEE0
		private void InsertForJsonPayloadKinds(MediaTypeWithFormat mediaTypeWithFormat, ODataFormat beforeFormat)
		{
			foreach (ODataPayloadKind odataPayloadKind in MediaTypeResolver.JsonPayloadKinds)
			{
				MediaTypeResolver.AddMediaTypeEntryOrdered(this.mediaTypesForPayloadKind[(int)odataPayloadKind], mediaTypeWithFormat, beforeFormat);
			}
		}

		/// <summary>
		/// Additional media types per payload kind for the WCF DS client on pre-v3 payloads.
		/// Anything that normally accepts application/atom+xml should also accept application/xml, and vice versa.
		/// </summary>
		// Token: 0x06000D82 RID: 3458 RVA: 0x0002ED14 File Offset: 0x0002CF14
		private void AddV2ClientMediaTypes()
		{
			MediaTypeWithFormat mediaTypeWithFormat = new MediaTypeWithFormat
			{
				Format = ODataFormat.Atom,
				MediaType = MediaTypeResolver.ApplicationAtomXmlMediaType
			};
			MediaTypeWithFormat mediaTypeWithFormat2 = new MediaTypeWithFormat
			{
				Format = ODataFormat.Atom,
				MediaType = MediaTypeResolver.ApplicationXmlMediaType
			};
			IList<MediaTypeWithFormat> list = this.mediaTypesForPayloadKind[0];
			list.Add(new MediaTypeWithFormat
			{
				Format = ODataFormat.Atom,
				MediaType = new MediaType("application", "xml", new KeyValuePair<string, string>[]
				{
					new KeyValuePair<string, string>("type", "feed")
				})
			});
			list.Add(mediaTypeWithFormat2);
			IList<MediaTypeWithFormat> list2 = this.mediaTypesForPayloadKind[1];
			list2.Add(new MediaTypeWithFormat
			{
				Format = ODataFormat.Atom,
				MediaType = new MediaType("application", "xml", new KeyValuePair<string, string>[]
				{
					new KeyValuePair<string, string>("type", "entry")
				})
			});
			list2.Add(mediaTypeWithFormat2);
			this.mediaTypesForPayloadKind[2].Add(mediaTypeWithFormat);
			this.mediaTypesForPayloadKind[3].Add(mediaTypeWithFormat);
			this.mediaTypesForPayloadKind[4].Add(mediaTypeWithFormat);
			this.mediaTypesForPayloadKind[7].Add(mediaTypeWithFormat);
			this.mediaTypesForPayloadKind[8].Add(mediaTypeWithFormat);
			this.mediaTypesForPayloadKind[9].Add(mediaTypeWithFormat);
			this.mediaTypesForPayloadKind[10].Add(mediaTypeWithFormat);
		}

		/// <summary>application/atom+xml media type</summary>
		// Token: 0x04000481 RID: 1153
		private static readonly MediaType ApplicationAtomXmlMediaType = new MediaType("application", "atom+xml");

		/// <summary>application/xml media type</summary>
		// Token: 0x04000482 RID: 1154
		private static readonly MediaType ApplicationXmlMediaType = new MediaType("application", "xml");

		/// <summary>text/xml media type</summary>
		// Token: 0x04000483 RID: 1155
		private static readonly MediaType TextXmlMediaType = new MediaType("text", "xml");

		/// <summary>application/json media type</summary>
		// Token: 0x04000484 RID: 1156
		private static readonly MediaType ApplicationJsonMediaType = new MediaType("application", "json");

		/// <summary>application/json;odata=verbose media type</summary>
		// Token: 0x04000485 RID: 1157
		private static readonly MediaType ApplicationJsonVerboseMediaType = new MediaType("application", "json", new KeyValuePair<string, string>[]
		{
			new KeyValuePair<string, string>("odata", "verbose")
		});

		/// <summary>
		/// An array that maps stores the supported media types for all <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> .
		/// </summary>
		/// <remarks>
		/// The set of supported media types is ordered (desc) by their precedence/priority with respect to (1) format and (2) media type.
		/// As a result the default media type for a given payloadKind is the first entry in the MediaTypeWithFormat array.
		/// </remarks>
		// Token: 0x04000486 RID: 1158
		private static readonly MediaTypeWithFormat[][] defaultMediaTypes = new MediaTypeWithFormat[][]
		{
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = new MediaType("application", "atom+xml", new KeyValuePair<string, string>[]
					{
						new KeyValuePair<string, string>("type", "feed")
					})
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationAtomXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = new MediaType("application", "atom+xml", new KeyValuePair<string, string>[]
					{
						new KeyValuePair<string, string>("type", "entry")
					})
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationAtomXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.TextXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.TextXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.TextXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.RawValue,
					MediaType = new MediaType("text", "plain")
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.RawValue,
					MediaType = new MediaType("application", "octet-stream")
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.TextXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = new MediaType("application", "atomsvc+xml")
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Metadata,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Atom,
					MediaType = MediaTypeResolver.ApplicationXmlMediaType
				},
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.Batch,
					MediaType = new MediaType("multipart", "mixed")
				}
			},
			new MediaTypeWithFormat[]
			{
				new MediaTypeWithFormat
				{
					Format = ODataFormat.VerboseJson,
					MediaType = MediaTypeResolver.ApplicationJsonVerboseMediaType
				}
			}
		};

		/// <summary>Cache for MediaTypeResolvers for each version.</summary>
		// Token: 0x04000487 RID: 1159
		private static readonly ODataVersionCache<MediaTypeResolver> MediaTypeResolverCache = new ODataVersionCache<MediaTypeResolver>((ODataVersion version) => new MediaTypeResolver(version));

		/// <summary>
		/// The version the media type resolver is used with.
		/// </summary>
		// Token: 0x04000488 RID: 1160
		private readonly ODataVersion version;

		/// <summary>
		/// Array of supported media types and formats for each payload kind.
		/// The index into the array matches the order of the ODataPayloadKind enum.
		/// </summary>
		// Token: 0x04000489 RID: 1161
		private readonly IList<MediaTypeWithFormat>[] mediaTypesForPayloadKind;

		/// <summary>
		/// The set of payload kinds which are supported for the JSON formats.
		/// </summary>
		// Token: 0x0400048A RID: 1162
		private static readonly ODataPayloadKind[] JsonPayloadKinds = new ODataPayloadKind[]
		{
			ODataPayloadKind.Feed,
			ODataPayloadKind.Entry,
			ODataPayloadKind.Property,
			ODataPayloadKind.EntityReferenceLink,
			ODataPayloadKind.EntityReferenceLinks,
			ODataPayloadKind.Collection,
			ODataPayloadKind.ServiceDocument,
			ODataPayloadKind.Error,
			ODataPayloadKind.Parameter
		};
	}
}
