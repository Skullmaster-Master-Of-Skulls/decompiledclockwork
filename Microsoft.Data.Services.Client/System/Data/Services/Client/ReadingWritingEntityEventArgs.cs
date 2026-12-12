using System;
using System.Diagnostics;
using System.Xml.Linq;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Event args for the event fired during reading or writing of
	/// an entity serialization/deserialization
	/// </summary>
	// Token: 0x02000110 RID: 272
	public sealed class ReadingWritingEntityEventArgs : EventArgs
	{
		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="entity">The entity being (de)serialized</param>
		/// <param name="data">The ATOM entry data to/from the network</param>
		/// <param name="baseUri">The xml base of the feed or entry containing the current ATOM entry</param>
		// Token: 0x060008E8 RID: 2280 RVA: 0x00024BE7 File Offset: 0x00022DE7
		internal ReadingWritingEntityEventArgs(object entity, XElement data, Uri baseUri)
		{
			this.entity = entity;
			this.data = data;
			this.baseUri = baseUri;
		}

		/// <summary>Gets the object representation of data returned from the <see cref="P:System.Data.Services.Client.ReadingWritingEntityEventArgs.Data" /> property. </summary>
		/// <returns><see cref="T:System.Object" /> representation of the <see cref="P:System.Data.Services.Client.ReadingWritingEntityEventArgs.Data" /> property.</returns>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00024C04 File Offset: 0x00022E04
		public object Entity
		{
			get
			{
				return this.entity;
			}
		}

		/// <summary>Gets an entry or feed data represented as an <see cref="T:System.Xml.Linq.XElement" />.</summary>
		/// <returns>
		///   <see cref="T:System.Xml.Linq.XElement" />
		/// </returns>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00024C0C File Offset: 0x00022E0C
		public XElement Data
		{
			[DebuggerStepThrough]
			get
			{
				return this.data;
			}
		}

		/// <summary>Gets the base URI base of the entry or feed.</summary>
		/// <returns>Returns <see cref="T:System.Uri" />.</returns>
		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00024C14 File Offset: 0x00022E14
		public Uri BaseUri
		{
			[DebuggerStepThrough]
			get
			{
				return this.baseUri;
			}
		}

		/// <summary>The entity being (de)serialized</summary>
		// Token: 0x04000519 RID: 1305
		private object entity;

		/// <summary>The ATOM entry data to/from the network</summary>
		// Token: 0x0400051A RID: 1306
		private XElement data;

		/// <summary>The xml base of the feed or entry containing the current ATOM entry</summary>
		// Token: 0x0400051B RID: 1307
		private Uri baseUri;
	}
}
