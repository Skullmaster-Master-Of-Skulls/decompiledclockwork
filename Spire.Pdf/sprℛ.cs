using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.FileSystem;

// Token: 0x02000AF3 RID: 2803
internal class sprℛ
{
	// Token: 0x060057B9 RID: 22457 RVA: 0x00460B60 File Offset: 0x0045FB60
	public sprℛ(spr\u1B02 A_0)
	{
		this.ᜆ = A_0;
	}

	// Token: 0x060057BA RID: 22458 RVA: 0x00460B7C File Offset: 0x0045FB7C
	public sprℛ(Guid A_0)
		: this(new spr\u1B02(A_0))
	{
	}

	// Token: 0x060057BB RID: 22459 RVA: 0x00460B98 File Offset: 0x0045FB98
	public sprℛ(string A_0)
	{
		using (Stream stream = File.OpenRead(A_0))
		{
			this.ᜀ(stream);
			this.ᜀ();
		}
	}

	// Token: 0x060057BC RID: 22460 RVA: 0x00460BE4 File Offset: 0x0045FBE4
	public sprℛ(Stream A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x060057BD RID: 22461 RVA: 0x00460C00 File Offset: 0x0045FC00
	public spr\u1B02 ᜃ()
	{
		int num = 2;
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
				switch (num)
				{
				case 0:
					goto IL_006A;
				case 1:
					goto IL_005C;
				}
				if (this.ᜆ == null)
				{
					num = 1;
					continue;
				}
				goto IL_006C;
			}
			IL_005C:
			this.ᜀ();
			num = 0;
		}
		IL_006A:
		IL_006C:
		return this.ᜆ;
	}

	// Token: 0x060057BE RID: 22462 RVA: 0x00460C80 File Offset: 0x0045FC80
	internal spr\u1AA5 ᜄ()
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
		return this.ᜁ;
	}

	// Token: 0x060057BF RID: 22463 RVA: 0x00460CC4 File Offset: 0x0045FCC4
	public static bool ᜁ(Stream A_0)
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
		long position = A_0.Position;
		byte[] array = new byte[4];
		int num = A_0.Read(array, 0, 4);
		A_0.Position = position;
		return sprℛ.ᜀ(array, num);
	}

	// Token: 0x060057C0 RID: 22464 RVA: 0x00460D28 File Offset: 0x0045FD28
	public static bool ᜀ(byte[] A_0, int A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 5;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AA;
				default:
					if (false)
					{
					}
					if (A_0[1] == 207)
					{
						num = 0;
						continue;
					}
					return false;
				}
				break;
			case 3:
				num = 4;
				continue;
			case 4:
				goto IL_00AA;
			case 5:
				if (A_0[2] == 17)
				{
					num = 6;
					continue;
				}
				return false;
			case 6:
				goto IL_0062;
			case 7:
				num = 1;
				continue;
			}
			if (A_1 >= 4)
			{
				num = 3;
				continue;
			}
			return false;
			IL_00AA:
			if (A_0[0] != 208)
			{
				return false;
			}
			if (true)
			{
			}
			num = 7;
		}
		IL_0062:
		return A_0[3] == 224;
	}

	// Token: 0x060057C1 RID: 22465 RVA: 0x00460E0C File Offset: 0x0045FE0C
	private void ᜀ(Stream A_0)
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
		this.ᜂ = A_0;
		this.ᜂ.Position = 0L;
		this.ᜃ = new sprᦆ(new BinaryReader(this.ᜂ, Encoding.Unicode));
		this.ᜁ = new spr\u1AA5(this.ᜂ, this.ᜃ);
		this.ᜁ.ᜂ();
		this.ᜂ();
		this.ᜄ = new spr\u2094(this.ᜀ(this.ᜃ.ᜏ, this.ᜃ.ᜀ(), this.ᜃ.ᜀ(), true));
		this.ᜁ();
	}

	// Token: 0x060057C2 RID: 22466 RVA: 0x00460ED8 File Offset: 0x0045FED8
	private void ᜂ()
	{
		int num = 16;
		for (;;)
		{
			int num2 = Math.Min(10, this.ᜁ.ᜃ());
			uint num3 = 0U;
			int num4 = 5;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					if ((ulong)num3 >= (ulong)((long)num2))
					{
						num4 = 1;
						continue;
					}
					num4 = 2;
					continue;
				case 1:
					goto IL_00C4;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0066;
					default:
						if (false)
						{
						}
						if (this.ᜁ.ᜀ(num3) != 0U)
						{
							num4 = 4;
							continue;
						}
						num3 += 1U;
						if (true)
						{
						}
						num4 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_0066;
				case 4:
					return;
				case 5:
					goto IL_00A8;
				}
				break;
				IL_00A8:
				num4 = 0;
				continue;
				IL_0066:
				goto IL_00A8;
			}
		}
		return;
		IL_00C4:
		throw new InvalidOperationException(PdfNamedAction.b("\uda8d\uf88f\uf791뒓\ue595\uec97\ue899\ue99bﶝ풟힡횣쎥첧誩\udfab\udaad\udfaf삱햳통\uddb7骹\ud8bb톽ꎿ럁꧃ꏅꛇ뻉\ueccb뷍뗏럑맓ꗕ\uf8d7껙돛ﻝ苟蟡쓣藥蟧飩黫鯭胯蛱釳鋵훷", num));
	}

	// Token: 0x060057C3 RID: 22467 RVA: 0x00460FC0 File Offset: 0x0045FFC0
	public void ᜀ(string A_0)
	{
		Stream stream = File.Create(A_0);
		try
		{
			if (true)
			{
			}
			this.ᜂ(stream);
		}
		finally
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0059;
						}
					}
					IL_0059:
					if (false)
					{
					}
					((IDisposable)stream).Dispose();
					num = 2;
					continue;
				case 2:
					goto IL_006D;
				}
				if (stream == null)
				{
					break;
				}
				num = 1;
			}
			IL_006D:;
		}
	}

	// Token: 0x060057C4 RID: 22468 RVA: 0x00461058 File Offset: 0x00460058
	public void ᜂ(Stream A_0)
	{
		for (;;)
		{
			this.ᜂ = A_0;
			this.ᜂ.Position = 512L;
			this.ᜃ = new sprᦆ();
			this.ᜁ = new spr\u1AA5(this.ᜂ, this.ᜃ);
			this.ᜄ = new spr\u2094();
			this.ᜅ = new MemoryStream();
			this.ᜀ = new sprᜤ();
			this.ᜀ(this.ᜆ, null);
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_015F;
				case 1:
					goto IL_00ED;
				case 2:
					if (this.ᜅ.Length <= 0L)
					{
						this.ᜃ.ᜏ = 4294967294U;
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0161;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 3:
				{
					this.ᜀ.ᜀ(0U).ᜏ = this.ᜀ(this.ᜅ, true);
					this.ᜀ.ᜀ(0U).ᜐ = this.ᜅ.Length;
					int num2;
					this.ᜃ.ᜏ = this.ᜀ(this.ᜄ.ᜄ(), true, out num2);
					this.ᜃ.ᜈ = num2;
					num = 0;
					continue;
				}
				}
				break;
			}
		}
		IL_00ED:
		IL_015F:
		IL_0161:
		this.ᜃ.ᜎ = this.ᜀ(this.ᜀ.ᜁ(), true);
		this.ᜁ.ᜁ();
		this.ᜂ.Position = 0L;
		this.ᜃ.ᜀ(new BinaryWriter(this.ᜂ, Encoding.Unicode));
		this.ᜂ.Position = this.ᜂ.Length;
	}

	// Token: 0x060057C5 RID: 22469 RVA: 0x0046122C File Offset: 0x0046022C
	private void ᜀ(spr\u1B02 A_0, spr\u20E0 A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
				{
					if (num3 >= A_0.Count)
					{
						num2 = 11;
						continue;
					}
					string text = (string)A_0.GetKey(num3);
					object byIndex = A_0.GetByIndex(num3);
					num2 = 13;
					continue;
				}
				case 1:
					goto IL_014B;
				case 3:
					A_1.ᜅ = (uint)this.ᜀ.ᜀ();
					num2 = 15;
					continue;
				case 4:
					goto IL_0089;
				case 5:
					goto IL_014B;
				case 6:
					if (num3 < A_0.Count - 1)
					{
						num2 = 14;
						continue;
					}
					goto IL_00F5;
				case 7:
					if (A_0.Count > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_01CD;
				case 8:
				{
					object byIndex;
					if (byIndex is Stream)
					{
						num2 = 16;
						continue;
					}
					goto IL_0137;
				}
				case 9:
					goto IL_0107;
				case 10:
					goto IL_0089;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0185;
					}
					break;
				case 12:
				{
					object byIndex;
					spr\u1B02 spr_u1B = (spr\u1B02)byIndex;
					string text;
					spr\u20E0 spr_u20E = new spr\u20E0(text, false, spr_u1B.ᜀ());
					this.ᜀ.ᜀ(spr_u20E);
					this.ᜀ(spr_u1B, spr_u20E);
					num2 = 4;
					continue;
				}
				case 13:
				{
					object byIndex;
					if (byIndex is spr\u1B02)
					{
						num2 = 12;
						continue;
					}
					num2 = 8;
					continue;
				}
				case 14:
				{
					spr\u20E0 spr_u20E;
					spr_u20E.ᜎ = (uint)this.ᜀ.ᜀ();
					num2 = 18;
					continue;
				}
				case 15:
					goto IL_01CD;
				case 16:
				{
					object byIndex;
					Stream stream = (Stream)byIndex;
					string text;
					spr\u20E0 spr_u20E = new spr\u20E0(text, DirEntryType.Stream, stream.Length);
					this.ᜀ.ᜀ(spr_u20E);
					spr_u20E.ᜏ = this.ᜀ(stream, false);
					if (true)
					{
					}
					num2 = 10;
					continue;
				}
				case 17:
					A_1 = new spr\u20E0(PdfNamedAction.b("\u2d7e\uee80\uec82\uf184Ꞇ첈\ue58a歷ﶎ\ue890", num), true, A_0.ᜀ());
					this.ᜀ.ᜀ(A_1);
					num2 = 9;
					continue;
				case 18:
					goto IL_00F5;
				}
				if (A_1 == null)
				{
					num2 = 17;
					continue;
				}
				goto IL_0107;
				IL_0089:
				num2 = 6;
				continue;
				IL_00F5:
				num3++;
				num2 = 5;
				continue;
				IL_0107:
				num2 = 7;
				continue;
				IL_014B:
				num2 = 0;
				continue;
				IL_01CD:
				num3 = 0;
				num2 = 1;
			}
			IL_0137:
			throw new InvalidOperationException(PdfNamedAction.b("⩾\uef80\ue882\ueb84\ue886ﺈ\ue58a권\ue08e\uf390漣\uf094\uf496\ued98뮚\uf49c\uf19e膠캢삤쪦욨\ud9aa풬辮슰잲\udab4얶\ud8b8\udcba\ud8bc醾", num));
			IL_0185:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060057C6 RID: 22470 RVA: 0x004614FC File Offset: 0x004604FC
	private uint ᜀ(Stream A_0, bool A_1, out int A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u2094 spr_u;
			uint num4;
			for (;;)
			{
				IL_006F:
				if (true)
				{
				}
				A_2 = 0;
				for (;;)
				{
					IL_007A:
					int num = 20;
					for (;;)
					{
						bool flag;
						int num2;
						bool flag2;
						uint num3;
						Stream stream;
						spr\u2094 spr_u2;
						switch (num)
						{
						case 0:
							if (!flag)
							{
								num = 7;
								continue;
							}
							num = 14;
							continue;
						case 1:
							if (!flag)
							{
								num = 21;
								continue;
							}
							num = 13;
							continue;
						case 2:
							return 4294967294U;
						case 3:
							num2 = 64;
							goto IL_0143;
						case 4:
							goto IL_0269;
						case 5:
							flag2 = A_1;
							goto IL_018A;
						case 6:
							if (!flag)
							{
								num = 17;
								continue;
							}
							num = 11;
							continue;
						case 7:
							num = 3;
							continue;
						case 8:
							if (!this.ᜃ.ᜀ(A_0.Length))
							{
								num = 12;
								continue;
							}
							num = 15;
							continue;
						case 9:
							goto IL_0269;
						case 10:
							if ((ulong)num3 >= (ulong)((long)A_2))
							{
								num = 16;
								continue;
							}
							spr_u.ᜁ(num4 + num3);
							num3 += 1U;
							num = 4;
							continue;
						case 11:
							stream = this.ᜂ;
							goto IL_021E;
						case 12:
							num = 5;
							continue;
						case 13:
							spr_u2 = this.ᜁ;
							goto IL_01FD;
						case 14:
							num2 = 512;
							goto IL_0143;
						case 15:
							flag2 = true;
							goto IL_018A;
						case 16:
							goto IL_028C;
						case 17:
							num = 18;
							continue;
						case 18:
							stream = this.ᜅ;
							goto IL_021E;
						case 19:
							spr_u2 = this.ᜄ;
							goto IL_01FD;
						case 20:
							if (A_0.Length == 0L)
							{
								num = 2;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007A;
							default:
								if (false)
								{
								}
								num = 8;
								continue;
							}
							break;
						case 21:
							num = 19;
							continue;
						}
						goto IL_006F;
						IL_0143:
						int num5 = num2;
						Stream stream2;
						num4 = sprᢧ.ᜀ(stream2.Position, flag);
						A_0.Position = 0L;
						spr\u1CC6.ᜀ(A_0, stream2);
						spr\u1CC6.ᜁ(stream2, num5);
						A_2 = spr\u1CC6.ᜁ(A_0.Length, num5);
						num3 = 1U;
						num = 9;
						continue;
						IL_018A:
						flag = flag2;
						num = 1;
						continue;
						IL_01FD:
						spr_u = spr_u2;
						num = 6;
						continue;
						IL_021E:
						stream2 = stream;
						num = 0;
						continue;
						IL_0269:
						num = 10;
					}
				}
			}
			return 4294967294U;
			IL_028C:
			spr_u.ᜁ(4294967294U);
			return num4;
		}
		}
	}

	// Token: 0x060057C7 RID: 22471 RVA: 0x004617A4 File Offset: 0x004607A4
	private uint ᜀ(Stream A_0, bool A_1)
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
		int num;
		return this.ᜀ(A_0, A_1, out num);
	}

	// Token: 0x060057C8 RID: 22472 RVA: 0x004617EC File Offset: 0x004607EC
	private void ᜁ()
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜀ = new sprᜤ();
				BinaryReader binaryReader = new BinaryReader(this.ᜂ, Encoding.Unicode);
				uint num2 = this.ᜃ.ᜎ;
				spr\u1A7F spr_u1A7F = new spr\u1A7F();
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_009B;
					case 1:
						return;
					case 2:
						goto IL_00E3;
					case 3:
					{
						if (num2 == 4294967294U)
						{
							num3 = 1;
							continue;
						}
						this.ᜂ.Position = sprᢧ.ᜀ(num2, true);
						int num4 = 0;
						num3 = 7;
						continue;
					}
					case 4:
						spr_u1A7F.ᜂ(num2);
						num2 = this.ᜁ.ᜀ(num2);
						goto IL_0145;
					case 5:
					{
						int num4;
						if (num4 >= 4)
						{
							num3 = 4;
							continue;
						}
						this.ᜀ.ᜀ(new spr\u20E0(binaryReader));
						num4++;
						num3 = 0;
						continue;
					}
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0145;
						default:
							goto IL_0181;
						}
						break;
					case 7:
						goto IL_009B;
					case 8:
						if (spr_u1A7F.ᜀ(num2))
						{
							num3 = 6;
							continue;
						}
						goto IL_00E3;
					}
					break;
					IL_009B:
					if (true)
					{
					}
					num3 = 5;
					continue;
					IL_00E3:
					num3 = 3;
					continue;
					IL_0145:
					num3 = 8;
				}
			}
			return;
			IL_0181:
			if (false)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("\udf8a\ue58c\uea8e놐\ue092\ue194\ue596\uec98\uf89a\ue99c\uea9e펠욢솤螦\udaa8\udfaa슬\uddae킰풲킴鞶\udfb8튺톼\udabe\ue1c0냂ꃄꋆ\ua4c8룊\uedcc믎뻐\uf3d2럔닖律룚닜귞鏠離闤鏦쟨쯪\uabec껮ꗰ폲雴飶韸迺鳼雾漀瀂┄搆瀈栊愌樎成㴒", num));
		}
	}

	// Token: 0x060057C9 RID: 22473 RVA: 0x00461988 File Offset: 0x00460988
	private MemoryStream ᜀ(uint A_0, int A_1, int A_2, bool A_3)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				A_2 = Math.Min(A_1, A_2);
				memoryStream = new MemoryStream(A_2);
				memoryStream.SetLength((long)A_2);
				int num = 5;
				for (;;)
				{
					long num2;
					int num4;
					int num6;
					Stream stream;
					int num8;
					spr\u2094 spr_u;
					uint num9;
					bool flag;
					bool flag2;
					spr\u2094 spr_u2;
					Stream stream2;
					int num10;
					switch (num)
					{
					case 0:
					{
						long num3;
						if (num2 != num3)
						{
							num = 27;
							continue;
						}
						goto IL_02AD;
					}
					case 1:
						num = 24;
						continue;
					case 2:
					{
						spr\u20E0 spr_u20E = this.ᜀ.ᜀ(0U);
						num = 17;
						continue;
					}
					case 3:
						if (this.ᜃ.ᜀ() != 0)
						{
							num = 23;
							continue;
						}
						goto IL_0105;
					case 4:
						if (num4 != 0)
						{
							num = 8;
							continue;
						}
						return memoryStream;
					case 5:
						if (!A_3)
						{
							num = 29;
							continue;
						}
						num = 11;
						continue;
					case 6:
						num = 32;
						continue;
					case 7:
						num = 26;
						continue;
					case 8:
					{
						int num5 = Math.Min(num6, num4);
						int num7 = stream.Read(memoryStream.GetBuffer(), num8, num5);
						num8 += num5;
						num2 += (long)num5;
						num9 = spr_u.ᜀ(num9);
						num = 16;
						continue;
					}
					case 9:
						if (!flag)
						{
							num = 35;
							continue;
						}
						num = 20;
						continue;
					case 10:
						num = 36;
						continue;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0105;
						default:
							if (false)
							{
							}
							flag2 = true;
							goto IL_038F;
						}
						break;
					case 12:
						if (!flag)
						{
							num = 10;
							continue;
						}
						num = 13;
						continue;
					case 13:
						spr_u2 = this.ᜁ;
						goto IL_0275;
					case 14:
						stream2 = this.ᜂ;
						goto IL_01DF;
					case 15:
						goto IL_01AA;
					case 16:
						goto IL_02D4;
					case 17:
					{
						spr\u20E0 spr_u20E;
						if (spr_u20E.ᜏ != 4294967295U)
						{
							num = 6;
							continue;
						}
						goto IL_01AA;
					}
					case 18:
						goto IL_02D4;
					case 19:
						if (num9 != 4294967294U)
						{
							num = 1;
							continue;
						}
						return memoryStream;
					case 20:
						num10 = 512;
						goto IL_03B0;
					case 21:
						goto IL_02AD;
					case 22:
					{
						spr\u20E0 spr_u20E;
						this.ᜅ = this.ᜀ(spr_u20E.ᜏ, (int)spr_u20E.ᜐ, (int)spr_u20E.ᜐ, true);
						num = 15;
						continue;
					}
					case 23:
						if (true)
						{
						}
						num = 31;
						continue;
					case 24:
					{
						if (num9 == 4294967295U)
						{
							num = 30;
							continue;
						}
						long num3 = sprᢧ.ᜀ(num9, flag);
						num = 0;
						continue;
					}
					case 25:
						if (!flag)
						{
							num = 2;
							continue;
						}
						goto IL_035C;
					case 26:
						stream2 = this.ᜅ;
						goto IL_01DF;
					case 27:
					{
						long num3;
						num2 = (stream.Position = num3);
						num = 21;
						continue;
					}
					case 28:
						flag2 = this.ᜃ.ᜀ((long)A_1);
						goto IL_038F;
					case 29:
						num = 28;
						continue;
					case 30:
						goto IL_0224;
					case 31:
						if (this.ᜅ == null)
						{
							num = 33;
							continue;
						}
						goto IL_035C;
					case 32:
						if (this.ᜅ == null)
						{
							num = 22;
							continue;
						}
						goto IL_01AA;
					case 33:
						goto IL_045F;
					case 34:
						num10 = 64;
						goto IL_03B0;
					case 35:
						num = 34;
						continue;
					case 36:
						spr_u2 = this.ᜄ;
						goto IL_0275;
					case 37:
						if (!flag)
						{
							num = 7;
							continue;
						}
						num = 14;
						continue;
					}
					break;
					IL_01AA:
					num = 3;
					continue;
					IL_01DF:
					stream = stream2;
					num = 9;
					continue;
					IL_0275:
					spr_u = spr_u2;
					num = 37;
					continue;
					IL_02AD:
					num4 = A_2 - num8;
					num = 4;
					continue;
					IL_02D4:
					num = 19;
					continue;
					IL_035C:
					num = 12;
					continue;
					IL_038F:
					flag = flag2;
					num = 25;
					continue;
					IL_03B0:
					num6 = num10;
					num8 = 0;
					num2 = stream.Position;
					num9 = A_0;
					num = 18;
				}
			}
			IL_0105:
			memoryStream.SetLength(0L);
			return memoryStream;
			IL_0224:
			return memoryStream;
			IL_045F:
			goto IL_0105;
		}
		}
	}

	// Token: 0x060057CA RID: 22474 RVA: 0x00461DFC File Offset: 0x00460DFC
	public MemoryStream ᜂ(string A_0)
	{
		int num = 16;
		spr\u20E0 spr_u20E = this.ᜀ.ᜀ(A_0);
		if (spr_u20E != null)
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
				return this.ᜀ(spr_u20E.ᜏ, (int)spr_u20E.ᜐ, 512, false);
			}
		}
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("춍\uf18fﲑ望秊\uec97몙瀞\uf79d캟욡蒣슥솧\ud8a9즫춭쒯\uddb1욳쾵颷\udfb9튻쪽늿믁\ue4c3뷅\uf8c7량\ue2cb", num), A_0));
	}

	// Token: 0x060057CB RID: 22475 RVA: 0x00461E88 File Offset: 0x00460E88
	private void ᜀ()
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
		this.ᜀ(this.ᜀ.ᜀ(0U), null);
	}

	// Token: 0x060057CC RID: 22476 RVA: 0x00461ED8 File Offset: 0x00460ED8
	private void ᜀ(spr\u20E0 A_0, spr\u1B02 A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 18;
			for (;;)
			{
				spr\u20E0 spr_u20E;
				spr\u1B02 spr_u1B;
				spr\u20E0 spr_u20E2;
				spr\u20E0 spr_u20E3;
				DirEntryType ᜉ;
				switch (num2)
				{
				case 0:
					if (spr_u20E != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0213;
				case 1:
					this.ᜀ(spr_u20E, spr_u1B);
					num2 = 15;
					continue;
				case 2:
					this.ᜆ = spr_u1B;
					num2 = 12;
					continue;
				case 3:
					goto IL_009B;
				case 4:
					if (this.ᜆ == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0289;
				case 5:
					goto IL_0199;
				case 6:
					if (spr_u20E2 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_01DD;
				case 7:
					goto IL_01DD;
				case 8:
					if (A_0.ᜉ == DirEntryType.Root)
					{
						num2 = 13;
						continue;
					}
					goto IL_0289;
				case 9:
					goto IL_01D8;
				case 10:
					this.ᜀ(spr_u20E3, A_1);
					num2 = 16;
					continue;
				case 11:
					switch (ᜉ)
					{
					case DirEntryType.Invalid:
						return;
					case DirEntryType.Storage:
					case DirEntryType.Root:
						spr_u1B = new spr\u1B02(A_0.ᜆ);
						num2 = 8;
						continue;
					case DirEntryType.Stream:
						A_1.ᜀ(A_0.ᜍ, this.ᜀ(A_0.ᜏ, (int)A_0.ᜐ, (int)A_0.ᜐ, false));
						num2 = 14;
						continue;
					case DirEntryType.LockBytes:
					case DirEntryType.Property:
						goto IL_00A0;
					default:
						num2 = 20;
						continue;
					}
					break;
				case 12:
					goto IL_0199;
				case 13:
					num2 = 4;
					continue;
				case 14:
					goto IL_0213;
				case 15:
					goto IL_0213;
				case 16:
					goto IL_0194;
				case 17:
					if (spr_u20E3 != null)
					{
						goto IL_0202;
					}
					return;
				case 19:
					this.ᜀ(spr_u20E2, A_1);
					num2 = 7;
					continue;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0202;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				}
				if (A_0.ᜊ)
				{
					num2 = 3;
					continue;
				}
				A_0.ᜊ = true;
				ᜉ = A_0.ᜉ;
				num2 = 11;
				continue;
				IL_0199:
				spr_u20E = this.ᜀ.ᜀ(A_0, A_0.ᜅ);
				num2 = 0;
				continue;
				IL_01DD:
				spr_u20E3 = this.ᜀ.ᜀ(A_0, A_0.ᜎ);
				num2 = 17;
				continue;
				IL_0202:
				num2 = 10;
				continue;
				IL_0213:
				spr_u20E2 = this.ᜀ.ᜀ(A_0, A_0.ᜋ);
				num2 = 6;
				continue;
				IL_0289:
				A_1.ᜀ(A_0.ᜍ, spr_u1B);
				num2 = 5;
			}
			IL_009B:
			if (true)
			{
			}
			return;
			IL_00A0:
			throw new InvalidOperationException(PdfNamedAction.b("펅\ue687\ue189\ue28b\ue18d\ue78fﲑ뒓\ue295\ue197\uea99鍊뺝쾟쒡蒣슥솧\ud8a9즫춭쒯\uddb1욳쾵颷\udfb9튻쪽늿믁\ue4c3꿅ꛇ\ueac9룋ꛍ뗏\uf2d1ꟓꋕ\uaad7꿙뿛ꫝ闟郡臣若죧駩飫臭苯鏱鏳鏵훷", num));
			IL_0194:
			return;
			IL_01D8:
			goto IL_00A0;
		}
		}
	}

	// Token: 0x060057CD RID: 22477 RVA: 0x004621C4 File Offset: 0x004611C4
	public bool ᜁ(string A_0)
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
		return this.ᜀ.ᜀ(A_0) != null;
	}

	// Token: 0x04003E02 RID: 15874
	private sprᜤ ᜀ;

	// Token: 0x04003E03 RID: 15875
	private spr\u1AA5 ᜁ;

	// Token: 0x04003E04 RID: 15876
	private Stream ᜂ;

	// Token: 0x04003E05 RID: 15877
	private sprᦆ ᜃ;

	// Token: 0x04003E06 RID: 15878
	private spr\u2094 ᜄ;

	// Token: 0x04003E07 RID: 15879
	private MemoryStream ᜅ;

	// Token: 0x04003E08 RID: 15880
	private spr\u1B02 ᜆ;
}
