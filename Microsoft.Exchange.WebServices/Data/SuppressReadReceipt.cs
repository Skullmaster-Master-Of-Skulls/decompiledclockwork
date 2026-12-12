using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a response object created to supress read receipts for an item.
	/// </summary>
	// Token: 0x020001AA RID: 426
	[ServiceObjectDefinition("SuppressReadReceipt", ReturnedByServer = false)]
	internal sealed class SuppressReadReceipt : ServiceObject
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.SuppressReadReceipt" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		// Token: 0x06001472 RID: 5234 RVA: 0x0003765E File Offset: 0x0003665E
		internal SuppressReadReceipt(Item referenceItem)
			: base(referenceItem.Service)
		{
			EwsUtilities.Assert(referenceItem != null, "SuppressReadReceipt.ctor", "referenceItem is null");
			referenceItem.ThrowIfThisIsNew();
			this.referenceItem = referenceItem;
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x06001473 RID: 5235 RVA: 0x0003768F File Offset: 0x0003668F
		internal override ServiceObjectSchema GetSchema()
		{
			return ResponseObjectSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x06001474 RID: 5236 RVA: 0x00037696 File Offset: 0x00036696
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Loads the specified set of properties on the object.
		/// </summary>
		/// <param name="propertySet">The properties to load.</param>
		// Token: 0x06001475 RID: 5237 RVA: 0x00037699 File Offset: 0x00036699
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
		// Token: 0x06001476 RID: 5238 RVA: 0x000376A0 File Offset: 0x000366A0
		internal override void InternalDelete(DeleteMode deleteMode, SendCancellationsMode? sendCancellationsMode, AffectedTaskOccurrence? affectedTaskOccurrences)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Create the response object.
		/// </summary>
		/// <param name="parentFolderId">The parent folder id.</param>
		/// <param name="messageDisposition">The message disposition.</param>
		// Token: 0x06001477 RID: 5239 RVA: 0x000376A7 File Offset: 0x000366A7
		internal void InternalCreate(FolderId parentFolderId, MessageDisposition? messageDisposition)
		{
			((ItemId)base.PropertyBag[ResponseObjectSchema.ReferenceItemId]).Assign(this.referenceItem.Id);
			base.Service.InternalCreateResponseObject(this, parentFolderId, messageDisposition);
		}

		// Token: 0x04000A0F RID: 2575
		private Item referenceItem;
	}
}
