using System;
using System.Collections;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000C44 RID: 3140
internal class spr\u1B6F
{
	// Token: 0x0600615F RID: 24927 RVA: 0x004D96F4 File Offset: 0x004D86F4
	internal spr\u1B6F(sprἂ A_0, int A_1)
	{
		this.ᜅ = ListType.BulletList;
		this.ᜆ = A_0;
		this.ᜄ = A_1;
		this.ᜃ = null;
	}

	// Token: 0x06006160 RID: 24928 RVA: 0x004D9730 File Offset: 0x004D8730
	internal spr\u1B6F(sprἂ A_0, ArrayList A_1)
	{
		this.ᜅ = ListType.NumberedList;
		this.ᜆ = A_0;
		this.ᜃ = A_1;
		this.ᜄ = -1;
	}

	// Token: 0x06006161 RID: 24929 RVA: 0x004D976C File Offset: 0x004D876C
	internal bool ᜁ(spr\u1B6F A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					return flag;
				case 1:
					if (!flag)
					{
						num = 5;
						continue;
					}
					return flag;
				case 2:
					goto IL_0108;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0108;
					default:
					{
						if (false)
						{
						}
						int num2;
						flag = this.ᜀ(A_0, num2);
						num = 9;
						continue;
					}
					}
					break;
				case 4:
					if (!flag)
					{
						num = 8;
						continue;
					}
					goto IL_0078;
				case 5:
				{
					int num2 = -1;
					flag = this.ᜂ(A_0, ref num2);
					num = 4;
					continue;
				}
				case 6:
				{
					int num2;
					flag = this.ᜀ(A_0, ref num2);
					num = 2;
					continue;
				}
				case 7:
					if (!flag)
					{
						num = 6;
						continue;
					}
					goto IL_0108;
				case 8:
				{
					int num2;
					flag = this.ᜁ(A_0, ref num2);
					num = 11;
					continue;
				}
				case 9:
					return flag;
				case 10:
					if (this.ᜅ == A_0.ᜅ)
					{
						num = 12;
						continue;
					}
					return flag;
				case 11:
					goto IL_0078;
				case 12:
					flag = this.ᜀ(A_0);
					num = 1;
					continue;
				}
				break;
				IL_0078:
				if (true)
				{
				}
				num = 7;
				continue;
				IL_0108:
				num = 0;
			}
		}
		return flag;
	}

	// Token: 0x06006162 RID: 24930 RVA: 0x004D98D4 File Offset: 0x004D88D4
	internal bool ᜂ(spr\u1B6F A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				IL_003F:
				flag = this.ᜅ == A_0.ᜅ;
				int num = 2;
				for (;;)
				{
					bool flag2;
					switch (num)
					{
					case 0:
						return flag;
					case 1:
						num = 7;
						continue;
					case 2:
						if (flag)
						{
							num = 1;
							continue;
						}
						return flag;
					case 3:
						flag = this.ᜀ().ᜆ().X - A_0.ᜀ().ᜆ().X > this.ᜀ().ᜍ();
						num = 0;
						continue;
					case 4:
						if (true)
						{
						}
						flag2 = false;
						goto IL_00C5;
					case 5:
					{
						int num2;
						if (this.ᜁ(A_0, ref num2))
						{
							num = 8;
							continue;
						}
						num = 4;
						continue;
					}
					case 6:
					{
						int num2;
						flag2 = this.ᜀ(A_0, num2);
						goto IL_00C5;
					}
					case 7:
					{
						if (this.ᜅ == ListType.BulletList)
						{
							num = 3;
							continue;
						}
						int num2 = -1;
						num = 5;
						continue;
					}
					case 8:
						num = 6;
						continue;
					case 9:
						return flag;
					}
					break;
					IL_00C5:
					flag = flag2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						if (false)
						{
						}
						num = 9;
						break;
					}
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06006163 RID: 24931 RVA: 0x004D9A38 File Offset: 0x004D8A38
	private bool ᜀ(spr\u1B6F A_0)
	{
		if (this.ᜅ == ListType.BulletList)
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
				return this.ᜆ.ᜋ().Length == A_0.ᜆ.ᜋ().Length;
			}
		}
		return false;
	}

	// Token: 0x06006164 RID: 24932 RVA: 0x004D9AA4 File Offset: 0x004D8AA4
	private bool ᜂ(spr\u1B6F A_0, ref int A_1)
	{
		bool flag;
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
				flag = false;
				break;
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					if (this.ᜃ.Count == A_0.ᜃ.Count)
					{
						num = 2;
						continue;
					}
					return flag;
				case 2:
					A_1 = this.ᜃ.Count - 1;
					flag = (int)this.ᜃ[A_1] - 1 == (int)A_0.ᜃ[A_1];
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06006165 RID: 24933 RVA: 0x004D9B68 File Offset: 0x004D8B68
	private bool ᜁ(spr\u1B6F A_0, ref int A_1)
	{
		bool flag;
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
				flag = false;
				break;
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					A_1 = A_0.ᜃ.Count;
					flag = (int)this.ᜃ[A_1] == 1;
					num = 1;
					continue;
				case 1:
					return flag;
				case 2:
					if (A_0.ᜃ.Count < this.ᜃ.Count)
					{
						num = 0;
						continue;
					}
					return flag;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06006166 RID: 24934 RVA: 0x004D9C14 File Offset: 0x004D8C14
	private bool ᜀ(spr\u1B6F A_0, ref int A_1)
	{
		bool flag;
		for (;;)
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
				flag = false;
				A_1 = -1;
				break;
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.ᜃ.Count > this.ᜃ.Count)
					{
						num = 2;
						continue;
					}
					return flag;
				case 1:
					return flag;
				case 2:
					A_1 = this.ᜃ.Count - 1;
					flag = (int)this.ᜃ[A_1] - 1 == (int)A_0.ᜃ[A_1];
					num = 1;
					continue;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x06006167 RID: 24935 RVA: 0x004D9CD8 File Offset: 0x004D8CD8
	private bool ᜀ(spr\u1B6F A_0, int A_1)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if ((int)this.ᜃ[num] != (int)A_0.ᜃ[num])
					{
						num2 = 1;
						continue;
					}
					num++;
					num2 = 2;
					continue;
				case 1:
					flag = false;
					num2 = 5;
					continue;
				case 2:
					goto IL_00B3;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_00B3;
					}
					break;
				case 4:
					return flag;
				case 5:
					return flag;
				case 6:
					if (num >= A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_007A;
				}
				break;
				IL_007A:
				num2 = 0;
				continue;
				IL_00B3:
				num2 = 6;
			}
		}
		return flag;
	}

	// Token: 0x06006168 RID: 24936 RVA: 0x004D9DB8 File Offset: 0x004D8DB8
	internal static bool ᜀ(string A_0)
	{
		int num = 12;
		for (;;)
		{
			Regex regex = new Regex(PdfNamedAction.b("톉벋ꎍꦏ\uf391릓\uec95\ud997랙욛쎝", num));
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (!regex.IsMatch(A_0))
					{
						num2 = 3;
						continue;
					}
					return false;
				case 2:
					goto IL_00A5;
				case 3:
					num2 = 6;
					continue;
				case 4:
					goto IL_006E;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (!(A_0 == PdfNamedAction.b("\ua789蚋", num)))
						{
							num2 = 0;
							continue;
						}
						return true;
					}
					break;
				case 6:
					if (A_0.Length == 2)
					{
						num2 = 2;
						continue;
					}
					return false;
				case 7:
					if (!(A_0 == PdfNamedAction.b("\ue589蚋", num)))
					{
						num2 = 4;
						continue;
					}
					return true;
				}
				break;
				IL_006E:
				num2 = 5;
			}
		}
		IL_00A5:
		return A_0[1] == '\n';
	}

	// Token: 0x06006169 RID: 24937 RVA: 0x004D9EE8 File Offset: 0x004D8EE8
	internal static bool ᜀ(string A_0, out ArrayList A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				A_1 = new ArrayList();
				Regex regex = new Regex(PdfNamedAction.b("펇횉ꒋ펍\uec8f즑좓뢕얗\ue699잛슝覟ﾡ", num));
				string[] array = regex.Split(A_0);
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						try
						{
							A_1.Add(int.Parse(array[num2]));
							flag = true;
							goto IL_0072;
						}
						catch (OverflowException)
						{
							flag = false;
						}
						catch (FormatException)
						{
						}
						return flag;
					case 1:
						if (true)
						{
						}
						goto IL_00D0;
					case 2:
						goto IL_00D0;
					case 3:
						if (num2 >= array.Length)
						{
							num3 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0072;
						default:
							if (false)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					case 4:
						return flag;
					case 5:
						if (!(array[num2] == ""))
						{
							num3 = 0;
							continue;
						}
						goto IL_0072;
					}
					break;
					IL_0072:
					num2++;
					num3 = 2;
					continue;
					IL_00D0:
					num3 = 3;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x0600616A RID: 24938 RVA: 0x004DA028 File Offset: 0x004D9028
	internal ListType ᜄ()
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
		return this.ᜅ;
	}

	// Token: 0x0600616B RID: 24939 RVA: 0x004DA06C File Offset: 0x004D906C
	internal sprἂ ᜀ()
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

	// Token: 0x0600616C RID: 24940 RVA: 0x004DA0B0 File Offset: 0x004D90B0
	internal ArrayList ᜂ()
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

	// Token: 0x0600616D RID: 24941 RVA: 0x004DA0F4 File Offset: 0x004D90F4
	internal int ᜁ()
	{
		if (this.ᜅ != ListType.BulletList)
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
			return this.ᜃ.Count - 1;
		}
		return this.ᜄ;
	}

	// Token: 0x0600616E RID: 24942 RVA: 0x004DA150 File Offset: 0x004D9150
	internal void ᜀ(spr\u1924 A_0)
	{
		for (;;)
		{
			IL_0014:
			this.ᜂ = A_0.ᜆ().Left - this.ᜀ().ᜆ().Right;
			for (;;)
			{
				IL_003C:
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (this.ᜂ < 0f)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						this.ᜂ = 0f;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003C;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					goto IL_0014;
				}
			}
		}
	}

	// Token: 0x0600616F RID: 24943 RVA: 0x004DA200 File Offset: 0x004D9200
	internal float ᜃ()
	{
		int num = 13;
		if (this.ᜂ == -1f)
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
			throw new InvalidOperationException(PdfNamedAction.b("\udb8a\uec8c\ue88e\uf490뎒\ue794\uf296滛\uf49a煮\uf19e좠힢첤좦잨讪쮬캮\ud8b0\udfb2킴펶鞸", num));
		}
		return this.ᜂ;
	}

	// Token: 0x040043E4 RID: 17380
	private const string ᜀ = "[\\(]|[\\.]|[\\)]";

	// Token: 0x040043E5 RID: 17381
	private const string ᜁ = "[0-9a-zA-Z]";

	// Token: 0x040043E6 RID: 17382
	private float ᜂ = -1f;

	// Token: 0x040043E7 RID: 17383
	private readonly ArrayList ᜃ;

	// Token: 0x040043E8 RID: 17384
	private readonly int ᜄ;

	// Token: 0x040043E9 RID: 17385
	private readonly ListType ᜅ;

	// Token: 0x040043EA RID: 17386
	private readonly sprἂ ᜆ;
}
