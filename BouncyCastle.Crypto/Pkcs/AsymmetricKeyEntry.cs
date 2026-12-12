using System;
using System.Collections;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005C7 RID: 1479
	public class AsymmetricKeyEntry : Pkcs12Entry
	{
		// Token: 0x06002E6D RID: 11885 RVA: 0x000F4D58 File Offset: 0x000F3D58
		public AsymmetricKeyEntry(AsymmetricKeyParameter key)
			: base(Platform.CreateHashtable())
		{
			this.key = key;
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000F4D78 File Offset: 0x000F3D78
		[Obsolete]
		public AsymmetricKeyEntry(AsymmetricKeyParameter key, Hashtable attributes)
			: base(attributes)
		{
			this.key = key;
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x000F4D94 File Offset: 0x000F3D94
		public AsymmetricKeyEntry(AsymmetricKeyParameter key, IDictionary attributes)
			: base(attributes)
		{
			this.key = key;
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x000F4DB0 File Offset: 0x000F3DB0
		public AsymmetricKeyParameter Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x000F4DC4 File Offset: 0x000F3DC4
		public override bool Equals(object obj)
		{
			AsymmetricKeyEntry asymmetricKeyEntry = obj as AsymmetricKeyEntry;
			return asymmetricKeyEntry != null && this.key.Equals(asymmetricKeyEntry.key);
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x000F4DF0 File Offset: 0x000F3DF0
		public override int GetHashCode()
		{
			return ~this.key.GetHashCode();
		}

		// Token: 0x04001703 RID: 5891
		private readonly AsymmetricKeyParameter key;
	}
}
