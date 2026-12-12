using System;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x02000003 RID: 3
	public abstract class X9ECParametersHolder
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002234 File Offset: 0x00001234
		public X9ECParameters Parameters
		{
			get
			{
				X9ECParameters x9ECParameters;
				lock (this)
				{
					if (this.parameters == null)
					{
						this.parameters = this.CreateParameters();
					}
					x9ECParameters = this.parameters;
				}
				return x9ECParameters;
			}
		}

		// Token: 0x0600000C RID: 12
		protected abstract X9ECParameters CreateParameters();

		// Token: 0x04000004 RID: 4
		private X9ECParameters parameters;
	}
}
