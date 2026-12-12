using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a dictionary of physical addresses.
	/// </summary>
	// Token: 0x02000084 RID: 132
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class PhysicalAddressDictionary : DictionaryProperty<PhysicalAddressKey, PhysicalAddressEntry>
	{
		/// <summary>
		/// Creates instance of dictionary entry.
		/// </summary>
		/// <returns>New instance.</returns>
		// Token: 0x060005EE RID: 1518 RVA: 0x000143CA File Offset: 0x000133CA
		internal override PhysicalAddressEntry CreateEntryInstance()
		{
			return new PhysicalAddressEntry();
		}

		/// <summary>
		/// Gets or sets the physical address at the specified key.
		/// </summary>
		/// <param name="key">The key of the physical address to get or set.</param>
		/// <returns>The physical address at the specified key.</returns>
		// Token: 0x1700014B RID: 331
		public PhysicalAddressEntry this[PhysicalAddressKey key]
		{
			get
			{
				return base.Entries[key];
			}
			set
			{
				if (value == null)
				{
					base.InternalRemove(key);
					return;
				}
				value.Key = key;
				base.InternalAddOrReplace(value);
			}
		}

		/// <summary>
		/// Tries to get the physical address associated with the specified key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="physicalAddress">
		/// When this method returns, contains the physical address associated with the specified key,
		/// if the key is found; otherwise, null. This parameter is passed uninitialized.
		/// </param>
		/// <returns>
		/// true if the Dictionary contains a physical address associated with the specified key; otherwise, false.
		/// </returns>
		// Token: 0x060005F1 RID: 1521 RVA: 0x000143FA File Offset: 0x000133FA
		public bool TryGetValue(PhysicalAddressKey key, out PhysicalAddressEntry physicalAddress)
		{
			return base.Entries.TryGetValue(key, out physicalAddress);
		}
	}
}
