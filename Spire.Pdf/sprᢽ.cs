using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text.RegularExpressions;
using Spire.Compression;
using Spire.Pdf.Actions;

// Token: 0x02000A78 RID: 2680
[DefaultMember("Item")]
internal class sprᢽ : IDisposable
{
	// Token: 0x060053D2 RID: 21458 RVA: 0x004371BC File Offset: 0x004361BC
	public spr\u1D4F ᜀ(int A_0)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 > this.ᜁ.Count)
				{
					num2 = 2;
					continue;
				}
				goto IL_009C;
			case 1:
				num2 = 0;
				continue;
			case 2:
				goto IL_009A;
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
				if (A_0 < 0)
				{
					goto IL_0065;
				}
				num2 = 1;
				break;
			}
		}
		IL_0065:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue58b\ue08d\uf48f\uf791\uec93", num));
		IL_009A:
		goto IL_0065;
		IL_009C:
		return this.ᜁ[A_0];
	}

	// Token: 0x060053D3 RID: 21459 RVA: 0x00437274 File Offset: 0x00436274
	public spr\u1D4F ᜃ(string A_0)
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
		spr\u1D4F spr_u1D4F;
		this.ᜂ.TryGetValue(A_0, out spr_u1D4F);
		return spr_u1D4F;
	}

	// Token: 0x060053D4 RID: 21460 RVA: 0x004372C0 File Offset: 0x004362C0
	public int ᜉ()
	{
		while (this.ᜁ == null)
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
				return 0;
			}
		}
		return this.ᜁ.Count;
	}

	// Token: 0x060053D5 RID: 21461 RVA: 0x00437314 File Offset: 0x00436314
	public spr\u1D4F[] ᜈ()
	{
		int num = 17;
		while (this.ᜁ != null)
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
				return this.ᜁ.ToArray();
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("욎\ue590\uf692\uf894\ue496", num));
	}

	// Token: 0x060053D6 RID: 21462 RVA: 0x00437384 File Offset: 0x00436384
	public spr᪖ ᜅ()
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
		return this.ᜃ;
	}

	// Token: 0x060053D7 RID: 21463 RVA: 0x004373C8 File Offset: 0x004363C8
	public void ᜀ(spr᪖ A_0)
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

	// Token: 0x060053D8 RID: 21464 RVA: 0x0043740C File Offset: 0x0043640C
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

	// Token: 0x060053D9 RID: 21465 RVA: 0x00437450 File Offset: 0x00436450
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

	// Token: 0x060053DA RID: 21466 RVA: 0x00437494 File Offset: 0x00436494
	public bool ᜆ()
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

	// Token: 0x060053DB RID: 21467 RVA: 0x004374D8 File Offset: 0x004364D8
	public void ᜀ(bool A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060053DC RID: 21468 RVA: 0x0043751C File Offset: 0x0043651C
	public bool ᜃ()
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
		return this.ᜆ;
	}

	// Token: 0x060053DD RID: 21469 RVA: 0x00437560 File Offset: 0x00436560
	public void ᜁ(bool A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x060053DE RID: 21470 RVA: 0x004375A4 File Offset: 0x004365A4
	[CLSCompliant(false)]
	public static long ᜀ(Stream A_0, uint A_1, int A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0017:
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (!flag)
						{
							if (true)
							{
							}
							num2 = 15;
							continue;
						}
						goto IL_0123;
					}
					case 1:
					{
						uint num3;
						if (num3 != A_1)
						{
							goto IL_01E5;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
							if (false)
							{
							}
							num2 = 16;
							continue;
						}
						break;
					}
					case 2:
						goto IL_0080;
					case 3:
						goto IL_011E;
					case 4:
					{
						if (!A_0.CanRead)
						{
							num2 = 3;
							continue;
						}
						long length = A_0.Length;
						num2 = 11;
						continue;
					}
					case 5:
						goto IL_014C;
					case 6:
						num2 = 4;
						continue;
					case 7:
					{
						bool flag;
						if (!flag)
						{
							num2 = 5;
							continue;
						}
						long num4;
						return num4;
					}
					case 8:
						goto IL_0252;
					case 10:
						goto IL_0123;
					case 11:
					{
						long length;
						if (length < 4L)
						{
							num2 = 8;
							continue;
						}
						byte[] array = new byte[4];
						long num5 = Math.Max(0L, length - (long)A_2);
						long num4 = length - 1L - 4L;
						A_0.Position = num4;
						A_0.Read(array, 0, 4);
						uint num3 = BitConverter.ToUInt32(array, 0);
						bool flag = num3 == A_1;
						num2 = 0;
						continue;
					}
					case 12:
						goto IL_01E5;
					case 13:
						goto IL_0123;
					case 14:
						if (A_0.CanSeek)
						{
							num2 = 6;
							continue;
						}
						goto IL_01D1;
					case 15:
						num2 = 12;
						continue;
					case 16:
					{
						bool flag = true;
						num2 = 13;
						continue;
					}
					case 17:
					{
						long num4;
						long num5;
						if (num4 <= num5)
						{
							num2 = 10;
							continue;
						}
						uint num3;
						num3 <<= 8;
						num4 -= 1L;
						A_0.Position = num4;
						num3 += (uint)A_0.ReadByte();
						num2 = 1;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 14;
					continue;
					IL_0123:
					num2 = 7;
					continue;
					IL_01E5:
					num2 = 17;
				}
			}
			IL_0080:
			throw new ArgumentNullException(PdfNamedAction.b("\uf37f\uf681\uf683\ue385\ue987\ue789", num));
			IL_011E:
			goto IL_01D1;
			IL_014C:
			return -1L;
			IL_01D1:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("흿\ue781ꒃ\ue885\ued87\uef89\ue88b꺍\ue48f\ufd91뒓ﺕ聯\uec99鍊뺝펟잡솣춥즧좩삫쮭邯펱\udab3튵颷좹\ud9bb\udfbd꒿ꏁꛃ\uaac5귇\ueac9뿋뫍ꋏ럑뗓믕\uf6d7", num));
			IL_0252:
			return -1L;
		}
	}

	// Token: 0x060053DF RID: 21471 RVA: 0x0043780C File Offset: 0x0043680C
	public static int ᜅ(Stream A_0)
	{
		int num = 5;
		while (A_0.Read(sprᢽ.ᜀ, 0, 4) != 4)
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
				throw new spr\u2180(PdfNamedAction.b("횂\ueb84\ue686\ueb88\ue78a\ue88c꾎\ue590ﲒ떔\ue596ﲘ漢列뾞힠슢즤튦첨讪첬\udbae醰잲\uddb4튶馸좺춼\udabeꋀꫂꏄ껆곈꿊\uedcc뿎뻐ꃒ볔ꏖ냘듚돜\uffde쳠쏢胤触跨쯪苬觮퇰胲致藶鳸髺郼\udffe瘀戂瘄✆笈渊氌氎礐瘒焔㤖", num));
			}
		}
		return BitConverter.ToInt32(sprᢽ.ᜀ, 0);
	}

	// Token: 0x060053E0 RID: 21472 RVA: 0x00437884 File Offset: 0x00436884
	public static short ᜄ(Stream A_0)
	{
		int num = 16;
		while (A_0.Read(sprᢽ.ᜀ, 0, 2) != 2)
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
				throw new spr\u2180(PdfNamedAction.b("\udb8dﺏ\uf391\uf693歹ﶗ몙\ue89b\uf19d肟킡솣장첧誩\udaab쾭\udcaf잱톳隵\ud9b7캹鲻쪽\ua8bfꟁ\ue4c3뗅룇꿉꿋ꟍ뛏믑뇓닕\uf8d7\uaad9돛귝觟雡跣觥蛧쫩쇫컭闯鳱郳훵韷鳹\udcfb跽瓿瀁愃朅攇⨉笋漍挏㈑易猕礗礙琛笝䐟డ", num));
			}
		}
		return BitConverter.ToInt16(sprᢽ.ᜀ, 0);
	}

	// Token: 0x060053E1 RID: 21473 RVA: 0x004378FC File Offset: 0x004368FC
	public sprᢽ()
	{
		this.ᜇ = new sprᢽ.ᜀ(this.ᜃ);
	}

	// Token: 0x060053E2 RID: 21474 RVA: 0x00437948 File Offset: 0x00436948
	private Stream ᜃ(Stream A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (!this.ᜆ)
			{
				goto IL_0041;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0030;
			}
		}
		IL_0030:
		if (false)
		{
		}
		return new spr\u18FB(Spire.Compression.CompressionLevel.Best, A_0);
		IL_0041:
		return new DeflateStream(A_0, CompressionMode.Compress, true);
	}

	// Token: 0x060053E3 RID: 21475 RVA: 0x004379A0 File Offset: 0x004369A0
	public spr\u1D4F ᜁ(string A_0)
	{
		int num = 15;
		int num2 = 6;
		FileAttributes attributes;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0072;
			case 1:
				if (this.ᜃ != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00E4;
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					goto IL_00DC;
				}
				break;
			case 3:
				goto IL_00A3;
			case 4:
			{
				if (A_0.Length == 0)
				{
					num2 = 3;
					continue;
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(A_0);
				attributes = directoryInfo.Attributes;
				num2 = 1;
				continue;
			}
			case 5:
				num2 = 4;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 5;
				continue;
			}
			break;
			IL_0072:
			A_0 = this.ᜃ.ᜀ(A_0);
			num2 = 2;
		}
		IL_0074:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue98c\ue68e\ue390\uf692\uf694\ue396\uf698\ue99a\ue49c톞삠캢삤", num));
		IL_00A3:
		goto IL_0074;
		IL_00DC:
		if (false)
		{
		}
		IL_00E4:
		return this.ᜁ(A_0, null, false, attributes);
	}

	// Token: 0x060053E4 RID: 21476 RVA: 0x00437A9C File Offset: 0x00436A9C
	public spr\u1D4F ᜅ(string A_0)
	{
		Stream stream;
		FileAttributes attributes;
		for (;;)
		{
			IL_0014:
			stream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
			FileInfo fileInfo = new FileInfo(A_0);
			attributes = fileInfo.Attributes;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0063;
				case 1:
					if (true)
					{
					}
					if (this.ᜃ != null)
					{
						num = 2;
						continue;
					}
					goto IL_008B;
				case 2:
					A_0 = this.ᜃ.ᜀ(A_0);
					num = 0;
					continue;
				}
				goto IL_0014;
			}
			IL_0063:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0079;
			}
		}
		IL_0079:
		if (false)
		{
		}
		IL_008B:
		return this.ᜁ(A_0, stream, true, attributes);
	}

	// Token: 0x060053E5 RID: 21477 RVA: 0x00437B40 File Offset: 0x00436B40
	public spr\u1D4F ᜁ(string A_0, Stream A_1, bool A_2, FileAttributes A_3)
	{
		int num = 14;
		for (;;)
		{
			A_0 = A_0.Replace('\\', '/');
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0059;
				case 1:
					if (A_0.IndexOf(':') != A_0.LastIndexOf(':'))
					{
						num2 = 0;
						continue;
					}
					num2 = 3;
					continue;
				case 2:
					goto IL_00C0;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						if (false)
						{
						}
						if (this.ᜂ.ContainsKey(A_0))
						{
							num2 = 2;
							continue;
						}
						goto IL_00E4;
					}
					break;
				}
				break;
			}
		}
		IL_0059:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("횋\ue78d\ue08f\udb91\ue093\uf395\uf597몙\uf29bﾝ춟잡蒣얥잧쒩\ud8ab쾭\ud9af\udcb1잳隵톷횹킻\udbbdꞿꏁ\ua8c3\ue6c5ꯇꋉ귋볍뇏뇑ꃓ돕\uaad7꧙\uf2db", num), PdfNamedAction.b("\ue58b揄\uf58fﾑ\uda93\uf795\uf597ﾙ", num));
		IL_005B:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("얋揄\uf58fﾑ뒓", num) + A_0 + PdfNamedAction.b("겋\uef8dﲏ\ue091\uf193\uf795ﲗ\ue399벛ﮝ\ud89f쮡힣튥\udba7誩얫삭邯욱\udcb3펵颷\udbb9캻\uddbd\ua8bfꯁ닃ꏅ", num));
		IL_00C0:
		goto IL_005B;
		IL_00E4:
		if (true)
		{
		}
		spr\u1D4F spr_u1D4F = new spr\u1D4F(this, A_0, A_1, A_2, A_3);
		spr_u1D4F.ᜀ(this.ᜅ);
		return this.ᜀ(spr_u1D4F);
	}

	// Token: 0x060053E6 RID: 21478 RVA: 0x00437C58 File Offset: 0x00436C58
	public spr\u1D4F ᜀ(spr\u1D4F A_0)
	{
		int num = 8;
		if (A_0 == null)
		{
			for (;;)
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
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uef85ﲇ\uef89\ue18b", num));
		}
		this.ᜁ.Add(A_0);
		this.ᜂ.Add(A_0.ᜇ(), A_0);
		return A_0;
	}

	// Token: 0x060053E7 RID: 21479 RVA: 0x00437CD4 File Offset: 0x00436CD4
	public void ᜀ(string A_0)
	{
		for (;;)
		{
			int num = this.ᜆ(A_0);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0032;
				case 1:
					if (num >= 0)
					{
						num2 = 0;
						continue;
					}
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0032;
					default:
						goto IL_0069;
					}
					break;
				}
				break;
				IL_0032:
				this.ᜁ(num);
				if (true)
				{
				}
				num2 = 2;
			}
		}
		IL_0069:
		if (false)
		{
		}
	}

	// Token: 0x060053E8 RID: 21480 RVA: 0x00437D54 File Offset: 0x00436D54
	public void ᜁ(int A_0)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 2:
				if (A_0 >= this.ᜁ.Count)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				goto IL_009C;
			case 3:
				goto IL_009A;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 0;
		}
		IL_0037:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_009A:
			goto IL_0037;
		default:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf890ﶒ\uf194\uf296\ue198", num));
		}
		IL_009C:
		spr\u1D4F spr_u1D4F = this.ᜀ(A_0);
		this.ᜁ.RemoveAt(A_0);
		this.ᜂ.Remove(spr_u1D4F.ᜇ());
	}

	// Token: 0x060053E9 RID: 21481 RVA: 0x00437E24 File Offset: 0x00436E24
	public void ᜀ(Regex A_0)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				int num = 0;
				int num2 = this.ᜁ.Count;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
					{
						if (num >= num2)
						{
							num3 = 0;
							continue;
						}
						spr\u1D4F spr_u1D4F = this.ᜁ[num];
						string text = spr_u1D4F.ᜇ();
						num3 = 5;
						continue;
					}
					case 2:
						goto IL_00FB;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
						{
							if (false)
							{
							}
							this.ᜁ.RemoveAt(num);
							string text;
							this.ᜂ.Remove(text);
							num--;
							num2--;
							num3 = 6;
							continue;
						}
						}
						break;
					case 4:
						goto IL_00FB;
					case 5:
					{
						string text;
						if (A_0.IsMatch(text))
						{
							num3 = 3;
							continue;
						}
						goto IL_0057;
					}
					case 6:
						goto IL_0057;
					}
					break;
					IL_0057:
					num++;
					num3 = 4;
					continue;
					IL_00FB:
					num3 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x060053EA RID: 21482 RVA: 0x00437F4C File Offset: 0x00436F4C
	public void ᜀ(string A_0, Stream A_1, bool A_2)
	{
		int num = 18;
		spr\u1D4F spr_u1D4F = this.ᜃ(A_0);
		if (spr_u1D4F == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐\ue691\uf193ﮕ횗ﮙ\uf19bﮝ", num), PdfNamedAction.b("펏\uf391望\uf895\uf797\uee99벛\uf89d즟첡삣蚥\udba7\udaa9즫춭\ud9af풱\uddb3펵\udcb7骹햻쪽ꖿ꿁\ueac3", num));
		}
		spr_u1D4F.ᜁ(A_1, A_2);
	}

	// Token: 0x060053EB RID: 21483 RVA: 0x00437FC8 File Offset: 0x00436FC8
	public void ᜀ(string A_0, Stream A_1, bool A_2, FileAttributes A_3)
	{
		spr\u1D4F spr_u1D4F = this.ᜃ(A_0);
		if (spr_u1D4F != null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0023;
				}
			}
			IL_0023:
			if (false)
			{
			}
			spr_u1D4F.ᜁ(A_1, A_2);
			return;
		}
		if (true)
		{
		}
		this.ᜁ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x060053EC RID: 21484 RVA: 0x00438028 File Offset: 0x00437028
	public void ᜀ(string A_0, byte[] A_1)
	{
		int num = 8;
		spr\u1D4F spr_u1D4F = this.ᜃ(A_0);
		if (spr_u1D4F == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uef85ﲇ\uef89\ue18b삍\uf18fﾑ\uf193", num), PdfNamedAction.b("얅\ue987\ue489\ue28b\ue18d\ue48f늑\uf293ﾕ\uf697ﺙ벛\ued9d킟잡잣쾥캧쎩즫쪭邯\udbb1삳펵햷钹", num));
		}
		if (true)
		{
		}
		MemoryStream memoryStream = new MemoryStream(A_1);
		spr_u1D4F.ᜁ(memoryStream, true);
	}

	// Token: 0x060053ED RID: 21485 RVA: 0x004380AC File Offset: 0x004370AC
	public void ᜂ(string A_0)
	{
		int num = 12;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0090;
			case 2:
				num2 = 3;
				continue;
			case 3:
				if (A_0.Length == 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0092;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				break;
			}
			num2 = 2;
		}
		IL_003E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0090:
			goto IL_003E;
		}
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue589曆揄\ue08f\ue791\ue093킕\uf197\uf699鍊킝솟쾡솣", num));
		IL_0092:
		this.ᜀ(A_0, false);
	}

	// Token: 0x060053EE RID: 21486 RVA: 0x00438154 File Offset: 0x00437154
	public void ᜀ(string A_0, bool A_1)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			string directoryName;
			FileStream fileStream;
			switch (num2)
			{
			case 0:
				goto IL_004E;
			case 2:
				goto IL_010C;
			case 3:
				if (A_1)
				{
					num2 = 2;
					continue;
				}
				goto IL_004E;
			case 4:
				goto IL_00C3;
			case 5:
				if (!Directory.Exists(directoryName))
				{
					num2 = 9;
					continue;
				}
				goto IL_004E;
			case 6:
				if (A_0.Length == 0)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
				num2 = 6;
				continue;
			case 8:
				try
				{
					this.ᜀ(fileStream, false);
					return;
				}
				finally
				{
					num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							((IDisposable)fileStream).Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_0109;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0109:;
				}
				goto IL_010C;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010C;
				default:
					if (false)
					{
					}
					Directory.CreateDirectory(directoryName);
					num2 = 0;
					continue;
				}
				break;
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
			}
			break;
			IL_004E:
			fileStream = new FileStream(A_0, FileMode.Create, FileAccess.Write);
			num2 = 8;
			continue;
			IL_010C:
			string fullPath = Path.GetFullPath(A_0);
			directoryName = Path.GetDirectoryName(fullPath);
			if (true)
			{
			}
			num2 = 5;
		}
		IL_008E:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uee80\uf682\uf184\uf786ﲈﾊ쮌\ue68e\ufd90\uf692\udb94\uf696\uf498ﺚ", num));
		IL_00C3:
		goto IL_008E;
	}

	// Token: 0x060053EF RID: 21487 RVA: 0x004382E4 File Offset: 0x004372E4
	public void ᜀ(Stream A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 12;
			for (;;)
			{
				int num2;
				int count;
				Stream stream;
				switch (num)
				{
				case 0:
					this.ᜂ(A_0);
					num = 3;
					continue;
				case 1:
				{
					if (num2 >= count)
					{
						num = 0;
						continue;
					}
					spr\u1D4F spr_u1D4F = this.ᜁ[num2];
					spr_u1D4F.ᜈ(A_0);
					num2++;
					num = 2;
					continue;
				}
				case 2:
					goto IL_00BE;
				case 3:
					if (stream != null)
					{
						num = 11;
						continue;
					}
					goto IL_0106;
				case 4:
					if (!A_0.CanSeek)
					{
						num = 6;
						continue;
					}
					goto IL_0167;
				case 5:
					A_0.Close();
					num = 7;
					continue;
				case 6:
					stream = A_0;
					A_0 = new MemoryStream();
					num = 13;
					continue;
				case 7:
					return;
				case 8:
					if (A_1)
					{
						num = 5;
						continue;
					}
					return;
				case 9:
					goto IL_0106;
				case 10:
					goto IL_0072;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						A_0.Position = 0L;
						((MemoryStream)A_0).WriteTo(stream);
						A_0.Close();
						A_0 = stream;
						num = 9;
						continue;
					}
					break;
				case 13:
					goto IL_0167;
				case 14:
					if (true)
					{
					}
					goto IL_00BE;
				}
				if (A_0 == null)
				{
					num = 10;
					continue;
				}
				stream = null;
				num = 4;
				continue;
				IL_00BE:
				num = 1;
				continue;
				IL_0106:
				num = 8;
				continue;
				IL_0167:
				num2 = 0;
				count = this.ᜁ.Count;
				num = 14;
			}
			IL_0072:
			throw new ArgumentNullException();
		}
		}
	}

	// Token: 0x060053F0 RID: 21488 RVA: 0x004384C0 File Offset: 0x004374C0
	public void ᜄ(string A_0)
	{
		int num = 17;
		int num2 = 4;
		for (;;)
		{
			FileStream fileStream;
			switch (num2)
			{
			case 0:
				goto IL_00E6;
			case 1:
				if (A_0.Length == 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_008C;
			case 2:
				try
				{
					this.ᜁ(fileStream, false);
					return;
				}
				finally
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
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
						num2 = 1;
					}
					IL_0089:;
				}
				goto IL_008C;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0095;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			break;
			IL_0095:
			num2 = 2;
			continue;
			IL_008C:
			fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
			goto IL_0095;
		}
		IL_00E6:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue68eﾐ\ue392\ue094\ue396\udf98\uf29a\uf19c爵\uefa0슢좤슦", num));
	}

	// Token: 0x060053F1 RID: 21489 RVA: 0x004385DC File Offset: 0x004375DC
	public void ᜁ(Stream A_0, bool A_1)
	{
		int num = 18;
		if (true)
		{
		}
		int num2 = 2;
		long num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0046;
			case 1:
				goto IL_009E;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					if (false)
					{
					}
					if (num3 < 0L)
					{
						num2 = 1;
						continue;
					}
					goto IL_00B4;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_005C:
			num3 = sprᢽ.ᜀ(A_0, 101010256U, 65557);
			num2 = 3;
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("\ue38f\ue691\ue693\uf395聯\uf799", num));
		IL_009E:
		throw new spr\u2180(PdfNamedAction.b("펏\uf391望놕\uec97몙\uf09b\uf19d쎟쎡킣쎥袧쾩슫쪭邯\uddb1튳隵\udbb7\udfb9튻쪽늿ꏁ\ua8c3\ue6c5곇ꏉ뻋ꯍ돏ꛑ믓ꓕꇗ龎껛믝菟跡難若웧쫩볫臭華臱鷳铵铷鿹\udcfb觽狿洁樃愅⠇氉攋戍甏㈑爓礕樗眙紛樝\u001f䴡嘣إ䤧堩伫䘭夯䐱儳ᘵ儷䤹᰻崽⼿ぁ㙃㍅㡇㹉手", num));
		IL_00B4:
		A_0.Position = num3 + 12L;
		int num4 = sprᢽ.ᜅ(A_0);
		long num5 = num3 - (long)num4;
		A_0.Position = num5;
		this.ᜁ(A_0);
		this.ᜀ(A_0);
	}

	// Token: 0x060053F2 RID: 21490 RVA: 0x004386CC File Offset: 0x004376CC
	public void ᜁ()
	{
		for (;;)
		{
			IL_003E:
			int num = 0;
			int count = this.ᜁ.Count;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0098;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_0056;
					case 1:
						goto IL_0072;
					case 2:
						goto IL_0056;
					case 3:
					{
						if (num >= count)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						spr\u1D4F spr_u1D4F = this.ᜁ[num];
						spr_u1D4F.\u1714();
						num++;
						num2 = 0;
						continue;
					}
					}
					goto IL_003E;
					IL_0056:
					num2 = 3;
					break;
				}
			}
		}
		IL_0072:
		IL_0098:
		this.ᜁ.Clear();
		this.ᜂ.Clear();
		this.ᜂ = null;
	}

	// Token: 0x060053F3 RID: 21491 RVA: 0x00438790 File Offset: 0x00437790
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
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						int num3 = 0;
						int count = this.ᜁ.Count;
						num2 = 7;
						continue;
					}
					case 1:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 2;
							continue;
						}
						spr\u1D4F spr_u1D4F = this.ᜁ[num3];
						num2 = 4;
						continue;
					}
					case 2:
						return num;
					case 3:
					{
						spr\u1D4F spr_u1D4F2;
						if (this.ᜂ.TryGetValue(A_0, out spr_u1D4F2))
						{
							num2 = 0;
							continue;
						}
						return num;
					}
					case 4:
					{
						spr\u1D4F spr_u1D4F;
						spr\u1D4F spr_u1D4F2;
						if (spr_u1D4F == spr_u1D4F2)
						{
							num2 = 6;
							continue;
						}
						int num3;
						num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C6;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					case 5:
						goto IL_00C6;
					case 6:
					{
						int num3;
						num = num3;
						num2 = 8;
						continue;
					}
					case 7:
						goto IL_00C6;
					case 8:
						return num;
					}
					break;
					IL_00C6:
					num2 = 1;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060053F4 RID: 21492 RVA: 0x004388C0 File Offset: 0x004378C0
	public int ᜁ(Regex A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = -1;
				int num2 = 0;
				int count = this.ᜁ.Count;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 >= count)
						{
							num3 = 6;
							continue;
						}
						spr\u1D4F spr_u1D4F = this.ᜁ[num2];
						string text = spr_u1D4F.ᜇ();
						num3 = 4;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = num2;
							num3 = 5;
							continue;
						}
						break;
					case 2:
						goto IL_00D7;
					case 3:
						goto IL_00D7;
					case 4:
					{
						string text;
						if (A_0.IsMatch(text))
						{
							num3 = 1;
							continue;
						}
						goto IL_0051;
					}
					case 5:
						return num;
					case 6:
						return num;
					}
					break;
					IL_0051:
					num2++;
					num3 = 2;
					continue;
					IL_00D7:
					num3 = 0;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060053F5 RID: 21493 RVA: 0x004389C4 File Offset: 0x004379C4
	private void ᜂ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			long position;
			for (;;)
			{
				position = A_0.Position;
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0051;
					case 1:
						goto IL_0051;
					case 2:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005A;
						default:
							goto IL_0085;
						}
						break;
					case 3:
						goto IL_005A;
					}
					break;
					IL_0051:
					num2 = 3;
					continue;
					IL_005A:
					if (num >= count)
					{
						num2 = 2;
					}
					else
					{
						spr\u1D4F spr_u1D4F = this.ᜁ[num];
						spr_u1D4F.ᜇ(A_0);
						num++;
						num2 = 1;
					}
				}
			}
			IL_0085:
			if (false)
			{
			}
			this.ᜀ(A_0, position);
			return;
		}
		}
	}

	// Token: 0x060053F6 RID: 21494 RVA: 0x00438A8C File Offset: 0x00437A8C
	private void ᜀ(Stream A_0, long A_1)
	{
		int num = 4;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0 != null)
		{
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
			return;
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\uf181\uf083\uf485\ued87\ueb89\ue18b", num));
	}

	// Token: 0x060053F7 RID: 21495 RVA: 0x00438B70 File Offset: 0x00437B70
	private void ᜁ(Stream A_0)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (sprᢽ.ᜅ(A_0) != 33639248)
				{
					num2 = 3;
					continue;
				}
				goto IL_0087;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0087;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_0054;
			case 3:
				return;
			case 4:
				goto IL_0068;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_0068:
			num2 = 0;
			continue;
			IL_0087:
			spr\u1D4F spr_u1D4F = new spr\u1D4F(this);
			spr_u1D4F.ᜆ(A_0);
			this.ᜁ.Add(spr_u1D4F);
			num2 = 4;
		}
		IL_0054:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue290\ue792\ue794\uf296\uf898\uf69a", num));
	}

	// Token: 0x060053F8 RID: 21496 RVA: 0x00438C3C File Offset: 0x00437C3C
	private void ᜀ(Stream A_0)
	{
		int num = 17;
		if (true)
		{
		}
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_00D6;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_006A;
				}
				break;
			case 3:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 0;
					continue;
				}
				spr\u1D4F spr_u1D4F = this.ᜁ[num3];
				spr_u1D4F.ᜀ(A_0, this.ᜄ);
				this.ᜂ.Add(spr_u1D4F.ᜇ(), spr_u1D4F);
				num3++;
				num2 = 1;
				continue;
			}
			case 4:
				goto IL_00D6;
			case 5:
				num2 = 9;
				continue;
			case 6:
				if (A_0.CanSeek)
				{
					num2 = 5;
					continue;
				}
				goto IL_0094;
			case 8:
				goto IL_0156;
			case 9:
			{
				if (!A_0.CanRead)
				{
					num2 = 8;
					continue;
				}
				int num3 = 0;
				int count = this.ᜁ.Count;
				num2 = 4;
				continue;
			}
			}
			IL_0049:
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 6;
			continue;
			goto IL_0049;
			IL_00D6:
			num2 = 3;
		}
		IL_006A:
		if (false)
		{
		}
		throw new ArgumentNullException();
		IL_0094:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﲎ\ue590\ue192\uf094\uf696\uf498", num), PdfNamedAction.b("\ud88e\uf490뎒ﮔ\uf296ﲘﾚ붜\uec9e쒠욢캤욦쮨잪좬辮킰\uddb2톴鞶쮸\udeba\udcbc\udbbeꃀꇂ꧄ꋆ\ue9c8룊만뷎듐닒룔\uf7d6귘듚\ufddc꿞胠釢雤苦짨苪駬諮鳰胲\udbf4", num));
		IL_0156:
		goto IL_0094;
	}

	// Token: 0x060053F9 RID: 21497 RVA: 0x00438DA4 File Offset: 0x00437DA4
	public sprᢽ ᜀ()
	{
		switch (0)
		{
		default:
		{
			sprᢽ sprᢽ;
			for (;;)
			{
				sprᢽ = (sprᢽ)base.MemberwiseClone();
				sprᢽ.ᜁ = new List<spr\u1D4F>();
				sprᢽ.ᜂ = new Dictionary<string, spr\u1D4F>();
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= count)
						{
							num2 = 2;
							continue;
						}
						goto IL_008C;
					case 1:
						if (true)
						{
						}
						goto IL_0074;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008C;
						default:
							goto IL_00D0;
						}
						break;
					case 3:
						goto IL_0074;
					}
					break;
					IL_0074:
					num2 = 0;
					continue;
					IL_008C:
					spr\u1D4F spr_u1D4F = this.ᜁ[num];
					spr_u1D4F = spr_u1D4F.ᜍ();
					sprᢽ.ᜀ(spr_u1D4F);
					num++;
					num2 = 3;
				}
			}
			IL_00D0:
			if (false)
			{
			}
			return sprᢽ;
		}
		}
	}

	// Token: 0x060053FA RID: 21498 RVA: 0x00438E88 File Offset: 0x00437E88
	public void ᜄ()
	{
		int num = 4;
		for (;;)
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
				switch (num)
				{
				case 0:
				{
					int num2;
					int count;
					if (num2 >= count)
					{
						num = 5;
						continue;
					}
					spr\u1D4F spr_u1D4F = this.ᜁ[num2];
					spr_u1D4F.ᜅ();
					num2++;
					num = 6;
					continue;
				}
				case 1:
					return;
				case 2:
				{
					int num2 = 0;
					int count = this.ᜁ.Count;
					num = 3;
					continue;
				}
				case 3:
					goto IL_00B7;
				case 5:
					GC.SuppressFinalize(this);
					if (true)
					{
					}
					num = 1;
					continue;
				case 6:
					goto IL_0064;
				}
				if (this.ᜁ != null)
				{
					num = 2;
					continue;
				}
				return;
			}
			IL_0064:
			num = 0;
			continue;
			IL_00B7:
			goto IL_0064;
		}
	}

	// Token: 0x060053FB RID: 21499 RVA: 0x00438F6C File Offset: 0x00437F6C
	protected virtual void ᜇ()
	{
		try
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0066;
					case 1:
						goto IL_006E;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 3:
						this.ᜄ();
						num = 0;
						continue;
					}
					if (this.ᜁ != null)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					IL_0066:
					num = 1;
				}
			}
			IL_006E:;
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x060053FC RID: 21500 RVA: 0x0043900C File Offset: 0x0043800C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᢽ()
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
		sprᢽ.ᜀ = new byte[4];
	}

	// Token: 0x04003C13 RID: 15379
	private static byte[] ᜀ;

	// Token: 0x04003C14 RID: 15380
	private List<spr\u1D4F> ᜁ = new List<spr\u1D4F>();

	// Token: 0x04003C15 RID: 15381
	private Dictionary<string, spr\u1D4F> ᜂ = new Dictionary<string, spr\u1D4F>();

	// Token: 0x04003C16 RID: 15382
	private spr᪖ ᜃ;

	// Token: 0x04003C17 RID: 15383
	private bool ᜄ = true;

	// Token: 0x04003C18 RID: 15384
	private Spire.Compression.CompressionLevel ᜅ = Spire.Compression.CompressionLevel.Best;

	// Token: 0x04003C19 RID: 15385
	private bool ᜆ;

	// Token: 0x04003C1A RID: 15386
	public sprᢽ.ᜀ ᜇ;

	// Token: 0x02000A79 RID: 2681
	// (Invoke) Token: 0x060053FE RID: 21502
	public delegate Stream ᜀ(Stream A_0);
}
