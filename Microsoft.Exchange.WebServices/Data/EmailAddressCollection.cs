using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of e-mail addresses.
	/// </summary>
	// Token: 0x02000053 RID: 83
	public sealed class EmailAddressCollection : ComplexPropertyCollection<EmailAddress>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EmailAddressCollection" /> class.
		/// </summary>
		/// <remarks>
		/// Note that XmlElementNames.Mailbox is the collection element name for ArrayOfRecipientsType, not ArrayOfEmailAddressesType.
		/// </remarks>
		// Token: 0x060003B7 RID: 951 RVA: 0x0000DD6A File Offset: 0x0000CD6A
		internal EmailAddressCollection()
			: this("Mailbox")
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.EmailAddressCollection" /> class.
		/// </summary>
		/// <param name="collectionItemXmlElementName">Name of the collection item XML element.</param>
		// Token: 0x060003B8 RID: 952 RVA: 0x0000DD77 File Offset: 0x0000CD77
		internal EmailAddressCollection(string collectionItemXmlElementName)
		{
			this.collectionItemXmlElementName = collectionItemXmlElementName;
		}

		/// <summary>
		/// Adds an e-mail address to the collection.
		/// </summary>
		/// <param name="emailAddress">The e-mail address to add.</param>
		// Token: 0x060003B9 RID: 953 RVA: 0x0000DD86 File Offset: 0x0000CD86
		public void Add(EmailAddress emailAddress)
		{
			base.InternalAdd(emailAddress);
		}

		/// <summary>
		/// Adds multiple e-mail addresses to the collection.
		/// </summary>
		/// <param name="emailAddresses">The e-mail addresses to add.</param>
		// Token: 0x060003BA RID: 954 RVA: 0x0000DD90 File Offset: 0x0000CD90
		public void AddRange(IEnumerable<EmailAddress> emailAddresses)
		{
			foreach (EmailAddress emailAddress in emailAddresses)
			{
				this.Add(emailAddress);
			}
		}

		/// <summary>
		/// Adds an e-mail address to the collection.
		/// </summary>
		/// <param name="smtpAddress">The SMTP address used to initialize the e-mail address.</param>
		/// <returns>An EmailAddress object initialized with the provided SMTP address.</returns>
		// Token: 0x060003BB RID: 955 RVA: 0x0000DDD8 File Offset: 0x0000CDD8
		public EmailAddress Add(string smtpAddress)
		{
			EmailAddress emailAddress = new EmailAddress(smtpAddress);
			this.Add(emailAddress);
			return emailAddress;
		}

		/// <summary>
		/// Adds multiple e-mail addresses to the collection.
		/// </summary>
		/// <param name="smtpAddresses">The SMTP addresses used to initialize the e-mail addresses.</param>
		// Token: 0x060003BC RID: 956 RVA: 0x0000DDF4 File Offset: 0x0000CDF4
		public void AddRange(IEnumerable<string> smtpAddresses)
		{
			foreach (string text in smtpAddresses)
			{
				this.Add(text);
			}
		}

		/// <summary>
		/// Adds an e-mail address to the collection.
		/// </summary>
		/// <param name="name">The name used to initialize the e-mail address.</param>
		/// <param name="smtpAddress">The SMTP address used to initialize the e-mail address.</param>
		/// <returns>An EmailAddress object initialized with the provided SMTP address.</returns>
		// Token: 0x060003BD RID: 957 RVA: 0x0000DE40 File Offset: 0x0000CE40
		public EmailAddress Add(string name, string smtpAddress)
		{
			EmailAddress emailAddress = new EmailAddress(name, smtpAddress);
			this.Add(emailAddress);
			return emailAddress;
		}

		/// <summary>
		/// Clears the collection.
		/// </summary>
		// Token: 0x060003BE RID: 958 RVA: 0x0000DE5D File Offset: 0x0000CE5D
		public void Clear()
		{
			base.InternalClear();
		}

		/// <summary>
		/// Removes an e-mail address from the collection.
		/// </summary>
		/// <param name="index">The index of the e-mail address to remove.</param>
		// Token: 0x060003BF RID: 959 RVA: 0x0000DE65 File Offset: 0x0000CE65
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index", Strings.IndexIsOutOfRange);
			}
			base.InternalRemoveAt(index);
		}

		/// <summary>
		/// Removes an e-mail address from the collection.
		/// </summary>
		/// <param name="emailAddress">The e-mail address to remove.</param>
		/// <returns>True if the email address was successfully removed from the collection, false otherwise.</returns>
		// Token: 0x060003C0 RID: 960 RVA: 0x0000DE90 File Offset: 0x0000CE90
		public bool Remove(EmailAddress emailAddress)
		{
			EwsUtilities.ValidateParam(emailAddress, "emailAddress");
			return base.InternalRemove(emailAddress);
		}

		/// <summary>
		/// Creates an EmailAddress object from an XML element name.
		/// </summary>
		/// <param name="xmlElementName">The XML element name from which to create the e-mail address.</param>
		/// <returns>An EmailAddress object.</returns>
		// Token: 0x060003C1 RID: 961 RVA: 0x0000DEA4 File Offset: 0x0000CEA4
		internal override EmailAddress CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName == this.collectionItemXmlElementName)
			{
				return new EmailAddress();
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060003C2 RID: 962 RVA: 0x0000DEBB File Offset: 0x0000CEBB
		internal override EmailAddress CreateDefaultComplexProperty()
		{
			return new EmailAddress();
		}

		/// <summary>
		/// Retrieves the XML element name corresponding to the provided EmailAddress object.
		/// </summary>
		/// <param name="emailAddress">The EmailAddress object from which to determine the XML element name.</param>
		/// <returns>The XML element name corresponding to the provided EmailAddress object.</returns>
		// Token: 0x060003C3 RID: 963 RVA: 0x0000DEC2 File Offset: 0x0000CEC2
		internal override string GetCollectionItemXmlElementName(EmailAddress emailAddress)
		{
			return this.collectionItemXmlElementName;
		}

		/// <summary>
		/// Determine whether we should write collection to XML or not.
		/// </summary>
		/// <returns>Always true, even if the collection is empty.</returns>
		// Token: 0x060003C4 RID: 964 RVA: 0x0000DECA File Offset: 0x0000CECA
		internal override bool ShouldWriteToRequest()
		{
			return true;
		}

		/// <summary>
		/// XML element name
		/// </summary>
		// Token: 0x0400017F RID: 383
		private string collectionItemXmlElementName;
	}
}
