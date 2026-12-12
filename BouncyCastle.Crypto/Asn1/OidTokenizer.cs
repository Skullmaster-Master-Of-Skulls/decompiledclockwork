using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000202 RID: 514
	public class OidTokenizer
	{
		// Token: 0x06000CE5 RID: 3301 RVA: 0x00032B20 File Offset: 0x00031B20
		public OidTokenizer(string oid)
		{
			this.oid = oid;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00032B3C File Offset: 0x00031B3C
		public bool HasMoreTokens
		{
			get
			{
				return this.index != -1;
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00032B58 File Offset: 0x00031B58
		public string NextToken()
		{
			if (this.index == -1)
			{
				return null;
			}
			int num = this.oid.IndexOf('.', this.index);
			if (num == -1)
			{
				string text = this.oid.Substring(this.index);
				this.index = -1;
				return text;
			}
			string text2 = this.oid.Substring(this.index, num - this.index);
			this.index = num + 1;
			return text2;
		}

		// Token: 0x040007DD RID: 2013
		private string oid;

		// Token: 0x040007DE RID: 2014
		private int index;
	}
}
