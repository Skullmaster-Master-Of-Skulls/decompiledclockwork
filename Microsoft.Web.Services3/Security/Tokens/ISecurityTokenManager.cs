using System;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000225 RID: 549
	public interface ISecurityTokenManager
	{
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000FDB RID: 4059
		// (set) Token: 0x06000FDC RID: 4060
		string DefaultKeyAlgorithm { get; set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000FDD RID: 4061
		string TokenType { get; }

		// Token: 0x06000FDE RID: 4062
		void CacheSecurityToken(SecurityToken token);

		// Token: 0x06000FDF RID: 4063
		void RemoveSecurityTokenFromCache(SecurityToken token);

		// Token: 0x06000FE0 RID: 4064
		SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo);

		// Token: 0x06000FE1 RID: 4065
		SecurityToken LoadTokenFromXml(XmlElement element);

		// Token: 0x06000FE2 RID: 4066
		void VerifyToken(SecurityToken token);
	}
}
