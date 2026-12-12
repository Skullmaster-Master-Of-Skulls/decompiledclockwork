using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000444 RID: 1092
	public abstract class DtlsProtocol
	{
		// Token: 0x06001D37 RID: 7479 RVA: 0x0009A220 File Offset: 0x00099220
		protected DtlsProtocol(SecureRandom secureRandom)
		{
			if (secureRandom == null)
			{
				throw new ArgumentNullException("secureRandom");
			}
			this.mSecureRandom = secureRandom;
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x0009A248 File Offset: 0x00099248
		protected virtual void ProcessFinished(byte[] body, byte[] expected_verify_data)
		{
			MemoryStream memoryStream = new MemoryStream(body, false);
			byte[] array = TlsUtilities.ReadFully(expected_verify_data.Length, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			if (!Arrays.ConstantTimeAreEqual(expected_verify_data, array))
			{
				throw new TlsFatalAlert(40);
			}
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x0009A280 File Offset: 0x00099280
		internal static void ApplyMaxFragmentLengthExtension(DtlsRecordLayer recordLayer, short maxFragmentLength)
		{
			if (maxFragmentLength >= 0)
			{
				if (!MaxFragmentLength.IsValid((byte)maxFragmentLength))
				{
					throw new TlsFatalAlert(80);
				}
				int num = 1 << (int)(8 + maxFragmentLength);
				recordLayer.SetPlaintextLimit(num);
			}
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x0009A2B4 File Offset: 0x000992B4
		protected static short EvaluateMaxFragmentLengthExtension(bool resumedSession, IDictionary clientExtensions, IDictionary serverExtensions, byte alertDescription)
		{
			short maxFragmentLengthExtension = TlsExtensionsUtilities.GetMaxFragmentLengthExtension(serverExtensions);
			if (maxFragmentLengthExtension >= 0 && (!MaxFragmentLength.IsValid((byte)maxFragmentLengthExtension) || (!resumedSession && maxFragmentLengthExtension != TlsExtensionsUtilities.GetMaxFragmentLengthExtension(clientExtensions))))
			{
				throw new TlsFatalAlert(alertDescription);
			}
			return maxFragmentLengthExtension;
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x0009A2EC File Offset: 0x000992EC
		protected static byte[] GenerateCertificate(Certificate certificate)
		{
			MemoryStream memoryStream = new MemoryStream();
			certificate.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x0009A30C File Offset: 0x0009930C
		protected static byte[] GenerateSupplementalData(IList supplementalData)
		{
			MemoryStream memoryStream = new MemoryStream();
			TlsProtocol.WriteSupplementalData(memoryStream, supplementalData);
			return memoryStream.ToArray();
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x0009A32C File Offset: 0x0009932C
		protected static void ValidateSelectedCipherSuite(int selectedCipherSuite, byte alertDescription)
		{
			switch (TlsUtilities.GetEncryptionAlgorithm(selectedCipherSuite))
			{
			case 1:
			case 2:
				throw new TlsFatalAlert(alertDescription);
			default:
				return;
			}
		}

		// Token: 0x04001273 RID: 4723
		protected readonly SecureRandom mSecureRandom;
	}
}
