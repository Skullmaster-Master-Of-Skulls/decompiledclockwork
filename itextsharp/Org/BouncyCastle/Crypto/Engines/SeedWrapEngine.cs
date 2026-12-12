using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	/// <remarks>
	/// An implementation of the SEED key wrapper based on RFC 4010/RFC 3394.
	/// <p />
	/// For further details see: <a href="http://www.ietf.org/rfc/rfc4010.txt">http://www.ietf.org/rfc/rfc4010.txt</a>.
	/// </remarks>
	// Token: 0x0200024C RID: 588
	public class SeedWrapEngine : Rfc3394WrapEngine
	{
		// Token: 0x06001689 RID: 5769 RVA: 0x00082F59 File Offset: 0x00081F59
		public SeedWrapEngine()
			: base(new SeedEngine())
		{
		}
	}
}
