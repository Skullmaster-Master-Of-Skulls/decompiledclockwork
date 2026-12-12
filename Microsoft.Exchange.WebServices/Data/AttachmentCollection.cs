using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an item's attachment collection.
	/// </summary>
	// Token: 0x02000038 RID: 56
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class AttachmentCollection : ComplexPropertyCollection<Attachment>, IOwnedProperty
	{
		/// <summary>
		/// Initializes a new instance of AttachmentCollection.
		/// </summary>
		// Token: 0x06000287 RID: 647 RVA: 0x0000A7DD File Offset: 0x000097DD
		internal AttachmentCollection()
		{
		}

		/// <summary>
		/// The owner of this attachment collection.
		/// </summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000A7E5 File Offset: 0x000097E5
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000A7F0 File Offset: 0x000097F0
		ServiceObject IOwnedProperty.Owner
		{
			get
			{
				return this.owner;
			}
			set
			{
				Item item = value as Item;
				EwsUtilities.Assert(item != null, "AttachmentCollection.IOwnedProperty.set_Owner", "value is not a descendant of ItemBase");
				this.owner = item;
			}
		}

		/// <summary>
		/// Adds a file attachment to the collection.
		/// </summary>
		/// <param name="fileName">The name of the file representing the content of the attachment.</param>
		/// <returns>A FileAttachment instance.</returns>
		// Token: 0x0600028A RID: 650 RVA: 0x0000A821 File Offset: 0x00009821
		public FileAttachment AddFileAttachment(string fileName)
		{
			return this.AddFileAttachment(Path.GetFileName(fileName), fileName);
		}

		/// <summary>
		/// Adds a file attachment to the collection.
		/// </summary>
		/// <param name="name">The display name of the new attachment.</param>
		/// <param name="fileName">The name of the file representing the content of the attachment.</param>
		/// <returns>A FileAttachment instance.</returns>
		// Token: 0x0600028B RID: 651 RVA: 0x0000A830 File Offset: 0x00009830
		public FileAttachment AddFileAttachment(string name, string fileName)
		{
			FileAttachment fileAttachment = new FileAttachment(this.owner);
			fileAttachment.Name = name;
			fileAttachment.FileName = fileName;
			base.InternalAdd(fileAttachment);
			return fileAttachment;
		}

		/// <summary>
		/// Adds a file attachment to the collection.
		/// </summary>
		/// <param name="name">The display name of the new attachment.</param>
		/// <param name="contentStream">The stream from which to read the content of the attachment.</param>
		/// <returns>A FileAttachment instance.</returns>
		// Token: 0x0600028C RID: 652 RVA: 0x0000A860 File Offset: 0x00009860
		public FileAttachment AddFileAttachment(string name, Stream contentStream)
		{
			FileAttachment fileAttachment = new FileAttachment(this.owner);
			fileAttachment.Name = name;
			fileAttachment.ContentStream = contentStream;
			base.InternalAdd(fileAttachment);
			return fileAttachment;
		}

		/// <summary>
		/// Adds a file attachment to the collection.
		/// </summary>
		/// <param name="name">The display name of the new attachment.</param>
		/// <param name="content">A byte arrays representing the content of the attachment.</param>
		/// <returns>A FileAttachment instance.</returns>
		// Token: 0x0600028D RID: 653 RVA: 0x0000A890 File Offset: 0x00009890
		public FileAttachment AddFileAttachment(string name, byte[] content)
		{
			FileAttachment fileAttachment = new FileAttachment(this.owner);
			fileAttachment.Name = name;
			fileAttachment.Content = content;
			base.InternalAdd(fileAttachment);
			return fileAttachment;
		}

		/// <summary>
		/// Adds an item attachment to the collection
		/// </summary>
		/// <typeparam name="TItem">The type of the item to attach.</typeparam>
		/// <returns>An ItemAttachment instance.</returns>
		// Token: 0x0600028E RID: 654 RVA: 0x0000A8C0 File Offset: 0x000098C0
		public ItemAttachment<TItem> AddItemAttachment<TItem>() where TItem : Item
		{
			if (typeof(TItem).GetCustomAttributes(typeof(AttachableAttribute), false).Length == 0)
			{
				throw new InvalidOperationException(string.Format("Items of type {0} are not supported as attachments.", typeof(TItem).Name));
			}
			ItemAttachment<TItem> itemAttachment = new ItemAttachment<TItem>(this.owner);
			itemAttachment.Item = (TItem)((object)EwsUtilities.CreateItemFromItemClass(itemAttachment, typeof(TItem), true));
			base.InternalAdd(itemAttachment);
			return itemAttachment;
		}

		/// <summary>
		/// Removes all attachments from this collection.
		/// </summary>
		// Token: 0x0600028F RID: 655 RVA: 0x0000A93A File Offset: 0x0000993A
		public void Clear()
		{
			base.InternalClear();
		}

		/// <summary>
		/// Removes the attachment at the specified index.
		/// </summary>
		/// <param name="index">Index of the attachment to remove.</param>
		// Token: 0x06000290 RID: 656 RVA: 0x0000A942 File Offset: 0x00009942
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index", Strings.IndexIsOutOfRange);
			}
			base.InternalRemoveAt(index);
		}

		/// <summary>
		/// Removes the specified attachment.
		/// </summary>
		/// <param name="attachment">The attachment to remove.</param>
		/// <returns>True if the attachment was successfully removed from the collection, false otherwise.</returns>
		// Token: 0x06000291 RID: 657 RVA: 0x0000A96D File Offset: 0x0000996D
		public bool Remove(Attachment attachment)
		{
			EwsUtilities.ValidateParam(attachment, "attachment");
			return base.InternalRemove(attachment);
		}

		/// <summary>
		/// Instantiate the appropriate attachment type depending on the current XML element name.
		/// </summary>
		/// <param name="xmlElementName">The XML element name from which to determine the type of attachment to create.</param>
		/// <returns>An Attachment instance.</returns>
		// Token: 0x06000292 RID: 658 RVA: 0x0000A984 File Offset: 0x00009984
		internal override Attachment CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName != null)
			{
				if (xmlElementName == "FileAttachment")
				{
					return new FileAttachment(this.owner);
				}
				if (xmlElementName == "ItemAttachment")
				{
					return new ItemAttachment(this.owner);
				}
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>An Attachment instance.</returns>
		// Token: 0x06000293 RID: 659 RVA: 0x0000A9CB File Offset: 0x000099CB
		internal override Attachment CreateDefaultComplexProperty()
		{
			throw new JsonDeserializationNotImplementedException();
		}

		/// <summary>
		/// Determines the name of the XML element associated with the complexProperty parameter.
		/// </summary>
		/// <param name="complexProperty">The attachment object for which to determine the XML element name with.</param>
		/// <returns>The XML element name associated with the complexProperty parameter.</returns>
		// Token: 0x06000294 RID: 660 RVA: 0x0000A9D2 File Offset: 0x000099D2
		internal override string GetCollectionItemXmlElementName(Attachment complexProperty)
		{
			if (complexProperty is FileAttachment)
			{
				return "FileAttachment";
			}
			return "ItemAttachment";
		}

		/// <summary>
		/// Saves this collection by creating new attachment and deleting removed ones.
		/// </summary>
		// Token: 0x06000295 RID: 661 RVA: 0x0000A9E8 File Offset: 0x000099E8
		internal void Save()
		{
			List<Attachment> list = new List<Attachment>();
			foreach (Attachment attachment in base.RemovedItems)
			{
				if (!attachment.IsNew)
				{
					list.Add(attachment);
				}
			}
			if (list.Count > 0)
			{
				this.InternalDeleteAttachments(list);
			}
			list.Clear();
			foreach (Attachment attachment2 in this)
			{
				if (attachment2.IsNew)
				{
					list.Add(attachment2);
				}
			}
			if (list.Count > 0)
			{
				if (this.owner.IsAttachment)
				{
					this.InternalCreateAttachments(this.owner.ParentAttachment.Id, list);
				}
				else
				{
					this.InternalCreateAttachments(this.owner.Id.UniqueId, list);
				}
			}
			foreach (Attachment attachment3 in this)
			{
				ItemAttachment itemAttachment = attachment3 as ItemAttachment;
				if (itemAttachment != null && itemAttachment.Item != null)
				{
					itemAttachment.Item.Attachments.Save();
					itemAttachment.Item.ClearChangeLog();
				}
			}
			base.ClearChangeLog();
		}

		/// <summary>
		/// Determines whether there are any unsaved attachment collection changes.
		/// </summary>
		/// <returns>True if attachment adds or deletes haven't been processed yet.</returns>
		// Token: 0x06000296 RID: 662 RVA: 0x0000AB58 File Offset: 0x00009B58
		internal bool HasUnprocessedChanges()
		{
			foreach (Attachment attachment in this)
			{
				if (attachment.IsNew)
				{
					return true;
				}
			}
			foreach (Attachment attachment2 in base.RemovedItems)
			{
				if (!attachment2.IsNew)
				{
					return true;
				}
			}
			foreach (ItemAttachment itemAttachment in this.OfType<ItemAttachment>())
			{
				if (itemAttachment.Item != null && itemAttachment.Item.Attachments.HasUnprocessedChanges())
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Disables the change log clearing mechanism. Attachment collections are saved separately
		/// from the items they belong to.
		/// </summary>
		// Token: 0x06000297 RID: 663 RVA: 0x0000AC50 File Offset: 0x00009C50
		internal override void ClearChangeLog()
		{
		}

		/// <summary>
		/// Validates this instance.
		/// </summary>
		// Token: 0x06000298 RID: 664 RVA: 0x0000AC54 File Offset: 0x00009C54
		internal void Validate()
		{
			bool flag = false;
			for (int i = 0; i < base.AddedItems.Count; i++)
			{
				Attachment attachment = base.AddedItems[i];
				if (attachment.IsNew)
				{
					if (this.owner.IsNew && this.owner.Service.RequestedServerVersion >= ExchangeVersion.Exchange2010_SP2)
					{
						FileAttachment fileAttachment = attachment as FileAttachment;
						if (fileAttachment != null && fileAttachment.IsContactPhoto)
						{
							if (flag)
							{
								throw new ServiceValidationException(Strings.MultipleContactPhotosInAttachment);
							}
							flag = true;
						}
					}
					attachment.Validate(i);
				}
			}
		}

		/// <summary>
		/// Calls the DeleteAttachment web method to delete a list of attachments.
		/// </summary>
		/// <param name="attachments">The attachments to delete.</param>
		// Token: 0x06000299 RID: 665 RVA: 0x0000ACDC File Offset: 0x00009CDC
		private void InternalDeleteAttachments(IEnumerable<Attachment> attachments)
		{
			ServiceResponseCollection<DeleteAttachmentResponse> serviceResponseCollection = this.owner.Service.DeleteAttachments(attachments);
			foreach (DeleteAttachmentResponse deleteAttachmentResponse in serviceResponseCollection)
			{
				if (deleteAttachmentResponse.Result != ServiceResult.Error)
				{
					base.RemoveFromChangeLog(deleteAttachmentResponse.Attachment);
				}
			}
			if (serviceResponseCollection.OverallResult == ServiceResult.Error)
			{
				throw new DeleteAttachmentException(serviceResponseCollection, Strings.AtLeastOneAttachmentCouldNotBeDeleted);
			}
		}

		/// <summary>
		/// Calls the CreateAttachment web method to create a list of attachments.
		/// </summary>
		/// <param name="parentItemId">The Id of the parent item of the new attachments.</param>
		/// <param name="attachments">The attachments to create.</param>
		// Token: 0x0600029A RID: 666 RVA: 0x0000AD60 File Offset: 0x00009D60
		private void InternalCreateAttachments(string parentItemId, IEnumerable<Attachment> attachments)
		{
			ServiceResponseCollection<CreateAttachmentResponse> serviceResponseCollection = this.owner.Service.CreateAttachments(parentItemId, attachments);
			foreach (CreateAttachmentResponse createAttachmentResponse in serviceResponseCollection)
			{
				if (createAttachmentResponse.Result != ServiceResult.Error)
				{
					base.RemoveFromChangeLog(createAttachmentResponse.Attachment);
				}
			}
			if (serviceResponseCollection.OverallResult == ServiceResult.Error)
			{
				throw new CreateAttachmentException(serviceResponseCollection, Strings.AttachmentCreationFailed);
			}
		}

		/// <summary>
		/// The item owner that owns this attachment collection
		/// </summary>
		// Token: 0x0400012C RID: 300
		private Item owner;
	}
}
