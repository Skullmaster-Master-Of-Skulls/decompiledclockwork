using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a dictionary of phone numbers.
	/// </summary>
	// Token: 0x02000082 RID: 130
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class PhoneNumberDictionary : DictionaryProperty<PhoneNumberKey, PhoneNumberEntry>
	{
		/// <summary>
		/// Gets the field URI.
		/// </summary>
		/// <returns>Field URI.</returns>
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001427B File Offset: 0x0001327B
		internal override string GetFieldURI()
		{
			return "contacts:PhoneNumber";
		}

		/// <summary>
		/// Creates instance of dictionary entry.
		/// </summary>
		/// <returns>New instance.</returns>
		// Token: 0x060005E1 RID: 1505 RVA: 0x00014282 File Offset: 0x00013282
		internal override PhoneNumberEntry CreateEntryInstance()
		{
			return new PhoneNumberEntry();
		}

		/// <summary>
		/// Gets or sets the phone number at the specified key.
		/// </summary>
		/// <param name="key">The key of the phone number to get or set.</param>
		/// <returns>The phone number at the specified key.</returns>
		// Token: 0x17000149 RID: 329
		public string this[PhoneNumberKey key]
		{
			get
			{
				return base.Entries[key].PhoneNumber;
			}
			set
			{
				if (value == null)
				{
					base.InternalRemove(key);
					return;
				}
				PhoneNumberEntry phoneNumberEntry;
				if (base.Entries.TryGetValue(key, out phoneNumberEntry))
				{
					phoneNumberEntry.PhoneNumber = value;
					this.Changed();
					return;
				}
				phoneNumberEntry = new PhoneNumberEntry(key, value);
				base.InternalAdd(phoneNumberEntry);
			}
		}

		/// <summary>
		/// Tries to get the phone number associated with the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="phoneNumber">
		/// When this method returns, contains the phone number associated with the specified key,
		/// if the key is found; otherwise, null. This parameter is passed uninitialized.
		/// </param>
		/// <returns>
		/// true if the Dictionary contains a phone number associated with the specified key; otherwise, false.
		/// </returns>
		// Token: 0x060005E4 RID: 1508 RVA: 0x000142E4 File Offset: 0x000132E4
		public bool TryGetValue(PhoneNumberKey key, out string phoneNumber)
		{
			PhoneNumberEntry phoneNumberEntry = null;
			if (base.Entries.TryGetValue(key, out phoneNumberEntry))
			{
				phoneNumber = phoneNumberEntry.PhoneNumber;
				return true;
			}
			phoneNumber = null;
			return false;
		}
	}
}
