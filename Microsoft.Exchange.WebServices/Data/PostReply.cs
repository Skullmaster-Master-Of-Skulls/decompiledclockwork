using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a reply to a post item.
	/// </summary>
	// Token: 0x020001A7 RID: 423
	[ServiceObjectDefinition("PostReplyItem", ReturnedByServer = false)]
	public sealed class PostReply : ServiceObject
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PostReply" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		// Token: 0x0600144F RID: 5199 RVA: 0x00037309 File Offset: 0x00036309
		internal PostReply(Item referenceItem)
			: base(referenceItem.Service)
		{
			EwsUtilities.Assert(referenceItem != null, "PostReply.ctor", "referenceItem is null");
			referenceItem.ThrowIfThisIsNew();
			this.referenceItem = referenceItem;
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x06001450 RID: 5200 RVA: 0x0003733A File Offset: 0x0003633A
		internal override ServiceObjectSchema GetSchema()
		{
			return PostReplySchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x06001451 RID: 5201 RVA: 0x00037341 File Offset: 0x00036341
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Create a PostItem response.
		/// </summary>
		/// <param name="parentFolderId">The parent folder id.</param>
		/// <param name="messageDisposition">The message disposition.</param>
		/// <returns>Created PostItem.</returns>
		// Token: 0x06001452 RID: 5202 RVA: 0x00037344 File Offset: 0x00036344
		internal PostItem InternalCreate(FolderId parentFolderId, MessageDisposition? messageDisposition)
		{
			((ItemId)base.PropertyBag[ResponseObjectSchema.ReferenceItemId]).Assign(this.referenceItem.Id);
			List<Item> list = base.Service.InternalCreateResponseObject(this, parentFolderId, messageDisposition);
			PostItem postItem = EwsUtilities.FindFirstItemOfType<PostItem>(list);
			EwsUtilities.Assert(postItem != null, "PostReply.InternalCreate", "postItem is null. The CreateItem call did not return the expected PostItem.");
			return postItem;
		}

		/// <summary>
		/// Loads the specified set of properties on the object.
		/// </summary>
		/// <param name="propertySet">The properties to load.</param>
		// Token: 0x06001453 RID: 5203 RVA: 0x000373A3 File Offset: 0x000363A3
		internal override void InternalLoad(PropertySet propertySet)
		{
			throw new InvalidOperationException(Strings.LoadingThisObjectTypeNotSupported);
		}

		/// <summary>
		/// Deletes the object.
		/// </summary>
		/// <param name="deleteMode">The deletion mode.</param>
		/// <param name="sendCancellationsMode">Indicates whether meeting cancellation messages should be sent.</param>
		/// <param name="affectedTaskOccurrences">Indicate which occurrence of a recurring task should be deleted.</param>
		// Token: 0x06001454 RID: 5204 RVA: 0x000373B4 File Offset: 0x000363B4
		internal override void InternalDelete(DeleteMode deleteMode, SendCancellationsMode? sendCancellationsMode, AffectedTaskOccurrence? affectedTaskOccurrences)
		{
			throw new InvalidOperationException(Strings.DeletingThisObjectTypeNotAuthorized);
		}

		/// <summary>
		/// Saves the post reply in the same folder as the original post item. Calling this method results in a call to EWS.
		/// </summary>
		/// <returns>A PostItem representing the posted reply.</returns>
		// Token: 0x06001455 RID: 5205 RVA: 0x000373C8 File Offset: 0x000363C8
		public PostItem Save()
		{
			return this.InternalCreate(null, null);
		}

		/// <summary>
		/// Saves the post reply in the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderId">The Id of the folder in which to save the post reply.</param>
		/// <returns>A PostItem representing the posted reply.</returns>
		// Token: 0x06001456 RID: 5206 RVA: 0x000373E8 File Offset: 0x000363E8
		public PostItem Save(FolderId destinationFolderId)
		{
			EwsUtilities.ValidateParam(destinationFolderId, "destinationFolderId");
			return this.InternalCreate(destinationFolderId, null);
		}

		/// <summary>
		/// Saves the post reply in a specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderName">The name of the folder in which to save the post reply.</param>
		/// <returns>A PostItem representing the posted reply.</returns>
		// Token: 0x06001457 RID: 5207 RVA: 0x00037410 File Offset: 0x00036410
		public PostItem Save(WellKnownFolderName destinationFolderName)
		{
			return this.InternalCreate(new FolderId(destinationFolderName), null);
		}

		/// <summary>
		/// Gets or sets the subject of the post reply.
		/// </summary>
		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x00037432 File Offset: 0x00036432
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x00037449 File Offset: 0x00036449
		public string Subject
		{
			get
			{
				return (string)base.PropertyBag[ItemSchema.Subject];
			}
			set
			{
				base.PropertyBag[ItemSchema.Subject] = value;
			}
		}

		/// <summary>
		/// Gets or sets the body of the post reply.
		/// </summary>
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x0003745C File Offset: 0x0003645C
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x00037473 File Offset: 0x00036473
		public MessageBody Body
		{
			get
			{
				return (MessageBody)base.PropertyBag[ItemSchema.Body];
			}
			set
			{
				base.PropertyBag[ItemSchema.Body] = value;
			}
		}

		/// <summary>
		/// Gets or sets the body prefix that should be prepended to the original post item's body.
		/// </summary>
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x00037486 File Offset: 0x00036486
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x0003749D File Offset: 0x0003649D
		public MessageBody BodyPrefix
		{
			get
			{
				return (MessageBody)base.PropertyBag[ResponseObjectSchema.BodyPrefix];
			}
			set
			{
				base.PropertyBag[ResponseObjectSchema.BodyPrefix] = value;
			}
		}

		// Token: 0x04000A0C RID: 2572
		private Item referenceItem;
	}
}
