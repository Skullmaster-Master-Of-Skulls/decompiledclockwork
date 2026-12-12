using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Google.Apis.Auth
{
	/// <summary>
	/// JSON Web Signature (JWS) implementation as specified in 
	/// http://tools.ietf.org/html/draft-ietf-jose-json-web-signature-11.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public class JsonWebSignature
	{
		/// <summary>
		/// Header as specified in http://tools.ietf.org/html/draft-ietf-jose-json-web-signature-11#section-4.1.
		/// </summary>
		// Token: 0x02000025 RID: 37
		public class Header : JsonWebToken.Header
		{
			/// <summary>
			/// Gets or set the algorithm header parameter that identifies the cryptographic algorithm used to secure 
			/// the JWS or <c>null</c>.
			/// </summary>
			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060000DD RID: 221 RVA: 0x000034A7 File Offset: 0x000016A7
			// (set) Token: 0x060000DE RID: 222 RVA: 0x000034AF File Offset: 0x000016AF
			[JsonProperty("alg")]
			public string Algorithm { get; set; }

			/// <summary>
			/// Gets or sets the JSON Web Key URL header parameter that is an absolute URL that refers to a resource 
			/// for a set of JSON-encoded public keys, one of which corresponds to the key that was used to digitally 
			/// sign the JWS or <c>null</c>.
			/// </summary>
			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060000DF RID: 223 RVA: 0x000034B8 File Offset: 0x000016B8
			// (set) Token: 0x060000E0 RID: 224 RVA: 0x000034C0 File Offset: 0x000016C0
			[JsonProperty("jku")]
			public string JwkUrl { get; set; }

			/// <summary>
			/// Gets or sets JSON Web Key header parameter that is a public key that corresponds to the key used to 
			/// digitally sign the JWS or <c>null</c>.
			/// </summary>
			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060000E1 RID: 225 RVA: 0x000034C9 File Offset: 0x000016C9
			// (set) Token: 0x060000E2 RID: 226 RVA: 0x000034D1 File Offset: 0x000016D1
			[JsonProperty("jwk")]
			public string Jwk { get; set; }

			/// <summary>
			/// Gets or sets key ID header parameter that is a hint indicating which specific key owned by the signer 
			/// should be used to validate the digital signature or <c>null</c>.
			/// </summary>
			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060000E3 RID: 227 RVA: 0x000034DA File Offset: 0x000016DA
			// (set) Token: 0x060000E4 RID: 228 RVA: 0x000034E2 File Offset: 0x000016E2
			[JsonProperty("kid")]
			public string KeyId { get; set; }

			/// <summary>
			/// Gets or sets X.509 URL header parameter that is an absolute URL that refers to a resource for the X.509
			/// public key certificate or certificate chain corresponding to the key used to digitally sign the JWS or 
			/// <c>null</c>.
			/// </summary>
			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060000E5 RID: 229 RVA: 0x000034EB File Offset: 0x000016EB
			// (set) Token: 0x060000E6 RID: 230 RVA: 0x000034F3 File Offset: 0x000016F3
			[JsonProperty("x5u")]
			public string X509Url { get; set; }

			/// <summary>
			/// Gets or sets X.509 certificate thumb print header parameter that provides a base64url encoded SHA-1 
			/// thumb-print (a.k.a. digest) of the DER encoding of an X.509 certificate that can be used to match the 
			/// certificate or <c>null</c>.
			/// </summary>
			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060000E7 RID: 231 RVA: 0x000034FC File Offset: 0x000016FC
			// (set) Token: 0x060000E8 RID: 232 RVA: 0x00003504 File Offset: 0x00001704
			[JsonProperty("x5t")]
			public string X509Thumbprint { get; set; }

			/// <summary>
			/// Gets or sets X.509 certificate chain header parameter contains the X.509 public key certificate or 
			/// certificate chain corresponding to the key used to digitally sign the JWS or <c>null</c>.
			/// </summary>
			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000350D File Offset: 0x0000170D
			// (set) Token: 0x060000EA RID: 234 RVA: 0x00003515 File Offset: 0x00001715
			[JsonProperty("x5c")]
			public string X509Certificate { get; set; }

			/// <summary>
			/// Gets or sets array listing the header parameter names that define extensions that are used in the JWS 
			/// header that MUST be understood and processed or <c>null</c>.
			/// </summary>
			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060000EB RID: 235 RVA: 0x0000351E File Offset: 0x0000171E
			// (set) Token: 0x060000EC RID: 236 RVA: 0x00003526 File Offset: 0x00001726
			[JsonProperty("crit")]
			public IList<string> critical { get; set; }
		}

		/// <summary>JWS Payload.</summary>
		// Token: 0x02000026 RID: 38
		public class Payload : JsonWebToken.Payload
		{
		}
	}
}
