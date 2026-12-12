using System;

namespace Org.BouncyCastle.Utilities.IO.Pem
{
	// Token: 0x02000632 RID: 1586
	public class PemHeader
	{
		// Token: 0x060031F1 RID: 12785 RVA: 0x0010D0D4 File Offset: 0x0010C0D4
		public PemHeader(string name, string val)
		{
			this.name = name;
			this.val = val;
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x0010D0F8 File Offset: 0x0010C0F8
		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x060031F3 RID: 12787 RVA: 0x0010D10C File Offset: 0x0010C10C
		public virtual string Value
		{
			get
			{
				return this.val;
			}
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x0010D120 File Offset: 0x0010C120
		public override int GetHashCode()
		{
			return this.GetHashCode(this.name) + 31 * this.GetHashCode(this.val);
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x0010D14C File Offset: 0x0010C14C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			if (!(obj is PemHeader))
			{
				return false;
			}
			PemHeader pemHeader = (PemHeader)obj;
			return object.Equals(this.name, pemHeader.name) && object.Equals(this.val, pemHeader.val);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x0010D198 File Offset: 0x0010C198
		private int GetHashCode(string s)
		{
			if (s == null)
			{
				return 1;
			}
			return s.GetHashCode();
		}

		// Token: 0x04001847 RID: 6215
		private string name;

		// Token: 0x04001848 RID: 6216
		private string val;
	}
}
