using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004AD RID: 1197
	public abstract class TlsUtilities
	{
		// Token: 0x06002026 RID: 8230 RVA: 0x000A82F4 File Offset: 0x000A72F4
		public static void CheckUint8(int i)
		{
			if (!TlsUtilities.IsValidUint8(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000A8314 File Offset: 0x000A7314
		public static void CheckUint8(long i)
		{
			if (!TlsUtilities.IsValidUint8(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000A8334 File Offset: 0x000A7334
		public static void CheckUint16(int i)
		{
			if (!TlsUtilities.IsValidUint16(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000A8354 File Offset: 0x000A7354
		public static void CheckUint16(long i)
		{
			if (!TlsUtilities.IsValidUint16(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x000A8374 File Offset: 0x000A7374
		public static void CheckUint24(int i)
		{
			if (!TlsUtilities.IsValidUint24(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x000A8394 File Offset: 0x000A7394
		public static void CheckUint24(long i)
		{
			if (!TlsUtilities.IsValidUint24(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000A83B4 File Offset: 0x000A73B4
		public static void CheckUint32(long i)
		{
			if (!TlsUtilities.IsValidUint32(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x000A83D4 File Offset: 0x000A73D4
		public static void CheckUint48(long i)
		{
			if (!TlsUtilities.IsValidUint48(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x000A83F4 File Offset: 0x000A73F4
		public static void CheckUint64(long i)
		{
			if (!TlsUtilities.IsValidUint64(i))
			{
				throw new TlsFatalAlert(80);
			}
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000A8414 File Offset: 0x000A7414
		public static bool IsValidUint8(int i)
		{
			return (i & 255) == i;
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000A842C File Offset: 0x000A742C
		public static bool IsValidUint8(long i)
		{
			return (i & 255L) == i;
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000A8444 File Offset: 0x000A7444
		public static bool IsValidUint16(int i)
		{
			return (i & 65535) == i;
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000A845C File Offset: 0x000A745C
		public static bool IsValidUint16(long i)
		{
			return (i & 65535L) == i;
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x000A8474 File Offset: 0x000A7474
		public static bool IsValidUint24(int i)
		{
			return (i & 16777215) == i;
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000A848C File Offset: 0x000A748C
		public static bool IsValidUint24(long i)
		{
			return (i & 16777215L) == i;
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000A84A4 File Offset: 0x000A74A4
		public static bool IsValidUint32(long i)
		{
			return (i & (long)((ulong)(-1))) == i;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000A84B8 File Offset: 0x000A74B8
		public static bool IsValidUint48(long i)
		{
			return (i & 281474976710655L) == i;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000A84D4 File Offset: 0x000A74D4
		public static bool IsValidUint64(long i)
		{
			return true;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000A84E4 File Offset: 0x000A74E4
		public static bool IsSsl(TlsContext context)
		{
			return context.ServerVersion.IsSsl;
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000A84FC File Offset: 0x000A74FC
		public static bool IsTlsV11(ProtocolVersion version)
		{
			return ProtocolVersion.TLSv11.IsEqualOrEarlierVersionOf(version.GetEquivalentTLSVersion());
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000A851C File Offset: 0x000A751C
		public static bool IsTlsV11(TlsContext context)
		{
			return TlsUtilities.IsTlsV11(context.ServerVersion);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000A8534 File Offset: 0x000A7534
		public static bool IsTlsV12(ProtocolVersion version)
		{
			return ProtocolVersion.TLSv12.IsEqualOrEarlierVersionOf(version.GetEquivalentTLSVersion());
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000A8554 File Offset: 0x000A7554
		public static bool IsTlsV12(TlsContext context)
		{
			return TlsUtilities.IsTlsV12(context.ServerVersion);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000A856C File Offset: 0x000A756C
		public static void WriteUint8(byte i, Stream output)
		{
			output.WriteByte(i);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000A8580 File Offset: 0x000A7580
		public static void WriteUint8(byte i, byte[] buf, int offset)
		{
			buf[offset] = i;
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000A8594 File Offset: 0x000A7594
		public static void WriteUint16(int i, Stream output)
		{
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000A85B4 File Offset: 0x000A75B4
		public static void WriteUint16(int i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 8);
			buf[offset + 1] = (byte)i;
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000A85D0 File Offset: 0x000A75D0
		public static void WriteUint24(int i, Stream output)
		{
			output.WriteByte((byte)(i >> 16));
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000A85FC File Offset: 0x000A75FC
		public static void WriteUint24(int i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 16);
			buf[offset + 1] = (byte)(i >> 8);
			buf[offset + 2] = (byte)i;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000A8624 File Offset: 0x000A7624
		public static void WriteUint32(long i, Stream output)
		{
			output.WriteByte((byte)(i >> 24));
			output.WriteByte((byte)(i >> 16));
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000A865C File Offset: 0x000A765C
		public static void WriteUint32(long i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 24);
			buf[offset + 1] = (byte)(i >> 16);
			buf[offset + 2] = (byte)(i >> 8);
			buf[offset + 3] = (byte)i;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000A868C File Offset: 0x000A768C
		public static void WriteUint48(long i, Stream output)
		{
			output.WriteByte((byte)(i >> 40));
			output.WriteByte((byte)(i >> 32));
			output.WriteByte((byte)(i >> 24));
			output.WriteByte((byte)(i >> 16));
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000A86D8 File Offset: 0x000A76D8
		public static void WriteUint48(long i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 40);
			buf[offset + 1] = (byte)(i >> 32);
			buf[offset + 2] = (byte)(i >> 24);
			buf[offset + 3] = (byte)(i >> 16);
			buf[offset + 4] = (byte)(i >> 8);
			buf[offset + 5] = (byte)i;
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000A871C File Offset: 0x000A771C
		public static void WriteUint64(long i, Stream output)
		{
			output.WriteByte((byte)(i >> 56));
			output.WriteByte((byte)(i >> 48));
			output.WriteByte((byte)(i >> 40));
			output.WriteByte((byte)(i >> 32));
			output.WriteByte((byte)(i >> 24));
			output.WriteByte((byte)(i >> 16));
			output.WriteByte((byte)(i >> 8));
			output.WriteByte((byte)i);
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000A8780 File Offset: 0x000A7780
		public static void WriteUint64(long i, byte[] buf, int offset)
		{
			buf[offset] = (byte)(i >> 56);
			buf[offset + 1] = (byte)(i >> 48);
			buf[offset + 2] = (byte)(i >> 40);
			buf[offset + 3] = (byte)(i >> 32);
			buf[offset + 4] = (byte)(i >> 24);
			buf[offset + 5] = (byte)(i >> 16);
			buf[offset + 6] = (byte)(i >> 8);
			buf[offset + 7] = (byte)i;
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000A87D8 File Offset: 0x000A77D8
		public static void WriteOpaque8(byte[] buf, Stream output)
		{
			TlsUtilities.WriteUint8((byte)buf.Length, output);
			output.Write(buf, 0, buf.Length);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000A87FC File Offset: 0x000A77FC
		public static void WriteOpaque16(byte[] buf, Stream output)
		{
			TlsUtilities.WriteUint16(buf.Length, output);
			output.Write(buf, 0, buf.Length);
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000A8820 File Offset: 0x000A7820
		public static void WriteOpaque24(byte[] buf, Stream output)
		{
			TlsUtilities.WriteUint24(buf.Length, output);
			output.Write(buf, 0, buf.Length);
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000A8844 File Offset: 0x000A7844
		public static void WriteUint8Array(byte[] uints, Stream output)
		{
			output.Write(uints, 0, uints.Length);
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000A885C File Offset: 0x000A785C
		public static void WriteUint8Array(byte[] uints, byte[] buf, int offset)
		{
			for (int i = 0; i < uints.Length; i++)
			{
				TlsUtilities.WriteUint8(uints[i], buf, offset);
				offset++;
			}
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000A8888 File Offset: 0x000A7888
		public static void WriteUint8ArrayWithUint8Length(byte[] uints, Stream output)
		{
			TlsUtilities.CheckUint8(uints.Length);
			TlsUtilities.WriteUint8((byte)uints.Length, output);
			TlsUtilities.WriteUint8Array(uints, output);
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000A88B0 File Offset: 0x000A78B0
		public static void WriteUint8ArrayWithUint8Length(byte[] uints, byte[] buf, int offset)
		{
			TlsUtilities.CheckUint8(uints.Length);
			TlsUtilities.WriteUint8((byte)uints.Length, buf, offset);
			TlsUtilities.WriteUint8Array(uints, buf, offset + 1);
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000A88DC File Offset: 0x000A78DC
		public static void WriteUint16Array(int[] uints, Stream output)
		{
			for (int i = 0; i < uints.Length; i++)
			{
				TlsUtilities.WriteUint16(uints[i], output);
			}
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x000A8900 File Offset: 0x000A7900
		public static void WriteUint16Array(int[] uints, byte[] buf, int offset)
		{
			for (int i = 0; i < uints.Length; i++)
			{
				TlsUtilities.WriteUint16(uints[i], buf, offset);
				offset += 2;
			}
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000A892C File Offset: 0x000A792C
		public static void WriteUint16ArrayWithUint16Length(int[] uints, Stream output)
		{
			int num = 2 * uints.Length;
			TlsUtilities.CheckUint16(num);
			TlsUtilities.WriteUint16(num, output);
			TlsUtilities.WriteUint16Array(uints, output);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000A8954 File Offset: 0x000A7954
		public static void WriteUint16ArrayWithUint16Length(int[] uints, byte[] buf, int offset)
		{
			int num = 2 * uints.Length;
			TlsUtilities.CheckUint16(num);
			TlsUtilities.WriteUint16(num, buf, offset);
			TlsUtilities.WriteUint16Array(uints, buf, offset + 2);
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000A8980 File Offset: 0x000A7980
		public static byte[] EncodeOpaque8(byte[] buf)
		{
			TlsUtilities.CheckUint8(buf.Length);
			return Arrays.Prepend(buf, (byte)buf.Length);
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000A89A0 File Offset: 0x000A79A0
		public static byte[] EncodeUint8ArrayWithUint8Length(byte[] uints)
		{
			byte[] array = new byte[1 + uints.Length];
			TlsUtilities.WriteUint8ArrayWithUint8Length(uints, array, 0);
			return array;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000A89C4 File Offset: 0x000A79C4
		public static byte[] EncodeUint16ArrayWithUint16Length(int[] uints)
		{
			int num = 2 * uints.Length;
			byte[] array = new byte[2 + num];
			TlsUtilities.WriteUint16ArrayWithUint16Length(uints, array, 0);
			return array;
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000A89EC File Offset: 0x000A79EC
		public static byte ReadUint8(Stream input)
		{
			int num = input.ReadByte();
			if (num < 0)
			{
				throw new EndOfStreamException();
			}
			return (byte)num;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x000A8A0C File Offset: 0x000A7A0C
		public static byte ReadUint8(byte[] buf, int offset)
		{
			return buf[offset];
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x000A8A1C File Offset: 0x000A7A1C
		public static int ReadUint16(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			if ((num | num2) < 0)
			{
				throw new EndOfStreamException();
			}
			return (num << 8) | num2;
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000A8A48 File Offset: 0x000A7A48
		public static int ReadUint16(byte[] buf, int offset)
		{
			uint num = (uint)((uint)buf[offset] << 8);
			return (int)(num | (uint)buf[++offset]);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000A8A68 File Offset: 0x000A7A68
		public static int ReadUint24(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			int num3 = input.ReadByte();
			if ((num | num2 | num3) < 0)
			{
				throw new EndOfStreamException();
			}
			return (num << 16) | (num2 << 8) | num3;
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000A8AA4 File Offset: 0x000A7AA4
		public static int ReadUint24(byte[] buf, int offset)
		{
			uint num = (uint)((uint)buf[offset] << 16);
			num |= (uint)((uint)buf[++offset] << 8);
			return (int)(num | (uint)buf[++offset]);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000A8AD4 File Offset: 0x000A7AD4
		public static long ReadUint32(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			int num3 = input.ReadByte();
			int num4 = input.ReadByte();
			if (num4 < 0)
			{
				throw new EndOfStreamException();
			}
			return (long)((ulong)((num << 24) | (num2 << 16) | (num3 << 8) | num4));
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000A8B18 File Offset: 0x000A7B18
		public static long ReadUint32(byte[] buf, int offset)
		{
			uint num = (uint)((uint)buf[offset] << 24);
			num |= (uint)((uint)buf[++offset] << 16);
			num |= (uint)((uint)buf[++offset] << 8);
			num |= (uint)buf[++offset];
			return (long)((ulong)num);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000A8B54 File Offset: 0x000A7B54
		public static long ReadUint48(Stream input)
		{
			int num = TlsUtilities.ReadUint24(input);
			int num2 = TlsUtilities.ReadUint24(input);
			return (((long)num & (long)((ulong)(-1))) << 24) | ((long)num2 & (long)((ulong)(-1)));
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000A8B80 File Offset: 0x000A7B80
		public static long ReadUint48(byte[] buf, int offset)
		{
			int num = TlsUtilities.ReadUint24(buf, offset);
			int num2 = TlsUtilities.ReadUint24(buf, offset + 3);
			return (((long)num & (long)((ulong)(-1))) << 24) | ((long)num2 & (long)((ulong)(-1)));
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000A8BB0 File Offset: 0x000A7BB0
		public static byte[] ReadAllOrNothing(int length, Stream input)
		{
			if (length < 1)
			{
				return TlsUtilities.EmptyBytes;
			}
			byte[] array = new byte[length];
			int num = Streams.ReadFully(input, array);
			if (num == 0)
			{
				return null;
			}
			if (num != length)
			{
				throw new EndOfStreamException();
			}
			return array;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000A8BE8 File Offset: 0x000A7BE8
		public static byte[] ReadFully(int length, Stream input)
		{
			if (length < 1)
			{
				return TlsUtilities.EmptyBytes;
			}
			byte[] array = new byte[length];
			if (length != Streams.ReadFully(input, array))
			{
				throw new EndOfStreamException();
			}
			return array;
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000A8C18 File Offset: 0x000A7C18
		public static void ReadFully(byte[] buf, Stream input)
		{
			if (Streams.ReadFully(input, buf, 0, buf.Length) < buf.Length)
			{
				throw new EndOfStreamException();
			}
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000A8C3C File Offset: 0x000A7C3C
		public static byte[] ReadOpaque8(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte[] array = new byte[(int)b];
			TlsUtilities.ReadFully(array, input);
			return array;
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000A8C60 File Offset: 0x000A7C60
		public static byte[] ReadOpaque16(Stream input)
		{
			int num = TlsUtilities.ReadUint16(input);
			byte[] array = new byte[num];
			TlsUtilities.ReadFully(array, input);
			return array;
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x000A8C84 File Offset: 0x000A7C84
		public static byte[] ReadOpaque24(Stream input)
		{
			int num = TlsUtilities.ReadUint24(input);
			return TlsUtilities.ReadFully(num, input);
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x000A8CA0 File Offset: 0x000A7CA0
		public static byte[] ReadUint8Array(int count, Stream input)
		{
			byte[] array = new byte[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = TlsUtilities.ReadUint8(input);
			}
			return array;
		}

		// Token: 0x06002068 RID: 8296 RVA: 0x000A8CCC File Offset: 0x000A7CCC
		public static int[] ReadUint16Array(int count, Stream input)
		{
			int[] array = new int[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = TlsUtilities.ReadUint16(input);
			}
			return array;
		}

		// Token: 0x06002069 RID: 8297 RVA: 0x000A8CF8 File Offset: 0x000A7CF8
		public static ProtocolVersion ReadVersion(byte[] buf, int offset)
		{
			return ProtocolVersion.Get((int)buf[offset], (int)buf[offset + 1]);
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000A8D14 File Offset: 0x000A7D14
		public static ProtocolVersion ReadVersion(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			if (num2 < 0)
			{
				throw new EndOfStreamException();
			}
			return ProtocolVersion.Get(num, num2);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000A8D40 File Offset: 0x000A7D40
		public static int ReadVersionRaw(byte[] buf, int offset)
		{
			return ((int)buf[offset] << 8) | (int)buf[offset + 1];
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x000A8D58 File Offset: 0x000A7D58
		public static int ReadVersionRaw(Stream input)
		{
			int num = input.ReadByte();
			int num2 = input.ReadByte();
			if (num2 < 0)
			{
				throw new EndOfStreamException();
			}
			return (num << 8) | num2;
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000A8D84 File Offset: 0x000A7D84
		public static Asn1Object ReadAsn1Object(byte[] encoding)
		{
			MemoryStream memoryStream = new MemoryStream(encoding, false);
			Asn1InputStream asn1InputStream = new Asn1InputStream(memoryStream, encoding.Length);
			Asn1Object asn1Object = asn1InputStream.ReadObject();
			if (asn1Object == null)
			{
				throw new TlsFatalAlert(50);
			}
			if (memoryStream.Position != memoryStream.Length)
			{
				throw new TlsFatalAlert(50);
			}
			return asn1Object;
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000A8DCC File Offset: 0x000A7DCC
		public static Asn1Object ReadDerObject(byte[] encoding)
		{
			Asn1Object asn1Object = TlsUtilities.ReadAsn1Object(encoding);
			byte[] encoded = asn1Object.GetEncoded("DER");
			if (!Arrays.AreEqual(encoded, encoding))
			{
				throw new TlsFatalAlert(50);
			}
			return asn1Object;
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x000A8E00 File Offset: 0x000A7E00
		public static void WriteGmtUnixTime(byte[] buf, int offset)
		{
			int num = (int)(DateTimeUtilities.CurrentUnixMs() / 1000L);
			buf[offset] = (byte)(num >> 24);
			buf[offset + 1] = (byte)(num >> 16);
			buf[offset + 2] = (byte)(num >> 8);
			buf[offset + 3] = (byte)num;
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x000A8E40 File Offset: 0x000A7E40
		public static void WriteVersion(ProtocolVersion version, Stream output)
		{
			output.WriteByte((byte)version.MajorVersion);
			output.WriteByte((byte)version.MinorVersion);
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000A8E68 File Offset: 0x000A7E68
		public static void WriteVersion(ProtocolVersion version, byte[] buf, int offset)
		{
			buf[offset] = (byte)version.MajorVersion;
			buf[offset + 1] = (byte)version.MinorVersion;
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000A8E8C File Offset: 0x000A7E8C
		public static IList GetDefaultDssSignatureAlgorithms()
		{
			return TlsUtilities.VectorOfOne(new SignatureAndHashAlgorithm(2, 2));
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000A8EA8 File Offset: 0x000A7EA8
		public static IList GetDefaultECDsaSignatureAlgorithms()
		{
			return TlsUtilities.VectorOfOne(new SignatureAndHashAlgorithm(2, 3));
		}

		// Token: 0x06002074 RID: 8308 RVA: 0x000A8EC4 File Offset: 0x000A7EC4
		public static IList GetDefaultRsaSignatureAlgorithms()
		{
			return TlsUtilities.VectorOfOne(new SignatureAndHashAlgorithm(2, 1));
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x000A8EE0 File Offset: 0x000A7EE0
		public static byte[] GetExtensionData(IDictionary extensions, int extensionType)
		{
			if (extensions != null)
			{
				return (byte[])extensions[extensionType];
			}
			return null;
		}

		// Token: 0x06002076 RID: 8310 RVA: 0x000A8F14 File Offset: 0x000A7F14
		public static IList GetDefaultSupportedSignatureAlgorithms()
		{
			byte[] array = new byte[] { 2, 3, 4, 5, 6 };
			byte[] array2 = new byte[] { 1, 2, 3 };
			IList list = Platform.CreateArrayList();
			for (int i = 0; i < array2.Length; i++)
			{
				for (int j = 0; j < array.Length; j++)
				{
					list.Add(new SignatureAndHashAlgorithm(array[j], array2[i]));
				}
			}
			return list;
		}

		// Token: 0x06002077 RID: 8311 RVA: 0x000A8F80 File Offset: 0x000A7F80
		public static SignatureAndHashAlgorithm GetSignatureAndHashAlgorithm(TlsContext context, TlsSignerCredentials signerCredentials)
		{
			SignatureAndHashAlgorithm signatureAndHashAlgorithm = null;
			if (TlsUtilities.IsTlsV12(context))
			{
				signatureAndHashAlgorithm = signerCredentials.SignatureAndHashAlgorithm;
				if (signatureAndHashAlgorithm == null)
				{
					throw new TlsFatalAlert(80);
				}
			}
			return signatureAndHashAlgorithm;
		}

		// Token: 0x06002078 RID: 8312 RVA: 0x000A8FAC File Offset: 0x000A7FAC
		public static bool HasExpectedEmptyExtensionData(IDictionary extensions, int extensionType, byte alertDescription)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, extensionType);
			if (extensionData == null)
			{
				return false;
			}
			if (extensionData.Length != 0)
			{
				throw new TlsFatalAlert(alertDescription);
			}
			return true;
		}

		// Token: 0x06002079 RID: 8313 RVA: 0x000A8FD4 File Offset: 0x000A7FD4
		public static TlsSession ImportSession(byte[] sessionID, SessionParameters sessionParameters)
		{
			return new TlsSessionImpl(sessionID, sessionParameters);
		}

		// Token: 0x0600207A RID: 8314 RVA: 0x000A8FE8 File Offset: 0x000A7FE8
		public static bool IsSignatureAlgorithmsExtensionAllowed(ProtocolVersion clientVersion)
		{
			return ProtocolVersion.TLSv12.IsEqualOrEarlierVersionOf(clientVersion.GetEquivalentTLSVersion());
		}

		// Token: 0x0600207B RID: 8315 RVA: 0x000A9008 File Offset: 0x000A8008
		public static void AddSignatureAlgorithmsExtension(IDictionary extensions, IList supportedSignatureAlgorithms)
		{
			extensions[13] = TlsUtilities.CreateSignatureAlgorithmsExtension(supportedSignatureAlgorithms);
		}

		// Token: 0x0600207C RID: 8316 RVA: 0x000A9028 File Offset: 0x000A8028
		public static IList GetSignatureAlgorithmsExtension(IDictionary extensions)
		{
			byte[] extensionData = TlsUtilities.GetExtensionData(extensions, 13);
			if (extensionData != null)
			{
				return TlsUtilities.ReadSignatureAlgorithmsExtension(extensionData);
			}
			return null;
		}

		// Token: 0x0600207D RID: 8317 RVA: 0x000A904C File Offset: 0x000A804C
		public static byte[] CreateSignatureAlgorithmsExtension(IList supportedSignatureAlgorithms)
		{
			MemoryStream memoryStream = new MemoryStream();
			TlsUtilities.EncodeSupportedSignatureAlgorithms(supportedSignatureAlgorithms, false, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x0600207E RID: 8318 RVA: 0x000A9070 File Offset: 0x000A8070
		public static IList ReadSignatureAlgorithmsExtension(byte[] extensionData)
		{
			if (extensionData == null)
			{
				throw new ArgumentNullException("extensionData");
			}
			MemoryStream memoryStream = new MemoryStream(extensionData, false);
			IList list = TlsUtilities.ParseSupportedSignatureAlgorithms(false, memoryStream);
			TlsProtocol.AssertEmpty(memoryStream);
			return list;
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x000A90A4 File Offset: 0x000A80A4
		public static void EncodeSupportedSignatureAlgorithms(IList supportedSignatureAlgorithms, bool allowAnonymous, Stream output)
		{
			if (supportedSignatureAlgorithms == null)
			{
				throw new ArgumentNullException("supportedSignatureAlgorithms");
			}
			if (supportedSignatureAlgorithms.Count < 1 || supportedSignatureAlgorithms.Count >= 32768)
			{
				throw new ArgumentException("must have length from 1 to (2^15 - 1)", "supportedSignatureAlgorithms");
			}
			int num = 2 * supportedSignatureAlgorithms.Count;
			TlsUtilities.CheckUint16(num);
			TlsUtilities.WriteUint16(num, output);
			foreach (object obj in supportedSignatureAlgorithms)
			{
				SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
				if (!allowAnonymous && signatureAndHashAlgorithm.Signature == 0)
				{
					throw new ArgumentException("SignatureAlgorithm.anonymous MUST NOT appear in the signature_algorithms extension");
				}
				signatureAndHashAlgorithm.Encode(output);
			}
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x000A9164 File Offset: 0x000A8164
		public static IList ParseSupportedSignatureAlgorithms(bool allowAnonymous, Stream input)
		{
			int num = TlsUtilities.ReadUint16(input);
			if (num < 2 || (num & 1) != 0)
			{
				throw new TlsFatalAlert(50);
			}
			int num2 = num / 2;
			IList list = Platform.CreateArrayList(num2);
			for (int i = 0; i < num2; i++)
			{
				SignatureAndHashAlgorithm signatureAndHashAlgorithm = SignatureAndHashAlgorithm.Parse(input);
				if (!allowAnonymous && signatureAndHashAlgorithm.Signature == 0)
				{
					throw new TlsFatalAlert(47);
				}
				list.Add(signatureAndHashAlgorithm);
			}
			return list;
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x000A91C8 File Offset: 0x000A81C8
		public static void VerifySupportedSignatureAlgorithm(IList supportedSignatureAlgorithms, SignatureAndHashAlgorithm signatureAlgorithm)
		{
			if (supportedSignatureAlgorithms == null)
			{
				throw new ArgumentNullException("supportedSignatureAlgorithms");
			}
			if (supportedSignatureAlgorithms.Count < 1 || supportedSignatureAlgorithms.Count >= 32768)
			{
				throw new ArgumentException("must have length from 1 to (2^15 - 1)", "supportedSignatureAlgorithms");
			}
			if (signatureAlgorithm == null)
			{
				throw new ArgumentNullException("signatureAlgorithm");
			}
			if (signatureAlgorithm.Signature != 0)
			{
				foreach (object obj in supportedSignatureAlgorithms)
				{
					SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
					if (signatureAndHashAlgorithm.Hash == signatureAlgorithm.Hash && signatureAndHashAlgorithm.Signature == signatureAlgorithm.Signature)
					{
						return;
					}
				}
			}
			throw new TlsFatalAlert(47);
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x000A9294 File Offset: 0x000A8294
		public static byte[] PRF(TlsContext context, byte[] secret, string asciiLabel, byte[] seed, int size)
		{
			ProtocolVersion serverVersion = context.ServerVersion;
			if (serverVersion.IsSsl)
			{
				throw new InvalidOperationException("No PRF available for SSLv3 session");
			}
			byte[] array = Strings.ToByteArray(asciiLabel);
			byte[] array2 = TlsUtilities.Concat(array, seed);
			int prfAlgorithm = context.SecurityParameters.PrfAlgorithm;
			if (prfAlgorithm == 0)
			{
				return TlsUtilities.PRF_legacy(secret, array, array2, size);
			}
			IDigest digest = TlsUtilities.CreatePrfHash(prfAlgorithm);
			byte[] array3 = new byte[size];
			TlsUtilities.HMacHash(digest, secret, array2, array3);
			return array3;
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x000A9304 File Offset: 0x000A8304
		public static byte[] PRF_legacy(byte[] secret, string asciiLabel, byte[] seed, int size)
		{
			byte[] array = Strings.ToByteArray(asciiLabel);
			byte[] array2 = TlsUtilities.Concat(array, seed);
			return TlsUtilities.PRF_legacy(secret, array, array2, size);
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x000A932C File Offset: 0x000A832C
		internal static byte[] PRF_legacy(byte[] secret, byte[] label, byte[] labelSeed, int size)
		{
			int num = (secret.Length + 1) / 2;
			byte[] array = new byte[num];
			byte[] array2 = new byte[num];
			Array.Copy(secret, 0, array, 0, num);
			Array.Copy(secret, secret.Length - num, array2, 0, num);
			byte[] array3 = new byte[size];
			byte[] array4 = new byte[size];
			TlsUtilities.HMacHash(TlsUtilities.CreateHash(1), array, labelSeed, array3);
			TlsUtilities.HMacHash(TlsUtilities.CreateHash(2), array2, labelSeed, array4);
			for (int i = 0; i < size; i++)
			{
				byte[] array5;
				IntPtr intPtr;
				(array5 = array3)[(int)(intPtr = (IntPtr)i)] = array5[(int)intPtr] ^ array4[i];
			}
			return array3;
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x000A93BC File Offset: 0x000A83BC
		internal static byte[] Concat(byte[] a, byte[] b)
		{
			byte[] array = new byte[a.Length + b.Length];
			Array.Copy(a, 0, array, 0, a.Length);
			Array.Copy(b, 0, array, a.Length, b.Length);
			return array;
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x000A93F4 File Offset: 0x000A83F4
		internal static void HMacHash(IDigest digest, byte[] secret, byte[] seed, byte[] output)
		{
			HMac hmac = new HMac(digest);
			hmac.Init(new KeyParameter(secret));
			byte[] array = seed;
			int digestSize = digest.GetDigestSize();
			int num = (output.Length + digestSize - 1) / digestSize;
			byte[] array2 = new byte[hmac.GetMacSize()];
			byte[] array3 = new byte[hmac.GetMacSize()];
			for (int i = 0; i < num; i++)
			{
				hmac.BlockUpdate(array, 0, array.Length);
				hmac.DoFinal(array2, 0);
				array = array2;
				hmac.BlockUpdate(array, 0, array.Length);
				hmac.BlockUpdate(seed, 0, seed.Length);
				hmac.DoFinal(array3, 0);
				Array.Copy(array3, 0, output, digestSize * i, Math.Min(digestSize, output.Length - digestSize * i));
			}
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x000A94A4 File Offset: 0x000A84A4
		internal static void ValidateKeyUsage(X509CertificateStructure c, int keyUsageBits)
		{
			X509Extensions extensions = c.TbsCertificate.Extensions;
			if (extensions != null)
			{
				X509Extension extension = extensions.GetExtension(X509Extensions.KeyUsage);
				if (extension != null)
				{
					DerBitString instance = KeyUsage.GetInstance(extension);
					int num = (int)instance.GetBytes()[0];
					if ((num & keyUsageBits) != keyUsageBits)
					{
						throw new TlsFatalAlert(46);
					}
				}
			}
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x000A94F0 File Offset: 0x000A84F0
		internal static byte[] CalculateKeyBlock(TlsContext context, int size)
		{
			SecurityParameters securityParameters = context.SecurityParameters;
			byte[] masterSecret = securityParameters.MasterSecret;
			byte[] array = TlsUtilities.Concat(securityParameters.ServerRandom, securityParameters.ClientRandom);
			if (TlsUtilities.IsSsl(context))
			{
				return TlsUtilities.CalculateKeyBlock_Ssl(masterSecret, array, size);
			}
			return TlsUtilities.PRF(context, masterSecret, "key expansion", array, size);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x000A953C File Offset: 0x000A853C
		internal static byte[] CalculateKeyBlock_Ssl(byte[] master_secret, byte[] random, int size)
		{
			IDigest digest = TlsUtilities.CreateHash(1);
			IDigest digest2 = TlsUtilities.CreateHash(2);
			int digestSize = digest.GetDigestSize();
			byte[] array = new byte[digest2.GetDigestSize()];
			byte[] array2 = new byte[size + digestSize];
			int num = 0;
			int i = 0;
			while (i < size)
			{
				byte[] array3 = TlsUtilities.SSL3_CONST[num];
				digest2.BlockUpdate(array3, 0, array3.Length);
				digest2.BlockUpdate(master_secret, 0, master_secret.Length);
				digest2.BlockUpdate(random, 0, random.Length);
				digest2.DoFinal(array, 0);
				digest.BlockUpdate(master_secret, 0, master_secret.Length);
				digest.BlockUpdate(array, 0, array.Length);
				digest.DoFinal(array2, i);
				i += digestSize;
				num++;
			}
			return Arrays.CopyOfRange(array2, 0, size);
		}

		// Token: 0x0600208A RID: 8330 RVA: 0x000A95F0 File Offset: 0x000A85F0
		internal static byte[] CalculateMasterSecret(TlsContext context, byte[] pre_master_secret)
		{
			SecurityParameters securityParameters = context.SecurityParameters;
			byte[] array = (securityParameters.extendedMasterSecret ? securityParameters.SessionHash : TlsUtilities.Concat(securityParameters.ClientRandom, securityParameters.ServerRandom));
			if (TlsUtilities.IsSsl(context))
			{
				return TlsUtilities.CalculateMasterSecret_Ssl(pre_master_secret, array);
			}
			string text = (securityParameters.extendedMasterSecret ? ExporterLabel.extended_master_secret : "master secret");
			return TlsUtilities.PRF(context, pre_master_secret, text, array, 48);
		}

		// Token: 0x0600208B RID: 8331 RVA: 0x000A9658 File Offset: 0x000A8658
		internal static byte[] CalculateMasterSecret_Ssl(byte[] pre_master_secret, byte[] random)
		{
			IDigest digest = TlsUtilities.CreateHash(1);
			IDigest digest2 = TlsUtilities.CreateHash(2);
			int digestSize = digest.GetDigestSize();
			byte[] array = new byte[digest2.GetDigestSize()];
			byte[] array2 = new byte[digestSize * 3];
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				byte[] array3 = TlsUtilities.SSL3_CONST[i];
				digest2.BlockUpdate(array3, 0, array3.Length);
				digest2.BlockUpdate(pre_master_secret, 0, pre_master_secret.Length);
				digest2.BlockUpdate(random, 0, random.Length);
				digest2.DoFinal(array, 0);
				digest.BlockUpdate(pre_master_secret, 0, pre_master_secret.Length);
				digest.BlockUpdate(array, 0, array.Length);
				digest.DoFinal(array2, num);
				num += digestSize;
			}
			return array2;
		}

		// Token: 0x0600208C RID: 8332 RVA: 0x000A9704 File Offset: 0x000A8704
		internal static byte[] CalculateVerifyData(TlsContext context, string asciiLabel, byte[] handshakeHash)
		{
			if (TlsUtilities.IsSsl(context))
			{
				return handshakeHash;
			}
			SecurityParameters securityParameters = context.SecurityParameters;
			byte[] masterSecret = securityParameters.MasterSecret;
			int verifyDataLength = securityParameters.VerifyDataLength;
			return TlsUtilities.PRF(context, masterSecret, asciiLabel, handshakeHash, verifyDataLength);
		}

		// Token: 0x0600208D RID: 8333 RVA: 0x000A973C File Offset: 0x000A873C
		public static IDigest CreateHash(byte hashAlgorithm)
		{
			switch (hashAlgorithm)
			{
			case 1:
				return new MD5Digest();
			case 2:
				return new Sha1Digest();
			case 3:
				return new Sha224Digest();
			case 4:
				return new Sha256Digest();
			case 5:
				return new Sha384Digest();
			case 6:
				return new Sha512Digest();
			default:
				throw new ArgumentException("unknown HashAlgorithm", "hashAlgorithm");
			}
		}

		// Token: 0x0600208E RID: 8334 RVA: 0x000A97A0 File Offset: 0x000A87A0
		public static IDigest CreateHash(SignatureAndHashAlgorithm signatureAndHashAlgorithm)
		{
			if (signatureAndHashAlgorithm != null)
			{
				return TlsUtilities.CreateHash(signatureAndHashAlgorithm.Hash);
			}
			return new CombinedHash();
		}

		// Token: 0x0600208F RID: 8335 RVA: 0x000A97C4 File Offset: 0x000A87C4
		public static IDigest CloneHash(byte hashAlgorithm, IDigest hash)
		{
			switch (hashAlgorithm)
			{
			case 1:
				return new MD5Digest((MD5Digest)hash);
			case 2:
				return new Sha1Digest((Sha1Digest)hash);
			case 3:
				return new Sha224Digest((Sha224Digest)hash);
			case 4:
				return new Sha256Digest((Sha256Digest)hash);
			case 5:
				return new Sha384Digest((Sha384Digest)hash);
			case 6:
				return new Sha512Digest((Sha512Digest)hash);
			default:
				throw new ArgumentException("unknown HashAlgorithm", "hashAlgorithm");
			}
		}

		// Token: 0x06002090 RID: 8336 RVA: 0x000A984C File Offset: 0x000A884C
		public static IDigest CreatePrfHash(int prfAlgorithm)
		{
			if (prfAlgorithm == 0)
			{
				return new CombinedHash();
			}
			return TlsUtilities.CreateHash(TlsUtilities.GetHashAlgorithmForPrfAlgorithm(prfAlgorithm));
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x000A9870 File Offset: 0x000A8870
		public static IDigest ClonePrfHash(int prfAlgorithm, IDigest hash)
		{
			if (prfAlgorithm == 0)
			{
				return new CombinedHash((CombinedHash)hash);
			}
			return TlsUtilities.CloneHash(TlsUtilities.GetHashAlgorithmForPrfAlgorithm(prfAlgorithm), hash);
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x000A989C File Offset: 0x000A889C
		public static byte GetHashAlgorithmForPrfAlgorithm(int prfAlgorithm)
		{
			switch (prfAlgorithm)
			{
			case 0:
				throw new ArgumentException("legacy PRF not a valid algorithm", "prfAlgorithm");
			case 1:
				return 4;
			case 2:
				return 5;
			default:
				throw new ArgumentException("unknown PrfAlgorithm", "prfAlgorithm");
			}
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x000A98E4 File Offset: 0x000A88E4
		public static DerObjectIdentifier GetOidForHashAlgorithm(byte hashAlgorithm)
		{
			switch (hashAlgorithm)
			{
			case 1:
				return PkcsObjectIdentifiers.MD5;
			case 2:
				return X509ObjectIdentifiers.IdSha1;
			case 3:
				return NistObjectIdentifiers.IdSha224;
			case 4:
				return NistObjectIdentifiers.IdSha256;
			case 5:
				return NistObjectIdentifiers.IdSha384;
			case 6:
				return NistObjectIdentifiers.IdSha512;
			default:
				throw new ArgumentException("unknown HashAlgorithm", "hashAlgorithm");
			}
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x000A9948 File Offset: 0x000A8948
		internal static short GetClientCertificateType(Certificate clientCertificate, Certificate serverCertificate)
		{
			if (clientCertificate.IsEmpty)
			{
				return -1;
			}
			X509CertificateStructure certificateAt = clientCertificate.GetCertificateAt(0);
			SubjectPublicKeyInfo subjectPublicKeyInfo = certificateAt.SubjectPublicKeyInfo;
			short num;
			try
			{
				AsymmetricKeyParameter asymmetricKeyParameter = PublicKeyFactory.CreateKey(subjectPublicKeyInfo);
				if (asymmetricKeyParameter.IsPrivate)
				{
					throw new TlsFatalAlert(80);
				}
				if (asymmetricKeyParameter is RsaKeyParameters)
				{
					TlsUtilities.ValidateKeyUsage(certificateAt, 128);
					num = 1;
				}
				else if (asymmetricKeyParameter is DsaPublicKeyParameters)
				{
					TlsUtilities.ValidateKeyUsage(certificateAt, 128);
					num = 2;
				}
				else
				{
					if (!(asymmetricKeyParameter is ECPublicKeyParameters))
					{
						throw new TlsFatalAlert(43);
					}
					TlsUtilities.ValidateKeyUsage(certificateAt, 128);
					num = 64;
				}
			}
			catch (Exception ex)
			{
				throw new TlsFatalAlert(43, ex);
			}
			return num;
		}

		// Token: 0x06002095 RID: 8341 RVA: 0x000A9A00 File Offset: 0x000A8A00
		internal static void TrackHashAlgorithms(TlsHandshakeHash handshakeHash, IList supportedSignatureAlgorithms)
		{
			if (supportedSignatureAlgorithms != null)
			{
				foreach (object obj in supportedSignatureAlgorithms)
				{
					SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
					byte hash = signatureAndHashAlgorithm.Hash;
					handshakeHash.TrackHashAlgorithm(hash);
				}
			}
		}

		// Token: 0x06002096 RID: 8342 RVA: 0x000A9A6C File Offset: 0x000A8A6C
		public static bool HasSigningCapability(byte clientCertificateType)
		{
			switch (clientCertificateType)
			{
			case 1:
			case 2:
				break;
			default:
				if (clientCertificateType != 64)
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x06002097 RID: 8343 RVA: 0x000A9A94 File Offset: 0x000A8A94
		public static TlsSigner CreateTlsSigner(byte clientCertificateType)
		{
			switch (clientCertificateType)
			{
			case 1:
				return new TlsRsaSigner();
			case 2:
				return new TlsDssSigner();
			default:
				if (clientCertificateType != 64)
				{
					throw new ArgumentException("not a type with signing capability", "clientCertificateType");
				}
				return new TlsECDsaSigner();
			}
		}

		// Token: 0x06002098 RID: 8344 RVA: 0x000A9ADC File Offset: 0x000A8ADC
		private static byte[][] GenSsl3Const()
		{
			int num = 10;
			byte[][] array = new byte[num][];
			for (int i = 0; i < num; i++)
			{
				byte[] array2 = new byte[i + 1];
				Arrays.Fill(array2, (byte)(65 + i));
				array[i] = array2;
			}
			return array;
		}

		// Token: 0x06002099 RID: 8345 RVA: 0x000A9B18 File Offset: 0x000A8B18
		private static IList VectorOfOne(object obj)
		{
			IList list = Platform.CreateArrayList(1);
			list.Add(obj);
			return list;
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x000A9B38 File Offset: 0x000A8B38
		public static int GetCipherType(int ciphersuite)
		{
			int encryptionAlgorithm = TlsUtilities.GetEncryptionAlgorithm(ciphersuite);
			switch (encryptionAlgorithm)
			{
			case 1:
			case 2:
				return 0;
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 12:
			case 13:
			case 14:
				return 1;
			case 10:
			case 11:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
				break;
			default:
				switch (encryptionAlgorithm)
				{
				case 100:
				case 101:
					return 0;
				case 102:
					break;
				default:
					throw new TlsFatalAlert(80);
				}
				break;
			}
			return 2;
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x000A9BC8 File Offset: 0x000A8BC8
		public static int GetEncryptionAlgorithm(int ciphersuite)
		{
			if (ciphersuite <= 49327)
			{
				switch (ciphersuite)
				{
				case 1:
					return 0;
				case 2:
				case 44:
				case 45:
				case 46:
					return 0;
				case 3:
				case 6:
				case 7:
				case 8:
				case 9:
				case 11:
				case 12:
				case 14:
				case 15:
				case 17:
				case 18:
				case 20:
				case 21:
				case 23:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 42:
				case 43:
				case 52:
				case 58:
				case 70:
				case 71:
				case 72:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
				case 78:
				case 79:
				case 80:
				case 81:
				case 82:
				case 83:
				case 84:
				case 85:
				case 86:
				case 87:
				case 88:
				case 89:
				case 90:
				case 91:
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 97:
				case 98:
				case 99:
				case 100:
				case 101:
				case 102:
				case 108:
				case 109:
				case 110:
				case 111:
				case 112:
				case 113:
				case 114:
				case 115:
				case 116:
				case 117:
				case 118:
				case 119:
				case 120:
				case 121:
				case 122:
				case 123:
				case 124:
				case 125:
				case 126:
				case 127:
				case 128:
				case 129:
				case 130:
				case 131:
				case 137:
				case 155:
				case 166:
				case 167:
				case 191:
					goto IL_06A6;
				case 4:
				case 24:
					return 2;
				case 5:
				case 138:
				case 142:
				case 146:
					return 2;
				case 10:
				case 13:
				case 16:
				case 19:
				case 22:
				case 139:
				case 143:
				case 147:
					break;
				case 47:
				case 48:
				case 49:
				case 50:
				case 51:
				case 140:
				case 144:
				case 148:
					return 8;
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
				case 141:
				case 145:
				case 149:
					return 9;
				case 59:
				case 176:
				case 180:
				case 184:
					return 0;
				case 60:
				case 62:
				case 63:
				case 64:
				case 103:
				case 174:
				case 178:
				case 182:
					return 8;
				case 61:
				case 104:
				case 105:
				case 106:
				case 107:
					return 9;
				case 65:
				case 66:
				case 67:
				case 68:
				case 69:
					return 12;
				case 132:
				case 133:
				case 134:
				case 135:
				case 136:
					return 13;
				case 150:
				case 151:
				case 152:
				case 153:
				case 154:
					return 14;
				case 156:
				case 158:
				case 160:
				case 162:
				case 164:
				case 168:
				case 170:
				case 172:
					return 10;
				case 157:
				case 159:
				case 161:
				case 163:
				case 165:
				case 169:
				case 171:
				case 173:
					return 11;
				case 175:
				case 179:
				case 183:
					return 9;
				case 177:
				case 181:
				case 185:
					return 0;
				case 186:
				case 187:
				case 188:
				case 189:
				case 190:
					return 12;
				case 192:
				case 193:
				case 194:
				case 195:
				case 196:
					return 13;
				default:
					switch (ciphersuite)
					{
					case 49153:
					case 49158:
					case 49163:
					case 49168:
					case 49209:
						return 0;
					case 49154:
					case 49159:
					case 49164:
					case 49169:
					case 49174:
					case 49203:
						return 2;
					case 49155:
					case 49160:
					case 49165:
					case 49170:
					case 49178:
					case 49179:
					case 49180:
					case 49204:
						break;
					case 49156:
					case 49161:
					case 49166:
					case 49171:
					case 49181:
					case 49182:
					case 49183:
					case 49205:
						return 8;
					case 49157:
					case 49162:
					case 49167:
					case 49172:
					case 49184:
					case 49185:
					case 49186:
					case 49206:
						return 9;
					case 49173:
					case 49175:
					case 49176:
					case 49177:
					case 49212:
					case 49213:
					case 49214:
					case 49215:
					case 49216:
					case 49217:
					case 49218:
					case 49219:
					case 49220:
					case 49221:
					case 49222:
					case 49223:
					case 49224:
					case 49225:
					case 49226:
					case 49227:
					case 49228:
					case 49229:
					case 49230:
					case 49231:
					case 49232:
					case 49233:
					case 49234:
					case 49235:
					case 49236:
					case 49237:
					case 49238:
					case 49239:
					case 49240:
					case 49241:
					case 49242:
					case 49243:
					case 49244:
					case 49245:
					case 49246:
					case 49247:
					case 49248:
					case 49249:
					case 49250:
					case 49251:
					case 49252:
					case 49253:
					case 49254:
					case 49255:
					case 49256:
					case 49257:
					case 49258:
					case 49259:
					case 49260:
					case 49261:
					case 49262:
					case 49263:
					case 49264:
					case 49265:
					case 49284:
					case 49285:
						goto IL_06A6;
					case 49187:
					case 49189:
					case 49191:
					case 49193:
					case 49207:
						return 8;
					case 49188:
					case 49190:
					case 49192:
					case 49194:
					case 49208:
						return 9;
					case 49195:
					case 49197:
					case 49199:
					case 49201:
						return 10;
					case 49196:
					case 49198:
					case 49200:
					case 49202:
						return 11;
					case 49210:
						return 0;
					case 49211:
						return 0;
					case 49266:
					case 49268:
					case 49270:
					case 49272:
					case 49300:
					case 49302:
					case 49304:
					case 49306:
						return 12;
					case 49267:
					case 49269:
					case 49271:
					case 49273:
					case 49301:
					case 49303:
					case 49305:
					case 49307:
						return 13;
					case 49274:
					case 49276:
					case 49278:
					case 49280:
					case 49282:
					case 49286:
					case 49288:
					case 49290:
					case 49292:
					case 49294:
					case 49296:
					case 49298:
						return 19;
					case 49275:
					case 49277:
					case 49279:
					case 49281:
					case 49283:
					case 49287:
					case 49289:
					case 49291:
					case 49293:
					case 49295:
					case 49297:
					case 49299:
						return 20;
					case 49308:
					case 49310:
					case 49316:
					case 49318:
					case 49324:
						return 15;
					case 49309:
					case 49311:
					case 49317:
					case 49319:
					case 49325:
						return 17;
					case 49312:
					case 49314:
					case 49320:
					case 49322:
					case 49326:
						return 16;
					case 49313:
					case 49315:
					case 49321:
					case 49323:
					case 49327:
						return 18;
					default:
						goto IL_06A6;
					}
					break;
				}
				return 7;
			}
			switch (ciphersuite)
			{
			case 52243:
			case 52244:
			case 52245:
				return 102;
			default:
				switch (ciphersuite)
				{
				case 58384:
				case 58386:
				case 58388:
				case 58390:
				case 58392:
				case 58394:
				case 58396:
				case 58398:
					return 100;
				case 58385:
				case 58387:
				case 58389:
				case 58391:
				case 58393:
				case 58395:
				case 58397:
				case 58399:
					return 101;
				}
				break;
			}
			IL_06A6:
			throw new TlsFatalAlert(80);
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x000AA284 File Offset: 0x000A9284
		public static int GetKeyExchangeAlgorithm(int ciphersuite)
		{
			if (ciphersuite > 196)
			{
				switch (ciphersuite)
				{
				case 49153:
				case 49154:
				case 49155:
				case 49156:
				case 49157:
				case 49189:
				case 49190:
				case 49197:
				case 49198:
				case 49268:
				case 49269:
				case 49288:
				case 49289:
					return 16;
				case 49158:
				case 49159:
				case 49160:
				case 49161:
				case 49162:
				case 49187:
				case 49188:
				case 49195:
				case 49196:
				case 49266:
				case 49267:
				case 49286:
				case 49287:
				case 49324:
				case 49325:
				case 49326:
				case 49327:
					break;
				case 49163:
				case 49164:
				case 49165:
				case 49166:
				case 49167:
				case 49193:
				case 49194:
				case 49201:
				case 49202:
				case 49272:
				case 49273:
				case 49292:
				case 49293:
					return 18;
				case 49168:
				case 49169:
				case 49170:
				case 49171:
				case 49172:
				case 49191:
				case 49192:
				case 49199:
				case 49200:
				case 49270:
				case 49271:
				case 49290:
				case 49291:
					return 19;
				case 49173:
				case 49174:
				case 49175:
				case 49176:
				case 49177:
				case 49212:
				case 49213:
				case 49214:
				case 49215:
				case 49216:
				case 49217:
				case 49218:
				case 49219:
				case 49220:
				case 49221:
				case 49222:
				case 49223:
				case 49224:
				case 49225:
				case 49226:
				case 49227:
				case 49228:
				case 49229:
				case 49230:
				case 49231:
				case 49232:
				case 49233:
				case 49234:
				case 49235:
				case 49236:
				case 49237:
				case 49238:
				case 49239:
				case 49240:
				case 49241:
				case 49242:
				case 49243:
				case 49244:
				case 49245:
				case 49246:
				case 49247:
				case 49248:
				case 49249:
				case 49250:
				case 49251:
				case 49252:
				case 49253:
				case 49254:
				case 49255:
				case 49256:
				case 49257:
				case 49258:
				case 49259:
				case 49260:
				case 49261:
				case 49262:
				case 49263:
				case 49264:
				case 49265:
				case 49284:
				case 49285:
					goto IL_067D;
				case 49178:
				case 49181:
				case 49184:
					return 21;
				case 49179:
				case 49182:
				case 49185:
					return 23;
				case 49180:
				case 49183:
				case 49186:
					return 22;
				case 49203:
				case 49204:
				case 49205:
				case 49206:
				case 49207:
				case 49208:
				case 49209:
				case 49210:
				case 49211:
				case 49306:
				case 49307:
					return 24;
				case 49274:
				case 49275:
				case 49308:
				case 49309:
				case 49312:
				case 49313:
					return 1;
				case 49276:
				case 49277:
				case 49310:
				case 49311:
				case 49314:
				case 49315:
					return 5;
				case 49278:
				case 49279:
					return 9;
				case 49280:
				case 49281:
					return 3;
				case 49282:
				case 49283:
					return 7;
				case 49294:
				case 49295:
				case 49300:
				case 49301:
				case 49316:
				case 49317:
				case 49320:
				case 49321:
					return 13;
				case 49296:
				case 49297:
				case 49302:
				case 49303:
				case 49318:
				case 49319:
				case 49322:
				case 49323:
					return 14;
				case 49298:
				case 49299:
				case 49304:
				case 49305:
					return 15;
				default:
					switch (ciphersuite)
					{
					case 52243:
						return 19;
					case 52244:
						break;
					case 52245:
						return 5;
					default:
						switch (ciphersuite)
						{
						case 58384:
						case 58385:
							return 1;
						case 58386:
						case 58387:
							return 19;
						case 58388:
						case 58389:
							break;
						case 58390:
						case 58391:
							return 13;
						case 58392:
						case 58393:
							return 24;
						case 58394:
						case 58395:
							return 15;
						case 58396:
						case 58397:
							return 14;
						case 58398:
						case 58399:
							return 5;
						default:
							goto IL_067D;
						}
						break;
					}
					break;
				}
				return 17;
			}
			switch (ciphersuite)
			{
			case 1:
			case 2:
			case 4:
			case 5:
				return 1;
			case 3:
				goto IL_067D;
			default:
				switch (ciphersuite)
				{
				case 10:
				case 47:
				case 53:
				case 59:
				case 60:
				case 61:
				case 65:
				case 132:
				case 150:
				case 156:
				case 157:
				case 186:
				case 192:
					return 1;
				case 11:
				case 12:
				case 14:
				case 15:
				case 17:
				case 18:
				case 20:
				case 21:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 42:
				case 43:
				case 52:
				case 58:
				case 70:
				case 71:
				case 72:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
				case 78:
				case 79:
				case 80:
				case 81:
				case 82:
				case 83:
				case 84:
				case 85:
				case 86:
				case 87:
				case 88:
				case 89:
				case 90:
				case 91:
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 97:
				case 98:
				case 99:
				case 100:
				case 101:
				case 102:
				case 108:
				case 109:
				case 110:
				case 111:
				case 112:
				case 113:
				case 114:
				case 115:
				case 116:
				case 117:
				case 118:
				case 119:
				case 120:
				case 121:
				case 122:
				case 123:
				case 124:
				case 125:
				case 126:
				case 127:
				case 128:
				case 129:
				case 130:
				case 131:
				case 137:
				case 155:
				case 166:
				case 167:
				case 191:
					goto IL_067D;
				case 13:
				case 48:
				case 54:
				case 62:
				case 66:
				case 104:
				case 133:
				case 151:
				case 164:
				case 165:
				case 187:
				case 193:
					break;
				case 16:
				case 49:
				case 55:
				case 63:
				case 67:
				case 105:
				case 134:
				case 152:
				case 160:
				case 161:
				case 188:
				case 194:
					return 9;
				case 19:
				case 50:
				case 56:
				case 64:
				case 68:
				case 106:
				case 135:
				case 153:
				case 162:
				case 163:
				case 189:
				case 195:
					return 3;
				case 22:
				case 51:
				case 57:
				case 69:
				case 103:
				case 107:
				case 136:
				case 154:
				case 158:
				case 159:
				case 190:
				case 196:
					return 5;
				case 44:
				case 138:
				case 139:
				case 140:
				case 141:
				case 168:
				case 169:
				case 174:
				case 175:
				case 176:
				case 177:
					return 13;
				case 45:
				case 142:
				case 143:
				case 144:
				case 145:
				case 170:
				case 171:
				case 178:
				case 179:
				case 180:
				case 181:
					return 14;
				case 46:
				case 146:
				case 147:
				case 148:
				case 149:
				case 172:
				case 173:
				case 182:
				case 183:
				case 184:
				case 185:
					return 15;
				default:
					goto IL_067D;
				}
				break;
			}
			return 7;
			IL_067D:
			throw new TlsFatalAlert(80);
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x000AA918 File Offset: 0x000A9918
		public static int GetMacAlgorithm(int ciphersuite)
		{
			if (ciphersuite <= 196)
			{
				switch (ciphersuite)
				{
				case 1:
				case 4:
					return 1;
				case 2:
				case 5:
					return 2;
				case 3:
					goto IL_065B;
				default:
					switch (ciphersuite)
					{
					case 10:
					case 13:
					case 16:
					case 19:
					case 22:
					case 44:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
					case 50:
					case 51:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
					case 65:
					case 66:
					case 67:
					case 68:
					case 69:
					case 132:
					case 133:
					case 134:
					case 135:
					case 136:
					case 138:
					case 139:
					case 140:
					case 141:
					case 142:
					case 143:
					case 144:
					case 145:
					case 146:
					case 147:
					case 148:
					case 149:
					case 150:
					case 151:
					case 152:
					case 153:
					case 154:
						return 2;
					case 11:
					case 12:
					case 14:
					case 15:
					case 17:
					case 18:
					case 20:
					case 21:
					case 23:
					case 24:
					case 25:
					case 26:
					case 27:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
					case 40:
					case 41:
					case 42:
					case 43:
					case 52:
					case 58:
					case 70:
					case 71:
					case 72:
					case 73:
					case 74:
					case 75:
					case 76:
					case 77:
					case 78:
					case 79:
					case 80:
					case 81:
					case 82:
					case 83:
					case 84:
					case 85:
					case 86:
					case 87:
					case 88:
					case 89:
					case 90:
					case 91:
					case 92:
					case 93:
					case 94:
					case 95:
					case 96:
					case 97:
					case 98:
					case 99:
					case 100:
					case 101:
					case 102:
					case 108:
					case 109:
					case 110:
					case 111:
					case 112:
					case 113:
					case 114:
					case 115:
					case 116:
					case 117:
					case 118:
					case 119:
					case 120:
					case 121:
					case 122:
					case 123:
					case 124:
					case 125:
					case 126:
					case 127:
					case 128:
					case 129:
					case 130:
					case 131:
					case 137:
					case 155:
					case 166:
					case 167:
					case 191:
						goto IL_065B;
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					case 64:
					case 103:
					case 104:
					case 105:
					case 106:
					case 107:
					case 174:
					case 176:
					case 178:
					case 180:
					case 182:
					case 184:
					case 186:
					case 187:
					case 188:
					case 189:
					case 190:
					case 192:
					case 193:
					case 194:
					case 195:
					case 196:
						return 3;
					case 156:
					case 157:
					case 158:
					case 159:
					case 160:
					case 161:
					case 162:
					case 163:
					case 164:
					case 165:
					case 168:
					case 169:
					case 170:
					case 171:
					case 172:
					case 173:
						break;
					case 175:
					case 177:
					case 179:
					case 181:
					case 183:
					case 185:
						return 4;
					default:
						goto IL_065B;
					}
					break;
				}
			}
			else
			{
				switch (ciphersuite)
				{
				case 49153:
				case 49154:
				case 49155:
				case 49156:
				case 49157:
				case 49158:
				case 49159:
				case 49160:
				case 49161:
				case 49162:
				case 49163:
				case 49164:
				case 49165:
				case 49166:
				case 49167:
				case 49168:
				case 49169:
				case 49170:
				case 49171:
				case 49172:
				case 49178:
				case 49179:
				case 49180:
				case 49181:
				case 49182:
				case 49183:
				case 49184:
				case 49185:
				case 49186:
				case 49203:
				case 49204:
				case 49205:
				case 49206:
				case 49209:
					return 2;
				case 49173:
				case 49174:
				case 49175:
				case 49176:
				case 49177:
				case 49212:
				case 49213:
				case 49214:
				case 49215:
				case 49216:
				case 49217:
				case 49218:
				case 49219:
				case 49220:
				case 49221:
				case 49222:
				case 49223:
				case 49224:
				case 49225:
				case 49226:
				case 49227:
				case 49228:
				case 49229:
				case 49230:
				case 49231:
				case 49232:
				case 49233:
				case 49234:
				case 49235:
				case 49236:
				case 49237:
				case 49238:
				case 49239:
				case 49240:
				case 49241:
				case 49242:
				case 49243:
				case 49244:
				case 49245:
				case 49246:
				case 49247:
				case 49248:
				case 49249:
				case 49250:
				case 49251:
				case 49252:
				case 49253:
				case 49254:
				case 49255:
				case 49256:
				case 49257:
				case 49258:
				case 49259:
				case 49260:
				case 49261:
				case 49262:
				case 49263:
				case 49264:
				case 49265:
				case 49284:
				case 49285:
					goto IL_065B;
				case 49187:
				case 49189:
				case 49191:
				case 49193:
				case 49207:
				case 49210:
				case 49266:
				case 49268:
				case 49270:
				case 49272:
				case 49300:
				case 49302:
				case 49304:
				case 49306:
					return 3;
				case 49188:
				case 49190:
				case 49192:
				case 49194:
				case 49208:
				case 49211:
				case 49267:
				case 49269:
				case 49271:
				case 49273:
				case 49301:
				case 49303:
				case 49305:
				case 49307:
					return 4;
				case 49195:
				case 49196:
				case 49197:
				case 49198:
				case 49199:
				case 49200:
				case 49201:
				case 49202:
				case 49274:
				case 49275:
				case 49276:
				case 49277:
				case 49278:
				case 49279:
				case 49280:
				case 49281:
				case 49282:
				case 49283:
				case 49286:
				case 49287:
				case 49288:
				case 49289:
				case 49290:
				case 49291:
				case 49292:
				case 49293:
				case 49294:
				case 49295:
				case 49296:
				case 49297:
				case 49298:
				case 49299:
				case 49308:
				case 49309:
				case 49310:
				case 49311:
				case 49312:
				case 49313:
				case 49314:
				case 49315:
				case 49316:
				case 49317:
				case 49318:
				case 49319:
				case 49320:
				case 49321:
				case 49322:
				case 49323:
				case 49324:
				case 49325:
				case 49326:
				case 49327:
					break;
				default:
					switch (ciphersuite)
					{
					case 52243:
					case 52244:
					case 52245:
						break;
					default:
						switch (ciphersuite)
						{
						case 58384:
						case 58385:
						case 58386:
						case 58387:
						case 58388:
						case 58389:
						case 58390:
						case 58391:
						case 58392:
						case 58393:
						case 58394:
						case 58395:
						case 58396:
						case 58397:
						case 58398:
						case 58399:
							return 2;
						default:
							goto IL_065B;
						}
						break;
					}
					break;
				}
			}
			return 0;
			IL_065B:
			throw new TlsFatalAlert(80);
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x000AAF88 File Offset: 0x000A9F88
		public static ProtocolVersion GetMinimumVersion(int ciphersuite)
		{
			if (ciphersuite <= 197)
			{
				switch (ciphersuite)
				{
				case 59:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
					break;
				default:
					switch (ciphersuite)
					{
					case 103:
					case 104:
					case 105:
					case 106:
					case 107:
						break;
					default:
						switch (ciphersuite)
						{
						case 156:
						case 157:
						case 158:
						case 159:
						case 160:
						case 161:
						case 162:
						case 163:
						case 164:
						case 165:
						case 168:
						case 169:
						case 170:
						case 171:
						case 172:
						case 173:
						case 186:
						case 187:
						case 188:
						case 189:
						case 190:
						case 191:
						case 192:
						case 193:
						case 194:
						case 195:
						case 196:
						case 197:
							break;
						case 166:
						case 167:
						case 174:
						case 175:
						case 176:
						case 177:
						case 178:
						case 179:
						case 180:
						case 181:
						case 182:
						case 183:
						case 184:
						case 185:
							goto IL_0274;
						default:
							goto IL_0274;
						}
						break;
					}
					break;
				}
			}
			else
			{
				switch (ciphersuite)
				{
				case 49187:
				case 49188:
				case 49189:
				case 49190:
				case 49191:
				case 49192:
				case 49193:
				case 49194:
				case 49195:
				case 49196:
				case 49197:
				case 49198:
				case 49199:
				case 49200:
				case 49201:
				case 49202:
					break;
				default:
					switch (ciphersuite)
					{
					case 49266:
					case 49267:
					case 49268:
					case 49269:
					case 49270:
					case 49271:
					case 49272:
					case 49273:
					case 49274:
					case 49275:
					case 49276:
					case 49277:
					case 49278:
					case 49279:
					case 49280:
					case 49281:
					case 49282:
					case 49283:
					case 49284:
					case 49285:
					case 49286:
					case 49287:
					case 49288:
					case 49289:
					case 49290:
					case 49291:
					case 49292:
					case 49293:
					case 49294:
					case 49295:
					case 49296:
					case 49297:
					case 49298:
					case 49299:
					case 49308:
					case 49309:
					case 49310:
					case 49311:
					case 49312:
					case 49313:
					case 49314:
					case 49315:
					case 49316:
					case 49317:
					case 49318:
					case 49319:
					case 49320:
					case 49321:
					case 49322:
					case 49323:
					case 49324:
					case 49325:
					case 49326:
					case 49327:
						break;
					case 49300:
					case 49301:
					case 49302:
					case 49303:
					case 49304:
					case 49305:
					case 49306:
					case 49307:
						goto IL_0274;
					default:
						switch (ciphersuite)
						{
						case 52243:
						case 52244:
						case 52245:
							break;
						default:
							goto IL_0274;
						}
						break;
					}
					break;
				}
			}
			return ProtocolVersion.TLSv12;
			IL_0274:
			return ProtocolVersion.SSLv3;
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x000AB210 File Offset: 0x000AA210
		public static bool IsAeadCipherSuite(int ciphersuite)
		{
			return 2 == TlsUtilities.GetCipherType(ciphersuite);
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x000AB228 File Offset: 0x000AA228
		public static bool IsBlockCipherSuite(int ciphersuite)
		{
			return 1 == TlsUtilities.GetCipherType(ciphersuite);
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x000AB240 File Offset: 0x000AA240
		public static bool IsStreamCipherSuite(int ciphersuite)
		{
			return 0 == TlsUtilities.GetCipherType(ciphersuite);
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x000AB258 File Offset: 0x000AA258
		public static bool IsValidCipherSuiteForVersion(int cipherSuite, ProtocolVersion serverVersion)
		{
			return TlsUtilities.GetMinimumVersion(cipherSuite).IsEqualOrEarlierVersionOf(serverVersion.GetEquivalentTLSVersion());
		}

		// Token: 0x04001482 RID: 5250
		public static readonly byte[] EmptyBytes = new byte[0];

		// Token: 0x04001483 RID: 5251
		public static readonly short[] EmptyShorts = new short[0];

		// Token: 0x04001484 RID: 5252
		public static readonly int[] EmptyInts = new int[0];

		// Token: 0x04001485 RID: 5253
		public static readonly long[] EmptyLongs = new long[0];

		// Token: 0x04001486 RID: 5254
		internal static readonly byte[] SSL_CLIENT = new byte[] { 67, 76, 78, 84 };

		// Token: 0x04001487 RID: 5255
		internal static readonly byte[] SSL_SERVER = new byte[] { 83, 82, 86, 82 };

		// Token: 0x04001488 RID: 5256
		internal static readonly byte[][] SSL3_CONST = TlsUtilities.GenSsl3Const();
	}
}
