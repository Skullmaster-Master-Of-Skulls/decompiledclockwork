using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000153 RID: 339
	public class DerObjectIdentifier : Asn1Object
	{
		// Token: 0x06000851 RID: 2129 RVA: 0x000219A0 File Offset: 0x000209A0
		public static DerObjectIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is DerObjectIdentifier)
			{
				return (DerObjectIdentifier)obj;
			}
			if (obj is byte[])
			{
				return DerObjectIdentifier.FromOctetString((byte[])obj);
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x000219F0 File Offset: 0x000209F0
		public static DerObjectIdentifier GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DerObjectIdentifier.GetInstance(obj.GetObject());
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00021A08 File Offset: 0x00020A08
		public DerObjectIdentifier(string identifier)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (!DerObjectIdentifier.IsValidIdentifier(identifier))
			{
				throw new FormatException("string " + identifier + " not an OID");
			}
			this.identifier = identifier;
		}

		// Token: 0x06000854 RID: 2132 RVA: 0x00021A58 File Offset: 0x00020A58
		internal DerObjectIdentifier(DerObjectIdentifier oid, string branchID)
		{
			if (!DerObjectIdentifier.IsValidBranchID(branchID, 0))
			{
				throw new ArgumentException("string " + branchID + " not a valid OID branch", "branchID");
			}
			this.identifier = oid.Id + "." + branchID;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00021AB0 File Offset: 0x00020AB0
		public string Id
		{
			get
			{
				return this.identifier;
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00021AC4 File Offset: 0x00020AC4
		public virtual DerObjectIdentifier Branch(string branchID)
		{
			return new DerObjectIdentifier(this, branchID);
		}

		// Token: 0x06000857 RID: 2135 RVA: 0x00021AD8 File Offset: 0x00020AD8
		public virtual bool On(DerObjectIdentifier stem)
		{
			string id = this.Id;
			string id2 = stem.Id;
			return id.Length > id2.Length && id[id2.Length] == '.' && Platform.StartsWith(id, id2);
		}

		// Token: 0x06000858 RID: 2136 RVA: 0x00021B1C File Offset: 0x00020B1C
		internal DerObjectIdentifier(byte[] bytes)
		{
			this.identifier = DerObjectIdentifier.MakeOidStringFromBytes(bytes);
			this.body = Arrays.Clone(bytes);
		}

		// Token: 0x06000859 RID: 2137 RVA: 0x00021B50 File Offset: 0x00020B50
		private void WriteField(Stream outputStream, long fieldValue)
		{
			byte[] array = new byte[9];
			int num = 8;
			array[num] = (byte)(fieldValue & 127L);
			while (fieldValue >= 128L)
			{
				fieldValue >>= 7;
				array[--num] = (byte)((fieldValue & 127L) | 128L);
			}
			outputStream.Write(array, num, 9 - num);
		}

		// Token: 0x0600085A RID: 2138 RVA: 0x00021BA0 File Offset: 0x00020BA0
		private void WriteField(Stream outputStream, BigInteger fieldValue)
		{
			int num = (fieldValue.BitLength + 6) / 7;
			if (num == 0)
			{
				outputStream.WriteByte(0);
				return;
			}
			BigInteger bigInteger = fieldValue;
			byte[] array = new byte[num];
			for (int i = num - 1; i >= 0; i--)
			{
				array[i] = (byte)((bigInteger.IntValue & 127) | 128);
				bigInteger = bigInteger.ShiftRight(7);
			}
			byte[] array2;
			IntPtr intPtr;
			(array2 = array)[(int)(intPtr = (IntPtr)(num - 1))] = array2[(int)intPtr] & 127;
			outputStream.Write(array, 0, array.Length);
		}

		// Token: 0x0600085B RID: 2139 RVA: 0x00021C14 File Offset: 0x00020C14
		private void DoOutput(MemoryStream bOut)
		{
			OidTokenizer oidTokenizer = new OidTokenizer(this.identifier);
			string text = oidTokenizer.NextToken();
			int num = int.Parse(text) * 40;
			text = oidTokenizer.NextToken();
			if (text.Length <= 18)
			{
				this.WriteField(bOut, (long)num + long.Parse(text));
			}
			else
			{
				this.WriteField(bOut, new BigInteger(text).Add(BigInteger.ValueOf((long)num)));
			}
			while (oidTokenizer.HasMoreTokens)
			{
				text = oidTokenizer.NextToken();
				if (text.Length <= 18)
				{
					this.WriteField(bOut, long.Parse(text));
				}
				else
				{
					this.WriteField(bOut, new BigInteger(text));
				}
			}
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00021CB4 File Offset: 0x00020CB4
		internal byte[] GetBody()
		{
			lock (this)
			{
				if (this.body == null)
				{
					MemoryStream memoryStream = new MemoryStream();
					this.DoOutput(memoryStream);
					this.body = memoryStream.ToArray();
				}
			}
			return this.body;
		}

		// Token: 0x0600085D RID: 2141 RVA: 0x00021D18 File Offset: 0x00020D18
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(6, this.GetBody());
		}

		// Token: 0x0600085E RID: 2142 RVA: 0x00021D34 File Offset: 0x00020D34
		protected override int Asn1GetHashCode()
		{
			return this.identifier.GetHashCode();
		}

		// Token: 0x0600085F RID: 2143 RVA: 0x00021D4C File Offset: 0x00020D4C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerObjectIdentifier derObjectIdentifier = asn1Object as DerObjectIdentifier;
			return derObjectIdentifier != null && this.identifier.Equals(derObjectIdentifier.identifier);
		}

		// Token: 0x06000860 RID: 2144 RVA: 0x00021D78 File Offset: 0x00020D78
		public override string ToString()
		{
			return this.identifier;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00021D8C File Offset: 0x00020D8C
		private static bool IsValidBranchID(string branchID, int start)
		{
			bool flag = false;
			int num = branchID.Length;
			while (--num >= start)
			{
				char c = branchID[num];
				if ('0' <= c && c <= '9')
				{
					flag = true;
				}
				else
				{
					if (c != '.')
					{
						return false;
					}
					if (!flag)
					{
						return false;
					}
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00021DD4 File Offset: 0x00020DD4
		private static bool IsValidIdentifier(string identifier)
		{
			if (identifier.Length < 3 || identifier[1] != '.')
			{
				return false;
			}
			char c = identifier[0];
			return c >= '0' && c <= '2' && DerObjectIdentifier.IsValidBranchID(identifier, 2);
		}

		// Token: 0x06000863 RID: 2147 RVA: 0x00021E14 File Offset: 0x00020E14
		private static string MakeOidStringFromBytes(byte[] bytes)
		{
			StringBuilder stringBuilder = new StringBuilder();
			long num = 0L;
			BigInteger bigInteger = null;
			bool flag = true;
			for (int num2 = 0; num2 != bytes.Length; num2++)
			{
				int num3 = (int)bytes[num2];
				if (num <= 72057594037927808L)
				{
					num += (long)(num3 & 127);
					if ((num3 & 128) == 0)
					{
						if (flag)
						{
							if (num < 40L)
							{
								stringBuilder.Append('0');
							}
							else if (num < 80L)
							{
								stringBuilder.Append('1');
								num -= 40L;
							}
							else
							{
								stringBuilder.Append('2');
								num -= 80L;
							}
							flag = false;
						}
						stringBuilder.Append('.');
						stringBuilder.Append(num);
						num = 0L;
					}
					else
					{
						num <<= 7;
					}
				}
				else
				{
					if (bigInteger == null)
					{
						bigInteger = BigInteger.ValueOf(num);
					}
					bigInteger = bigInteger.Or(BigInteger.ValueOf((long)(num3 & 127)));
					if ((num3 & 128) == 0)
					{
						if (flag)
						{
							stringBuilder.Append('2');
							bigInteger = bigInteger.Subtract(BigInteger.ValueOf(80L));
							flag = false;
						}
						stringBuilder.Append('.');
						stringBuilder.Append(bigInteger);
						bigInteger = null;
						num = 0L;
					}
					else
					{
						bigInteger = bigInteger.ShiftLeft(7);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000864 RID: 2148 RVA: 0x00021F2C File Offset: 0x00020F2C
		internal static DerObjectIdentifier FromOctetString(byte[] enc)
		{
			int hashCode = Arrays.GetHashCode(enc);
			int num = hashCode & 1023;
			DerObjectIdentifier derObjectIdentifier2;
			lock (DerObjectIdentifier.cache)
			{
				DerObjectIdentifier derObjectIdentifier = DerObjectIdentifier.cache[num];
				if (derObjectIdentifier != null && Arrays.AreEqual(enc, derObjectIdentifier.GetBody()))
				{
					derObjectIdentifier2 = derObjectIdentifier;
				}
				else
				{
					derObjectIdentifier2 = (DerObjectIdentifier.cache[num] = new DerObjectIdentifier(enc));
				}
			}
			return derObjectIdentifier2;
		}

		// Token: 0x040005B1 RID: 1457
		private const long LONG_LIMIT = 72057594037927808L;

		// Token: 0x040005B2 RID: 1458
		private readonly string identifier;

		// Token: 0x040005B3 RID: 1459
		private byte[] body = null;

		// Token: 0x040005B4 RID: 1460
		private static readonly DerObjectIdentifier[] cache = new DerObjectIdentifier[1024];
	}
}
