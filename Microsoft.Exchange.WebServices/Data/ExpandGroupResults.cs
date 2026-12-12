using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the results of an ExpandGroup operation.
	/// </summary>
	// Token: 0x02000294 RID: 660
	public sealed class ExpandGroupResults : IEnumerable<EmailAddress>, IEnumerable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ExpandGroupResults" /> class.
		/// </summary>
		// Token: 0x06001746 RID: 5958 RVA: 0x0003F6D4 File Offset: 0x0003E6D4
		internal ExpandGroupResults()
		{
		}

		/// <summary>
		/// Gets the number of members that were returned by the ExpandGroup operation. Count might be
		/// less than the total number of members in the group, in which case the value of the
		/// IncludesAllMembers is false.
		/// </summary>
		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x0003F6E7 File Offset: 0x0003E6E7
		public int Count
		{
			get
			{
				return this.members.Count;
			}
		}

		/// <summary>
		/// Gets a value indicating whether all the members of the group have been returned by ExpandGroup.
		/// </summary>
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001748 RID: 5960 RVA: 0x0003F6F4 File Offset: 0x0003E6F4
		public bool IncludesAllMembers
		{
			get
			{
				return this.includesAllMembers;
			}
		}

		/// <summary>
		/// Gets the members of the expanded group.
		/// </summary>
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x0003F6FC File Offset: 0x0003E6FC
		public Collection<EmailAddress> Members
		{
			get
			{
				return this.members;
			}
		}

		/// <summary>
		/// Gets an enumerator that iterates through the elements of the collection.
		/// </summary>
		/// <returns>An IEnumerator for the collection.</returns>
		// Token: 0x0600174A RID: 5962 RVA: 0x0003F704 File Offset: 0x0003E704
		public IEnumerator<EmailAddress> GetEnumerator()
		{
			return this.members.GetEnumerator();
		}

		/// <summary>
		/// Gets an enumerator that iterates through the elements of the collection.
		/// </summary>
		/// <returns>An IEnumerator for the collection.</returns>
		// Token: 0x0600174B RID: 5963 RVA: 0x0003F711 File Offset: 0x0003E711
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.members.GetEnumerator();
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x0600174C RID: 5964 RVA: 0x0003F720 File Offset: 0x0003E720
		internal void LoadFromXml(EwsServiceXmlReader reader)
		{
			reader.ReadStartElement(XmlNamespace.Messages, "DLExpansion");
			if (!reader.IsEmptyElement)
			{
				int num = reader.ReadAttributeValue<int>("TotalItemsInView");
				this.includesAllMembers = reader.ReadAttributeValue<bool>("IncludesLastItemInRange");
				for (int i = 0; i < num; i++)
				{
					EmailAddress emailAddress = new EmailAddress();
					reader.ReadStartElement(XmlNamespace.Types, "Mailbox");
					emailAddress.LoadFromXml(reader, "Mailbox");
					this.members.Add(emailAddress);
				}
				reader.ReadEndElement(XmlNamespace.Messages, "DLExpansion");
			}
		}

		/// <summary>
		/// True, if all members are returned.
		/// EWS always returns true on ExpandDL, i.e. all members are returned.
		/// </summary>
		// Token: 0x0400134E RID: 4942
		private bool includesAllMembers;

		/// <summary>
		/// DL members.
		/// </summary>
		// Token: 0x0400134F RID: 4943
		private Collection<EmailAddress> members = new Collection<EmailAddress>();
	}
}
