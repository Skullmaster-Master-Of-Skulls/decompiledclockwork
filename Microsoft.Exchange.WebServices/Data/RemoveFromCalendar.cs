using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a response object created to remove a calendar item from a meeting cancellation.
	/// </summary>
	// Token: 0x020001A8 RID: 424
	[ServiceObjectDefinition("RemoveItem", ReturnedByServer = false)]
	internal sealed class RemoveFromCalendar : ServiceObject
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.RemoveFromCalendar" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		// Token: 0x0600145E RID: 5214 RVA: 0x000374B0 File Offset: 0x000364B0
		internal RemoveFromCalendar(Item referenceItem)
			: base(referenceItem.Service)
		{
			EwsUtilities.Assert(referenceItem != null, "RemoveFromCalendar.ctor", "referenceItem is null");
			referenceItem.ThrowIfThisIsNew();
			this.referenceItem = referenceItem;
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600145F RID: 5215 RVA: 0x000374E1 File Offset: 0x000364E1
		internal override ServiceObjectSchema GetSchema()
		{
			return ResponseObjectSchema.Instance;
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x06001460 RID: 5216 RVA: 0x000374E8 File Offset: 0x000364E8
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Loads the specified set of properties on the object.
		/// </summary>
		/// <param name="propertySet">The properties to load.</param>
		// Token: 0x06001461 RID: 5217 RVA: 0x000374EB File Offset: 0x000364EB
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
		// Token: 0x06001462 RID: 5218 RVA: 0x000374F2 File Offset: 0x000364F2
		internal override void InternalDelete(DeleteMode deleteMode, SendCancellationsMode? sendCancellationsMode, AffectedTaskOccurrence? affectedTaskOccurrences)
		{
			throw new NotSupportedException();
		}

		/// <summary>
		/// Create response object.
		/// </summary>
		/// <param name="parentFolderId">The parent folder id.</param>
		/// <param name="messageDisposition">The message disposition.</param>
		/// <returns>A list of items that were created or modified as a results of this operation.</returns>
		// Token: 0x06001463 RID: 5219 RVA: 0x000374F9 File Offset: 0x000364F9
		internal List<Item> InternalCreate(FolderId parentFolderId, MessageDisposition? messageDisposition)
		{
			((ItemId)base.PropertyBag[ResponseObjectSchema.ReferenceItemId]).Assign(this.referenceItem.Id);
			return base.Service.InternalCreateResponseObject(this, parentFolderId, messageDisposition);
		}

		// Token: 0x04000A0D RID: 2573
		private Item referenceItem;
	}
}
