using System;
using System.Collections;

namespace Org.BouncyCastle.Utilities.IO.Pem
{
	// Token: 0x02000633 RID: 1587
	public class PemObject : PemObjectGenerator
	{
		// Token: 0x060031F7 RID: 12791 RVA: 0x0010D1B0 File Offset: 0x0010C1B0
		public PemObject(string type, byte[] content)
			: this(type, Platform.CreateArrayList(), content)
		{
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x0010D1CC File Offset: 0x0010C1CC
		public PemObject(string type, IList headers, byte[] content)
		{
			this.type = type;
			this.headers = Platform.CreateArrayList(headers);
			this.content = content;
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x060031F9 RID: 12793 RVA: 0x0010D1FC File Offset: 0x0010C1FC
		public string Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x060031FA RID: 12794 RVA: 0x0010D210 File Offset: 0x0010C210
		public IList Headers
		{
			get
			{
				return this.headers;
			}
		}

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x060031FB RID: 12795 RVA: 0x0010D224 File Offset: 0x0010C224
		public byte[] Content
		{
			get
			{
				return this.content;
			}
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x0010D238 File Offset: 0x0010C238
		public PemObject Generate()
		{
			return this;
		}

		// Token: 0x04001849 RID: 6217
		private string type;

		// Token: 0x0400184A RID: 6218
		private IList headers;

		// Token: 0x0400184B RID: 6219
		private byte[] content;
	}
}
