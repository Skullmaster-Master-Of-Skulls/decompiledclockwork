using System;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Tls
{
	/// <remarks>
	/// A generic TLS MAC implementation, which can be used with any kind of
	/// IDigest to act as an HMAC.
	/// </remarks>
	// Token: 0x02000083 RID: 131
	public class TlsMac
	{
		/// Generate a new instance of an TlsMac.
		///
		/// @param digest    The digest to use.
		/// @param key_block A byte-array where the key for this mac is located.
		/// @param offset    The number of bytes to skip, before the key starts in the buffer.
		/// @param len       The length of the key.
		// Token: 0x0600041E RID: 1054 RVA: 0x00016314 File Offset: 0x00015314
		internal TlsMac(IDigest digest, byte[] key_block, int offset, int len)
		{
			this.mac = new HMac(digest);
			KeyParameter keyParameter = new KeyParameter(key_block, offset, len);
			this.mac.Init(keyParameter);
			this.seqNo = 0L;
		}

		/// @return The Keysize of the mac.
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00016351 File Offset: 0x00015351
		internal int Size
		{
			get
			{
				return this.mac.GetMacSize();
			}
		}

		/// Calculate the mac for some given data.
		/// <p />
		/// TlsMac will keep track of the sequence number internally.
		///
		/// @param type    The message type of the message.
		/// @param message A byte-buffer containing the message.
		/// @param offset  The number of bytes to skip, before the message starts.
		/// @param len     The length of the message.
		/// @return A new byte-buffer containing the mac value.
		// Token: 0x06000420 RID: 1056 RVA: 0x00016360 File Offset: 0x00015360
		internal byte[] CalculateMac(short type, byte[] message, int offset, int len)
		{
			byte[] array = new byte[13];
			long num;
			this.seqNo = (num = this.seqNo) + 1L;
			TlsUtilities.WriteUint64(num, array, 0);
			TlsUtilities.WriteUint8(type, array, 8);
			TlsUtilities.WriteVersion(array, 9);
			TlsUtilities.WriteUint16(len, array, 11);
			this.mac.BlockUpdate(array, 0, array.Length);
			this.mac.BlockUpdate(message, offset, len);
			return MacUtilities.DoFinal(this.mac);
		}

		// Token: 0x04000219 RID: 537
		private long seqNo;

		// Token: 0x0400021A RID: 538
		private HMac mac;
	}
}
