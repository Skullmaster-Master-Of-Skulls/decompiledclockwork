using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200046D RID: 1133
	internal class RecordStream
	{
		// Token: 0x06001DF8 RID: 7672 RVA: 0x0009E35C File Offset: 0x0009D35C
		internal RecordStream(TlsProtocol handler, Stream input, Stream output)
		{
			this.mHandler = handler;
			this.mInput = input;
			this.mOutput = output;
			this.mReadCompression = new TlsNullCompression();
			this.mWriteCompression = this.mReadCompression;
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x0009E3FC File Offset: 0x0009D3FC
		internal virtual void Init(TlsContext context)
		{
			this.mReadCipher = new TlsNullCipher(context);
			this.mWriteCipher = this.mReadCipher;
			this.mHandshakeHash = new DeferredHash();
			this.mHandshakeHash.Init(context);
			this.SetPlaintextLimit(16384);
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x0009E444 File Offset: 0x0009D444
		internal virtual int GetPlaintextLimit()
		{
			return this.mPlaintextLimit;
		}

		// Token: 0x06001DFB RID: 7675 RVA: 0x0009E458 File Offset: 0x0009D458
		internal virtual void SetPlaintextLimit(int plaintextLimit)
		{
			this.mPlaintextLimit = plaintextLimit;
			this.mCompressedLimit = this.mPlaintextLimit + 1024;
			this.mCiphertextLimit = this.mCompressedLimit + 1024;
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001DFC RID: 7676 RVA: 0x0009E490 File Offset: 0x0009D490
		// (set) Token: 0x06001DFD RID: 7677 RVA: 0x0009E4A4 File Offset: 0x0009D4A4
		internal virtual ProtocolVersion ReadVersion
		{
			get
			{
				return this.mReadVersion;
			}
			set
			{
				this.mReadVersion = value;
			}
		}

		// Token: 0x06001DFE RID: 7678 RVA: 0x0009E4B8 File Offset: 0x0009D4B8
		internal virtual void SetWriteVersion(ProtocolVersion writeVersion)
		{
			this.mWriteVersion = writeVersion;
		}

		// Token: 0x06001DFF RID: 7679 RVA: 0x0009E4CC File Offset: 0x0009D4CC
		internal virtual void SetRestrictReadVersion(bool enabled)
		{
			this.mRestrictReadVersion = enabled;
		}

		// Token: 0x06001E00 RID: 7680 RVA: 0x0009E4E0 File Offset: 0x0009D4E0
		internal virtual void SetPendingConnectionState(TlsCompression tlsCompression, TlsCipher tlsCipher)
		{
			this.mPendingCompression = tlsCompression;
			this.mPendingCipher = tlsCipher;
		}

		// Token: 0x06001E01 RID: 7681 RVA: 0x0009E4FC File Offset: 0x0009D4FC
		internal virtual void SentWriteCipherSpec()
		{
			if (this.mPendingCompression == null || this.mPendingCipher == null)
			{
				throw new TlsFatalAlert(40);
			}
			this.mWriteCompression = this.mPendingCompression;
			this.mWriteCipher = this.mPendingCipher;
			this.mWriteSeqNo = 0L;
		}

		// Token: 0x06001E02 RID: 7682 RVA: 0x0009E544 File Offset: 0x0009D544
		internal virtual void ReceivedReadCipherSpec()
		{
			if (this.mPendingCompression == null || this.mPendingCipher == null)
			{
				throw new TlsFatalAlert(40);
			}
			this.mReadCompression = this.mPendingCompression;
			this.mReadCipher = this.mPendingCipher;
			this.mReadSeqNo = 0L;
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x0009E58C File Offset: 0x0009D58C
		internal virtual void FinaliseHandshake()
		{
			if (this.mReadCompression != this.mPendingCompression || this.mWriteCompression != this.mPendingCompression || this.mReadCipher != this.mPendingCipher || this.mWriteCipher != this.mPendingCipher)
			{
				throw new TlsFatalAlert(40);
			}
			this.mPendingCompression = null;
			this.mPendingCipher = null;
		}

		// Token: 0x06001E04 RID: 7684 RVA: 0x0009E5E8 File Offset: 0x0009D5E8
		internal virtual bool ReadRecord()
		{
			byte[] array = TlsUtilities.ReadAllOrNothing(5, this.mInput);
			if (array == null)
			{
				return false;
			}
			byte b = TlsUtilities.ReadUint8(array, 0);
			RecordStream.CheckType(b, 10);
			if (!this.mRestrictReadVersion)
			{
				int num = TlsUtilities.ReadVersionRaw(array, 1);
				if (((long)num & (long)((ulong)(-256))) != 768L)
				{
					throw new TlsFatalAlert(47);
				}
			}
			else
			{
				ProtocolVersion protocolVersion = TlsUtilities.ReadVersion(array, 1);
				if (this.mReadVersion == null)
				{
					this.mReadVersion = protocolVersion;
				}
				else if (!protocolVersion.Equals(this.mReadVersion))
				{
					throw new TlsFatalAlert(47);
				}
			}
			int num2 = TlsUtilities.ReadUint16(array, 3);
			byte[] array2 = this.DecodeAndVerify(b, this.mInput, num2);
			this.mHandler.ProcessRecord(b, array2, 0, array2.Length);
			return true;
		}

		// Token: 0x06001E05 RID: 7685 RVA: 0x0009E6A0 File Offset: 0x0009D6A0
		internal virtual byte[] DecodeAndVerify(byte type, Stream input, int len)
		{
			RecordStream.CheckLength(len, this.mCiphertextLimit, 22);
			byte[] array = TlsUtilities.ReadFully(len, input);
			TlsCipher tlsCipher = this.mReadCipher;
			long num;
			this.mReadSeqNo = (num = this.mReadSeqNo) + 1L;
			byte[] array2 = tlsCipher.DecodeCiphertext(num, type, array, 0, array.Length);
			RecordStream.CheckLength(array2.Length, this.mCompressedLimit, 22);
			Stream stream = this.mReadCompression.Decompress(this.mBuffer);
			if (stream != this.mBuffer)
			{
				stream.Write(array2, 0, array2.Length);
				stream.Flush();
				array2 = this.GetBufferContents();
			}
			RecordStream.CheckLength(array2.Length, this.mPlaintextLimit, 30);
			if (array2.Length < 1 && type != 23)
			{
				throw new TlsFatalAlert(47);
			}
			return array2;
		}

		// Token: 0x06001E06 RID: 7686 RVA: 0x0009E750 File Offset: 0x0009D750
		internal virtual void WriteRecord(byte type, byte[] plaintext, int plaintextOffset, int plaintextLength)
		{
			if (this.mWriteVersion == null)
			{
				return;
			}
			RecordStream.CheckType(type, 80);
			RecordStream.CheckLength(plaintextLength, this.mPlaintextLimit, 80);
			if (plaintextLength < 1 && type != 23)
			{
				throw new TlsFatalAlert(80);
			}
			if (type == 22)
			{
				this.UpdateHandshakeData(plaintext, plaintextOffset, plaintextLength);
			}
			Stream stream = this.mWriteCompression.Compress(this.mBuffer);
			byte[] array;
			if (stream == this.mBuffer)
			{
				TlsCipher tlsCipher = this.mWriteCipher;
				long num;
				this.mWriteSeqNo = (num = this.mWriteSeqNo) + 1L;
				array = tlsCipher.EncodePlaintext(num, type, plaintext, plaintextOffset, plaintextLength);
			}
			else
			{
				stream.Write(plaintext, plaintextOffset, plaintextLength);
				stream.Flush();
				byte[] bufferContents = this.GetBufferContents();
				RecordStream.CheckLength(bufferContents.Length, plaintextLength + 1024, 80);
				TlsCipher tlsCipher2 = this.mWriteCipher;
				long num;
				this.mWriteSeqNo = (num = this.mWriteSeqNo) + 1L;
				array = tlsCipher2.EncodePlaintext(num, type, bufferContents, 0, bufferContents.Length);
			}
			RecordStream.CheckLength(array.Length, this.mCiphertextLimit, 80);
			byte[] array2 = new byte[array.Length + 5];
			TlsUtilities.WriteUint8(type, array2, 0);
			TlsUtilities.WriteVersion(this.mWriteVersion, array2, 1);
			TlsUtilities.WriteUint16(array.Length, array2, 3);
			Array.Copy(array, 0, array2, 5, array.Length);
			this.mOutput.Write(array2, 0, array2.Length);
			this.mOutput.Flush();
		}

		// Token: 0x06001E07 RID: 7687 RVA: 0x0009E890 File Offset: 0x0009D890
		internal virtual void NotifyHelloComplete()
		{
			this.mHandshakeHash = this.mHandshakeHash.NotifyPrfDetermined();
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001E08 RID: 7688 RVA: 0x0009E8B0 File Offset: 0x0009D8B0
		internal virtual TlsHandshakeHash HandshakeHash
		{
			get
			{
				return this.mHandshakeHash;
			}
		}

		// Token: 0x06001E09 RID: 7689 RVA: 0x0009E8C4 File Offset: 0x0009D8C4
		internal virtual TlsHandshakeHash PrepareToFinish()
		{
			TlsHandshakeHash tlsHandshakeHash = this.mHandshakeHash;
			this.mHandshakeHash = this.mHandshakeHash.StopTracking();
			return tlsHandshakeHash;
		}

		// Token: 0x06001E0A RID: 7690 RVA: 0x0009E8EC File Offset: 0x0009D8EC
		internal virtual void UpdateHandshakeData(byte[] message, int offset, int len)
		{
			this.mHandshakeHash.BlockUpdate(message, offset, len);
		}

		// Token: 0x06001E0B RID: 7691 RVA: 0x0009E908 File Offset: 0x0009D908
		internal virtual void SafeClose()
		{
			try
			{
				Platform.Dispose(this.mInput);
			}
			catch (IOException)
			{
			}
			try
			{
				Platform.Dispose(this.mOutput);
			}
			catch (IOException)
			{
			}
		}

		// Token: 0x06001E0C RID: 7692 RVA: 0x0009E96C File Offset: 0x0009D96C
		internal virtual void Flush()
		{
			this.mOutput.Flush();
		}

		// Token: 0x06001E0D RID: 7693 RVA: 0x0009E984 File Offset: 0x0009D984
		private byte[] GetBufferContents()
		{
			byte[] array = this.mBuffer.ToArray();
			this.mBuffer.SetLength(0L);
			return array;
		}

		// Token: 0x06001E0E RID: 7694 RVA: 0x0009E9AC File Offset: 0x0009D9AC
		private static void CheckType(byte type, byte alertDescription)
		{
			switch (type)
			{
			case 20:
			case 21:
			case 22:
			case 23:
			case 24:
				return;
			default:
				throw new TlsFatalAlert(alertDescription);
			}
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x0009E9E0 File Offset: 0x0009D9E0
		private static void CheckLength(int length, int limit, byte alertDescription)
		{
			if (length > limit)
			{
				throw new TlsFatalAlert(alertDescription);
			}
		}

		// Token: 0x0400137A RID: 4986
		private const int DEFAULT_PLAINTEXT_LIMIT = 16384;

		// Token: 0x0400137B RID: 4987
		internal const int TLS_HEADER_SIZE = 5;

		// Token: 0x0400137C RID: 4988
		internal const int TLS_HEADER_TYPE_OFFSET = 0;

		// Token: 0x0400137D RID: 4989
		internal const int TLS_HEADER_VERSION_OFFSET = 1;

		// Token: 0x0400137E RID: 4990
		internal const int TLS_HEADER_LENGTH_OFFSET = 3;

		// Token: 0x0400137F RID: 4991
		private TlsProtocol mHandler;

		// Token: 0x04001380 RID: 4992
		private Stream mInput;

		// Token: 0x04001381 RID: 4993
		private Stream mOutput;

		// Token: 0x04001382 RID: 4994
		private TlsCompression mPendingCompression = null;

		// Token: 0x04001383 RID: 4995
		private TlsCompression mReadCompression = null;

		// Token: 0x04001384 RID: 4996
		private TlsCompression mWriteCompression = null;

		// Token: 0x04001385 RID: 4997
		private TlsCipher mPendingCipher = null;

		// Token: 0x04001386 RID: 4998
		private TlsCipher mReadCipher = null;

		// Token: 0x04001387 RID: 4999
		private TlsCipher mWriteCipher = null;

		// Token: 0x04001388 RID: 5000
		private long mReadSeqNo = 0L;

		// Token: 0x04001389 RID: 5001
		private long mWriteSeqNo = 0L;

		// Token: 0x0400138A RID: 5002
		private MemoryStream mBuffer = new MemoryStream();

		// Token: 0x0400138B RID: 5003
		private TlsHandshakeHash mHandshakeHash = null;

		// Token: 0x0400138C RID: 5004
		private ProtocolVersion mReadVersion = null;

		// Token: 0x0400138D RID: 5005
		private ProtocolVersion mWriteVersion = null;

		// Token: 0x0400138E RID: 5006
		private bool mRestrictReadVersion = true;

		// Token: 0x0400138F RID: 5007
		private int mPlaintextLimit;

		// Token: 0x04001390 RID: 5008
		private int mCompressedLimit;

		// Token: 0x04001391 RID: 5009
		private int mCiphertextLimit;
	}
}
