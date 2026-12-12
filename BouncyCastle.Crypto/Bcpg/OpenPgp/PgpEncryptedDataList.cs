using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000594 RID: 1428
	public class PgpEncryptedDataList : PgpObject
	{
		// Token: 0x06002C89 RID: 11401 RVA: 0x000EB284 File Offset: 0x000EA284
		public PgpEncryptedDataList(BcpgInputStream bcpgInput)
		{
			while (bcpgInput.NextPacketTag() == PacketTag.PublicKeyEncryptedSession || bcpgInput.NextPacketTag() == PacketTag.SymmetricKeyEncryptedSessionKey)
			{
				this.list.Add(bcpgInput.ReadPacket());
			}
			this.data = (InputStreamPacket)bcpgInput.ReadPacket();
			for (int num = 0; num != this.list.Count; num++)
			{
				if (this.list[num] is SymmetricKeyEncSessionPacket)
				{
					this.list[num] = new PgpPbeEncryptedData((SymmetricKeyEncSessionPacket)this.list[num], this.data);
				}
				else
				{
					this.list[num] = new PgpPublicKeyEncryptedData((PublicKeyEncSessionPacket)this.list[num], this.data);
				}
			}
		}

		// Token: 0x17000775 RID: 1909
		public PgpEncryptedData this[int index]
		{
			get
			{
				return (PgpEncryptedData)this.list[index];
			}
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x000EB374 File Offset: 0x000EA374
		[Obsolete("Use 'object[index]' syntax instead")]
		public object Get(int index)
		{
			return this[index];
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002C8C RID: 11404 RVA: 0x000EB388 File Offset: 0x000EA388
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002C8D RID: 11405 RVA: 0x000EB3A0 File Offset: 0x000EA3A0
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x000EB3B8 File Offset: 0x000EA3B8
		public bool IsEmpty
		{
			get
			{
				return this.list.Count == 0;
			}
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000EB3D4 File Offset: 0x000EA3D4
		public IEnumerable GetEncryptedDataObjects()
		{
			return new EnumerableProxy(this.list);
		}

		// Token: 0x0400166D RID: 5741
		private IList list = Platform.CreateArrayList();

		// Token: 0x0400166E RID: 5742
		private InputStreamPacket data;
	}
}
