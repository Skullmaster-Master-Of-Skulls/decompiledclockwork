using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Compression;

// Token: 0x020002D7 RID: 727
[DefaultMember("Item")]
internal class spr\u1FDD : IDisposable
{
	// Token: 0x0600278B RID: 10123 RVA: 0x0027B34C File Offset: 0x0027A34C
	public sprℭ ᜀ(int A_0)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009A;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				default:
					if (false)
					{
					}
					if (A_0 > this.ᜁ.Count)
					{
						num2 = 0;
						continue;
					}
					goto IL_009C;
				}
				break;
			case 3:
				num2 = 1;
				continue;
			}
			goto IL_0029;
			IL_0035:
			num2 = 3;
			continue;
			IL_0029:
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				goto IL_0035;
			}
			break;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u196fᱱ\u1073፵w", num));
		IL_009A:
		goto IL_0049;
		IL_009C:
		return this.ᜁ[A_0];
	}

	// Token: 0x0600278C RID: 10124 RVA: 0x0027B404 File Offset: 0x0027A404
	public sprℭ ᜃ(string A_0)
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
		sprℭ sprℭ;
		this.ᜂ.TryGetValue(A_0, out sprℭ);
		return sprℭ;
	}

	// Token: 0x0600278D RID: 10125 RVA: 0x0027B450 File Offset: 0x0027A450
	public int ᜈ()
	{
		if (this.ᜁ == null)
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
			if (true)
			{
			}
			return 0;
		}
		return this.ᜁ.Count;
	}

	// Token: 0x0600278E RID: 10126 RVA: 0x0027B4A4 File Offset: 0x0027A4A4
	public sprᰣ ᜇ()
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

	// Token: 0x0600278F RID: 10127 RVA: 0x0027B4E8 File Offset: 0x0027A4E8
	public void ᜀ(sprᰣ A_0)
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

	// Token: 0x06002790 RID: 10128 RVA: 0x0027B52C File Offset: 0x0027A52C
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

	// Token: 0x06002791 RID: 10129 RVA: 0x0027B570 File Offset: 0x0027A570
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

	// Token: 0x06002792 RID: 10130 RVA: 0x0027B5B4 File Offset: 0x0027A5B4
	public bool ᜄ()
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

	// Token: 0x06002793 RID: 10131 RVA: 0x0027B5F8 File Offset: 0x0027A5F8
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

	// Token: 0x06002794 RID: 10132 RVA: 0x0027B63C File Offset: 0x0027A63C
	public bool ᜆ()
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
		return this.ᜆ;
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x0027B680 File Offset: 0x0027A680
	public void ᜁ(bool A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x0027B6C4 File Offset: 0x0027A6C4
	[CLSCompliant(false)]
	public static long ᜀ(Stream A_0, uint A_1, int A_2)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.CanSeek)
					{
						num2 = 15;
						continue;
					}
					goto IL_01D4;
				case 1:
				{
					long num3;
					long num4;
					if (num3 <= num4)
					{
						num2 = 10;
						continue;
					}
					uint num5;
					num5 <<= 8;
					num3 -= 1L;
					A_0.Position = num3;
					num5 += (uint)A_0.ReadByte();
					num2 = 2;
					continue;
				}
				case 2:
				{
					uint num5;
					if (num5 == A_1)
					{
						num2 = 13;
						continue;
					}
					goto IL_01E8;
				}
				case 4:
				{
					long length;
					if (length < 4L)
					{
						num2 = 8;
						continue;
					}
					byte[] array = new byte[4];
					long num4 = Math.Max(0L, length - (long)A_2);
					long num3 = length - 1L - 4L;
					A_0.Position = num3;
					A_0.Read(array, 0, 4);
					uint num5 = BitConverter.ToUInt32(array, 0);
					bool flag = num5 == A_1;
					num2 = 17;
					continue;
				}
				case 5:
					goto IL_01E8;
				case 6:
					goto IL_0168;
				case 7:
				{
					bool flag;
					if (!flag)
					{
						num2 = 6;
						continue;
					}
					long num3;
					return num3;
				}
				case 8:
					goto IL_0252;
				case 9:
					num2 = 5;
					continue;
				case 10:
					goto IL_012D;
				case 11:
					goto IL_012D;
				case 12:
					goto IL_0080;
				case 13:
				{
					bool flag = true;
					num2 = 11;
					continue;
				}
				case 14:
				{
					if (true)
					{
					}
					if (!A_0.CanRead)
					{
						num2 = 16;
						continue;
					}
					long length = A_0.Length;
					num2 = 4;
					continue;
				}
				case 15:
					num2 = 14;
					continue;
				case 16:
					goto IL_0128;
				case 17:
				{
					bool flag;
					if (!flag)
					{
						num2 = 9;
						continue;
					}
					goto IL_012D;
				}
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num2 = 0;
				continue;
				IL_012D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0168;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				IL_01E8:
				num2 = 1;
			}
			IL_0080:
			throw new ArgumentNullException(ClipboardData.b("űsѵᵷ᭹ᅻ", num));
			IL_0128:
			goto IL_01D4;
			IL_0168:
			return -1L;
			IL_01D4:
			throw new ArgumentOutOfRangeException(ClipboardData.b("╱ᅳ噵ᙷό\u197b\u1a7dꁿ\uf681\ueb83ꚅ\ue087\ueb89懲\ueb8d낏\ue191\uf193\uf395\uf397ﮙﺛ\uf29d얟芡얣좥첧誩\udeab쮭톯횱햳풵풷\udfb9鲻춽뒿냁ꇃꟅꗇ\ue4c9", num));
			IL_0252:
			return -1L;
		}
		}
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x0027B92C File Offset: 0x0027A92C
	public static int ᜅ(Stream A_0)
	{
		int num = 13;
		if (A_0.Read(spr\u1FDD.ᜀ, 0, 4) != 4)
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
				break;
			}
			throw new sprᥠ(ClipboardData.b("♲᭴ᙶ᭸\u177a\u187c彾\uf580\uec82ꖄ\uf586\uec88\uea8a\ue98c꾎\ue790\uf292璉\ue296ﲘ뮚ﲜ\ueb9e膠힢춤슦覨\ud8aa\uddac쪮튰\udab2펴\udeb6\udcb8\udfba鶼쾾껀냂계돆ꃈ\ua4caꏌ\uefceﳐ\uf3d2냔맖뷘ﯚ닜맞쇠郢釤闦賨諪胬쿮蛰鋲蛴ퟶ诸黺鳼鳾椀昂愄⤆", num));
		}
		return BitConverter.ToInt32(spr\u1FDD.ᜀ, 0);
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x0027B9A4 File Offset: 0x0027A9A4
	public static short ᜄ(Stream A_0)
	{
		int num = 3;
		if (A_0.Read(spr\u1FDD.ᜀ, 0, 2) != 2)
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
				break;
			}
			throw new sprᥠ(ClipboardData.b("㱨ժ౬൮ᵰᙲ啴Ͷᙸ孺\u0f7c\u1a7e\ue080\ue782ꖄ\uf186\ue888\ue78a\uf88c\uea8e놐\uf292\ue194랖\ued98\uf39a\uf89c뾞튠펢삤쒦삨춪쒬쪮햰鎲어\ud8b6쪸튺즼횾껀귂\ue5c4\ueac6\ue9c8껊ꏌꯎ\uf1d0볒돔\uf7d6\uaad8꿚꿜뫞胠転엤郦裨飪췬鷮铰鋲雴鿶鳸鿺폼", num));
		}
		return BitConverter.ToInt16(spr\u1FDD.ᜀ, 0);
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x0027BA1C File Offset: 0x0027AA1C
	public spr\u1FDD()
	{
		this.ᜇ = new spr\u1FDD.ᜀ(this.ᜃ);
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x0027BA68 File Offset: 0x0027AA68
	private Stream ᜃ(Stream A_0)
	{
		if (this.ᜆ)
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
				break;
			}
			return new spr᭗(Spire.Compression.CompressionLevel.Best, A_0);
		}
		return new DeflateStream(A_0, CompressionMode.Compress, true);
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x0027BAC0 File Offset: 0x0027AAC0
	public sprℭ ᜁ(string A_0)
	{
		int num = 16;
		int num2 = 0;
		FileAttributes attributes;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_00B0;
			case 2:
				goto IL_00E8;
			case 3:
				num2 = 1;
				continue;
			case 4:
				if (this.ᜃ == null)
				{
					goto IL_00EA;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B0;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 5:
				A_0 = this.ᜃ.ᜀ(A_0);
				num2 = 2;
				continue;
			case 6:
				goto IL_00CD;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			break;
			IL_00B0:
			if (A_0.Length == 0)
			{
				num2 = 6;
			}
			else
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(A_0);
				attributes = directoryInfo.Attributes;
				num2 = 4;
			}
		}
		IL_0091:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ትᅷࡹ\u197bᵽ\uf47f\ued81\uf683ﾅ욇\ueb89\ue18b\ueb8d", num));
		IL_00CD:
		goto IL_0091;
		IL_00E8:
		IL_00EA:
		return this.ᜁ(A_0, null, false, attributes);
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x0027BBC4 File Offset: 0x0027ABC4
	public sprℭ ᜅ(string A_0)
	{
		Stream stream;
		FileAttributes attributes;
		for (;;)
		{
			IL_0030:
			stream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
			FileInfo fileInfo = new FileInfo(A_0);
			attributes = fileInfo.Attributes;
			int num = 1;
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
						goto IL_006B;
					case 1:
						if (this.ᜃ != null)
						{
							num = 0;
							continue;
						}
						goto IL_008E;
					case 2:
						goto IL_008C;
					}
					goto IL_0030;
				}
				IL_006B:
				A_0 = this.ᜃ.ᜀ(A_0);
				if (true)
				{
				}
				num = 2;
			}
		}
		IL_008C:
		IL_008E:
		return this.ᜁ(A_0, stream, true, attributes);
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x0027BC6C File Offset: 0x0027AC6C
	public sprℭ ᜁ(string A_0, Stream A_1, bool A_2, FileAttributes A_3)
	{
		int num = 11;
		for (;;)
		{
			A_0 = A_0.Replace('\\', '/');
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.ᜂ.ContainsKey(A_0))
					{
						goto IL_00EC;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 1:
					goto IL_0057;
				case 2:
					if (A_0.IndexOf(':') != A_0.LastIndexOf(':'))
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					goto IL_00C8;
				}
				break;
			}
		}
		IL_0057:
		throw new ArgumentOutOfRangeException(ClipboardData.b("⭰\u1a72մ㹶൸Ṻၼ彾\uef80\ue282\ue884\ue286ꦈ\ue88a\ue28c\ue18e\ue590\uf292ﲔ練\uea98뮚\uf49c\uf39e춠욢스욦얨讪캬잮킰솲풴풶춸\udeba쾼첾\uefc0", num), ClipboardData.b("ᡰݲ\u1074\u1a76㝸\u1a7aၼ\u1a7e", num));
		IL_00C8:
		throw new ArgumentOutOfRangeException(ClipboardData.b("㡰ݲ\u1074\u1a76奸", num) + A_0 + ClipboardData.b("兰ቲᥴնᱸ\u1a7a\u197cپꆀ\ue682ﶄ\uee86愈ﾊﺌ꾎\uf890ﶒ떔\ue396\uf198ﺚ붜ﺞ펠삢춤캦\udfa8캪", num));
		IL_00EC:
		sprℭ sprℭ = new sprℭ(this, A_0, A_1, A_2, A_3);
		sprℭ.ᜀ(this.ᜅ);
		return this.ᜀ(sprℭ);
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x0027BD84 File Offset: 0x0027AD84
	public sprℭ ᜀ(sprℭ A_0)
	{
		int num = 0;
		if (A_0 == null)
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
			throw new ArgumentNullException(ClipboardData.b("ཥᱧཀྵū", num));
		}
		if (true)
		{
		}
		this.ᜁ.Add(A_0);
		this.ᜂ.Add(A_0.ᜇ(), A_0);
		return A_0;
	}

	// Token: 0x0600279F RID: 10143 RVA: 0x0027BE00 File Offset: 0x0027AE00
	public void ᜀ(string A_0)
	{
		for (;;)
		{
			IL_0014:
			if (true)
			{
			}
			int num = this.ᜆ(A_0);
			for (;;)
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜁ(num);
						num2 = 2;
						continue;
					case 1:
						if (num >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0055;
					case 2:
						goto IL_0053;
					}
					goto IL_0014;
				}
				IL_0055:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_006B;
				}
				IL_0053:
				goto IL_0055;
			}
		}
		IL_006B:
		if (false)
		{
		}
	}

	// Token: 0x060027A0 RID: 10144 RVA: 0x0027BE80 File Offset: 0x0027AE80
	public void ᜁ(int A_0)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009A;
			case 1:
				if (A_0 >= this.ᜁ.Count)
				{
					num2 = 0;
					continue;
				}
				goto IL_009C;
			case 3:
				num2 = 1;
				continue;
			}
			if (A_0 < 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_009C;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
		}
		IL_005D:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᡰᵲᅴቶŸ", num));
		IL_009A:
		goto IL_005D;
		IL_009C:
		sprℭ sprℭ = this.ᜀ(A_0);
		this.ᜁ.RemoveAt(A_0);
		this.ᜂ.Remove(sprℭ.ᜇ());
	}

	// Token: 0x060027A1 RID: 10145 RVA: 0x0027BF50 File Offset: 0x0027AF50
	public void ᜀ(Regex A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = this.ᜁ.Count;
				int num3 = 6;
				for (;;)
				{
					string text;
					switch (num3)
					{
					case 0:
						if (A_0.IsMatch(text))
						{
							num3 = 3;
							continue;
						}
						goto IL_0056;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0065;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							if (num >= num2)
							{
								num3 = 2;
								continue;
							}
							sprℭ sprℭ = this.ᜁ[num];
							text = sprℭ.ᜇ();
							num3 = 0;
							continue;
						}
						}
						break;
					case 2:
						return;
					case 3:
						goto IL_0065;
					case 4:
						goto IL_00C8;
					case 5:
						goto IL_0056;
					case 6:
						goto IL_00C8;
					}
					break;
					IL_0056:
					num++;
					num3 = 4;
					continue;
					IL_0065:
					this.ᜁ.RemoveAt(num);
					this.ᜂ.Remove(text);
					num--;
					num2--;
					num3 = 5;
					continue;
					IL_00C8:
					num3 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x060027A2 RID: 10146 RVA: 0x0027C068 File Offset: 0x0027B068
	public void ᜀ(string A_0, Stream A_1, bool A_2)
	{
		int num = 1;
		if (true)
		{
		}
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
			sprℭ sprℭ = this.ᜃ(A_0);
			if (sprℭ != null)
			{
				sprℭ.ᜁ(A_1, A_2);
				return;
			}
			break;
		}
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u0e66ᵨ\u0e6alⅮၰṲ\u1074", num), ClipboardData.b("⑦ࡨժ\u036cnհ卲፴Ṷ\u1778ὺ嵼౾\uf180\ue682\ue684\uee86\uef88\ue28a\ue88c\ueb8e놐朗\ue194\uf296\uf498떚", num));
	}

	// Token: 0x060027A3 RID: 10147 RVA: 0x0027C0E4 File Offset: 0x0027B0E4
	public void ᜀ(string A_0, Stream A_1, bool A_2, FileAttributes A_3)
	{
		sprℭ sprℭ;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			sprℭ = this.ᜃ(A_0);
			if (sprℭ == null)
			{
				this.ᜁ(A_0, A_1, A_2, A_3);
				return;
			}
			break;
		}
		if (true)
		{
		}
		sprℭ.ᜁ(A_1, A_2);
	}

	// Token: 0x060027A4 RID: 10148 RVA: 0x0027C144 File Offset: 0x0027B144
	public void ᜀ(string A_0, byte[] A_1)
	{
		int num = 12;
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
			sprℭ sprℭ = this.ᜃ(A_0);
			if (sprℭ != null)
			{
				if (true)
				{
				}
				MemoryStream memoryStream = new MemoryStream(A_1);
				sprℭ.ᜁ(memoryStream, true);
				return;
			}
			break;
		}
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1b71s፵ᕷ㑹ᵻ\u137d\ue57f", num), ClipboardData.b("ㅱᕳᡵᙷᕹࡻ幽\ue67f\ueb81\uea83\ue285ꢇ黎ﲋ\ueb8d\uf38fﮑ\uf293ﾕﶗﺙ벛\uf79d풟잡즣袥", num));
	}

	// Token: 0x060027A5 RID: 10149 RVA: 0x0027C1C8 File Offset: 0x0027B1C8
	public void ᜂ(string A_0)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0090;
			case 1:
				if (A_0.Length == 0)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_0092;
			case 3:
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0092;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
		}
		IL_005C:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ὧݱsٵ൷\u0e79㩻\u177d\uec7f\ue781쪃\ue785\ue587\uef89", num));
		IL_0090:
		goto IL_005C;
		IL_0092:
		this.ᜀ(A_0, false);
	}

	// Token: 0x060027A6 RID: 10150 RVA: 0x0027C270 File Offset: 0x0027B270
	public void ᜀ(string A_0, bool A_1)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			FileStream fileStream;
			string directoryName;
			switch (num2)
			{
			case 0:
				if (A_0.Length == 0)
				{
					num2 = 7;
					continue;
				}
				num2 = 5;
				continue;
			case 1:
				num2 = 0;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					goto IL_00F8;
				}
				break;
			case 3:
				if (true)
				{
				}
				try
				{
					this.ᜀ(fileStream, false);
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
							goto IL_00F5;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00F5:;
				}
				goto IL_00F8;
			case 5:
				if (A_1)
				{
					num2 = 2;
					continue;
				}
				goto IL_004E;
			case 6:
				if (!Directory.Exists(directoryName))
				{
					num2 = 8;
					continue;
				}
				goto IL_004E;
			case 7:
				goto IL_00AF;
			case 8:
				Directory.CreateDirectory(directoryName);
				num2 = 9;
				continue;
			case 9:
				goto IL_004E;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_004E:
			fileStream = new FileStream(A_0, FileMode.Create, FileAccess.Write);
			num2 = 3;
			continue;
			IL_00F8:
			string fullPath = Path.GetFullPath(A_0);
			directoryName = Path.GetDirectoryName(fullPath);
			num2 = 6;
		}
		IL_007A:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ѫᡬ\u1b6eŰٲŴㅶၸ\u177a\u187cㅾ\ue080\uee82\ue084", num));
		IL_00AF:
		goto IL_007A;
	}

	// Token: 0x060027A7 RID: 10151 RVA: 0x0027C400 File Offset: 0x0027B400
	public void ᜀ(Stream A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			for (;;)
			{
				Stream stream;
				int num2;
				int count;
				switch (num)
				{
				case 0:
					goto IL_014E;
				case 1:
					if (stream != null)
					{
						goto IL_0126;
					}
					goto IL_00EA;
				case 2:
					goto IL_00A2;
				case 3:
					if (!A_0.CanSeek)
					{
						num = 7;
						continue;
					}
					goto IL_014E;
				case 5:
				{
					if (num2 >= count)
					{
						num = 9;
						continue;
					}
					sprℭ sprℭ = this.ᜁ[num2];
					sprℭ.ᜈ(A_0);
					num2++;
					num = 2;
					continue;
				}
				case 6:
					A_0.Position = 0L;
					((MemoryStream)A_0).WriteTo(stream);
					A_0.Close();
					A_0 = stream;
					num = 10;
					continue;
				case 7:
					stream = A_0;
					A_0 = new MemoryStream();
					num = 0;
					continue;
				case 8:
					if (A_1)
					{
						num = 13;
						continue;
					}
					return;
				case 9:
					this.ᜂ(A_0);
					num = 1;
					continue;
				case 10:
					goto IL_00EA;
				case 11:
					goto IL_00A2;
				case 12:
					goto IL_0072;
				case 13:
					A_0.Close();
					num = 14;
					continue;
				case 14:
					return;
				}
				if (A_0 == null)
				{
					num = 12;
					continue;
				}
				stream = null;
				num = 3;
				continue;
				IL_00A2:
				num = 5;
				continue;
				IL_00EA:
				num = 8;
				continue;
				IL_0126:
				num = 6;
				continue;
				IL_014E:
				if (true)
				{
				}
				num2 = 0;
				count = this.ᜁ.Count;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0126;
				default:
					if (false)
					{
					}
					num = 11;
					break;
				}
			}
			IL_0072:
			throw new ArgumentNullException();
		}
		}
	}

	// Token: 0x060027A8 RID: 10152 RVA: 0x0027C5E0 File Offset: 0x0027B5E0
	public void ᜄ(string A_0)
	{
		int num = 11;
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
							goto IL_00A7;
						case 2:
							((IDisposable)fileStream).Dispose();
							num2 = 1;
							continue;
						}
						if (fileStream == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_00A7:;
				}
				goto IL_00AA;
			case 1:
				if (A_0.Length == 0)
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				goto IL_00AA;
			case 2:
				goto IL_00E6;
			case 3:
				num2 = 1;
				continue;
			}
			IL_002D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002D;
			default:
				if (false)
				{
				}
				if (A_0 != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00E8;
			}
			IL_00AA:
			fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
			num2 = 0;
		}
		IL_00E6:
		IL_00E8:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ᡰᵲմɶ൸㵺ᑼ\u137e\ue480춂\ue484\uea86\uec88", num));
	}

	// Token: 0x060027A9 RID: 10153 RVA: 0x0027C6FC File Offset: 0x0027B6FC
	public void ᜁ(Stream A_0, bool A_1)
	{
		int num = 6;
		int num2 = 1;
		long num3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0062;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0062;
				case 2:
					goto IL_00A1;
				case 3:
					if (num3 < 0L)
					{
						num2 = 2;
						continue;
					}
					goto IL_00B7;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num3 = spr\u1FDD.ᜀ(A_0, 101010256U, 65557);
					num2 = 3;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(ClipboardData.b("Ὣ\u1a6dɯ\u1771ᕳ᭵", num));
		IL_00A1:
		throw new sprᥠ(ClipboardData.b("⽫\u0f6dṯ啱s噵ᑷᕹύώ\uf47f\ue781ꒃ\ue385\ue687\uee89겋\ue18d\uf68f늑\uf793\uf395\uf697\uee99\uee9bﾝ첟芡삣쾥\udaa7쾩쾫\udaad\udfaf삱춳隵쪷\udfb9\udfbb톽늿ꛁ\ueac3\ue6c5飇ꗉ뿋뷍맏냑룓돕\uf8d7귙껛뇝軟藡쓣胥臧蛩觫컭雯鷱蛳鯵駷軹\udcfb釽狿∁攃琅欇戉攋砍甏㈑紓攕㠗礙猛氝刟圡吣別ا", num));
		IL_00B7:
		A_0.Position = num3 + 12L;
		int num4 = spr\u1FDD.ᜅ(A_0);
		long num5 = num3 - (long)num4;
		A_0.Position = num5;
		this.ᜁ(A_0);
		this.ᜀ(A_0);
	}

	// Token: 0x060027AA RID: 10154 RVA: 0x0027C7EC File Offset: 0x0027B7EC
	public void ᜁ()
	{
		if (true)
		{
		}
		for (;;)
		{
			int num = 0;
			int count = this.ᜁ.Count;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (num >= count)
					{
						num2 = 1;
						continue;
					}
					sprℭ sprℭ = this.ᜁ[num];
					sprℭ.\u1714();
					num++;
					num2 = 3;
					continue;
				}
				case 1:
					goto IL_0068;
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
						goto IL_0054;
					}
					break;
				case 3:
					goto IL_0054;
				}
				break;
				IL_0054:
				num2 = 0;
			}
		}
		IL_0068:
		this.ᜁ.Clear();
		this.ᜂ.Clear();
		this.ᜂ = null;
	}

	// Token: 0x060027AB RID: 10155 RVA: 0x0027C8B0 File Offset: 0x0027B8B0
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
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009F;
					case 1:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						sprℭ sprℭ = this.ᜁ[num3];
						num2 = 8;
						continue;
					}
					case 2:
						return num;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							if (false)
							{
							}
							int num3;
							num = num3;
							num2 = 6;
							continue;
						}
						}
						break;
					case 4:
						goto IL_009F;
					case 5:
					{
						sprℭ sprℭ2;
						if (this.ᜂ.TryGetValue(A_0, out sprℭ2))
						{
							num2 = 7;
							continue;
						}
						return num;
					}
					case 6:
						return num;
					case 7:
					{
						int num3 = 0;
						int count = this.ᜁ.Count;
						num2 = 0;
						continue;
					}
					case 8:
					{
						sprℭ sprℭ;
						sprℭ sprℭ2;
						if (sprℭ == sprℭ2)
						{
							num2 = 3;
							continue;
						}
						int num3;
						num3++;
						num2 = 4;
						continue;
					}
					}
					break;
					IL_009F:
					num2 = 1;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060027AC RID: 10156 RVA: 0x0027C9DC File Offset: 0x0027B9DC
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
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						string text;
						if (A_0.IsMatch(text))
						{
							num3 = 4;
							continue;
						}
						if (true)
						{
						}
						num2++;
						num3 = 6;
						continue;
					}
					case 1:
						goto IL_00B2;
					case 2:
						return num;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006F;
						default:
						{
							if (false)
							{
							}
							if (num2 >= count)
							{
								num3 = 5;
								continue;
							}
							sprℭ sprℭ = this.ᜁ[num2];
							string text = sprℭ.ᜇ();
							num3 = 0;
							continue;
						}
						}
						break;
					case 4:
						goto IL_006F;
					case 5:
						return num;
					case 6:
						goto IL_00B2;
					}
					break;
					IL_006F:
					num = num2;
					num3 = 2;
					continue;
					IL_00B2:
					num3 = 3;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060027AD RID: 10157 RVA: 0x0027CAD8 File Offset: 0x0027BAD8
	private void ᜂ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			long position;
			for (;;)
			{
				IL_0043:
				position = A_0.Position;
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0061;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_0061;
						case 1:
							goto IL_008B;
						case 2:
						{
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							sprℭ sprℭ = this.ᜁ[num];
							sprℭ.ᜇ(A_0);
							num++;
							num2 = 3;
							continue;
						}
						case 3:
							goto IL_0075;
						}
						goto IL_0043;
					}
					IL_0075:
					num2 = 2;
					continue;
					IL_0061:
					if (true)
					{
					}
					goto IL_0075;
				}
			}
			IL_008B:
			this.ᜀ(A_0, position);
			return;
		}
		}
	}

	// Token: 0x060027AE RID: 10158 RVA: 0x0027CBA0 File Offset: 0x0027BBA0
	private void ᜀ(Stream A_0, long A_1)
	{
		int num = 6;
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
			break;
		}
		throw new ArgumentNullException(ClipboardData.b("Ὣ\u1a6dɯ\u1771ᕳ᭵", num));
	}

	// Token: 0x060027AF RID: 10159 RVA: 0x0027CC84 File Offset: 0x0027BC84
	private void ᜁ(Stream A_0)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (spr\u1FDD.ᜅ(A_0) != 33639248)
				{
					num2 = 3;
					continue;
				}
				sprℭ sprℭ = new sprℭ(this);
				sprℭ.ᜆ(A_0);
				this.ᜁ.Add(sprℭ);
				num2 = 1;
				continue;
			}
			case 1:
				goto IL_0068;
			case 3:
				return;
			case 4:
				goto IL_0066;
			}
			IL_002D:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002D;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				break;
			}
			IL_0068:
			num2 = 0;
		}
		IL_0066:
		throw new ArgumentNullException(ClipboardData.b("ɰݲݴቶᡸᙺ", num));
	}

	// Token: 0x060027B0 RID: 10160 RVA: 0x0027CD54 File Offset: 0x0027BD54
	private void ᜀ(Stream A_0)
	{
		int num = 2;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_00A8;
			case 2:
				goto IL_004C;
			case 4:
				if (A_0.CanSeek)
				{
					num2 = 9;
					continue;
				}
				goto IL_0069;
			case 5:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 0;
					continue;
				}
				sprℭ sprℭ = this.ᜁ[num3];
				sprℭ.ᜀ(A_0, this.ᜄ);
				this.ᜂ.Add(sprℭ.ᜇ(), sprℭ);
				num3++;
				num2 = 1;
				continue;
			}
			case 6:
				goto IL_00A8;
			case 7:
			{
				if (!A_0.CanRead)
				{
					num2 = 8;
					continue;
				}
				int num3 = 0;
				int count = this.ᜁ.Count;
				num2 = 6;
				continue;
			}
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0153;
				}
				break;
			case 9:
				num2 = 7;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 4;
			continue;
			IL_00A8:
			if (true)
			{
			}
			num2 = 5;
		}
		IL_004C:
		throw new ArgumentNullException();
		IL_0069:
		throw new ArgumentOutOfRangeException(ClipboardData.b("᭧ṩṫ୭ᅯά", num), ClipboardData.b("㽧ཀྵ䱫mᕯ\u1771\u1073噵୷ό\u197bᕽ\ue17f\ue081\ue883\ue385ꢇ\ueb89\ue28b\uea8d낏\ue091\uf193\uf795ﲗﮙﺛ\uf29d얟芡힣튥\udaa7쾩춫쎭邯욱\udbb3隵좷\udbb9캻춽ꖿ\ue2c1귃닅귇Ꟊ뿋\ue0cd", num));
		IL_0153:
		if (false)
		{
		}
		goto IL_0069;
	}

	// Token: 0x060027B1 RID: 10161 RVA: 0x0027CEC0 File Offset: 0x0027BEC0
	public spr\u1FDD ᜀ()
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			spr\u1FDD spr_u1FDD;
			for (;;)
			{
				IL_004B:
				spr_u1FDD = (spr\u1FDD)base.MemberwiseClone();
				spr_u1FDD.ᜁ = new List<sprℭ>();
				spr_u1FDD.ᜂ = new Dictionary<string, sprℭ>();
				int num = 0;
				int count = this.ᜁ.Count;
				int num2 = 2;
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
						switch (num2)
						{
						case 0:
							goto IL_0090;
						case 1:
						{
							if (num >= count)
							{
								num2 = 3;
								continue;
							}
							sprℭ sprℭ = this.ᜁ[num];
							sprℭ = sprℭ.ᜍ();
							spr_u1FDD.ᜀ(sprℭ);
							num++;
							num2 = 0;
							continue;
						}
						case 2:
							goto IL_008E;
						case 3:
							return spr_u1FDD;
						}
						goto IL_004B;
					}
					IL_0090:
					num2 = 1;
					continue;
					IL_008E:
					goto IL_0090;
				}
			}
			return spr_u1FDD;
		}
		}
	}

	// Token: 0x060027B2 RID: 10162 RVA: 0x0027CFAC File Offset: 0x0027BFAC
	public void ᜃ()
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0041;
			case 1:
				goto IL_0041;
			case 2:
			{
				int num2 = 0;
				int count = this.ᜁ.Count;
				num = 1;
				continue;
			}
			case 3:
				return;
			case 4:
			{
				if (true)
				{
				}
				int num2;
				int count;
				if (num2 >= count)
				{
					num = 6;
					continue;
				}
				sprℭ sprℭ = this.ᜁ[num2];
				sprℭ.ᜅ();
				num2++;
				num = 0;
				continue;
			}
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					GC.SuppressFinalize(this);
					break;
				}
				num = 3;
				continue;
			}
			if (this.ᜁ != null)
			{
				num = 2;
				continue;
			}
			break;
			IL_0041:
			num = 4;
		}
	}

	// Token: 0x060027B3 RID: 10163 RVA: 0x0027D090 File Offset: 0x0027C090
	protected virtual void ᜅ()
	{
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					IL_0030:
					this.ᜃ();
					num = 3;
					continue;
				case 2:
					goto IL_0066;
				case 3:
					goto IL_0042;
				}
				if (this.ᜁ != null)
				{
					num = 1;
					continue;
				}
				IL_0042:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
			IL_0066:;
		}
		finally
		{
			base.Finalize();
		}
		if (true)
		{
		}
	}

	// Token: 0x060027B4 RID: 10164 RVA: 0x0027D130 File Offset: 0x0027C130
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1FDD()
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
		spr\u1FDD.ᜀ = new byte[4];
	}

	// Token: 0x040022DA RID: 8922
	private static byte[] ᜀ;

	// Token: 0x040022DB RID: 8923
	private List<sprℭ> ᜁ = new List<sprℭ>();

	// Token: 0x040022DC RID: 8924
	private Dictionary<string, sprℭ> ᜂ = new Dictionary<string, sprℭ>();

	// Token: 0x040022DD RID: 8925
	private sprᰣ ᜃ;

	// Token: 0x040022DE RID: 8926
	private bool ᜄ = true;

	// Token: 0x040022DF RID: 8927
	private Spire.Compression.CompressionLevel ᜅ = Spire.Compression.CompressionLevel.Best;

	// Token: 0x040022E0 RID: 8928
	private bool ᜆ;

	// Token: 0x040022E1 RID: 8929
	public spr\u1FDD.ᜀ ᜇ;

	// Token: 0x020002D8 RID: 728
	// (Invoke) Token: 0x060027B6 RID: 10166
	public delegate Stream ᜀ(Stream A_0);
}
