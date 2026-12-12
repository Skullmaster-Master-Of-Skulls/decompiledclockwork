using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a dictionary of e-mail addresses.
	/// </summary>
	// Token: 0x02000054 RID: 84
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class EmailAddressDictionary : DictionaryProperty<EmailAddressKey, EmailAddressEntry>
	{
		/// <summary>
		/// Gets the field URI.
		/// </summary>
		/// <returns>Field URI.</returns>
		// Token: 0x060003C5 RID: 965 RVA: 0x0000DECD File Offset: 0x0000CECD
		internal override string GetFieldURI()
		{
			return "contacts:EmailAddress";
		}

		/// <summary>
		/// Creates instance of dictionary entry.
		/// </summary>
		/// <returns>New instance.</returns>
		// Token: 0x060003C6 RID: 966 RVA: 0x0000DED4 File Offset: 0x0000CED4
		internal override EmailAddressEntry CreateEntryInstance()
		{
			return new EmailAddressEntry();
		}

		/// <summary>
		/// Gets or sets the e-mail address at the specified key.
		/// </summary>
		/// <param name="key">The key of the e-mail address to get or set.</param>
		/// <returns>The e-mail address at the specified key.</returns>
		// Token: 0x170000D8 RID: 216
		public EmailAddress this[EmailAddressKey key]
		{
			get
			{
				return base.Entries[key].EmailAddress;
			}
			set
			{
				if (value == null)
				{
					base.InternalRemove(key);
					return;
				}
				EmailAddressEntry emailAddressEntry;
				if (base.Entries.TryGetValue(key, out emailAddressEntry))
				{
					emailAddressEntry.EmailAddress = value;
					this.Changed();
					return;
				}
				emailAddressEntry = new EmailAddressEntry(key, value);
				base.InternalAdd(emailAddressEntry);
			}
		}

		/// <summary>
		/// Tries to get the e-mail address associated with the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="emailAddress">
		/// When this method returns, contains the e-mail address associated with the specified key,
		/// if the key is found; otherwise, null. This parameter is passed uninitialized.
		/// </param>
		/// <returns>
		/// true if the Dictionary contains an e-mail address associated with the specified key; otherwise, false.
		/// </returns>
		// Token: 0x060003C9 RID: 969 RVA: 0x0000DF38 File Offset: 0x0000CF38
		public bool TryGetValue(EmailAddressKey key, out EmailAddress emailAddress)
		{
			EmailAddressEntry emailAddressEntry = null;
			if (base.Entries.TryGetValue(key, out emailAddressEntry))
			{
				emailAddress = emailAddressEntry.EmailAddress;
				return true;
			}
			emailAddress = null;
			return false;
		}
	}
}
