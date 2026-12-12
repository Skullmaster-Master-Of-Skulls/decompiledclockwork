using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Holds information about stream.
	/// </summary>
	// Token: 0x02000124 RID: 292
	public sealed class StreamDescriptor : Descriptor
	{
		/// <summary>
		/// Creates a StreamDescriptor class with the given name and other information
		/// </summary>
		/// <param name="name">name of the stream.</param>
		/// <param name="entityDescriptor">instance of entity descriptor that contains this stream.</param>
		// Token: 0x060009B6 RID: 2486 RVA: 0x00027C41 File Offset: 0x00025E41
		internal StreamDescriptor(string name, EntityDescriptor entityDescriptor)
			: base(EntityStates.Unchanged)
		{
			this.streamLink = new DataServiceStreamLink(name);
			this.entityDescriptor = entityDescriptor;
		}

		/// <summary>
		/// Creates a StreamDescriptor class for the default stream (MR) associated with an entity.
		/// </summary>
		/// <param name="entityDescriptor">instance of entity descriptor that contains this stream.</param>
		// Token: 0x060009B7 RID: 2487 RVA: 0x00027C5D File Offset: 0x00025E5D
		internal StreamDescriptor(EntityDescriptor entityDescriptor)
			: base(EntityStates.Unchanged)
		{
			this.streamLink = new DataServiceStreamLink(null);
			this.entityDescriptor = entityDescriptor;
		}

		/// <summary>The <see cref="T:System.Data.Services.Client.DataServiceStreamLink" /> that represents the binary resource stream.</summary>
		/// <returns>Returns <see cref="T:System.Data.Services.Client.DataServiceStreamLink" />.</returns>
		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x00027C79 File Offset: 0x00025E79
		public DataServiceStreamLink StreamLink
		{
			get
			{
				return this.streamLink;
			}
		}

		/// <summary>The <see cref="T:System.Data.Services.Client.EntityDescriptor" /> that represents the entity to which the named resource stream belongs.</summary>
		/// <returns>The <see cref="T:System.Data.Services.Client.EntityDescriptor" /> of the entity.</returns>
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00027C81 File Offset: 0x00025E81
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x00027C89 File Offset: 0x00025E89
		public EntityDescriptor EntityDescriptor
		{
			get
			{
				return this.entityDescriptor;
			}
			set
			{
				this.entityDescriptor = value;
			}
		}

		/// <summary>
		/// Returns the name of the stream.
		/// </summary>
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x00027C92 File Offset: 0x00025E92
		internal string Name
		{
			get
			{
				return this.streamLink.Name;
			}
		}

		/// <summary>
		/// Returns the URI to get the named stream.
		/// </summary>
		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00027C9F File Offset: 0x00025E9F
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00027CAC File Offset: 0x00025EAC
		internal Uri SelfLink
		{
			get
			{
				return this.streamLink.SelfLink;
			}
			set
			{
				this.streamLink.SelfLink = value;
			}
		}

		/// <summary>
		/// Returns the URI to update the named stream.
		/// </summary>
		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00027CBA File Offset: 0x00025EBA
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00027CC7 File Offset: 0x00025EC7
		internal Uri EditLink
		{
			get
			{
				return this.streamLink.EditLink;
			}
			set
			{
				this.streamLink.EditLink = value;
			}
		}

		/// <summary>
		/// Returns the content type of the named stream.
		/// </summary>
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00027CD5 File Offset: 0x00025ED5
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x00027CE2 File Offset: 0x00025EE2
		internal string ContentType
		{
			get
			{
				return this.streamLink.ContentType;
			}
			set
			{
				this.streamLink.ContentType = value;
			}
		}

		/// <summary>
		/// Returns the etag for the named stream.
		/// </summary>
		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00027CF0 File Offset: 0x00025EF0
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x00027CFD File Offset: 0x00025EFD
		internal string ETag
		{
			get
			{
				return this.streamLink.ETag;
			}
			set
			{
				this.streamLink.ETag = value;
			}
		}

		/// <summary>
		/// Returns the stream associated with this name.
		/// </summary>
		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00027D0B File Offset: 0x00025F0B
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x00027D13 File Offset: 0x00025F13
		internal DataServiceSaveStream SaveStream { get; set; }

		/// <summary>return true, since this class represents entity descriptor.</summary>
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00027D1C File Offset: 0x00025F1C
		internal override DescriptorKind DescriptorKind
		{
			get
			{
				return DescriptorKind.NamedStream;
			}
		}

		/// <summary>
		/// Transient named stream info, if there are responses which hasn't been fully processed yet.
		/// </summary>
		// Token: 0x17000257 RID: 599
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00027D1F File Offset: 0x00025F1F
		internal StreamDescriptor TransientNamedStreamInfo
		{
			set
			{
				if (this.transientNamedStreamInfo == null)
				{
					this.transientNamedStreamInfo = value;
					return;
				}
				StreamDescriptor.MergeStreamDescriptor(this.transientNamedStreamInfo, value);
			}
		}

		/// <summary>
		/// Merge the information from the new stream info into the existing one.
		/// </summary>
		/// <param name="existingStreamDescriptor">stream info into which the data needs to be merged.</param>
		/// <param name="newStreamDescriptor">stream info which contains the latest data.</param>
		// Token: 0x060009C8 RID: 2504 RVA: 0x00027D40 File Offset: 0x00025F40
		internal static void MergeStreamDescriptor(StreamDescriptor existingStreamDescriptor, StreamDescriptor newStreamDescriptor)
		{
			if (newStreamDescriptor.SelfLink != null)
			{
				existingStreamDescriptor.SelfLink = newStreamDescriptor.SelfLink;
			}
			if (newStreamDescriptor.EditLink != null)
			{
				existingStreamDescriptor.EditLink = newStreamDescriptor.EditLink;
			}
			if (newStreamDescriptor.ContentType != null)
			{
				existingStreamDescriptor.ContentType = newStreamDescriptor.ContentType;
			}
			if (newStreamDescriptor.ETag != null)
			{
				existingStreamDescriptor.ETag = newStreamDescriptor.ETag;
			}
		}

		/// <summary>
		/// clears all the changes - like closes the save stream, clears the transient entity descriptor.
		/// This method is called when the client is done with sending all the pending requests.
		/// </summary>
		// Token: 0x060009C9 RID: 2505 RVA: 0x00027DA9 File Offset: 0x00025FA9
		internal override void ClearChanges()
		{
			this.transientNamedStreamInfo = null;
			this.CloseSaveStream();
		}

		/// <summary>return the most recent edit link for the named stream</summary>
		/// <returns>the uri to edit the named stream.</returns>
		// Token: 0x060009CA RID: 2506 RVA: 0x00027DB8 File Offset: 0x00025FB8
		internal Uri GetLatestEditLink()
		{
			if (this.transientNamedStreamInfo != null && this.transientNamedStreamInfo.EditLink != null)
			{
				return this.transientNamedStreamInfo.EditLink;
			}
			return this.EditLink;
		}

		/// <summary>return the most recent etag for the named stream</summary>
		/// <returns>the etag for the named stream.</returns>
		// Token: 0x060009CB RID: 2507 RVA: 0x00027DE7 File Offset: 0x00025FE7
		internal string GetLatestETag()
		{
			if (this.transientNamedStreamInfo != null && this.transientNamedStreamInfo.ETag != null)
			{
				return this.transientNamedStreamInfo.ETag;
			}
			return this.ETag;
		}

		/// <summary>
		/// Closes the save stream if there's any and sets it to null
		/// </summary>
		// Token: 0x060009CC RID: 2508 RVA: 0x00027E10 File Offset: 0x00026010
		internal void CloseSaveStream()
		{
			if (this.SaveStream != null)
			{
				DataServiceSaveStream saveStream = this.SaveStream;
				this.SaveStream = null;
				saveStream.Close();
			}
		}

		/// <summary>
		/// The Data service stream link object
		/// </summary>
		// Token: 0x0400059C RID: 1436
		private DataServiceStreamLink streamLink;

		/// <summary>entity descriptor refering the parent entity.</summary>
		// Token: 0x0400059D RID: 1437
		private EntityDescriptor entityDescriptor;

		/// <summary>
		/// transient named stream info, which contains metadata from the response which has not been materialized yet.
		/// </summary>
		// Token: 0x0400059E RID: 1438
		private StreamDescriptor transientNamedStreamInfo;
	}
}
