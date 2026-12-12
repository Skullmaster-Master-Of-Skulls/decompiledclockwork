using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a dictionary of Instant Messaging addresses.
	/// </summary>
	// Token: 0x02000069 RID: 105
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ImAddressDictionary : DictionaryProperty<ImAddressKey, ImAddressEntry>
	{
		/// <summary>
		/// Gets the field URI.
		/// </summary>
		/// <returns>Field URI.</returns>
		// Token: 0x060004E9 RID: 1257 RVA: 0x00011C9E File Offset: 0x00010C9E
		internal override string GetFieldURI()
		{
			return "contacts:ImAddress";
		}

		/// <summary>
		/// Creates instance of dictionary entry.
		/// </summary>
		/// <returns>New instance.</returns>
		// Token: 0x060004EA RID: 1258 RVA: 0x00011CA5 File Offset: 0x00010CA5
		internal override ImAddressEntry CreateEntryInstance()
		{
			return new ImAddressEntry();
		}

		/// <summary>
		/// Gets or sets the Instant Messaging address at the specified key.
		/// </summary>
		/// <param name="key">The key of the Instant Messaging address to get or set.</param>
		/// <returns>The Instant Messaging address at the specified key.</returns>
		// Token: 0x17000109 RID: 265
		public string this[ImAddressKey key]
		{
			get
			{
				return base.Entries[key].ImAddress;
			}
			set
			{
				if (value == null)
				{
					base.InternalRemove(key);
					return;
				}
				ImAddressEntry imAddressEntry;
				if (base.Entries.TryGetValue(key, out imAddressEntry))
				{
					imAddressEntry.ImAddress = value;
					this.Changed();
					return;
				}
				imAddressEntry = new ImAddressEntry(key, value);
				base.InternalAdd(imAddressEntry);
			}
		}

		/// <summary>
		/// Tries to get the IM address associated with the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="imAddress">
		/// When this method returns, contains the IM address associated with the specified key,
		/// if the key is found; otherwise, null. This parameter is passed uninitialized.
		/// </param>
		/// <returns>
		/// true if the Dictionary contains an IM address associated with the specified key; otherwise, false.
		/// </returns>
		// Token: 0x060004ED RID: 1261 RVA: 0x00011D08 File Offset: 0x00010D08
		public bool TryGetValue(ImAddressKey key, out string imAddress)
		{
			ImAddressEntry imAddressEntry = null;
			if (base.Entries.TryGetValue(key, out imAddressEntry))
			{
				imAddress = imAddressEntry.ImAddress;
				return true;
			}
			imAddress = null;
			return false;
		}
	}
}
