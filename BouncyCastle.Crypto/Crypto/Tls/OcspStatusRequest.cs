using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1.Ocsp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000468 RID: 1128
	public class OcspStatusRequest
	{
		// Token: 0x06001DD3 RID: 7635 RVA: 0x0009DC00 File Offset: 0x0009CC00
		public OcspStatusRequest(IList responderIDList, X509Extensions requestExtensions)
		{
			this.mResponderIDList = responderIDList;
			this.mRequestExtensions = requestExtensions;
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x0009DC24 File Offset: 0x0009CC24
		public virtual IList ResponderIDList
		{
			get
			{
				return this.mResponderIDList;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x0009DC38 File Offset: 0x0009CC38
		public virtual X509Extensions RequestExtensions
		{
			get
			{
				return this.mRequestExtensions;
			}
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0009DC4C File Offset: 0x0009CC4C
		public virtual void Encode(Stream output)
		{
			if (this.mResponderIDList == null || this.mResponderIDList.Count < 1)
			{
				TlsUtilities.WriteUint16(0, output);
			}
			else
			{
				MemoryStream memoryStream = new MemoryStream();
				for (int i = 0; i < this.mResponderIDList.Count; i++)
				{
					ResponderID responderID = (ResponderID)this.mResponderIDList[i];
					byte[] encoded = responderID.GetEncoded("DER");
					TlsUtilities.WriteOpaque16(encoded, memoryStream);
				}
				TlsUtilities.CheckUint16(memoryStream.Length);
				TlsUtilities.WriteUint16((int)memoryStream.Length, output);
				memoryStream.WriteTo(output);
			}
			if (this.mRequestExtensions == null)
			{
				TlsUtilities.WriteUint16(0, output);
				return;
			}
			byte[] encoded2 = this.mRequestExtensions.GetEncoded("DER");
			TlsUtilities.CheckUint16(encoded2.Length);
			TlsUtilities.WriteUint16(encoded2.Length, output);
			output.Write(encoded2, 0, encoded2.Length);
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x0009DD1C File Offset: 0x0009CD1C
		public static OcspStatusRequest Parse(Stream input)
		{
			IList list = Platform.CreateArrayList();
			int num = TlsUtilities.ReadUint16(input);
			if (num > 0)
			{
				byte[] array = TlsUtilities.ReadFully(num, input);
				MemoryStream memoryStream = new MemoryStream(array, false);
				do
				{
					byte[] array2 = TlsUtilities.ReadOpaque16(memoryStream);
					ResponderID instance = ResponderID.GetInstance(TlsUtilities.ReadDerObject(array2));
					list.Add(instance);
				}
				while (memoryStream.Position < memoryStream.Length);
			}
			X509Extensions x509Extensions = null;
			int num2 = TlsUtilities.ReadUint16(input);
			if (num2 > 0)
			{
				byte[] array3 = TlsUtilities.ReadFully(num2, input);
				x509Extensions = X509Extensions.GetInstance(TlsUtilities.ReadDerObject(array3));
			}
			return new OcspStatusRequest(list, x509Extensions);
		}

		// Token: 0x0400136B RID: 4971
		protected readonly IList mResponderIDList;

		// Token: 0x0400136C RID: 4972
		protected readonly X509Extensions mRequestExtensions;
	}
}
