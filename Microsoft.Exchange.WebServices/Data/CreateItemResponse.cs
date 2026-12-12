using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the response to an individual item creation operation.
	/// </summary>
	// Token: 0x02000152 RID: 338
	internal sealed class CreateItemResponse : CreateItemResponseBase
	{
		/// <summary>
		/// Gets Item instance.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>Item.</returns>
		// Token: 0x0600104C RID: 4172 RVA: 0x0002FB47 File Offset: 0x0002EB47
		internal override Item GetObjectInstance(ExchangeService service, string xmlElementName)
		{
			return this.item;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CreateItemResponse" /> class.
		/// </summary>
		/// <param name="item">The item.</param>
		// Token: 0x0600104D RID: 4173 RVA: 0x0002FB4F File Offset: 0x0002EB4F
		internal CreateItemResponse(Item item)
		{
			this.item = item;
		}

		/// <summary>
		/// Clears the change log of the created folder if the creation succeeded.
		/// </summary>
		// Token: 0x0600104E RID: 4174 RVA: 0x0002FB5E File Offset: 0x0002EB5E
		internal override void Loaded()
		{
			if (base.Result == ServiceResult.Success)
			{
				this.item.ClearChangeLog();
			}
		}

		// Token: 0x04000997 RID: 2455
		private Item item;
	}
}
