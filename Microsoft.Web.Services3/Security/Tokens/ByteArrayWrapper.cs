using System;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000241 RID: 577
	internal class ByteArrayWrapper
	{
		// Token: 0x06001133 RID: 4403 RVA: 0x0004BAC8 File Offset: 0x0004AAC8
		public ByteArrayWrapper(byte[] bytes)
		{
			this._bytes = bytes;
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0004BAD8 File Offset: 0x0004AAD8
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != typeof(ByteArrayWrapper))
			{
				return false;
			}
			ByteArrayWrapper byteArrayWrapper = (ByteArrayWrapper)obj;
			return Utility.CompareArray(this._bytes, byteArrayWrapper._bytes);
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0004BB14 File Offset: 0x0004AB14
		public override int GetHashCode()
		{
			return Utility.GetHashCode(this._bytes);
		}

		// Token: 0x040009C0 RID: 2496
		private byte[] _bytes;
	}
}
