using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Net;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200015E RID: 350
	public class GeneralName : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060008A9 RID: 2217 RVA: 0x00022E38 File Offset: 0x00021E38
		public GeneralName(X509Name directoryName)
		{
			this.obj = directoryName;
			this.tag = 4;
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00022E5C File Offset: 0x00021E5C
		public GeneralName(Asn1Object name, int tag)
		{
			this.obj = name;
			this.tag = tag;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00022E80 File Offset: 0x00021E80
		public GeneralName(int tag, Asn1Encodable name)
		{
			this.obj = name;
			this.tag = tag;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00022EA4 File Offset: 0x00021EA4
		public GeneralName(int tag, string name)
		{
			this.tag = tag;
			if (tag == 1 || tag == 2 || tag == 6)
			{
				this.obj = new DerIA5String(name);
				return;
			}
			if (tag == 8)
			{
				this.obj = new DerObjectIdentifier(name);
				return;
			}
			if (tag == 4)
			{
				this.obj = new X509Name(name);
				return;
			}
			if (tag != 7)
			{
				throw new ArgumentException("can't process string for tag: " + tag, "tag");
			}
			byte[] array = this.toGeneralNameEncoding(name);
			if (array == null)
			{
				throw new ArgumentException("IP Address is invalid", "name");
			}
			this.obj = new DerOctetString(array);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00022F40 File Offset: 0x00021F40
		public static GeneralName GetInstance(object obj)
		{
			if (obj == null || obj is GeneralName)
			{
				return (GeneralName)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
				int tagNo = asn1TaggedObject.TagNo;
				switch (tagNo)
				{
				case 0:
					return new GeneralName(tagNo, Asn1Sequence.GetInstance(asn1TaggedObject, false));
				case 1:
					return new GeneralName(tagNo, DerIA5String.GetInstance(asn1TaggedObject, false));
				case 2:
					return new GeneralName(tagNo, DerIA5String.GetInstance(asn1TaggedObject, false));
				case 3:
					throw new ArgumentException("unknown tag: " + tagNo);
				case 4:
					return new GeneralName(tagNo, X509Name.GetInstance(asn1TaggedObject, true));
				case 5:
					return new GeneralName(tagNo, Asn1Sequence.GetInstance(asn1TaggedObject, false));
				case 6:
					return new GeneralName(tagNo, DerIA5String.GetInstance(asn1TaggedObject, false));
				case 7:
					return new GeneralName(tagNo, Asn1OctetString.GetInstance(asn1TaggedObject, false));
				case 8:
					return new GeneralName(tagNo, DerObjectIdentifier.GetInstance(asn1TaggedObject, false));
				}
			}
			if (obj is byte[])
			{
				try
				{
					return GeneralName.GetInstance(Asn1Object.FromByteArray((byte[])obj));
				}
				catch (IOException)
				{
					throw new ArgumentException("unable to parse encoded general name");
				}
			}
			throw new ArgumentException("unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00023090 File Offset: 0x00022090
		public static GeneralName GetInstance(Asn1TaggedObject tagObj, bool explicitly)
		{
			return GeneralName.GetInstance(Asn1TaggedObject.GetInstance(tagObj, true));
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x000230AC File Offset: 0x000220AC
		public int TagNo
		{
			get
			{
				return this.tag;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x000230C0 File Offset: 0x000220C0
		public Asn1Encodable Name
		{
			get
			{
				return this.obj;
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x000230D4 File Offset: 0x000220D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.tag);
			stringBuilder.Append(": ");
			switch (this.tag)
			{
			case 1:
			case 2:
			case 6:
				stringBuilder.Append(DerIA5String.GetInstance(this.obj).GetString());
				goto IL_008C;
			case 4:
				stringBuilder.Append(X509Name.GetInstance(this.obj).ToString());
				goto IL_008C;
			}
			stringBuilder.Append(this.obj.ToString());
			IL_008C:
			return stringBuilder.ToString();
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00023174 File Offset: 0x00022174
		private byte[] toGeneralNameEncoding(string ip)
		{
			if (Org.BouncyCastle.Utilities.Net.IPAddress.IsValidIPv6WithNetmask(ip) || Org.BouncyCastle.Utilities.Net.IPAddress.IsValidIPv6(ip))
			{
				int num = ip.IndexOf('/');
				if (num < 0)
				{
					byte[] array = new byte[16];
					int[] array2 = this.parseIPv6(ip);
					this.copyInts(array2, array, 0);
					return array;
				}
				byte[] array3 = new byte[32];
				int[] array4 = this.parseIPv6(ip.Substring(0, num));
				this.copyInts(array4, array3, 0);
				string text = ip.Substring(num + 1);
				if (text.IndexOf(':') > 0)
				{
					array4 = this.parseIPv6(text);
				}
				else
				{
					array4 = this.parseMask(text);
				}
				this.copyInts(array4, array3, 16);
				return array3;
			}
			else
			{
				if (!Org.BouncyCastle.Utilities.Net.IPAddress.IsValidIPv4WithNetmask(ip) && !Org.BouncyCastle.Utilities.Net.IPAddress.IsValidIPv4(ip))
				{
					return null;
				}
				int num2 = ip.IndexOf('/');
				if (num2 < 0)
				{
					byte[] array5 = new byte[4];
					this.parseIPv4(ip, array5, 0);
					return array5;
				}
				byte[] array6 = new byte[8];
				this.parseIPv4(ip.Substring(0, num2), array6, 0);
				string text2 = ip.Substring(num2 + 1);
				if (text2.IndexOf('.') > 0)
				{
					this.parseIPv4(text2, array6, 4);
				}
				else
				{
					this.parseIPv4Mask(text2, array6, 4);
				}
				return array6;
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0002329C File Offset: 0x0002229C
		private void parseIPv4Mask(string mask, byte[] addr, int offset)
		{
			int num = int.Parse(mask);
			for (int num2 = 0; num2 != num; num2++)
			{
				IntPtr intPtr;
				addr[(int)(intPtr = (IntPtr)(num2 / 8 + offset))] = addr[(int)intPtr] | (byte)(1 << num2 % 8);
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x000232D8 File Offset: 0x000222D8
		private void parseIPv4(string ip, byte[] addr, int offset)
		{
			foreach (string text in ip.Split(new char[] { '.', '/' }))
			{
				addr[offset++] = (byte)int.Parse(text);
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00023320 File Offset: 0x00022320
		private int[] parseMask(string mask)
		{
			int[] array = new int[8];
			int num = int.Parse(mask);
			for (int num2 = 0; num2 != num; num2++)
			{
				int[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)(num2 / 16))] = array2[(int)intPtr] | (1 << num2 % 16);
			}
			return array;
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00023364 File Offset: 0x00022364
		private void copyInts(int[] parsedIp, byte[] addr, int offSet)
		{
			for (int num = 0; num != parsedIp.Length; num++)
			{
				addr[num * 2 + offSet] = (byte)(parsedIp[num] >> 8);
				addr[num * 2 + 1 + offSet] = (byte)parsedIp[num];
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x0002339C File Offset: 0x0002239C
		private int[] parseIPv6(string ip)
		{
			if (Platform.StartsWith(ip, "::"))
			{
				ip = ip.Substring(1);
			}
			else if (Platform.EndsWith(ip, "::"))
			{
				ip = ip.Substring(0, ip.Length - 1);
			}
			IEnumerator enumerator = ip.Split(new char[] { ':' }).GetEnumerator();
			int num = 0;
			int[] array = new int[8];
			int num2 = -1;
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				string text = (string)obj;
				if (text.Length == 0)
				{
					num2 = num;
					array[num++] = 0;
				}
				else if (text.IndexOf('.') < 0)
				{
					array[num++] = int.Parse(text, NumberStyles.AllowHexSpecifier);
				}
				else
				{
					string[] array2 = text.Split(new char[] { '.' });
					array[num++] = (int.Parse(array2[0]) << 8) | int.Parse(array2[1]);
					array[num++] = (int.Parse(array2[2]) << 8) | int.Parse(array2[3]);
				}
			}
			if (num != array.Length)
			{
				Array.Copy(array, num2, array, array.Length - (num - num2), num - num2);
				for (int num3 = num2; num3 != array.Length - (num - num2); num3++)
				{
					array[num3] = 0;
				}
			}
			return array;
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000234E0 File Offset: 0x000224E0
		public override Asn1Object ToAsn1Object()
		{
			return new DerTaggedObject(this.tag == 4, this.tag, this.obj);
		}

		// Token: 0x040005D6 RID: 1494
		public const int OtherName = 0;

		// Token: 0x040005D7 RID: 1495
		public const int Rfc822Name = 1;

		// Token: 0x040005D8 RID: 1496
		public const int DnsName = 2;

		// Token: 0x040005D9 RID: 1497
		public const int X400Address = 3;

		// Token: 0x040005DA RID: 1498
		public const int DirectoryName = 4;

		// Token: 0x040005DB RID: 1499
		public const int EdiPartyName = 5;

		// Token: 0x040005DC RID: 1500
		public const int UniformResourceIdentifier = 6;

		// Token: 0x040005DD RID: 1501
		public const int IPAddress = 7;

		// Token: 0x040005DE RID: 1502
		public const int RegisteredID = 8;

		// Token: 0x040005DF RID: 1503
		internal readonly Asn1Encodable obj;

		// Token: 0x040005E0 RID: 1504
		internal readonly int tag;
	}
}
