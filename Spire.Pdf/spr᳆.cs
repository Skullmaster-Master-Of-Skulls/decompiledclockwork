using System;
using System.Collections;
using System.Collections.Specialized;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000825 RID: 2085
internal class spr\u1CC6
{
	// Token: 0x06003F81 RID: 16257 RVA: 0x0032FF18 File Offset: 0x0032EF18
	private spr\u1CC6()
	{
	}

	// Token: 0x06003F82 RID: 16258 RVA: 0x0032FF2C File Offset: 0x0032EF2C
	public static void ᜀ(int A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_002C;
				case 1:
					goto IL_0076;
				case 2:
					return;
				case 3:
					if (num >= 4)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
						if (false)
						{
						}
						A_1[A_2 + num] = (byte)A_0;
						A_0 >>= 8;
						num++;
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_002C:
				num2 = 3;
				continue;
				IL_0076:
				goto IL_002C;
			}
		}
	}

	// Token: 0x06003F83 RID: 16259 RVA: 0x0032FFBC File Offset: 0x0032EFBC
	public static void ᜀ(uint A_0, Stream A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					goto IL_002C;
				case 2:
					goto IL_0077;
				case 3:
					if (num >= 4)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0077;
					default:
						if (false)
						{
						}
						A_1.WriteByte((byte)A_0);
						A_0 >>= 8;
						num++;
						num2 = 2;
						continue;
					}
					break;
				}
				break;
				IL_002C:
				num2 = 3;
				continue;
				IL_0077:
				goto IL_002C;
			}
		}
	}

	// Token: 0x06003F84 RID: 16260 RVA: 0x0033004C File Offset: 0x0032F04C
	public static void ᜁ(string A_0, Stream A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0081;
				case 1:
					return;
				case 2:
					if (num >= A_0.Length)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
					{
						if (false)
						{
						}
						if (true)
						{
						}
						char c = A_0[num];
						A_1.WriteByte((byte)c);
						num++;
						num2 = 0;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0026;
				}
				break;
				IL_0026:
				num2 = 2;
				continue;
				IL_0081:
				goto IL_0026;
			}
		}
	}

	// Token: 0x06003F85 RID: 16261 RVA: 0x003300E8 File Offset: 0x0032F0E8
	public static bool ᜀ(long A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return (A_0 & 1L) != 0L;
	}

	// Token: 0x06003F86 RID: 16262 RVA: 0x00330130 File Offset: 0x0032F130
	public static int ᜁ(long A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0045:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0030;
		}
		long num2;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				num2 += 1L;
				num = 1;
				continue;
			case 1:
				goto IL_006E;
			case 2:
				goto IL_003D;
			}
			goto IL_0030;
		}
		IL_003D:
		if (A_0 % (long)A_1 != 0L)
		{
			goto IL_0045;
		}
		IL_006E:
		return (int)num2;
		IL_0030:
		num2 = A_0 / (long)A_1;
		num = 2;
		goto IL_001E;
	}

	// Token: 0x06003F87 RID: 16263 RVA: 0x003301B0 File Offset: 0x0032F1B0
	public static int ᜀ(long A_0, int A_1)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return spr\u1CC6.ᜁ(A_0, A_1) * A_1;
	}

	// Token: 0x06003F88 RID: 16264 RVA: 0x003301F4 File Offset: 0x0032F1F4
	public static void ᜁ(Stream A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0057:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0038;
		}
		int num2;
		for (;;)
		{
			IL_001E:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_007B;
			case 1:
				A_0.SetLength((long)num2);
				num = 0;
				continue;
			case 2:
				goto IL_004D;
			}
			goto IL_0038;
		}
		IL_004D:
		if (A_0.Length < (long)num2)
		{
			goto IL_0057;
		}
		IL_007B:
		A_0.Position = (long)num2;
		return;
		IL_0038:
		num2 = spr\u1CC6.ᜀ(A_0.Position, A_1);
		num = 2;
		goto IL_001E;
	}

	// Token: 0x06003F89 RID: 16265 RVA: 0x00330288 File Offset: 0x0032F288
	public static byte[] ᜀ(Stream A_0, int A_1)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		long position = A_0.Position;
		byte[] array = new byte[A_1];
		A_0.Read(array, 0, array.Length);
		A_0.Position = position;
		return array;
	}

	// Token: 0x06003F8A RID: 16266 RVA: 0x003302E8 File Offset: 0x0032F2E8
	public static void ᜀ(Stream A_0, Stream A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			int num3;
			byte[] array;
			switch (num2)
			{
			case 1:
				if (num3 <= 0)
				{
					num2 = 7;
					continue;
				}
				A_1.Write(array, 0, num3);
				goto IL_00FE;
			case 2:
				goto IL_00D8;
			case 3:
				goto IL_006A;
			case 4:
				goto IL_006A;
			case 5:
				goto IL_0068;
			case 6:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				array = new byte[4096];
				num2 = 3;
				continue;
			case 7:
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00FE:
				num2 = 4;
				continue;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			}
			IL_006A:
			num3 = A_0.Read(array, 0, array.Length);
			num2 = 1;
		}
		IL_0068:
		throw new ArgumentNullException(PdfNamedAction.b("\ue38f\ue091\uf793얕\uec97\ue899鍊ﾝ춟", num));
		IL_00D8:
		throw new ArgumentNullException(PdfNamedAction.b("\uf48f\ue191\ue093얕\uec97\ue899鍊ﾝ춟", num));
	}

	// Token: 0x06003F8B RID: 16267 RVA: 0x00330404 File Offset: 0x0032F404
	public static MemoryStream ᜁ(Stream A_0)
	{
		if (A_0 is MemoryStream)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return (MemoryStream)A_0;
			}
		}
		MemoryStream memoryStream = new MemoryStream((int)A_0.Length);
		spr\u1CC6.ᜀ(A_0, memoryStream);
		return memoryStream;
	}

	// Token: 0x06003F8C RID: 16268 RVA: 0x00330468 File Offset: 0x0032F468
	public static byte[] ᜀ(Stream A_0)
	{
		int num = 10;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = 2;
			for (;;)
			{
				MemoryStream memoryStream;
				byte[] array;
				switch (num2)
				{
				case 0:
					try
					{
						A_0.Position = 0L;
						spr\u1CC6.ᜀ(A_0, memoryStream);
						return array;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)memoryStream).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_00A0;
							}
							if (memoryStream == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_00A0:;
					}
					goto IL_00A3;
				case 1:
					goto IL_0054;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				IL_00A3:
				array = new byte[(int)A_0.Length];
				memoryStream = new MemoryStream(array);
				num2 = 0;
			}
			byte[] array2;
			return array2;
		}
		}
		IL_0054:
		throw new ArgumentNullException(PdfNamedAction.b("ﮇ\uf889\uef8b\udd8d\ue48f\ue091\uf193\uf795\uf597", num));
	}

	// Token: 0x06003F8D RID: 16269 RVA: 0x00330568 File Offset: 0x0032F568
	public static void ᜀ(string A_0, Stream A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			Stream stream = File.OpenRead(A_0);
			try
			{
				spr\u1CC6.ᜀ(stream, A_1);
			}
			finally
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0077;
					case 2:
						((IDisposable)stream).Dispose();
						num = 0;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num = 2;
				}
				IL_0077:;
			}
			break;
		}
		}
	}

	// Token: 0x06003F8E RID: 16270 RVA: 0x00330600 File Offset: 0x0032F600
	public static byte[] ᜌ(string A_0)
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			Stream stream = File.OpenRead(A_0);
			try
			{
				array = spr\u1CC6.ᜀ(stream);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_006D;
					case 2:
						((IDisposable)stream).Dispose();
						num = 1;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num = 2;
				}
				IL_006D:;
			}
			break;
		}
		}
		return array;
	}

	// Token: 0x06003F8F RID: 16271 RVA: 0x00330698 File Offset: 0x0032F698
	public static Stream ᜂ()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return spr\u1DA1.ᜂ(PdfNamedAction.b("Ȿ\uf180\uea82\uf784\ue286ꞈ\udb8a\ue98c\ue98e뾐솒\uf094\ue496\uf698\uee9a\uef9cﲞ쒠킢认\ueea6쒨쪪쪬쪮ﾰ\udcb2솴\uf2b6솸튺캼쮾닀\uedc2뗄꧆껈", num));
	}

	// Token: 0x06003F90 RID: 16272 RVA: 0x003306F0 File Offset: 0x0032F6F0
	public static byte[] ᜁ()
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			if (true)
			{
			}
			Stream stream = spr\u1CC6.ᜂ();
			try
			{
				array = spr\u1CC6.ᜀ(stream);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						((IDisposable)stream).Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_006C;
					}
					if (stream == null)
					{
						break;
					}
					num = 0;
				}
				IL_006C:;
			}
			break;
		}
		}
		return array;
	}

	// Token: 0x06003F91 RID: 16273 RVA: 0x00330788 File Offset: 0x0032F788
	public static string ᜁ(object A_0, string A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(PdfNamedAction.b("女뒃ﮅꢇ\ud989\uf88b\uef8d\ue28f\ue691麓", num), A_1);
				Type type = A_0.GetType();
				FieldInfo[] fields = type.GetFields();
				FieldInfo[] array = fields;
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= array.Length)
						{
							num3 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FB;
						default:
						{
							if (false)
							{
							}
							FieldInfo fieldInfo = array[num2];
							stringBuilder.AppendFormat(PdfNamedAction.b("女뒃ﮅ늇\uf189붋\uf38d벏늑꒓\uee95\ue397ꢙꚛ욝\udd9fꢡ", num), fieldInfo.Name, fieldInfo.GetValue(A_0), fieldInfo.GetValue(A_0));
							num2++;
							num3 = 3;
							continue;
						}
						}
						break;
					case 1:
						goto IL_0073;
					case 2:
						goto IL_008D;
					case 3:
						goto IL_0073;
					}
					break;
					IL_0073:
					num3 = 0;
				}
			}
			IL_008D:
			IL_00FB:
			stringBuilder.AppendFormat(PdfNamedAction.b("女뒃ﮅꢇ쾉\ue28b\uea8d", num), A_1);
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06003F92 RID: 16274 RVA: 0x003308AC File Offset: 0x0032F8AC
	public static bool ᜋ(string A_0)
	{
		while (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return false;
		}
		return A_0.Length > 0;
	}

	// Token: 0x06003F93 RID: 16275 RVA: 0x003308F8 File Offset: 0x0032F8F8
	public static string ᜀ(string A_0, int A_1)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				num2 = 7;
				continue;
			case 3:
				if (A_1 < A_0.Length)
				{
					num2 = 2;
					continue;
				}
				return A_0;
			case 4:
				goto IL_009D;
			case 5:
				if (spr\u1CC6.ᜋ(A_0))
				{
					num2 = 6;
					continue;
				}
				goto IL_0119;
			case 6:
				num2 = 3;
				continue;
			case 7:
				if (A_1 > PdfNamedAction.b("ꆎ뾐붒", num).Length)
				{
					num2 = 4;
					continue;
				}
				goto IL_006E;
			}
			if (A_1 <= 0)
			{
				goto IL_0119;
			}
			num2 = 0;
		}
		IL_006E:
		return A_0.Substring(0, A_1);
		IL_009D:
		return A_0.Substring(0, A_1 - PdfNamedAction.b("ꆎ뾐붒", num).Length) + PdfNamedAction.b("ꆎ뾐붒", num);
		IL_0119:
		return string.Empty;
	}

	// Token: 0x06003F94 RID: 16276 RVA: 0x00330A24 File Offset: 0x0032FA24
	public static string ᜊ(string A_0)
	{
		while (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return A_0;
		}
		return "";
	}

	// Token: 0x06003F95 RID: 16277 RVA: 0x00330A6C File Offset: 0x0032FA6C
	public static void ᜁ(string A_0, string A_1)
	{
		int num = 12;
		while (spr\u1CC6.ᜋ(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return;
			}
		}
		if (true)
		{
		}
		throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏\uf391\ue693\uf195\ued97\uf799鍊\uf09d풟芡잣장욧쒩쎫\udaad邯킱톳隵횷쾹킻튽\ue0bf귁뛃\ue6c5귇Ꟊ볋뫍ꧏ\uf2d1ꟓꋕ\uaad7동닛망컟", num), A_1);
	}

	// Token: 0x06003F96 RID: 16278 RVA: 0x00330AD0 File Offset: 0x0032FAD0
	public static void ᜀ(object A_0, string A_1)
	{
		while (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
		throw new ArgumentNullException(A_1);
	}

	// Token: 0x06003F97 RID: 16279 RVA: 0x00330B18 File Offset: 0x0032FB18
	public static void ᜀ(int A_0, int A_1, int A_2, string A_3)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0071;
			case 2:
				if (A_0 > A_2)
				{
					num2 = 1;
					continue;
				}
				goto IL_0073;
			case 3:
				num2 = 2;
				continue;
			}
			if (A_0 < A_1)
			{
				break;
			}
			num2 = 3;
		}
		IL_0037:
		throw new ArgumentOutOfRangeException(A_3, string.Format(PdfNamedAction.b("쒀ﮂ\uf584\ue286\uea88ﾊ\ue88c\ueb8e놐\uf292떔\ue196\uf898\uf79a\ue89c爵膠솢삤펦\udea8캪좬솮醰좲薴쪶馸\udaba펼\udbbe\ue1c0룂\uf4c4뫆\ue7c8", num), A_1, A_2));
		IL_0071:
		goto IL_0037;
		IL_0073:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0037;
		}
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06003F98 RID: 16280 RVA: 0x00330BC8 File Offset: 0x0032FBC8
	public static void ᜀ(int A_0, string A_1)
	{
		int num = 3;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 <= 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_004C;
			}
		}
		throw new ArgumentOutOfRangeException(A_1, PdfNamedAction.b("쒀ﮂ\uf584\ue286\uea88ﾊ\ue88c\ueb8e놐\uf292떔\ue796\uf698\ue89a\uf49c\ueb9e좠햢삤螦\udfa8쪪솬\udaae풰鶲", num));
		IL_004C:
		if (false)
		{
		}
	}

	// Token: 0x06003F99 RID: 16281 RVA: 0x00330C28 File Offset: 0x0032FC28
	public static double ᜀ(double A_0, double A_1, double A_2, double A_3, double A_4, bool A_5, string A_6)
	{
		int num = 6;
		double num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 10;
				continue;
			case 1:
				goto IL_0084;
			case 2:
				goto IL_0048;
			case 3:
				return num2;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0 > A_3)
					{
						num = 0;
						continue;
					}
					num2 = A_0;
					num = 1;
					continue;
				}
				break;
			case 5:
				return num2;
			case 7:
				goto IL_00A3;
			case 8:
				goto IL_0066;
			case 9:
				if (A_5)
				{
					num = 7;
					continue;
				}
				num2 = A_2;
				num = 3;
				continue;
			case 10:
				if (A_5)
				{
					num = 8;
					continue;
				}
				num2 = A_4;
				num = 5;
				continue;
			}
			if (A_0 < A_1)
			{
				num = 2;
				continue;
			}
			num = 4;
			continue;
			IL_0048:
			num = 9;
		}
		IL_0066:
		throw new ArgumentOutOfRangeException(A_6);
		IL_0084:
		return num2;
		IL_00A3:
		throw new ArgumentOutOfRangeException(A_6);
	}

	// Token: 0x06003F9A RID: 16282 RVA: 0x00330D40 File Offset: 0x0032FD40
	public static int ᜀ(double A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		long num = (long)A_0;
		return (int)num;
	}

	// Token: 0x06003F9B RID: 16283 RVA: 0x00330D80 File Offset: 0x0032FD80
	public static bool ᜉ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_004F:
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004F;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							return true;
						case 1:
						{
							if (num >= A_0.Length)
							{
								num2 = 0;
								continue;
							}
							char c = A_0[num];
							num2 = 6;
							continue;
						}
						case 2:
						{
							bool flag;
							return flag;
						}
						case 3:
							goto IL_0068;
						case 4:
						{
							if (true)
							{
							}
							bool flag = false;
							num2 = 2;
							continue;
						}
						case 5:
							goto IL_0068;
						case 6:
						{
							char c;
							if (c > '\u007f')
							{
								num2 = 4;
								continue;
							}
							num++;
							num2 = 5;
							continue;
						}
						}
						goto IL_004F;
						IL_0068:
						num2 = 1;
						break;
					}
				}
			}
			return true;
		}
	}

	// Token: 0x06003F9C RID: 16284 RVA: 0x00330E68 File Offset: 0x0032FE68
	public static bool ᜀ(string A_0, string A_1, bool A_2)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					A_0 = A_0.ToUpper();
					A_1 = A_1.ToUpper();
					num = 0;
					continue;
				}
				break;
			}
			IL_001C:
			if (true)
			{
			}
			if (A_2)
			{
				num = 2;
				continue;
			}
			break;
			goto IL_001C;
		}
		IL_006F:
		return A_0.IndexOf(A_1) >= 0;
	}

	// Token: 0x06003F9D RID: 16285 RVA: 0x00330EF4 File Offset: 0x0032FEF4
	public static bool ᜈ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_004F:
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004F;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
						{
							bool flag = false;
							num2 = 1;
							continue;
						}
						case 1:
						{
							bool flag;
							return flag;
						}
						case 2:
							goto IL_0068;
						case 3:
						{
							if (true)
							{
							}
							char c;
							if (c != ' ')
							{
								num2 = 0;
								continue;
							}
							num++;
							num2 = 2;
							continue;
						}
						case 4:
							goto IL_0068;
						case 5:
						{
							if (num >= A_0.Length)
							{
								num2 = 6;
								continue;
							}
							char c = A_0[num];
							num2 = 3;
							continue;
						}
						case 6:
							return true;
						}
						goto IL_004F;
						IL_0068:
						num2 = 5;
						break;
					}
				}
			}
			return true;
		}
	}

	// Token: 0x06003F9E RID: 16286 RVA: 0x00330FDC File Offset: 0x0032FFDC
	public static bool ᜇ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_004F:
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004F;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_005E;
						case 1:
						{
							if (num >= A_0.Length)
							{
								num2 = 6;
								continue;
							}
							char c = A_0[num];
							num2 = 4;
							continue;
						}
						case 2:
						{
							bool flag;
							return flag;
						}
						case 3:
						{
							bool flag = false;
							num2 = 2;
							continue;
						}
						case 4:
						{
							char c;
							if (!char.IsWhiteSpace(c))
							{
								num2 = 3;
								continue;
							}
							num++;
							num2 = 0;
							continue;
						}
						case 5:
							goto IL_005E;
						case 6:
							goto IL_0079;
						}
						goto IL_004F;
						IL_005E:
						num2 = 1;
						break;
					}
				}
			}
			IL_0079:
			if (true)
			{
			}
			return true;
		}
	}

	// Token: 0x06003F9F RID: 16287 RVA: 0x003310C4 File Offset: 0x003300C4
	public static bool ᜆ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0083:
					num++;
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num >= A_0.Length)
						{
							num2 = 6;
							continue;
						}
						char c = A_0[num];
						num2 = 5;
						continue;
					}
					case 1:
					{
						bool flag = true;
						num2 = 4;
						continue;
					}
					case 2:
						goto IL_0066;
					case 3:
						goto IL_0066;
					case 4:
					{
						bool flag;
						return flag;
					}
					case 5:
					{
						char c;
						if (char.IsWhiteSpace(c))
						{
							num2 = 1;
							continue;
						}
						goto IL_0083;
					}
					case 6:
						return false;
					}
					break;
					IL_0066:
					num2 = 0;
				}
			}
			return false;
		}
	}

	// Token: 0x06003FA0 RID: 16288 RVA: 0x003311AC File Offset: 0x003301AC
	public static bool ᜃ(int A_0)
	{
		if (true)
		{
		}
		for (;;)
		{
			IL_0046:
			for (;;)
			{
				IL_0048:
				int num = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							num = 2;
							continue;
						case 1:
							goto IL_008E;
						case 2:
							if (A_0 == 32)
							{
								num = 1;
								continue;
							}
							return false;
						case 3:
							switch (A_0)
							{
							case 9:
							case 10:
							case 13:
								return true;
							case 11:
							case 12:
								return false;
							default:
								num = 0;
								continue;
							}
							break;
						}
						goto IL_0046;
					}
				}
			}
		}
		return true;
		IL_008E:
		return true;
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x0033124C File Offset: 0x0033024C
	public static int ᜂ(char A_0)
	{
		int num = 8;
		int num2 = 0;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 1:
				if (num3 >= 0)
				{
					num2 = 6;
					continue;
				}
				goto IL_006C;
			case 2:
				goto IL_006A;
			case 3:
				num2 = 7;
				continue;
			case 4:
				num4 = spr\u1CC6.ᜁ(A_0) + 10;
				goto IL_00C8;
			case 5:
				if (num3 > 15)
				{
					num2 = 2;
					continue;
				}
				return num3;
			case 6:
				goto IL_0052;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0052;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num4 = (int)(A_0 - '0');
					goto IL_00C8;
				}
				break;
			}
			if (A_0 <= '9')
			{
				num2 = 3;
				continue;
			}
			num2 = 4;
			continue;
			IL_0052:
			num2 = 5;
			continue;
			IL_00C8:
			num3 = num4;
			num2 = 1;
		}
		IL_006A:
		IL_006C:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue285\ue187\ued89\ue58b揄", num));
	}

	// Token: 0x06003FA2 RID: 16290 RVA: 0x00331344 File Offset: 0x00330344
	public static int ᜁ(char A_0)
	{
		int num = 12;
		int num2 = 3;
		for (;;)
		{
			int num3;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					if (num3 >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_007E;
				case 2:
					goto IL_006F;
				case 4:
					goto IL_0086;
				case 5:
					goto IL_007E;
				}
				if (true)
				{
				}
				num3 = (int)(A_0 - ((A_0 <= 'Z') ? 'A' : 'a'));
				num2 = 1;
				continue;
				IL_007E:
				num2 = 4;
				continue;
			}
			IL_006F:
			if (num3 <= 25)
			{
				return num3;
			}
			num2 = 5;
		}
		IL_0086:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue689\ue98b揄\ue48f\uf791\ue693", num));
	}

	// Token: 0x06003FA3 RID: 16291 RVA: 0x00331414 File Offset: 0x00330414
	public static bool ᜂ(int A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006E;
			case 1:
				goto IL_0083;
			case 2:
				if (A_0 > 122)
				{
					num = 0;
					continue;
				}
				return true;
			case 3:
				if (A_0 >= 65)
				{
					num = 1;
					continue;
				}
				return false;
			case 4:
				goto IL_0085;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (A_0 >= 97)
			{
				num = 4;
				continue;
			}
			IL_006E:
			num = 3;
			continue;
			IL_0085:
			num = 2;
		}
		IL_0083:
		if (true)
		{
		}
		return A_0 <= 90;
	}

	// Token: 0x06003FA4 RID: 16292 RVA: 0x003314C0 File Offset: 0x003304C0
	public static bool ᜁ(int A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			if (spr\u1CC6.ᜂ(A_0))
			{
				return true;
			}
			break;
		}
		return spr\u1CC6.ᜀ(A_0);
	}

	// Token: 0x06003FA5 RID: 16293 RVA: 0x00331510 File Offset: 0x00330510
	public static bool ᜀ(char A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				num = 9;
				continue;
			case 2:
				if (A_0 > 'F')
				{
					num = 5;
					continue;
				}
				goto IL_00C2;
			case 3:
				goto IL_0088;
			case 4:
				if (A_0 >= 'A')
				{
					num = 7;
					continue;
				}
				goto IL_00A5;
			case 5:
				goto IL_00A5;
			case 6:
				if (A_0 >= 'a')
				{
					goto IL_00B5;
				}
				return false;
			case 7:
				num = 2;
				continue;
			case 8:
				goto IL_00C0;
			case 9:
				if (A_0 > '9')
				{
					num = 3;
					continue;
				}
				goto IL_00C2;
			}
			if (A_0 >= '0')
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			IL_0088:
			num = 4;
			continue;
			IL_00A5:
			num = 6;
			continue;
			IL_00B5:
			num = 8;
			continue;
			IL_00C2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00B5;
			default:
				goto IL_00D8;
			}
		}
		return false;
		IL_00C0:
		return A_0 <= 'f';
		IL_00D8:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x06003FA6 RID: 16294 RVA: 0x00331608 File Offset: 0x00330608
	public static bool ᜅ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0083:
					num++;
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0079;
					case 1:
						goto IL_005E;
					case 2:
						goto IL_005E;
					case 3:
					{
						bool flag;
						return flag;
					}
					case 4:
					{
						if (num >= A_0.Length)
						{
							num2 = 0;
							continue;
						}
						char c = A_0[num];
						num2 = 5;
						continue;
					}
					case 5:
					{
						char c;
						if (!spr\u1CC6.ᜀ((int)c))
						{
							num2 = 6;
							continue;
						}
						goto IL_0083;
					}
					case 6:
					{
						bool flag = false;
						num2 = 3;
						continue;
					}
					}
					break;
					IL_005E:
					num2 = 4;
				}
			}
			IL_0079:
			if (true)
			{
			}
			return true;
		}
	}

	// Token: 0x06003FA7 RID: 16295 RVA: 0x003316F0 File Offset: 0x003306F0
	public static bool ᜄ(string A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
			for (;;)
			{
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0083:
					num++;
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0066;
					case 1:
					{
						bool flag;
						return flag;
					}
					case 2:
					{
						char c;
						if (!spr\u1CC6.ᜀ(c))
						{
							num2 = 6;
							continue;
						}
						goto IL_0083;
					}
					case 3:
						goto IL_0066;
					case 4:
						return true;
					case 5:
					{
						if (num >= A_0.Length)
						{
							num2 = 4;
							continue;
						}
						char c = A_0[num];
						num2 = 2;
						continue;
					}
					case 6:
					{
						bool flag = false;
						num2 = 1;
						continue;
					}
					}
					break;
					IL_0066:
					num2 = 5;
				}
			}
			return true;
		}
	}

	// Token: 0x06003FA8 RID: 16296 RVA: 0x003317D8 File Offset: 0x003307D8
	public static string ᜀ(byte[] A_0, int A_1, int A_2, bool A_3)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder(A_2 * 2);
			int num = 9;
			for (;;)
			{
				int num2;
				int num3;
				int num4;
				switch (num)
				{
				case 0:
					num2 = -1;
					goto IL_00DE;
				case 1:
					goto IL_008F;
				case 2:
					if (A_3)
					{
						goto IL_00F0;
					}
					goto IL_0052;
				case 3:
					goto IL_008F;
				case 4:
					goto IL_0052;
				case 5:
					num = 10;
					continue;
				case 6:
					goto IL_00A9;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F0;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						A_1 += A_2 - 1;
						num = 4;
						continue;
					}
					break;
				case 8:
					if (num3 >= A_2)
					{
						num = 6;
						continue;
					}
					stringBuilder.Append(spr\u1CC6.ᜁ(A_0[A_1]));
					A_1 += num4;
					num3++;
					num = 1;
					continue;
				case 9:
					if (!A_3)
					{
						num = 5;
						continue;
					}
					num = 0;
					continue;
				case 10:
					num2 = 1;
					goto IL_00DE;
				}
				break;
				IL_0052:
				num3 = 0;
				num = 3;
				continue;
				IL_008F:
				num = 8;
				continue;
				IL_00DE:
				num4 = num2;
				num = 2;
				continue;
				IL_00F0:
				num = 7;
			}
		}
		IL_00A9:
		return stringBuilder.ToString();
	}

	// Token: 0x06003FA9 RID: 16297 RVA: 0x00331908 File Offset: 0x00330908
	public static char[] ᜁ(byte A_0)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return new char[]
		{
			spr\u1CC6.ᜈ[(A_0 >> 4) & 15],
			spr\u1CC6.ᜈ[(int)(A_0 & 15)]
		};
	}

	// Token: 0x06003FAA RID: 16298 RVA: 0x00331968 File Offset: 0x00330968
	public static string ᜀ(byte[] A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return spr\u1CC6.ᜀ(A_0, 0, A_0.Length, false);
	}

	// Token: 0x06003FAB RID: 16299 RVA: 0x003319B0 File Offset: 0x003309B0
	public static bool ᜀ(string A_0, string A_1)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return sprẎ.ᜃ(A_0, A_1);
	}

	// Token: 0x06003FAC RID: 16300 RVA: 0x003319F4 File Offset: 0x003309F4
	public static bool ᜀ(SizeF A_0, SizeF A_1, bool A_2, double A_3)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return true;
			case 2:
				if ((double)Math.Abs(A_0.Height - A_1.Height) <= A_3)
				{
					num = 0;
					continue;
				}
				goto IL_0111;
			case 3:
				if ((double)Math.Abs(A_0.Height - A_1.Width) <= A_3)
				{
					num = 9;
					continue;
				}
				goto IL_0111;
			case 4:
				num = 2;
				continue;
			case 5:
				if (true)
				{
				}
				num = 3;
				continue;
			case 6:
				if ((double)Math.Abs(A_0.Width - A_1.Width) <= A_3)
				{
					goto IL_0101;
				}
				goto IL_0111;
			case 7:
				if ((double)Math.Abs(A_0.Width - A_1.Height) <= A_3)
				{
					num = 5;
					continue;
				}
				goto IL_0111;
			case 8:
				num = 7;
				continue;
			case 9:
				return true;
			}
			if (A_2)
			{
				num = 8;
				continue;
			}
			num = 6;
			continue;
			IL_0101:
			num = 4;
			continue;
			IL_0111:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0101;
			default:
				goto IL_0127;
			}
		}
		return true;
		IL_0127:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06003FAD RID: 16301 RVA: 0x00331B3C File Offset: 0x00330B3C
	public static bool[] ᜀ(byte A_0)
	{
		bool[] array;
		for (;;)
		{
			IL_003E:
			array = new bool[8];
			int num = 0;
			for (;;)
			{
				IL_0047:
				int num2 = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0047;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							return array;
						case 1:
							if (true)
							{
							}
							if (num >= array.Length)
							{
								num2 = 0;
								continue;
							}
							array[num] = ((int)A_0 & (1 << num)) != 0;
							num++;
							num2 = 2;
							continue;
						case 2:
							goto IL_0051;
						case 3:
							goto IL_0051;
						}
						goto IL_003E;
						IL_0051:
						num2 = 1;
						break;
					}
				}
			}
		}
		return array;
	}

	// Token: 0x06003FAE RID: 16302 RVA: 0x00331BE0 File Offset: 0x00330BE0
	public static byte[] ᜀ(Guid A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		byte[] array = A_0.ToByteArray();
		Array.Reverse(array, 0, 4);
		Array.Reverse(array, 4, 2);
		Array.Reverse(array, 6, 2);
		return array;
	}

	// Token: 0x06003FAF RID: 16303 RVA: 0x00331C3C File Offset: 0x00330C3C
	public static char[] ᜀ()
	{
		for (;;)
		{
			char c = sprᜌ.ᜂ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0061;
				case 1:
					switch (c)
					{
					case ',':
						goto IL_0053;
					case '-':
					case '.':
						goto IL_007F;
					default:
						if (true)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_0053:
		return spr\u1CC6.ᜆ;
		IL_0061:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0053;
		default:
			if (false)
			{
			}
			break;
		}
		IL_007F:
		return spr\u1CC6.ᜇ;
	}

	// Token: 0x06003FB0 RID: 16304 RVA: 0x00331CD0 File Offset: 0x00330CD0
	public static bool ᜀ(BinaryReader A_0, int A_1)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return (long)A_1 <= A_0.BaseStream.Length - A_0.BaseStream.Position;
	}

	// Token: 0x06003FB1 RID: 16305 RVA: 0x00331D2C File Offset: 0x00330D2C
	public static PointF ᜀ(PointF A_0, SizeF A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return new PointF(A_0.X + A_1.Width, A_0.Y + A_1.Height);
	}

	// Token: 0x06003FB2 RID: 16306 RVA: 0x00331D8C File Offset: 0x00330D8C
	public static bool ᜀ(int A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 < 48)
			{
				return false;
			}
			break;
		}
		return A_0 <= 57;
	}

	// Token: 0x06003FB3 RID: 16307 RVA: 0x00331DD8 File Offset: 0x00330DD8
	public static StringCollection ᜀ(string A_0, bool A_1)
	{
		StringCollection stringCollection;
		for (;;)
		{
			stringCollection = new StringCollection();
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0042:
				if (A_1)
				{
					num = 2;
				}
				else
				{
					stringCollection.AddRange(Directory.GetFiles(A_0));
					num = 1;
				}
				break;
			default:
				if (false)
				{
				}
				num = 3;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return stringCollection;
				case 1:
					return stringCollection;
				case 2:
					if (true)
					{
					}
					spr\u1CC6.ᜀ(stringCollection, A_0);
					num = 0;
					continue;
				case 3:
					goto IL_0042;
				}
				break;
			}
		}
		return stringCollection;
	}

	// Token: 0x06003FB4 RID: 16308 RVA: 0x00331E74 File Offset: 0x00330E74
	private static void ᜀ(StringCollection A_0, string A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
		for (;;)
		{
			A_0.AddRange(Directory.GetFiles(A_1));
			string[] directories = Directory.GetDirectories(A_1);
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005D;
				case 1:
					return;
				case 2:
					goto IL_005D;
				case 3:
				{
					if (num >= directories.Length)
					{
						num2 = 1;
						continue;
					}
					string text = directories[num];
					spr\u1CC6.ᜀ(A_0, text);
					num++;
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				}
				break;
				IL_005D:
				num2 = 3;
			}
		}
	}

	// Token: 0x06003FB5 RID: 16309 RVA: 0x00331F18 File Offset: 0x00330F18
	public static void ᜀ(Exception A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06003FB6 RID: 16310 RVA: 0x00331F54 File Offset: 0x00330F54
	public static bool ᜀ(char[] A_0, char A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
				{
					if (false)
					{
					}
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							bool flag = true;
							num2 = 6;
							continue;
						}
						case 1:
							goto IL_0066;
						case 2:
						{
							if (num >= A_0.Length)
							{
								num2 = 5;
								continue;
							}
							char c = A_0[num];
							num2 = 4;
							continue;
						}
						case 3:
							goto IL_0066;
						case 4:
						{
							char c;
							if (A_1 == c)
							{
								num2 = 0;
								continue;
							}
							num++;
							num2 = 1;
							continue;
						}
						case 5:
							return false;
						case 6:
						{
							bool flag;
							return flag;
						}
						}
						break;
						IL_0066:
						num2 = 2;
					}
					break;
				}
				}
			}
			return false;
		}
	}

	// Token: 0x06003FB7 RID: 16311 RVA: 0x00332034 File Offset: 0x00331034
	public static string ᜃ(string A_0)
	{
		int num;
		for (;;)
		{
			IL_0020:
			num = A_0.Length - 1;
			for (;;)
			{
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (char.IsDigit(A_0[num]))
						{
							num2 = 2;
							continue;
						}
						num--;
						num2 = 1;
						continue;
					case 1:
						goto IL_0095;
					case 2:
						goto IL_0093;
					case 3:
						goto IL_00AF;
					case 4:
						if (num < 0)
						{
							num2 = 3;
							continue;
						}
						num2 = 0;
						continue;
					case 5:
						goto IL_0095;
					}
					goto IL_0020;
					IL_0095:
					num2 = 4;
				}
				IL_0093:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0061;
				}
			}
		}
		IL_0061:
		if (false)
		{
		}
		return A_0.Substring(0, num + 1);
		IL_00AF:
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x06003FB8 RID: 16312 RVA: 0x003320FC File Offset: 0x003310FC
	public static Uri ᜂ(string A_0)
	{
		if (spr\u1CC6.ᜋ(A_0))
		{
			try
			{
				return new Uri(A_0);
			}
			catch (UriFormatException)
			{
				return null;
			}
		}
		IL_0008:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0008;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return null;
		}
	}

	// Token: 0x06003FB9 RID: 16313 RVA: 0x00332164 File Offset: 0x00331164
	public static void ᜀ(MemoryStream A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.Dispose();
	}

	// Token: 0x06003FBA RID: 16314 RVA: 0x003321A8 File Offset: 0x003311A8
	public static string ᜁ(string A_0)
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		char[] array = A_0.ToCharArray();
		Array.Reverse(array);
		return new string(array);
	}

	// Token: 0x06003FBB RID: 16315 RVA: 0x003321F8 File Offset: 0x003311F8
	public static string ᜀ(string A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder = new StringBuilder();
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 != 0)
						{
							num = 1;
							continue;
						}
						goto IL_00DA;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							int num2;
							stringBuilder.Append(sprᝅ.ᜂ(num2));
							num = 5;
							continue;
						}
						}
						break;
					case 2:
						goto IL_00E6;
					case 3:
						goto IL_00DA;
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 0;
						continue;
					}
					}
					IL_00A3:
					num = 6;
					continue;
					goto IL_00A3;
					IL_00DA:
					num = 2;
				}
				IL_00E6:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_012A;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_012C;
						}
						break;
					}
				}
				IL_012A:
				IL_012C:;
			}
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06003FBC RID: 16316 RVA: 0x00332348 File Offset: 0x00331348
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1CC6()
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1CC6.ᜅ = PdfNamedAction.b("붌\uf78e", num);
		spr\u1CC6.ᜆ = new char[] { ';' };
		spr\u1CC6.ᜇ = new char[] { ',' };
		spr\u1CC6.ᜈ = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};
	}

	// Token: 0x04002D81 RID: 11649
	internal const int ᜀ = 0;

	// Token: 0x04002D82 RID: 11650
	internal const int ᜁ = 1;

	// Token: 0x04002D83 RID: 11651
	internal const int ᜂ = 2;

	// Token: 0x04002D84 RID: 11652
	internal const int ᜃ = 3;

	// Token: 0x04002D85 RID: 11653
	internal const int ᜄ = 4;

	// Token: 0x04002D86 RID: 11654
	public static readonly string ᜅ;

	// Token: 0x04002D87 RID: 11655
	private static readonly char[] ᜆ;

	// Token: 0x04002D88 RID: 11656
	private static readonly char[] ᜇ;

	// Token: 0x04002D89 RID: 11657
	private static readonly char[] ᜈ;
}
