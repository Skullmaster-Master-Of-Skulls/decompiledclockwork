using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B7 RID: 1463
	public class WrappedGeneratorStream : FilterStream
	{
		// Token: 0x06002E2F RID: 11823 RVA: 0x000F3490 File Offset: 0x000F2490
		public WrappedGeneratorStream(IStreamGenerator gen, Stream str)
			: base(str)
		{
			this.gen = gen;
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000F34AC File Offset: 0x000F24AC
		public override void Close()
		{
			this.gen.Close();
		}

		// Token: 0x040016DA RID: 5850
		private readonly IStreamGenerator gen;
	}
}
