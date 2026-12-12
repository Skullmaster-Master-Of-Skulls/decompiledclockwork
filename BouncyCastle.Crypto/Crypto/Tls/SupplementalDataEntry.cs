using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000481 RID: 1153
	public class SupplementalDataEntry
	{
		// Token: 0x06001E7D RID: 7805 RVA: 0x0009FB60 File Offset: 0x0009EB60
		public SupplementalDataEntry(int dataType, byte[] data)
		{
			this.mDataType = dataType;
			this.mData = data;
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x0009FB84 File Offset: 0x0009EB84
		public virtual int DataType
		{
			get
			{
				return this.mDataType;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x0009FB98 File Offset: 0x0009EB98
		public virtual byte[] Data
		{
			get
			{
				return this.mData;
			}
		}

		// Token: 0x040013D4 RID: 5076
		protected readonly int mDataType;

		// Token: 0x040013D5 RID: 5077
		protected readonly byte[] mData;
	}
}
