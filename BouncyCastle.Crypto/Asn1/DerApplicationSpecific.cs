using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001CB RID: 459
	public class DerApplicationSpecific : Asn1Object
	{
		// Token: 0x06000B79 RID: 2937 RVA: 0x0002E788 File Offset: 0x0002D788
		internal DerApplicationSpecific(bool isConstructed, int tag, byte[] octets)
		{
			this.isConstructed = isConstructed;
			this.tag = tag;
			this.octets = octets;
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0002E7B0 File Offset: 0x0002D7B0
		public DerApplicationSpecific(int tag, byte[] octets)
			: this(false, tag, octets)
		{
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0002E7C8 File Offset: 0x0002D7C8
		public DerApplicationSpecific(int tag, Asn1Encodable obj)
			: this(true, tag, obj)
		{
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0002E7E0 File Offset: 0x0002D7E0
		public DerApplicationSpecific(bool isExplicit, int tag, Asn1Encodable obj)
		{
			Asn1Object asn1Object = obj.ToAsn1Object();
			byte[] derEncoded = asn1Object.GetDerEncoded();
			this.isConstructed = Asn1TaggedObject.IsConstructed(isExplicit, asn1Object);
			this.tag = tag;
			if (isExplicit)
			{
				this.octets = derEncoded;
				return;
			}
			int lengthOfHeader = this.GetLengthOfHeader(derEncoded);
			byte[] array = new byte[derEncoded.Length - lengthOfHeader];
			Array.Copy(derEncoded, lengthOfHeader, array, 0, array.Length);
			this.octets = array;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0002E848 File Offset: 0x0002D848
		public DerApplicationSpecific(int tagNo, Asn1EncodableVector vec)
		{
			this.tag = tagNo;
			this.isConstructed = true;
			MemoryStream memoryStream = new MemoryStream();
			for (int num = 0; num != vec.Count; num++)
			{
				try
				{
					byte[] derEncoded = vec[num].GetDerEncoded();
					memoryStream.Write(derEncoded, 0, derEncoded.Length);
				}
				catch (IOException ex)
				{
					throw new InvalidOperationException("malformed object", ex);
				}
			}
			this.octets = memoryStream.ToArray();
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0002E8D0 File Offset: 0x0002D8D0
		private int GetLengthOfHeader(byte[] data)
		{
			int num = (int)data[1];
			if (num == 128)
			{
				return 2;
			}
			if (num <= 127)
			{
				return 2;
			}
			int num2 = num & 127;
			if (num2 > 4)
			{
				throw new InvalidOperationException("DER length more than 4 bytes: " + num2);
			}
			return num2 + 2;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0002E914 File Offset: 0x0002D914
		public bool IsConstructed()
		{
			return this.isConstructed;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0002E928 File Offset: 0x0002D928
		public byte[] GetContents()
		{
			return this.octets;
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0002E93C File Offset: 0x0002D93C
		public int ApplicationTag
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0002E950 File Offset: 0x0002D950
		public Asn1Object GetObject()
		{
			return Asn1Object.FromByteArray(this.GetContents());
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0002E968 File Offset: 0x0002D968
		public Asn1Object GetObject(int derTagNo)
		{
			if (derTagNo >= 31)
			{
				throw new IOException("unsupported tag number");
			}
			byte[] encoded = base.GetEncoded();
			byte[] array = this.ReplaceTagNumber(derTagNo, encoded);
			if ((encoded[0] & 32) != 0)
			{
				byte[] array2;
				(array2 = array)[0] = array2[0] | 32;
			}
			return Asn1Object.FromByteArray(array);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0002E9B0 File Offset: 0x0002D9B0
		internal override void Encode(DerOutputStream derOut)
		{
			int num = 64;
			if (this.isConstructed)
			{
				num |= 32;
			}
			derOut.WriteEncoded(num, this.tag, this.octets);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0002E9E0 File Offset: 0x0002D9E0
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerApplicationSpecific derApplicationSpecific = asn1Object as DerApplicationSpecific;
			return derApplicationSpecific != null && (this.isConstructed == derApplicationSpecific.isConstructed && this.tag == derApplicationSpecific.tag) && Arrays.AreEqual(this.octets, derApplicationSpecific.octets);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0002EA28 File Offset: 0x0002DA28
		protected override int Asn1GetHashCode()
		{
			return this.isConstructed.GetHashCode() ^ this.tag.GetHashCode() ^ Arrays.GetHashCode(this.octets);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0002EA60 File Offset: 0x0002DA60
		private byte[] ReplaceTagNumber(int newTag, byte[] input)
		{
			int num = (int)(input[0] & 31);
			int num2 = 1;
			if (num == 31)
			{
				num = 0;
				int num3 = (int)(input[num2++] & byte.MaxValue);
				if ((num3 & 127) == 0)
				{
					throw new InvalidOperationException("corrupted stream - invalid high tag number found");
				}
				while (num3 >= 0 && (num3 & 128) != 0)
				{
					num |= num3 & 127;
					num <<= 7;
					num3 = (int)(input[num2++] & byte.MaxValue);
				}
				num |= num3 & 127;
			}
			byte[] array = new byte[input.Length - num2 + 1];
			Array.Copy(input, num2, array, 1, array.Length - 1);
			array[0] = (byte)newTag;
			return array;
		}

		// Token: 0x04000796 RID: 1942
		private readonly bool isConstructed;

		// Token: 0x04000797 RID: 1943
		private readonly int tag;

		// Token: 0x04000798 RID: 1944
		private readonly byte[] octets;
	}
}
