using System;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// To cache the entity instance as annotation for firing ReadingEntity event
	/// </summary>
	// Token: 0x02000074 RID: 116
	internal sealed class ReadingEntityInfo
	{
		/// <summary>
		/// Creates a new instance of ReadingEntityInfo
		/// </summary>
		/// <param name="payload">XElement containing the entry payload.</param>
		/// <param name="uri">base uri for the entry payload.</param>
		// Token: 0x060003D7 RID: 983 RVA: 0x000105A7 File Offset: 0x0000E7A7
		internal ReadingEntityInfo(XElement payload, Uri uri)
		{
			this.EntryPayload = payload;
			this.BaseUri = uri;
		}

		/// <summary>
		/// Returns the new XmlReader to cache the payload for firing ReadingEntity event.
		/// </summary>
		/// <param name="entry">ODataEntry instance that is currently getting deserialized.</param>
		/// <param name="entryReader">XmlReader that is used to read the payload.</param>
		/// <param name="baseUri">BaseUri for the entry payload.</param>
		/// <returns>XmlReader instance that needs to be used to read the payload for the given odataentry.</returns>
		// Token: 0x060003D8 RID: 984 RVA: 0x000105C0 File Offset: 0x0000E7C0
		internal static XmlReader BufferAndCacheEntryPayload(ODataEntry entry, XmlReader entryReader, Uri baseUri)
		{
			XElement xelement = XElement.Load(entryReader.ReadSubtree(), LoadOptions.None);
			entryReader.Read();
			entry.SetAnnotation<ReadingEntityInfo>(new ReadingEntityInfo(xelement, baseUri));
			XmlReader xmlReader = xelement.CreateReader();
			xmlReader.Read();
			return xmlReader;
		}

		/// <summary>XDocument instance to cache the payload.</summary>
		// Token: 0x040002B7 RID: 695
		internal readonly XElement EntryPayload;

		/// <summary>BaseUri for the entry payload.</summary>
		// Token: 0x040002B8 RID: 696
		internal readonly Uri BaseUri;
	}
}
