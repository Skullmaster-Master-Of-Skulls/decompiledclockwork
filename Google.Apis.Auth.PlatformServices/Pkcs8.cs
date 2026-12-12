using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Google.Apis.Util;

namespace Google.Apis.Auth.OAuth2
{
	// Token: 0x02000007 RID: 7
	internal class Pkcs8
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002858 File Offset: 0x00000A58
		public static RSAParameters DecodeRsaParameters(string pkcs8PrivateKey)
		{
			pkcs8PrivateKey.ThrowIfNullOrEmpty("pkcs8PrivateKey");
			pkcs8PrivateKey = pkcs8PrivateKey.Trim();
			if (!pkcs8PrivateKey.StartsWith("-----BEGIN PRIVATE KEY-----") || !pkcs8PrivateKey.EndsWith("-----END PRIVATE KEY-----"))
			{
				throw new ArgumentException(string.Format("PKCS8 data must be contained within '{0}' and '{1}'.", "-----BEGIN PRIVATE KEY-----", "-----END PRIVATE KEY-----"), "pkcs8PrivateKey");
			}
			object[] array = (object[])((object[])Pkcs8.Asn1.Decode(Convert.FromBase64String(pkcs8PrivateKey.Substring("-----BEGIN PRIVATE KEY-----".Length, pkcs8PrivateKey.Length - "-----BEGIN PRIVATE KEY-----".Length - "-----END PRIVATE KEY-----".Length))))[2];
			return new RSAParameters
			{
				Modulus = Pkcs8.TrimLeadingZeroes((byte[])array[1], true),
				Exponent = Pkcs8.TrimLeadingZeroes((byte[])array[2], false),
				D = Pkcs8.TrimLeadingZeroes((byte[])array[3], true),
				P = Pkcs8.TrimLeadingZeroes((byte[])array[4], true),
				Q = Pkcs8.TrimLeadingZeroes((byte[])array[5], true),
				DP = Pkcs8.TrimLeadingZeroes((byte[])array[6], true),
				DQ = Pkcs8.TrimLeadingZeroes((byte[])array[7], true),
				InverseQ = Pkcs8.TrimLeadingZeroes((byte[])array[8], true)
			};
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000029A8 File Offset: 0x00000BA8
		internal static byte[] TrimLeadingZeroes(byte[] bs, bool alignTo8Bytes = true)
		{
			int num = 0;
			while (num < bs.Length && bs[num] == 0)
			{
				num++;
			}
			int num2 = bs.Length - num;
			if (alignTo8Bytes)
			{
				int num3 = num2 & 7;
				if (num3 != 0)
				{
					num2 += 8 - num3;
				}
			}
			if (num2 == bs.Length)
			{
				return bs;
			}
			byte[] array = new byte[num2];
			if (num2 < bs.Length)
			{
				Buffer.BlockCopy(bs, bs.Length - num2, array, 0, num2);
			}
			else
			{
				Buffer.BlockCopy(bs, 0, array, num2 - bs.Length, bs.Length);
			}
			return array;
		}

		/// <summary>
		/// An incomplete ASN.1 decoder, only implements what's required
		/// to decode a Service Credential.
		/// </summary>
		// Token: 0x02000015 RID: 21
		internal class Asn1
		{
			// Token: 0x06000069 RID: 105 RVA: 0x00003D3A File Offset: 0x00001F3A
			public static object Decode(byte[] bs)
			{
				return new Pkcs8.Asn1.Decoder(bs).Decode();
			}

			// Token: 0x02000021 RID: 33
			internal enum Tag
			{
				// Token: 0x04000095 RID: 149
				Integer = 2,
				// Token: 0x04000096 RID: 150
				OctetString = 4,
				// Token: 0x04000097 RID: 151
				Null,
				// Token: 0x04000098 RID: 152
				ObjectIdentifier,
				// Token: 0x04000099 RID: 153
				Sequence = 16
			}

			// Token: 0x02000022 RID: 34
			internal class Decoder
			{
				// Token: 0x0600008D RID: 141 RVA: 0x00004ABA File Offset: 0x00002CBA
				public Decoder(byte[] bytes)
				{
					this._bytes = bytes;
					this._index = 0;
				}

				// Token: 0x0600008E RID: 142 RVA: 0x00004AD0 File Offset: 0x00002CD0
				public object Decode()
				{
					Pkcs8.Asn1.Tag tag = this.ReadTag();
					switch (tag)
					{
					case Pkcs8.Asn1.Tag.Integer:
						return this.ReadInteger();
					case (Pkcs8.Asn1.Tag)3:
						break;
					case Pkcs8.Asn1.Tag.OctetString:
						return this.ReadOctetString();
					case Pkcs8.Asn1.Tag.Null:
						return this.ReadNull();
					case Pkcs8.Asn1.Tag.ObjectIdentifier:
						return this.ReadOid();
					default:
						if (tag == Pkcs8.Asn1.Tag.Sequence)
						{
							return this.ReadSequence();
						}
						break;
					}
					throw new NotSupportedException(string.Format("Tag '{0}' not supported.", tag));
				}

				// Token: 0x0600008F RID: 143 RVA: 0x00004B40 File Offset: 0x00002D40
				private byte NextByte()
				{
					byte[] bytes = this._bytes;
					int index = this._index;
					this._index = index + 1;
					return bytes[index];
				}

				// Token: 0x06000090 RID: 144 RVA: 0x00004B68 File Offset: 0x00002D68
				private byte[] ReadLengthPrefixedBytes()
				{
					int num = this.ReadLength();
					return this.ReadBytes(num);
				}

				// Token: 0x06000091 RID: 145 RVA: 0x00004B83 File Offset: 0x00002D83
				private byte[] ReadInteger()
				{
					return this.ReadLengthPrefixedBytes();
				}

				// Token: 0x06000092 RID: 146 RVA: 0x00004B8B File Offset: 0x00002D8B
				private object ReadOctetString()
				{
					return new Pkcs8.Asn1.Decoder(this.ReadLengthPrefixedBytes()).Decode();
				}

				// Token: 0x06000093 RID: 147 RVA: 0x00004B9D File Offset: 0x00002D9D
				private object ReadNull()
				{
					if (this.ReadLength() != 0)
					{
						throw new InvalidDataException("Invalid data, Null length must be 0.");
					}
					return null;
				}

				// Token: 0x06000094 RID: 148 RVA: 0x00004BB4 File Offset: 0x00002DB4
				private int[] ReadOid()
				{
					byte[] array = this.ReadLengthPrefixedBytes();
					List<int> list = new List<int>();
					bool flag = true;
					int i = 0;
					while (i < array.Length)
					{
						int num = 0;
						byte b;
						do
						{
							b = array[i++];
							if (((long)num & (long)((ulong)(-16777216))) != 0L)
							{
								goto Block_1;
							}
							num = (num << 7) | (int)(b & 127);
						}
						while ((b & 128) != 0);
						if (flag)
						{
							flag = false;
							list.Add(num / 40);
							list.Add(num % 40);
							continue;
						}
						list.Add(num);
						continue;
						Block_1:
						throw new NotSupportedException("Oid subId > 2^31 not supported.");
					}
					return list.ToArray();
				}

				// Token: 0x06000095 RID: 149 RVA: 0x00004C40 File Offset: 0x00002E40
				private object[] ReadSequence()
				{
					int num = this.ReadLength();
					int num2 = this._index + num;
					if (num2 < 0 || num2 > this._bytes.Length)
					{
						throw new InvalidDataException("Invalid sequence, too long.");
					}
					List<object> list = new List<object>();
					while (this._index < num2)
					{
						list.Add(this.Decode());
					}
					return list.ToArray();
				}

				// Token: 0x06000096 RID: 150 RVA: 0x00004C9C File Offset: 0x00002E9C
				private byte[] ReadBytes(int length)
				{
					if (length <= 0)
					{
						throw new ArgumentOutOfRangeException("length", "length must be positive.");
					}
					if (this._bytes.Length - length < 0)
					{
						throw new ArgumentException("Cannot read past end of buffer.");
					}
					byte[] array = new byte[length];
					Array.Copy(this._bytes, this._index, array, 0, length);
					this._index += length;
					return array;
				}

				// Token: 0x06000097 RID: 151 RVA: 0x00004D00 File Offset: 0x00002F00
				private Pkcs8.Asn1.Tag ReadTag()
				{
					int num = (int)(this.NextByte() & 31);
					if (num == 31)
					{
						throw new NotSupportedException("Tags of value > 30 not supported.");
					}
					return (Pkcs8.Asn1.Tag)num;
				}

				// Token: 0x06000098 RID: 152 RVA: 0x00004D28 File Offset: 0x00002F28
				private int ReadLength()
				{
					byte b = this.NextByte();
					if ((b & 128) == 0)
					{
						return (int)b;
					}
					if (b == 255)
					{
						throw new InvalidDataException("Invalid length byte: 0xff");
					}
					int num = (int)(b & 127);
					if (num == 0)
					{
						throw new NotSupportedException("Lengths in Indefinite Form not supported.");
					}
					int num2 = 0;
					for (int i = 0; i < num; i++)
					{
						if (((long)num2 & (long)((ulong)(-8388608))) != 0L)
						{
							throw new NotSupportedException("Lengths > 2^31 not supported.");
						}
						num2 = (num2 << 8) | (int)this.NextByte();
					}
					return num2;
				}

				// Token: 0x0400009A RID: 154
				private byte[] _bytes;

				// Token: 0x0400009B RID: 155
				private int _index;
			}
		}
	}
}
