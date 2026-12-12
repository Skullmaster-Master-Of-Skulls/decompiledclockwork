using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the base class for all responses that can be sent.
	/// </summary>
	/// <typeparam name="TMessage">Type of message.</typeparam>
	// Token: 0x020001A1 RID: 417
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class ResponseObject<TMessage> : ServiceObject where TMessage : EmailMessage
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ResponseObject`1" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		// Token: 0x0600141D RID: 5149 RVA: 0x00036F56 File Offset: 0x00035F56
		internal ResponseObject(Item referenceItem)
			: base(referenceItem.Service)
		{
			EwsUtilities.Assert(referenceItem != null, "ResponseObject.ctor", "referenceItem is null");
			referenceItem.ThrowIfThisIsNew();
			this.referenceItem = referenceItem;
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600141E RID: 5150 RVA: 0x00036F87 File Offset: 0x00035F87
		internal override ServiceObjectSchema GetSchema()
		{
			return ResponseObjectSchema.Instance;
		}

		/// <summary>
		/// Loads the specified set of properties on the object.
		/// </summary>
		/// <param name="propertySet">The properties to load.</param>
		// Token: 0x0600141F RID: 5151 RVA: 0x00036F8E File Offset: 0x00035F8E
		internal override void InternalLoad(PropertySet propertySet)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Deletes the object.
		/// </summary>
		/// <param name="deleteMode">The deletion mode.</param>
		/// <param name="sendCancellationsMode">Indicates whether meeting cancellation messages should be sent.</param>
		/// <param name="affectedTaskOccurrences">Indicate which occurrence of a recurring task should be deleted.</param>
		// Token: 0x06001420 RID: 5152 RVA: 0x00036F95 File Offset: 0x00035F95
		internal override void InternalDelete(DeleteMode deleteMode, SendCancellationsMode? sendCancellationsMode, AffectedTaskOccurrence? affectedTaskOccurrences)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Create the response object.
		/// </summary>
		/// <param name="destinationFolderId">The destination folder id.</param>
		/// <param name="messageDisposition">The message disposition.</param>
		/// <returns>The list of items returned by EWS.</returns>
		// Token: 0x06001421 RID: 5153 RVA: 0x00036F9C File Offset: 0x00035F9C
		internal List<Item> InternalCreate(FolderId destinationFolderId, MessageDisposition messageDisposition)
		{
			((ItemId)base.PropertyBag[ResponseObjectSchema.ReferenceItemId]).Assign(this.referenceItem.Id);
			return base.Service.InternalCreateResponseObject(this, destinationFolderId, new MessageDisposition?(messageDisposition));
		}

		/// <summary>
		/// Saves the response in the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderId">The Id of the folder in which to save the response.</param>
		/// <returns>A TMessage that represents the response.</returns>
		// Token: 0x06001422 RID: 5154 RVA: 0x00036FD6 File Offset: 0x00035FD6
		public TMessage Save(FolderId destinationFolderId)
		{
			EwsUtilities.ValidateParam(destinationFolderId, "destinationFolderId");
			return this.InternalCreate(destinationFolderId, MessageDisposition.SaveOnly)[0] as TMessage;
		}

		/// <summary>
		/// Saves the response in the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderName">The name of the folder in which to save the response.</param>
		/// <returns>A TMessage that represents the response.</returns>
		// Token: 0x06001423 RID: 5155 RVA: 0x00036FFB File Offset: 0x00035FFB
		public TMessage Save(WellKnownFolderName destinationFolderName)
		{
			return this.InternalCreate(new FolderId(destinationFolderName), MessageDisposition.SaveOnly)[0] as TMessage;
		}

		/// <summary>
		/// Saves the response in the Drafts folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <returns>A TMessage that represents the response.</returns>
		// Token: 0x06001424 RID: 5156 RVA: 0x0003701A File Offset: 0x0003601A
		public TMessage Save()
		{
			return this.InternalCreate(null, MessageDisposition.SaveOnly)[0] as TMessage;
		}

		/// <summary>
		/// Sends this response without saving a copy. Calling this method results in a call to EWS.
		/// </summary>
		// Token: 0x06001425 RID: 5157 RVA: 0x00037034 File Offset: 0x00036034
		public void Send()
		{
			this.InternalCreate(null, MessageDisposition.SendOnly);
		}

		/// <summary>
		/// Sends this response and saves a copy in the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderId">The Id of the folder in which to save the copy of the message.</param>
		// Token: 0x06001426 RID: 5158 RVA: 0x0003703F File Offset: 0x0003603F
		public void SendAndSaveCopy(FolderId destinationFolderId)
		{
			EwsUtilities.ValidateParam(destinationFolderId, "destinationFolderId");
			this.InternalCreate(destinationFolderId, MessageDisposition.SendAndSaveCopy);
		}

		/// <summary>
		/// Sends this response and saves a copy in the specified folder. Calling this method results in a call to EWS.
		/// </summary>
		/// <param name="destinationFolderName">The name of the folder in which to save the copy of the message.</param>
		// Token: 0x06001427 RID: 5159 RVA: 0x00037055 File Offset: 0x00036055
		public void SendAndSaveCopy(WellKnownFolderName destinationFolderName)
		{
			this.InternalCreate(new FolderId(destinationFolderName), MessageDisposition.SendAndSaveCopy);
		}

		/// <summary>
		/// Sends this response and saves a copy in the Sent Items folder. Calling this method results in a call to EWS.
		/// </summary>
		// Token: 0x06001428 RID: 5160 RVA: 0x00037065 File Offset: 0x00036065
		public void SendAndSaveCopy()
		{
			this.InternalCreate(null, MessageDisposition.SendAndSaveCopy);
		}

		/// <summary>
		/// Gets or sets a value indicating whether read receipts will be requested from recipients of this response.
		/// </summary>
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x00037070 File Offset: 0x00036070
		// (set) Token: 0x0600142A RID: 5162 RVA: 0x00037087 File Offset: 0x00036087
		public bool IsReadReceiptRequested
		{
			get
			{
				return (bool)base.PropertyBag[EmailMessageSchema.IsReadReceiptRequested];
			}
			set
			{
				base.PropertyBag[EmailMessageSchema.IsReadReceiptRequested] = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether delivery receipts should be sent to the sender.
		/// </summary>
		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x0003709F File Offset: 0x0003609F
		// (set) Token: 0x0600142C RID: 5164 RVA: 0x000370B6 File Offset: 0x000360B6
		public bool IsDeliveryReceiptRequested
		{
			get
			{
				return (bool)base.PropertyBag[EmailMessageSchema.IsDeliveryReceiptRequested];
			}
			set
			{
				base.PropertyBag[EmailMessageSchema.IsDeliveryReceiptRequested] = value;
			}
		}

		// Token: 0x04000A0A RID: 2570
		private Item referenceItem;
	}
}
