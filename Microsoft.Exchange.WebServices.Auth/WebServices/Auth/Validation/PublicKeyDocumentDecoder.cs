using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for the PublicKeyDocumentDecoder class
	/// </summary>
	// Token: 0x0200000F RID: 15
	internal class PublicKeyDocumentDecoder
	{
		/// <summary>
		/// Initializes a new instance of the PublicKeyDocumentDecoder class.
		/// </summary>
		/// <param name="publicKeyDocument">document containing the public key to be certified.</param>
		// Token: 0x0600004A RID: 74 RVA: 0x00003274 File Offset: 0x00001474
		internal PublicKeyDocumentDecoder(string publicKeyDocument)
		{
			try
			{
				JsonDecoder jsonDecoder = new JsonDecoder(publicKeyDocument);
				this.keys = new List<PublicKey>();
				List<JsonDecoder> childObjects = jsonDecoder.GetChildObjects("keys");
				foreach (JsonDecoder jsonDecoder2 in childObjects)
				{
					this.keys.Add(new PublicKey(jsonDecoder2.GetField("keyvalue.type", true), jsonDecoder2.GetField("keyvalue.value", true), jsonDecoder2.GetField("usage", true), jsonDecoder2.GetField("keyinfo.x5t", true)));
				}
				if (this.keys.Count == 0)
				{
					throw new InvalidTokenSignatureException(string.Format(Strings.MalformedField, "keys"));
				}
			}
			catch (MissingFieldException ex)
			{
				throw new InvalidTokenSignatureException(ex.Message);
			}
			catch (MalformedContentException ex2)
			{
				throw new InvalidTokenSignatureException(ex2.Message);
			}
		}

		/// <summary>
		/// Gets an enumerable list of keys in string form
		/// </summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003380 File Offset: 0x00001580
		public List<PublicKey> Keys
		{
			get
			{
				return this.keys;
			}
		}

		/// <summary>
		/// Name of the keys field
		/// </summary>
		// Token: 0x04000026 RID: 38
		private const string KeysField = "keys";

		/// <summary>
		/// Name of a key intended usage field
		/// </summary>
		// Token: 0x04000027 RID: 39
		private const string KeyUsageField = "usage";

		/// <summary>
		/// Name of the key's thumbprint field
		/// </summary>
		// Token: 0x04000028 RID: 40
		private const string KeyThumbprintField = "keyinfo.x5t";

		/// <summary>
		/// Name of a key Type field
		/// </summary>
		// Token: 0x04000029 RID: 41
		private const string KeyTypeField = "keyvalue.type";

		/// <summary>
		/// Name of a key Value field
		/// </summary>
		// Token: 0x0400002A RID: 42
		private const string KeyValueField = "keyvalue.value";

		/// <summary>
		/// List of PublicKeys found in the parsed document
		/// </summary>
		// Token: 0x0400002B RID: 43
		private readonly List<PublicKey> keys;
	}
}
