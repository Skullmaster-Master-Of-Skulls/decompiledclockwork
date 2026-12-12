using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text.RegularExpressions;
using Spire.Compression;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200037B RID: 891
[DefaultMember("Item")]
internal class spr\u249E : IDisposable
{
	// Token: 0x0600364D RID: 13901 RVA: 0x001EB4CC File Offset: 0x001EA4CC
	public spr\u2570 ᜀ(int A_0)
	{
		int num = 12;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (A_0 > this.ᜁ.Count)
				{
					num2 = 3;
					continue;
				}
				goto IL_0099;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0091;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 0;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁⩃≅ⵇ㉉", num));
		IL_0091:
		if (false)
		{
		}
		goto IL_0049;
		IL_0099:
		return this.ᜁ[A_0];
	}

	// Token: 0x0600364E RID: 13902 RVA: 0x001EB580 File Offset: 0x001EA580
	public spr\u2570 ᜃ(string A_0)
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
		spr\u2570 spr_u;
		this.ᜂ.TryGetValue(A_0, out spr_u);
		return spr_u;
	}

	// Token: 0x0600364F RID: 13903 RVA: 0x001EB5CC File Offset: 0x001EA5CC
	public int ᜇ()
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
			if (this.ᜁ == null)
			{
				if (true)
				{
				}
				return 0;
			}
			break;
		}
		return this.ᜁ.Count;
	}

	// Token: 0x06003650 RID: 13904 RVA: 0x001EB620 File Offset: 0x001EA620
	public spr\u24A5 ᜆ()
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
		return this.ᜃ;
	}

	// Token: 0x06003651 RID: 13905 RVA: 0x001EB664 File Offset: 0x001EA664
	public void ᜀ(spr\u24A5 A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06003652 RID: 13906 RVA: 0x001EB6A8 File Offset: 0x001EA6A8
	public Spire.Compression.CompressionLevel ᜂ()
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
		return this.ᜅ;
	}

	// Token: 0x06003653 RID: 13907 RVA: 0x001EB6EC File Offset: 0x001EA6EC
	public void ᜀ(Spire.Compression.CompressionLevel A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06003654 RID: 13908 RVA: 0x001EB730 File Offset: 0x001EA730
	public bool ᜅ()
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
		return this.ᜄ;
	}

	// Token: 0x06003655 RID: 13909 RVA: 0x001EB774 File Offset: 0x001EA774
	public void ᜀ(bool A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06003656 RID: 13910 RVA: 0x001EB7B8 File Offset: 0x001EA7B8
	[CLSCompliant(false)]
	public static long ᜀ(Stream A_0, uint A_1, int A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				bool flag;
				switch (num2)
				{
				case 0:
				{
					long length;
					if (length < 4L)
					{
						num2 = 13;
						continue;
					}
					byte[] array = new byte[4];
					long num3 = Math.Max(0L, length - (long)A_2);
					long num4 = length - 1L - 4L;
					A_0.Position = num4;
					A_0.Read(array, 0, 4);
					uint num5 = BitConverter.ToUInt32(array, 0);
					flag = num5 == A_1;
					num2 = 16;
					continue;
				}
				case 1:
					num2 = 5;
					continue;
				case 2:
				{
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					long num4;
					return num4;
				}
				case 3:
					goto IL_013F;
				case 4:
					if (A_0.CanSeek)
					{
						num2 = 11;
						continue;
					}
					goto IL_01CC;
				case 5:
					goto IL_01E0;
				case 6:
				{
					uint num5;
					if (num5 == A_1)
					{
						num2 = 8;
						continue;
					}
					goto IL_01E0;
				}
				case 7:
					if (true)
					{
					}
					goto IL_0144;
				case 8:
					flag = true;
					num2 = 10;
					continue;
				case 9:
					goto IL_0163;
				case 10:
					goto IL_0144;
				case 11:
					num2 = 12;
					continue;
				case 12:
				{
					if (!A_0.CanRead)
					{
						num2 = 3;
						continue;
					}
					long length = A_0.Length;
					num2 = 0;
					continue;
				}
				case 13:
					goto IL_0252;
				case 15:
					goto IL_009C;
				case 16:
					goto IL_0107;
				case 17:
				{
					long num3;
					long num4;
					if (num4 <= num3)
					{
						num2 = 7;
						continue;
					}
					uint num5;
					num5 <<= 8;
					num4 -= 1L;
					A_0.Position = num4;
					num5 += (uint)A_0.ReadByte();
					num2 = 6;
					continue;
				}
				}
				if (A_0 != null)
				{
					num2 = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 15;
					continue;
				}
				IL_0107:
				if (!flag)
				{
					num2 = 1;
					continue;
				}
				IL_0144:
				num2 = 2;
				continue;
				IL_01E0:
				num2 = 17;
			}
			IL_009C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸伺似娾\u2040⹂", num));
			IL_013F:
			goto IL_01CC;
			IL_0163:
			return -1L;
			IL_01CC:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("游帺ᴼ儾⑀♂⅄杆㵈⑊浌❎ぐ╒ご睖⩘㹚㡜㑞`Ţ।ɦ䥨੪\u036c୮兰Ų\u1074ᙶᵸ\u1a7aὼ\u137e\ue480ꎂ\uf684\uf386ﮈ\uee8a\uec8c\ue28e뾐", num));
			IL_0252:
			return -1L;
		}
		}
	}

	// Token: 0x06003657 RID: 13911 RVA: 0x001EBA20 File Offset: 0x001EAA20
	public static int ᜅ(Stream A_0)
	{
		int num = 17;
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0.Read(spr\u249E.ᜀ, 0, 4) != 4)
			{
				throw new sprớ(RecordTableEnumerator.b("ቆ❈⩊⽌⍎㑐獒⅔㡖祘⥚㡜㹞ՠ䍢፤٦ըṪ\u086c佮ၰݲ啴ͶᅸṺ嵼౾\uf180\ue682\ue684\uee86\uef88\ue28a\ue88c\ueb8e놐\ue392杖\ue496\uf098\uef9a\uf49c\uf09e쾠莢袤螦첨얪즬辮\udeb0햲閴쒶춸즺\ud8bc\udebe곀\ue3c2닄ꛆ뫈\uebca뿌\uaace냐냒뷔닖뷘\uf5da", num));
			}
			break;
		}
		return BitConverter.ToInt32(spr\u249E.ᜀ, 0);
	}

	// Token: 0x06003658 RID: 13912 RVA: 0x001EBA98 File Offset: 0x001EAA98
	public static short ᜄ(Stream A_0)
	{
		int num = 14;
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
			if (A_0.Read(spr\u249E.ᜀ, 0, 2) != 2)
			{
				throw new sprớ(RecordTableEnumerator.b("ᅃ⡅⥇⡉⁋⭍灏♑㭓癕⩗㽙㵛㩝䁟ᑡգ\u0a65ᵧཀྵ䱫\u0f6dѯ剱sṵᵷ婹\u0f7b\u0e7d\ue57f\ue181\ued83\ue085\ue187\uef89\ue88b꺍\ue08f\ufd91\ue793ﾕ\uec97\uf399\uf39b\uf09d肟辡蒣쎥욧캩貫솭횯銱잳습쪷\udfb9\uddbb펽\ue0bf뗁ꗃ뗅\ue8c7룉꧋꿍돏뫑뇓닕\uf6d7", num));
			}
			break;
		}
		return BitConverter.ToInt16(spr\u249E.ᜀ, 0);
	}

	// Token: 0x06003659 RID: 13913 RVA: 0x001EBB10 File Offset: 0x001EAB10
	public spr\u249E()
	{
		this.ᜆ = new spr\u249E.ᜀ(this.ᜃ);
	}

	// Token: 0x0600365A RID: 13914 RVA: 0x001EBB5C File Offset: 0x001EAB5C
	private Stream ᜃ(Stream A_0)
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
		return new DeflateStream(A_0, CompressionMode.Compress, true);
	}

	// Token: 0x0600365B RID: 13915 RVA: 0x001EBBA0 File Offset: 0x001EABA0
	public spr\u2570 ᜁ(string A_0)
	{
		int num = 7;
		int num2 = 4;
		FileAttributes attributes;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜃ != null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00E7;
			case 1:
				A_0 = this.ᜃ.ᜀ(A_0);
				num2 = 6;
				continue;
			case 2:
				num2 = 3;
				continue;
			case 3:
			{
				if (A_0.Length == 0)
				{
					num2 = 5;
					continue;
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(A_0);
				attributes = directoryInfo.Attributes;
				num2 = 0;
				continue;
			}
			case 5:
				goto IL_00CA;
			case 6:
				goto IL_00E5;
			}
			IL_0035:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0035;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					goto IL_008E;
				}
				num2 = 2;
				break;
			}
		}
		IL_008E:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("夼嘾㍀♂♄㍆♈㥊㑌Ŏぐ㹒ご", num));
		IL_00CA:
		goto IL_008E;
		IL_00E5:
		IL_00E7:
		return this.ᜁ(A_0, null, false, attributes);
	}

	// Token: 0x0600365C RID: 13916 RVA: 0x001EBCA0 File Offset: 0x001EACA0
	public spr\u2570 ᜅ(string A_0)
	{
		Stream stream;
		FileAttributes attributes;
		for (;;)
		{
			for (;;)
			{
				stream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
				FileInfo fileInfo = new FileInfo(A_0);
				attributes = fileInfo.Attributes;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						A_0 = this.ᜃ.ᜀ(A_0);
						num = 2;
						continue;
					case 1:
						if (this.ᜃ != null)
						{
							num = 0;
							continue;
						}
						goto IL_008B;
					case 2:
						goto IL_006D;
					}
					break;
				}
			}
			IL_006D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0083;
			}
		}
		IL_0083:
		if (false)
		{
		}
		IL_008B:
		return this.ᜁ(A_0, stream, true, attributes);
	}

	// Token: 0x0600365D RID: 13917 RVA: 0x001EBD44 File Offset: 0x001EAD44
	public spr\u2570 ᜁ(string A_0, Stream A_1, bool A_2, FileAttributes A_3)
	{
		int num = 0;
		for (;;)
		{
			A_0 = A_0.Replace('\\', '/');
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (A_0.IndexOf(':') == A_0.LastIndexOf(':'))
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					if (this.ᜂ.ContainsKey(A_0))
					{
						num2 = 3;
						continue;
					}
					goto IL_00EF;
				case 2:
					goto IL_007D;
				case 3:
					goto IL_00CB;
				}
				break;
			}
		}
		IL_007D:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("氵儷䨹画䨽┿⽁摃⡅⥇❉⥋湍㍏㵑㩓≕㥗㍙㉛ⵝ䁟ୡࡣ\u0a65൧൩൫ɭ偯ᅱᱳ\u1775\u0a77᭹ύ\u0a7d\ue57f\uf081\uf783ꢅ", num), RecordTableEnumerator.b("張䰷弹儻瀽ℿ⽁⅃", num));
		IL_00CB:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("缵䰷弹儻ḽ", num) + A_0 + RecordTableEnumerator.b("ᘵ夷嘹主嬽ℿ♁㵃晅ⵇ㉉╋㵍\u244f⅑瑓㽕㙗穙⡛㙝՟䉡գᑥ୧ɩիᡭᕯ", num));
		IL_00EF:
		spr\u2570 spr_u = new spr\u2570(this, A_0, A_1, A_2, A_3);
		spr_u.ᜀ(this.ᜅ);
		return this.ᜀ(spr_u);
	}

	// Token: 0x0600365E RID: 13918 RVA: 0x001EBE60 File Offset: 0x001EAE60
	public spr\u2570 ᜀ(spr\u2570 A_0)
	{
		int num = 10;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("⤿㙁⅃⭅", num));
			}
			break;
		}
		this.ᜁ.Add(A_0);
		this.ᜂ.Add(A_0.ᜇ(), A_0);
		return A_0;
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x001EBEDC File Offset: 0x001EAEDC
	public void ᜀ(string A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = this.ᜆ(A_0);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (num >= 0)
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						goto IL_0053;
					case 2:
						this.ᜁ(num);
						num2 = 1;
						continue;
					}
					break;
				}
			}
			IL_0053:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0069;
			}
		}
		IL_0069:
		if (false)
		{
		}
	}

	// Token: 0x06003660 RID: 13920 RVA: 0x001EBF5C File Offset: 0x001EAF5C
	public void ᜁ(int A_0)
	{
		int num = 14;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜁ.Count)
				{
					num2 = 2;
					continue;
				}
				goto IL_0091;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0089;
				}
				break;
			case 3:
				num2 = 0;
				continue;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 3;
		}
		IL_0041:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⵃ⡅ⱇ⽉㑋", num));
		IL_0089:
		if (false)
		{
		}
		goto IL_0041;
		IL_0091:
		if (true)
		{
		}
		spr\u2570 spr_u = this.ᜀ(A_0);
		this.ᜁ.RemoveAt(A_0);
		this.ᜂ.Remove(spr_u.ᜇ());
	}

	// Token: 0x06003661 RID: 13921 RVA: 0x001EC028 File Offset: 0x001EB028
	public void ᜀ(Regex A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				int num = 0;
				int num2 = this.ᜁ.Count;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							if (num >= num2)
							{
								num3 = 5;
								continue;
							}
							spr\u2570 spr_u = this.ᜁ[num];
							string text = spr_u.ᜇ();
							num3 = 6;
							continue;
						}
						}
						break;
					case 1:
						goto IL_005E;
					case 2:
						goto IL_00D3;
					case 3:
					{
						this.ᜁ.RemoveAt(num);
						string text;
						this.ᜂ.Remove(text);
						num--;
						num2--;
						num3 = 1;
						continue;
					}
					case 4:
						goto IL_00D3;
					case 5:
						return;
					case 6:
					{
						string text;
						if (A_0.IsMatch(text))
						{
							num3 = 3;
							continue;
						}
						goto IL_005E;
					}
					}
					break;
					IL_005E:
					num++;
					num3 = 2;
					continue;
					IL_00D3:
					num3 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06003662 RID: 13922 RVA: 0x001EC144 File Offset: 0x001EB144
	public void ᜀ(string A_0, Stream A_1, bool A_2)
	{
		int num = 18;
		spr\u2570 spr_u;
		for (;;)
		{
			spr_u = this.ᜃ(A_0);
			if (spr_u != null)
			{
				goto IL_0066;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002A;
			}
		}
		IL_002A:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ㹉⥋⍍ṏ㍑㥓㍕", num), RecordTableEnumerator.b("\u0b47⭉≋⁍㽏♑瑓さㅗ㑙㡛繝\u135fቡţեŧ౩ի୭ᑯ剱ᵳɵᵷ\u1779剻", num));
		IL_0066:
		spr_u.ᜁ(A_1, A_2);
	}

	// Token: 0x06003663 RID: 13923 RVA: 0x001EC1C0 File Offset: 0x001EB1C0
	public void ᜀ(string A_0, Stream A_1, bool A_2, FileAttributes A_3)
	{
		spr\u2570 spr_u;
		for (;;)
		{
			spr_u = this.ᜃ(A_0);
			if (spr_u == null)
			{
				goto IL_0044;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0021;
			}
		}
		IL_0021:
		if (false)
		{
		}
		if (true)
		{
		}
		spr_u.ᜁ(A_1, A_2);
		return;
		IL_0044:
		this.ᜁ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003664 RID: 13924 RVA: 0x001EC220 File Offset: 0x001EB220
	public void ᜀ(string A_0, byte[] A_1)
	{
		int num = 13;
		spr\u2570 spr_u;
		for (;;)
		{
			if (true)
			{
			}
			spr_u = this.ᜃ(A_0);
			if (spr_u != null)
			{
				goto IL_0066;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0032;
			}
		}
		IL_0032:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩂ㅄ≆⑈Պⱌ≎㑐", num), RecordTableEnumerator.b("B⑄⥆❈⑊㥌潎㝐㩒㭔㍖祘⡚ⵜ㩞ɠ\u0a62\u0364\u0e66౨ཪ䵬ٮհᙲᡴ奶", num));
		IL_0066:
		MemoryStream memoryStream = new MemoryStream(A_1);
		spr_u.ᜁ(memoryStream, true);
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x001EC2A4 File Offset: 0x001EB2A4
	public void ᜂ(string A_0)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_004A;
			case 2:
				goto IL_0086;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					if (A_0.Length == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0088;
				}
				break;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_004A:
			num2 = 3;
		}
		IL_0036:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("吺䠼䬾ㅀ㙂ㅄņ⁈❊⡌Ŏぐ㹒ご", num));
		IL_0086:
		goto IL_0036;
		IL_0088:
		this.ᜀ(A_0, false);
	}

	// Token: 0x06003666 RID: 13926 RVA: 0x001EC34C File Offset: 0x001EB34C
	public void ᜀ(string A_0, bool A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			string directoryName;
			FileStream fileStream;
			switch (num2)
			{
			case 1:
				if (A_0.Length == 0)
				{
					num2 = 8;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				Directory.CreateDirectory(directoryName);
				num2 = 9;
				continue;
			case 3:
				if (A_1)
				{
					num2 = 4;
					continue;
				}
				goto IL_006A;
			case 4:
				if (true)
				{
				}
				goto IL_0119;
			case 5:
				if (!Directory.Exists(directoryName))
				{
					goto IL_013D;
				}
				goto IL_006A;
			case 6:
				try
				{
					this.ᜀ(fileStream, false);
					return;
				}
				finally
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_0116;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0116:;
				}
				goto IL_0119;
			case 7:
				num2 = 1;
				continue;
			case 8:
				goto IL_00D0;
			case 9:
				goto IL_006A;
			}
			if (A_0 == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_013D;
			default:
				if (false)
				{
				}
				num2 = 7;
				continue;
			}
			IL_006A:
			fileStream = new FileStream(A_0, FileMode.Create, FileAccess.Write);
			num2 = 6;
			continue;
			IL_0119:
			string fullPath = Path.GetFullPath(A_0);
			directoryName = Path.GetDirectoryName(fullPath);
			num2 = 5;
			continue;
			IL_013D:
			num2 = 2;
		}
		IL_009B:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("❇㽉㡋㹍╏♑ቓ㽕㑗㽙ቛ㽝ൟݡ", num));
		IL_00D0:
		goto IL_009B;
	}

	// Token: 0x06003667 RID: 13927 RVA: 0x001EC4DC File Offset: 0x001EB4DC
	public void ᜀ(Stream A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_000E:
				int num = 11;
				for (;;)
				{
					int num2;
					int count;
					Stream stream;
					switch (num)
					{
					case 0:
						goto IL_009F;
					case 1:
						return;
					case 2:
						goto IL_0164;
					case 3:
					{
						if (num2 >= count)
						{
							num = 9;
							continue;
						}
						spr\u2570 spr_u = this.ᜁ[num2];
						spr_u.ᜈ(A_0);
						num2++;
						num = 0;
						continue;
					}
					case 4:
						if (stream != null)
						{
							num = 14;
							continue;
						}
						goto IL_0103;
					case 5:
						goto IL_009F;
					case 6:
						if (!A_0.CanSeek)
						{
							num = 8;
							continue;
						}
						goto IL_0164;
					case 7:
						goto IL_0103;
					case 8:
						stream = A_0;
						A_0 = new MemoryStream();
						if (true)
						{
						}
						num = 2;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_000E;
						default:
							if (false)
							{
							}
							this.ᜂ(A_0);
							num = 4;
							continue;
						}
						break;
					case 10:
						goto IL_0072;
					case 12:
						if (A_1)
						{
							num = 13;
							continue;
						}
						return;
					case 13:
						A_0.Close();
						num = 1;
						continue;
					case 14:
						A_0.Position = 0L;
						((MemoryStream)A_0).WriteTo(stream);
						A_0.Close();
						A_0 = stream;
						num = 7;
						continue;
					}
					if (A_0 == null)
					{
						num = 10;
						continue;
					}
					stream = null;
					num = 6;
					continue;
					IL_009F:
					num = 3;
					continue;
					IL_0103:
					num = 12;
					continue;
					IL_0164:
					num2 = 0;
					count = this.ᜁ.Count;
					num = 5;
				}
			}
			IL_0072:
			throw new ArgumentNullException();
		}
	}

	// Token: 0x06003668 RID: 13928 RVA: 0x001EC6B4 File Offset: 0x001EB6B4
	public void ᜄ(string A_0)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			FileStream fileStream;
			switch (num2)
			{
			case 0:
				try
				{
					this.ᜁ(fileStream, false);
					goto IL_00D6;
				}
				finally
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_0089;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0089:;
				}
				goto IL_008C;
				IL_00D6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A2;
				default:
					goto IL_00F6;
				}
				break;
			case 1:
				goto IL_00C0;
			case 2:
				if (A_0.Length == 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_008C;
			case 3:
				goto IL_00A2;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num2 = 3;
				continue;
			}
			break;
			IL_008C:
			fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
			num2 = 0;
			continue;
			IL_00A2:
			num2 = 2;
		}
		IL_00C0:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷吹䰻䬽㐿сⵃ⩅ⵇщⵋ⍍㕏", num));
		IL_00F6:
		if (false)
		{
		}
	}

	// Token: 0x06003669 RID: 13929 RVA: 0x001EC7D0 File Offset: 0x001EB7D0
	public void ᜁ(Stream A_0, bool A_1)
	{
		int num = 10;
		int num2 = 2;
		long num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A1;
			case 1:
				goto IL_0034;
			case 3:
				if (num3 >= 0L)
				{
					goto IL_00B7;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			}
			goto IL_0029;
			IL_002C:
			num2 = 1;
			continue;
			IL_0029:
			if (A_0 == null)
			{
				goto IL_002C;
			}
			num3 = spr\u249E.ᜀ(A_0, 101010256U, 65557);
			num2 = 3;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("㌿㙁㙃⍅⥇❉", num));
		IL_00A1:
		throw new sprớ(RecordTableEnumerator.b("\u033f⍁⩃慅㱇橉⁋⅍㍏㍑⁓㍕硗㽙㉛㩝䁟ൡɣ䙥୧ཀྵɫ\u1a6dɯ፱ᡳ噵ᱷ፹\u0e7b᭽\ue37f\uf681\ueb83\uf485\uf187ꪉﺋ\ueb8d\uf38f\ufd91\ue693\uf295뚗몙첛\uf19d펟톡춣쒥쒧쾩貫\ud9ad슯\uddb1\udab3통颷\udcb9햻튽ꖿ\ue2c1ꋃ꧅뫇Ꟊ귋뫍\uf0cf뷑ꛓ\uf6d5맗꣙뿛뛝觟铡臣웥臧駩쳫跭鿯胱蛳菵裷軹틻", num));
		IL_00B7:
		A_0.Position = num3 + 12L;
		int num4 = spr\u249E.ᜅ(A_0);
		long num5 = num3 - (long)num4;
		A_0.Position = num5;
		this.ᜁ(A_0);
		this.ᜀ(A_0);
	}

	// Token: 0x0600366A RID: 13930 RVA: 0x001EC8C0 File Offset: 0x001EB8C0
	public void ᜁ()
	{
		for (;;)
		{
			IL_0018:
			int num = 0;
			int count = this.ᜁ.Count;
			for (;;)
			{
				IL_0030:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004E;
					case 1:
						goto IL_003A;
					case 2:
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0030;
						default:
						{
							if (false)
							{
							}
							spr\u2570 spr_u = this.ᜁ[num];
							spr_u.\u1714();
							num++;
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						}
						break;
					case 3:
						goto IL_003A;
					}
					goto IL_0018;
					IL_003A:
					num2 = 2;
				}
			}
		}
		IL_004E:
		this.ᜁ.Clear();
		this.ᜂ.Clear();
		this.ᜂ = null;
	}

	// Token: 0x0600366B RID: 13931 RVA: 0x001EC984 File Offset: 0x001EB984
	public int ᜆ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = -1;
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return num;
				default:
				{
					if (false)
					{
					}
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3;
							num = num3;
							num2 = 6;
							continue;
						}
						case 1:
						{
							spr\u2570 spr_u;
							spr\u2570 spr_u2;
							if (spr_u == spr_u2)
							{
								num2 = 0;
								continue;
							}
							int num3;
							num3++;
							num2 = 7;
							continue;
						}
						case 2:
							return num;
						case 3:
							goto IL_00D0;
						case 4:
						{
							int num3 = 0;
							int count = this.ᜁ.Count;
							num2 = 3;
							continue;
						}
						case 5:
						{
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 2;
								continue;
							}
							spr\u2570 spr_u = this.ᜁ[num3];
							num2 = 1;
							continue;
						}
						case 6:
							return num;
						case 7:
							goto IL_00D0;
						case 8:
						{
							spr\u2570 spr_u2;
							if (this.ᜂ.TryGetValue(A_0, out spr_u2))
							{
								num2 = 4;
								continue;
							}
							return num;
						}
						}
						break;
						IL_00D0:
						num2 = 5;
					}
					break;
				}
				}
			}
			return num;
		}
		}
	}

	// Token: 0x0600366C RID: 13932 RVA: 0x001ECAB0 File Offset: 0x001EBAB0
	public int ᜁ(Regex A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num;
			for (;;)
			{
				num = -1;
				int num2 = 0;
				int count = this.ᜁ.Count;
				int num3 = 5;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00B5;
					case 1:
						return num;
					case 2:
					{
						string text;
						if (A_0.IsMatch(text))
						{
							num3 = 6;
							continue;
						}
						num2++;
						num3 = 0;
						continue;
					}
					case 3:
						return num;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
						{
							if (false)
							{
							}
							if (num2 >= count)
							{
								num3 = 1;
								continue;
							}
							spr\u2570 spr_u = this.ᜁ[num2];
							string text = spr_u.ᜇ();
							num3 = 2;
							continue;
						}
						}
						break;
					case 5:
						goto IL_00B5;
					case 6:
						num = num2;
						num3 = 3;
						continue;
					}
					break;
					IL_00B5:
					num3 = 4;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x0600366D RID: 13933 RVA: 0x001ECBB0 File Offset: 0x001EBBB0
	private void ᜂ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			long position;
			for (;;)
			{
				IL_0027:
				position = A_0.Position;
				int num = 0;
				int count = this.ᜁ.Count;
				for (;;)
				{
					IL_003C:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_005D;
						case 1:
							goto IL_0047;
						case 2:
							goto IL_0047;
						case 3:
							if (num >= count)
							{
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003C;
							default:
							{
								if (false)
								{
								}
								spr\u2570 spr_u = this.ᜁ[num];
								spr_u.ᜇ(A_0);
								num++;
								num2 = 2;
								continue;
							}
							}
							break;
						}
						goto IL_0027;
						IL_0047:
						num2 = 3;
					}
				}
			}
			IL_005D:
			this.ᜀ(A_0, position);
			return;
		}
		}
	}

	// Token: 0x0600366E RID: 13934 RVA: 0x001ECC78 File Offset: 0x001EBC78
	private void ᜀ(Stream A_0, long A_1)
	{
		int num = 14;
		while (A_0 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㝃㉅㩇⽉ⵋ⍍", num));
			}
		}
		int num2 = (int)(A_0.Position - A_1);
		A_0.Write(BitConverter.GetBytes(101010256), 0, 4);
		A_0.WriteByte(0);
		A_0.WriteByte(0);
		A_0.WriteByte(0);
		A_0.WriteByte(0);
		byte[] bytes = BitConverter.GetBytes((short)this.ᜁ.Count);
		A_0.Write(bytes, 0, 2);
		A_0.Write(bytes, 0, 2);
		A_0.Write(BitConverter.GetBytes(num2), 0, 4);
		A_0.Write(BitConverter.GetBytes((int)A_1), 0, 4);
		A_0.WriteByte(0);
		A_0.WriteByte(0);
	}

	// Token: 0x0600366F RID: 13935 RVA: 0x001ECD5C File Offset: 0x001EBD5C
	private void ᜁ(Stream A_0)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_003A;
			case 2:
				goto IL_005F;
			case 3:
			{
				if (spr\u249E.ᜅ(A_0) != 33639248)
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				spr\u2570 spr_u = new spr\u2570(this);
				spr_u.ᜆ(A_0);
				this.ᜁ.Add(spr_u);
				num2 = 0;
				continue;
			}
			case 4:
				goto IL_0038;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			IL_003A:
			num2 = 3;
		}
		for (;;)
		{
			IL_005F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00B9;
			}
		}
		IL_00B9:
		if (false)
		{
		}
		return;
		IL_0038:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑆㵈㥊⡌⹎㱐", num));
	}

	// Token: 0x06003670 RID: 13936 RVA: 0x001ECE28 File Offset: 0x001EBE28
	private void ᜀ(Stream A_0)
	{
		int num = 5;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 9;
					continue;
				}
				spr\u2570 spr_u = this.ᜁ[num3];
				spr_u.ᜀ(A_0, this.ᜄ);
				this.ᜂ.Add(spr_u.ᜇ(), spr_u);
				num3++;
				goto IL_012B;
			}
			case 1:
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 2:
				goto IL_0068;
			case 3:
				goto IL_0159;
			case 4:
				if (A_0.CanSeek)
				{
					num2 = 1;
					continue;
				}
				goto IL_0085;
			case 6:
			{
				if (!A_0.CanRead)
				{
					num2 = 3;
					continue;
				}
				int num3 = 0;
				int count = this.ᜁ.Count;
				num2 = 8;
				continue;
			}
			case 7:
				goto IL_00D9;
			case 8:
				goto IL_00D9;
			case 9:
				return;
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_012B;
			default:
				if (false)
				{
				}
				num2 = 2;
				continue;
			}
			IL_00D9:
			num2 = 0;
			continue;
			IL_012B:
			num2 = 7;
		}
		IL_0068:
		throw new ArgumentNullException();
		IL_0085:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠺䤼䴾⑀≂⡄", num), RecordTableEnumerator.b("氺堼Ἶ⽀♂⁄⍆楈㡊⡌⩎㩐㉒㝔㭖㱘筚㱜ㅞՠ䍢ᝤɦࡨཪ౬൮ᵰᙲ啴Ѷ൸ॺ\u187cṾ\uec80ꎂ\uf184\ue886ꦈﮊ\uec8cﶎ\ue290\uf692떔ﺖ\ued98ﺚ\uf09c\uec9e辠", num));
		IL_0159:
		goto IL_0085;
	}

	// Token: 0x06003671 RID: 13937 RVA: 0x001ECF94 File Offset: 0x001EBF94
	public spr\u249E ᜀ()
	{
		switch (0)
		{
		default:
		{
			spr\u249E spr_u249E;
			for (;;)
			{
				IL_0027:
				if (true)
				{
				}
				spr_u249E = (spr\u249E)base.MemberwiseClone();
				spr_u249E.ᜁ = new List<spr\u2570>();
				spr_u249E.ᜂ = new Dictionary<string, spr\u2570>();
				int num = 0;
				int count = this.ᜁ.Count;
				for (;;)
				{
					IL_005F:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_006A;
						case 1:
							return spr_u249E;
						case 2:
							goto IL_006A;
						case 3:
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005F;
							default:
							{
								if (false)
								{
								}
								spr\u2570 spr_u = this.ᜁ[num];
								spr_u = spr_u.ᜍ();
								spr_u249E.ᜀ(spr_u);
								num++;
								num2 = 2;
								continue;
							}
							}
							break;
						}
						goto IL_0027;
						IL_006A:
						num2 = 3;
					}
				}
			}
			return spr_u249E;
		}
		}
	}

	// Token: 0x06003672 RID: 13938 RVA: 0x001ED078 File Offset: 0x001EC078
	public void ᜃ()
	{
		int num = 3;
		for (;;)
		{
			int num2;
			int count;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0064;
				case 1:
					goto IL_0064;
				case 2:
					num2 = 0;
					count = this.ᜁ.Count;
					num = 1;
					continue;
				case 4:
					goto IL_006C;
				case 5:
					return;
				case 6:
					GC.SuppressFinalize(this);
					num = 5;
					continue;
				}
				if (this.ᜁ != null)
				{
					num = 2;
					continue;
				}
				return;
				IL_0064:
				num = 4;
				continue;
			}
			IL_006C:
			if (true)
			{
			}
			if (num2 >= count)
			{
				num = 6;
			}
			else
			{
				spr\u2570 spr_u = this.ᜁ[num2];
				spr_u.ᜅ();
				num2++;
				num = 0;
			}
		}
	}

	// Token: 0x06003673 RID: 13939 RVA: 0x001ED15C File Offset: 0x001EC15C
	protected virtual void ᜄ()
	{
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0056;
				case 1:
					goto IL_0066;
				case 2:
					goto IL_006E;
				}
				if (this.ᜁ == null)
				{
					goto IL_0066;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				IL_0056:
				this.ᜃ();
				num = 1;
				continue;
				IL_0066:
				num = 2;
			}
			IL_006E:;
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06003674 RID: 13940 RVA: 0x001ED1FC File Offset: 0x001EC1FC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u249E()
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
		spr\u249E.ᜀ = new byte[4];
	}

	// Token: 0x0400178E RID: 6030
	private static byte[] ᜀ;

	// Token: 0x0400178F RID: 6031
	private List<spr\u2570> ᜁ = new List<spr\u2570>();

	// Token: 0x04001790 RID: 6032
	private Dictionary<string, spr\u2570> ᜂ = new Dictionary<string, spr\u2570>();

	// Token: 0x04001791 RID: 6033
	private spr\u24A5 ᜃ;

	// Token: 0x04001792 RID: 6034
	private bool ᜄ = true;

	// Token: 0x04001793 RID: 6035
	private Spire.Compression.CompressionLevel ᜅ = Spire.Compression.CompressionLevel.Best;

	// Token: 0x04001794 RID: 6036
	public spr\u249E.ᜀ ᜆ;

	// Token: 0x0200037C RID: 892
	// (Invoke) Token: 0x06003676 RID: 13942
	public delegate Stream ᜀ(Stream A_0);
}
