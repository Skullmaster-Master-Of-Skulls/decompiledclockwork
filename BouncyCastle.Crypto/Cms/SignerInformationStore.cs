using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x0200029E RID: 670
	public class SignerInformationStore
	{
		// Token: 0x0600106E RID: 4206 RVA: 0x00042850 File Offset: 0x00041850
		public SignerInformationStore(SignerInformation signerInfo)
		{
			this.all = Platform.CreateArrayList(1);
			this.all.Add(signerInfo);
			SignerID signerID = signerInfo.SignerID;
			this.table[signerID] = this.all;
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x000428A0 File Offset: 0x000418A0
		public SignerInformationStore(ICollection signerInfos)
		{
			foreach (object obj in signerInfos)
			{
				SignerInformation signerInformation = (SignerInformation)obj;
				SignerID signerID = signerInformation.SignerID;
				IList list = (IList)this.table[signerID];
				if (list == null)
				{
					list = (this.table[signerID] = Platform.CreateArrayList(1));
				}
				list.Add(signerInformation);
			}
			this.all = Platform.CreateArrayList(signerInfos);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x00042954 File Offset: 0x00041954
		public SignerInformation GetFirstSigner(SignerID selector)
		{
			IList list = (IList)this.table[selector];
			if (list != null)
			{
				return (SignerInformation)list[0];
			}
			return null;
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x00042984 File Offset: 0x00041984
		public int Count
		{
			get
			{
				return this.all.Count;
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0004299C File Offset: 0x0004199C
		public ICollection GetSigners()
		{
			return Platform.CreateArrayList(this.all);
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000429B4 File Offset: 0x000419B4
		public ICollection GetSigners(SignerID selector)
		{
			IList list = (IList)this.table[selector];
			if (list != null)
			{
				return Platform.CreateArrayList(list);
			}
			return Platform.CreateArrayList();
		}

		// Token: 0x04000A10 RID: 2576
		private readonly IList all;

		// Token: 0x04000A11 RID: 2577
		private readonly IDictionary table = Platform.CreateHashtable();
	}
}
