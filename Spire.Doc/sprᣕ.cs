using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;

// Token: 0x020002DF RID: 735
internal class sprᣕ : spr\u2562
{
	// Token: 0x0600287A RID: 10362 RVA: 0x002855F8 File Offset: 0x002845F8
	internal override int ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0052:
			num = 0;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0038:
			switch (num)
			{
			case 0:
				this.ᜆ = 20;
				num = 2;
				continue;
			case 1:
				goto IL_002E;
			case 2:
				goto IL_006C;
			}
			goto IL_004A;
		}
		IL_002E:
		if (true)
		{
		}
		IL_004A:
		if (this.ᜆ == 0)
		{
			goto IL_0052;
		}
		IL_006C:
		return this.ᜆ;
		IL_0020:
		if (false)
		{
		}
		num = 1;
		goto IL_0038;
	}

	// Token: 0x0600287B RID: 10363 RVA: 0x0028567C File Offset: 0x0028467C
	internal sprᣕ(spr\u2578 A_0)
	{
		byte[] array = new byte[A_0.Length];
		A_0.Read(array, 0, array.Length);
		this.ᜁ(array, 0);
	}

	// Token: 0x0600287C RID: 10364 RVA: 0x002856BC File Offset: 0x002846BC
	internal sprᣕ(OleLinkType A_0, string A_1)
	{
		this.\u1718 = A_0;
		this.ᜇ = 33554433;
		this.ᜊ = 0;
		this.ᜋ = 0;
		if (A_0 == OleLinkType.Embed)
		{
			this.ᜈ = 8;
			return;
		}
		this.ᜈ = 1;
		this.\u1719 = A_1;
		this.ᜉ = 3;
	}

	// Token: 0x0600287D RID: 10365 RVA: 0x0028571C File Offset: 0x0028471C
	internal override void ᜁ(byte[] A_0, int A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜆ = A_0.Length;
				this.ᜇ = spr\u2562.ᜃ(A_0, ref A_1);
				int num2 = 12;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (this.ᜑ == -1)
						{
							num2 = 10;
							continue;
						}
						byte[] array = spr\u2562.ᜀ(A_0, 16, ref A_1);
						this.\u1712 = new sprᣕ.ᜀ();
						this.\u1712.ᜁ(array, 0);
						this.\u1713 = spr\u2562.ᜃ(A_0, ref A_1);
						this.\u1714 = spr\u2562.ᜃ(A_0, ref A_1);
						this.\u1715 = spr\u2562.ᜃ(A_0, ref A_1);
						this.\u1716 = spr\u2562.ᜃ(A_0, ref A_1);
						this.\u1717 = spr\u2562.ᜃ(A_0, ref A_1);
						num2 = 15;
						continue;
					}
					case 1:
						if (this.ᜈ != 8)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						if (this.ᜍ != 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_02B3;
					case 3:
						goto IL_00AA;
					case 4:
						this.ᜋ = spr\u2562.ᜃ(A_0, ref A_1);
						num2 = 14;
						continue;
					case 5:
					{
						byte[] array2 = spr\u2562.ᜀ(A_0, this.ᜋ, ref A_1);
						this.ᜌ = new sprᣕ.ᜁ(this.\u1719);
						this.ᜌ.ᜁ(array2, 0);
						num2 = 16;
						continue;
					}
					case 6:
						num2 = 1;
						continue;
					case 7:
						if (this.ᜊ != 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 13;
						continue;
					case 8:
						goto IL_01A8;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0372;
						default:
						{
							if (false)
							{
							}
							byte[] array3 = spr\u2562.ᜀ(A_0, this.ᜍ, ref A_1);
							this.ᜎ = new sprᣕ.ᜁ(this.\u1719);
							this.ᜎ.ᜁ(array3, 0);
							num2 = 11;
							continue;
						}
						}
						break;
					case 10:
						goto IL_0320;
					case 11:
						goto IL_02B3;
					case 12:
						if (this.ᜇ != 33554433)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						this.ᜈ = spr\u2562.ᜃ(A_0, ref A_1);
						this.ᜉ = spr\u2562.ᜃ(A_0, ref A_1);
						this.ᜊ = spr\u2562.ᜃ(A_0, ref A_1);
						num2 = 7;
						continue;
					case 13:
						if (this.ᜈ != 0)
						{
							goto IL_0372;
						}
						return;
					case 14:
						if (this.ᜋ != 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_01AA;
					case 15:
						goto IL_0271;
					case 16:
						goto IL_01AA;
					}
					break;
					IL_01AA:
					this.ᜍ = spr\u2562.ᜃ(A_0, ref A_1);
					num2 = 2;
					continue;
					IL_02B3:
					this.ᜏ = spr\u2562.ᜃ(A_0, ref A_1);
					byte[] array4 = spr\u2562.ᜀ(A_0, this.ᜏ, ref A_1);
					this.ᜐ = new sprᣕ.ᜁ(this.\u1719);
					this.ᜐ.ᜁ(array4, 0);
					this.ᜑ = spr\u2562.ᜃ(A_0, ref A_1);
					num2 = 0;
					continue;
					IL_0372:
					num2 = 6;
				}
			}
			IL_00AA:
			throw new InvalidDataException(ClipboardData.b("㝷㙹㥻幽\uf37f\uf681\uf683\ue385\ue987\ue789겋\ue78dﺏ늑望秊\uec97몙\uea9bﾝ첟쮡삣", num));
			IL_01A8:
			throw new InvalidDataException(ClipboardData.b("㝷㙹㥻幽\uf37f\uf681\uf683\ue385\ue987\ue789겋\ue78dﺏ늑望秊\uec97몙\uea9bﾝ첟쮡삣", num));
			IL_0271:
			return;
			IL_0320:
			throw new InvalidDataException(ClipboardData.b("㝷㙹㥻幽\uf37f\uf681\uf683\ue385\ue987\ue789겋\ue78dﺏ늑望秊\uec97몙\uea9bﾝ첟쮡삣", num));
		}
	}

	// Token: 0x0600287E RID: 10366 RVA: 0x00285AAC File Offset: 0x00284AAC
	internal override int ᜀ(byte[] A_0, int A_1)
	{
		for (;;)
		{
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜇ);
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜈ);
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜉ);
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜊ);
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜎ.ᜀ(A_0, A_1);
					A_1 += this.ᜎ.ᜀ();
					num = 2;
					continue;
				case 1:
					if (this.ᜋ != 0)
					{
						if (true)
						{
						}
						num = 5;
						continue;
					}
					goto IL_007D;
				case 2:
					goto IL_010E;
				case 3:
					goto IL_007B;
				case 4:
					if (this.ᜍ != 0)
					{
						num = 0;
						continue;
					}
					goto IL_014C;
				case 5:
					this.ᜌ.ᜀ(A_0, A_1);
					A_1 += this.ᜌ.ᜀ();
					num = 7;
					continue;
				case 6:
					if (this.ᜈ == 0)
					{
						num = 3;
						continue;
					}
					spr\u2562.ᜀ(A_0, ref A_1, this.ᜋ);
					num = 1;
					continue;
				case 7:
					goto IL_007D;
				}
				break;
				IL_007D:
				spr\u2562.ᜀ(A_0, ref A_1, this.ᜍ);
				num = 4;
			}
		}
		IL_007B:
		IL_00E2:
		return A_0.Length;
		IL_010E:
		IL_014C:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_00E2;
		default:
			if (false)
			{
			}
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜏ);
			this.ᜐ.ᜀ(A_0, A_1);
			A_1 += this.ᜐ.ᜀ();
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜑ);
			this.\u1712.ᜀ(A_0, A_1);
			A_1 += this.\u1712.ᜀ();
			spr\u2562.ᜀ(A_0, ref A_1, this.\u1713);
			spr\u2562.ᜀ(A_0, ref A_1, this.\u1714);
			spr\u2562.ᜀ(A_0, ref A_1, this.\u1715);
			spr\u2562.ᜀ(A_0, ref A_1, this.\u1716);
			spr\u2562.ᜀ(A_0, ref A_1, this.\u1717);
			return A_0.Length;
		}
	}

	// Token: 0x0600287F RID: 10367 RVA: 0x00285CC0 File Offset: 0x00284CC0
	internal void ᜀ(spr\u2578 A_0)
	{
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				IL_0030:
				int num = 0;
				byte[] array = new byte[20];
				spr\u2562.ᜀ(array, ref num, this.ᜇ);
				spr\u2562.ᜀ(array, ref num, this.ᜈ);
				spr\u2562.ᜀ(array, ref num, this.ᜉ);
				spr\u2562.ᜀ(array, ref num, this.ᜊ);
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							spr\u2562.ᜀ(array, ref num, this.ᜋ);
							A_0.Write(array, 0, array.Length);
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 1:
							if (this.\u1718 == OleLinkType.Embed)
							{
								num2 = 0;
								continue;
							}
							return;
						case 2:
							return;
						}
						goto IL_0030;
					}
				}
			}
		}
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x00285D94 File Offset: 0x00284D94
	internal void ᜀ(sprᤘ A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00AF:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_003F;
			}
			break;
		}
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				if (true)
				{
				}
				int num2 = 4;
				this.ᜀ(A_0, num2);
				string[] array = this.\u1719.Split(new char[] { '\\' });
				string text = array[array.Length - 1];
				this.ᜎ = new sprᣕ.ᜁ(text);
				this.ᜎ.ᜀ(A_0, false);
				this.ᜐ = new sprᣕ.ᜁ(this.\u1719);
				this.ᜐ.ᜀ(A_0, true);
				this.ᜀ(A_0, 16);
				this.ᜀ(A_0, num2);
				this.ᜀ(A_0, num2);
				this.ᜀ(A_0, num2);
				this.ᜀ(A_0, num2);
				this.ᜀ(A_0, num2);
				num = 0;
				continue;
			}
			case 2:
				goto IL_00A3;
			}
			goto IL_003F;
		}
		IL_00A3:
		if (this.\u1718 == OleLinkType.Link)
		{
			goto IL_00AF;
		}
		return;
		IL_003F:
		int num3 = 0;
		byte[] array2 = new byte[20];
		spr\u2562.ᜀ(array2, ref num3, this.ᜇ);
		spr\u2562.ᜀ(array2, ref num3, this.ᜈ);
		spr\u2562.ᜀ(array2, ref num3, this.ᜉ);
		spr\u2562.ᜀ(array2, ref num3, this.ᜊ);
		spr\u2562.ᜀ(array2, ref num3, this.ᜋ);
		A_0.Write(array2, 0, array2.Length);
		num = 2;
		goto IL_002C;
	}

	// Token: 0x06002881 RID: 10369 RVA: 0x00285F18 File Offset: 0x00284F18
	private void ᜀ(sprᤘ A_0, int A_1)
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
		byte[] array = new byte[A_1];
		A_0.Write(array, 0, A_1);
	}

	// Token: 0x06002882 RID: 10370 RVA: 0x00285F64 File Offset: 0x00284F64
	private void ᜀ(sprᤘ A_0, string A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0047:
				byte[] array = new byte[4];
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				int num = 0;
				byte[] bytes = asciiencoding.GetBytes(A_1);
				spr\u2562.ᜀ(array, ref num, bytes.Length);
				A_0.Write(array, 0, array.Length);
				for (;;)
				{
					IL_0074:
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0074;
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
								if (bytes.Length > 0)
								{
									num2 = 2;
									continue;
								}
								return;
							case 1:
								return;
							case 2:
								A_0.Write(bytes, 0, bytes.Length);
								num2 = 1;
								continue;
							}
							goto IL_0047;
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x0400233C RID: 9020
	private new const int ᜀ = 33554433;

	// Token: 0x0400233D RID: 9021
	private new const int ᜁ = 0;

	// Token: 0x0400233E RID: 9022
	private new const int ᜂ = 20;

	// Token: 0x0400233F RID: 9023
	private new const int ᜃ = -1;

	// Token: 0x04002340 RID: 9024
	private new const int ᜄ = 8;

	// Token: 0x04002341 RID: 9025
	private const int ᜅ = 1;

	// Token: 0x04002342 RID: 9026
	private int ᜆ;

	// Token: 0x04002343 RID: 9027
	private int ᜇ;

	// Token: 0x04002344 RID: 9028
	private int ᜈ;

	// Token: 0x04002345 RID: 9029
	private int ᜉ;

	// Token: 0x04002346 RID: 9030
	private int ᜊ;

	// Token: 0x04002347 RID: 9031
	private int ᜋ;

	// Token: 0x04002348 RID: 9032
	private sprᣕ.ᜁ ᜌ;

	// Token: 0x04002349 RID: 9033
	private int ᜍ;

	// Token: 0x0400234A RID: 9034
	private sprᣕ.ᜁ ᜎ;

	// Token: 0x0400234B RID: 9035
	private int ᜏ;

	// Token: 0x0400234C RID: 9036
	private sprᣕ.ᜁ ᜐ;

	// Token: 0x0400234D RID: 9037
	private int ᜑ;

	// Token: 0x0400234E RID: 9038
	private sprᣕ.ᜀ \u1712;

	// Token: 0x0400234F RID: 9039
	private int \u1713;

	// Token: 0x04002350 RID: 9040
	private int \u1714;

	// Token: 0x04002351 RID: 9041
	private int \u1715;

	// Token: 0x04002352 RID: 9042
	private int \u1716;

	// Token: 0x04002353 RID: 9043
	private int \u1717;

	// Token: 0x04002354 RID: 9044
	private OleLinkType \u1718;

	// Token: 0x04002355 RID: 9045
	private string \u1719 = string.Empty;

	// Token: 0x020002E0 RID: 736
	private new class ᜁ : spr\u2562
	{
		// Token: 0x06002883 RID: 10371 RVA: 0x00286024 File Offset: 0x00285024
		internal override int ᜀ()
		{
			while (this.ᜄ != null)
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
					return this.ᜄ.Length + 16;
				}
			}
			return 0;
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x00286078 File Offset: 0x00285078
		internal ᜁ(string A_0)
		{
			this.ᜅ = A_0;
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x00286094 File Offset: 0x00285094
		internal override void ᜁ(byte[] A_0, int A_1)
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
			this.ᜃ = new sprᣕ.ᜀ();
			this.ᜃ.ᜁ(A_0, A_1);
			A_1 += this.ᜃ.ᜀ();
			int num = A_0.Length - this.ᜃ.ᜀ();
			this.ᜄ = spr\u2562.ᜀ(A_0, num, ref A_1);
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x00286118 File Offset: 0x00285118
		internal override int ᜀ(byte[] A_0, int A_1)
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
			this.ᜃ.ᜀ(A_0, A_1);
			A_1 += this.ᜃ.ᜀ();
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜄ);
			return 0;
		}

		// Token: 0x06002887 RID: 10375
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		public static extern int GetShortPathName([MarshalAs(UnmanagedType.LPTStr)] string A_0, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder A_1, int A_2);

		// Token: 0x06002888 RID: 10376 RVA: 0x00286180 File Offset: 0x00285180
		internal void ᜀ(sprᤘ A_0, bool A_1)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				ASCIIEncoding asciiencoding;
				UnicodeEncoding unicodeEncoding;
				string text;
				string text2;
				for (;;)
				{
					IL_0027:
					this.ᜃ = new sprᣕ.ᜀ();
					array = new byte[16];
					this.ᜃ.ᜀ(array, 0);
					asciiencoding = new ASCIIEncoding();
					unicodeEncoding = new UnicodeEncoding();
					text = string.Empty;
					text2 = string.Empty;
					for (;;)
					{
						IL_0061:
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								StringBuilder stringBuilder = new StringBuilder(255);
								sprᣕ.ᜁ.GetShortPathName(this.ᜅ, stringBuilder, stringBuilder.Capacity);
								string text3 = stringBuilder.ToString();
								text = text3;
								text2 = text3;
								if (true)
								{
								}
								num = 2;
								continue;
							}
							case 1:
								goto IL_00B2;
							case 2:
								goto IL_00F9;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0061;
								default:
									if (false)
									{
									}
									if (A_1)
									{
										num = 0;
										continue;
									}
									text = this.ᜅ;
									text2 = this.ᜅ;
									num = 1;
									continue;
								}
								break;
							}
							goto IL_0027;
						}
					}
				}
				IL_00B2:
				IL_00F9:
				byte[] bytes = asciiencoding.GetBytes(text);
				byte[] bytes2 = BitConverter.GetBytes(-559022081);
				byte[] bytes3 = unicodeEncoding.GetBytes(text2);
				int num2 = array.Length + bytes.Length + bytes2.Length + bytes3.Length;
				int num3 = 4;
				A_0.Write(BitConverter.GetBytes(num2), 0, num3);
				A_0.Write(array, 0, array.Length);
				A_0.Write(bytes, 0, bytes.Length);
				A_0.Write(bytes2, 0, bytes2.Length);
				A_0.Write(bytes3, 0, bytes3.Length);
				return;
			}
			}
		}

		// Token: 0x04002356 RID: 9046
		private new const int ᜀ = 0;

		// Token: 0x04002357 RID: 9047
		private new const int ᜁ = -559022081;

		// Token: 0x04002358 RID: 9048
		private new const int ᜂ = 4;

		// Token: 0x04002359 RID: 9049
		internal new sprᣕ.ᜀ ᜃ;

		// Token: 0x0400235A RID: 9050
		internal new byte[] ᜄ;

		// Token: 0x0400235B RID: 9051
		internal string ᜅ;
	}

	// Token: 0x020002E1 RID: 737
	private new class ᜀ : spr\u2562
	{
		// Token: 0x06002889 RID: 10377 RVA: 0x0028630C File Offset: 0x0028530C
		internal override int ᜀ()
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
			return 16;
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x0028634C File Offset: 0x0028534C
		internal ᜀ()
		{
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x00286360 File Offset: 0x00285360
		internal override void ᜁ(byte[] A_0, int A_1)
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
			this.ᜁ = spr\u2562.ᜃ(A_0, ref A_1);
			this.ᜂ = spr\u2562.ᜄ(A_0, ref A_1);
			this.ᜃ = spr\u2562.ᜄ(A_0, ref A_1);
			this.ᜄ = spr\u2562.ᜂ(A_0, ref A_1);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x002863D4 File Offset: 0x002853D4
		internal override int ᜀ(byte[] A_0, int A_1)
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
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜁ);
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜂ);
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜃ);
			spr\u2562.ᜀ(A_0, ref A_1, this.ᜄ);
			return 16;
		}

		// Token: 0x0400235C RID: 9052
		internal new const int ᜀ = 16;

		// Token: 0x0400235D RID: 9053
		internal new int ᜁ;

		// Token: 0x0400235E RID: 9054
		internal new short ᜂ;

		// Token: 0x0400235F RID: 9055
		internal new short ᜃ;

		// Token: 0x04002360 RID: 9056
		internal new long ᜄ;
	}
}
