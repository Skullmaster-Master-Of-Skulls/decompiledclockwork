using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200045E RID: 1118
	public class HeartbeatMessage
	{
		// Token: 0x06001DBD RID: 7613 RVA: 0x0009D8A8 File Offset: 0x0009C8A8
		public HeartbeatMessage(byte type, byte[] payload, int paddingLength)
		{
			if (!HeartbeatMessageType.IsValid(type))
			{
				throw new ArgumentException("not a valid HeartbeatMessageType value", "type");
			}
			if (payload == null || payload.Length >= 65536)
			{
				throw new ArgumentException("must have length < 2^16", "payload");
			}
			if (paddingLength < 16)
			{
				throw new ArgumentException("must be at least 16", "paddingLength");
			}
			this.mType = type;
			this.mPayload = payload;
			this.mPaddingLength = paddingLength;
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x0009D91C File Offset: 0x0009C91C
		public virtual void Encode(TlsContext context, Stream output)
		{
			TlsUtilities.WriteUint8(this.mType, output);
			TlsUtilities.CheckUint16(this.mPayload.Length);
			TlsUtilities.WriteUint16(this.mPayload.Length, output);
			output.Write(this.mPayload, 0, this.mPayload.Length);
			byte[] array = new byte[this.mPaddingLength];
			context.NonceRandomGenerator.NextBytes(array);
			output.Write(array, 0, array.Length);
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x0009D988 File Offset: 0x0009C988
		public static HeartbeatMessage Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			if (!HeartbeatMessageType.IsValid(b))
			{
				throw new TlsFatalAlert(47);
			}
			int num = TlsUtilities.ReadUint16(input);
			HeartbeatMessage.PayloadBuffer payloadBuffer = new HeartbeatMessage.PayloadBuffer();
			Streams.PipeAll(input, payloadBuffer);
			byte[] array = payloadBuffer.ToTruncatedByteArray(num);
			if (array == null)
			{
				return null;
			}
			TlsUtilities.CheckUint16(payloadBuffer.Length);
			int num2 = (int)payloadBuffer.Length - array.Length;
			return new HeartbeatMessage(b, array, num2);
		}

		// Token: 0x0400131E RID: 4894
		protected readonly byte mType;

		// Token: 0x0400131F RID: 4895
		protected readonly byte[] mPayload;

		// Token: 0x04001320 RID: 4896
		protected readonly int mPaddingLength;

		// Token: 0x0200045F RID: 1119
		internal class PayloadBuffer : MemoryStream
		{
			// Token: 0x06001DC0 RID: 7616 RVA: 0x0009D9F0 File Offset: 0x0009C9F0
			internal byte[] ToTruncatedByteArray(int payloadLength)
			{
				int num = payloadLength + 16;
				if (this.Length < (long)num)
				{
					return null;
				}
				byte[] buffer = this.GetBuffer();
				return Arrays.CopyOf(buffer, payloadLength);
			}
		}
	}
}
