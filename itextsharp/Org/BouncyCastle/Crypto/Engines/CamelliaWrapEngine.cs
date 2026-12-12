using System;

namespace Org.BouncyCastle.Crypto.Engines
{
	/// <remarks>
	/// An implementation of the Camellia key wrapper based on RFC 3657/RFC 3394.
	/// <p />
	/// For further details see: <a href="http://www.ietf.org/rfc/rfc3657.txt">http://www.ietf.org/rfc/rfc3657.txt</a>.
	/// </remarks>
	// Token: 0x020001F8 RID: 504
	public class CamelliaWrapEngine : Rfc3394WrapEngine
	{
		// Token: 0x06001388 RID: 5000 RVA: 0x0006F8B5 File Offset: 0x0006E8B5
		public CamelliaWrapEngine()
			: base(new CamelliaEngine())
		{
		}
	}
}
