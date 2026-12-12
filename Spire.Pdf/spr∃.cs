using System;
using System.IO;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x02000A06 RID: 2566
internal class spr\u2203 : Stream
{
	// Token: 0x06004F1E RID: 20254 RVA: 0x003FC368 File Offset: 0x003FB368
	internal int ᜎ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return 0;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜌ != null)
		{
			return this.ᜌ.ᜁ();
		}
		return 0;
	}

	// Token: 0x06004F1F RID: 20255 RVA: 0x003FC3BC File Offset: 0x003FB3BC
	public spr\u2203(Stream A_0, CompressionMode A_1, CompressionLevel A_2, ZlibStreamFlavor A_3, bool A_4)
	{
		this.ᜂ = FlushType.None;
		this.ᜊ = A_0;
		this.ᜆ = A_4;
		this.ᜄ = A_1;
		this.ᜃ = A_3;
		this.ᜅ = A_2;
		if (A_3 == ZlibStreamFlavor.GZIP)
		{
			this.ᜌ = new sprὟ();
		}
	}

	// Token: 0x06004F20 RID: 20256 RVA: 0x003FC434 File Offset: 0x003FB434
	protected internal bool ᜌ()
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
		return this.ᜄ == CompressionMode.Compress;
	}

	// Token: 0x06004F21 RID: 20257 RVA: 0x003FC478 File Offset: 0x003FB478
	private spr\u24B8 ᜅ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00C6;
			case 2:
			{
				bool flag;
				this.ᜀ.ᜁ(flag);
				num = 0;
				continue;
			}
			case 3:
			{
				bool flag = this.ᜃ == ZlibStreamFlavor.ZLIB;
				this.ᜀ = new spr\u24B8();
				num = 4;
				continue;
			}
			case 4:
			{
				if (this.ᜄ == CompressionMode.Decompress)
				{
					num = 2;
					continue;
				}
				this.ᜀ.ᜎ = this.ᜋ;
				bool flag;
				this.ᜀ.ᜀ(this.ᜅ, flag);
				goto IL_0061;
			}
			case 5:
				goto IL_00C6;
			}
			if (this.ᜀ == null)
			{
				num = 3;
				continue;
			}
			goto IL_00C6;
			IL_0061:
			num = 5;
			continue;
			IL_00C6:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0061;
			default:
				goto IL_00E4;
			}
		}
		IL_00E4:
		if (false)
		{
		}
		return this.ᜀ;
	}

	// Token: 0x06004F22 RID: 20258 RVA: 0x003FC578 File Offset: 0x003FB578
	private byte[] ᜄ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜇ = new byte[this.ᜈ];
					break;
				}
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_0075;
			}
			if (this.ᜇ != null)
			{
				break;
			}
			num = 1;
		}
		IL_0075:
		return this.ᜇ;
	}

	// Token: 0x06004F23 RID: 20259 RVA: 0x003FC604 File Offset: 0x003FB604
	public virtual void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 1;
		int num2 = 29;
		for (;;)
		{
			bool flag;
			int num3;
			int num4;
			bool flag2;
			bool flag3;
			switch (num2)
			{
			case 0:
				goto IL_02AF;
			case 1:
				if (!this.ᜌ())
				{
					num2 = 10;
					continue;
				}
				num2 = 6;
				continue;
			case 2:
				return;
			case 3:
				num2 = 18;
				continue;
			case 4:
				if (A_2 == 0)
				{
					num2 = 37;
					continue;
				}
				this.ᜅ().ᜀ = A_0;
				this.ᜀ.ᜁ = A_1;
				this.ᜀ.ᜂ = A_2;
				flag = false;
				num2 = 0;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01CB;
				default:
					if (false)
					{
					}
					num2 = 24;
					continue;
				}
				break;
			case 6:
				num3 = this.ᜀ.ᜀ(this.ᜂ);
				goto IL_0354;
			case 7:
				if (num4 != 0)
				{
					num2 = 17;
					continue;
				}
				goto IL_044C;
			case 8:
				goto IL_0134;
			case 9:
				num2 = 36;
				continue;
			case 10:
				num2 = 13;
				continue;
			case 11:
				num2 = 32;
				continue;
			case 12:
				if (this.ᜃ == ZlibStreamFlavor.GZIP)
				{
					num2 = 3;
					continue;
				}
				goto IL_0208;
			case 13:
				num3 = this.ᜀ.ᜁ(this.ᜂ);
				goto IL_0354;
			case 14:
				this.ᜌ.ᜀ(A_0, A_1, A_2);
				num2 = 33;
				continue;
			case 15:
				goto IL_0121;
			case 16:
				goto IL_01CB;
			case 17:
				num2 = 35;
				continue;
			case 18:
				if (!this.ᜌ())
				{
					num2 = 11;
					continue;
				}
				goto IL_0208;
			case 19:
				flag2 = false;
				goto IL_03F9;
			case 20:
				num2 = 15;
				continue;
			case 21:
				this.ᜁ = spr\u2203.StreamMode.Writer;
				num2 = 8;
				continue;
			case 22:
				goto IL_0439;
			case 23:
				if (this.ᜀ.ᜂ == 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 31;
				continue;
			case 24:
				flag3 = this.ᜀ.ᜆ != 0;
				goto IL_032B;
			case 25:
				if (flag)
				{
					num2 = 2;
					continue;
				}
				goto IL_02AF;
			case 26:
				num2 = 16;
				continue;
			case 27:
				goto IL_0199;
			case 28:
				goto IL_0208;
			case 30:
				if (this.ᜁ == spr\u2203.StreamMode.Undefined)
				{
					num2 = 21;
					continue;
				}
				num2 = 34;
				continue;
			case 31:
				flag3 = false;
				goto IL_032B;
			case 32:
				if (this.ᜀ.ᜂ == 8)
				{
					num2 = 9;
					continue;
				}
				num2 = 19;
				continue;
			case 33:
				goto IL_040A;
			case 34:
				if (this.ᜁ != spr\u2203.StreamMode.Writer)
				{
					num2 = 27;
					continue;
				}
				goto IL_0134;
			case 35:
				if (num4 != 1)
				{
					num2 = 26;
					continue;
				}
				goto IL_044C;
			case 36:
				flag2 = this.ᜀ.ᜆ != 0;
				goto IL_03F9;
			case 37:
				return;
			}
			if (this.ᜌ != null)
			{
				num2 = 14;
				continue;
			}
			goto IL_040A;
			IL_0134:
			num2 = 4;
			continue;
			IL_01CB:
			if (!this.ᜌ())
			{
				num2 = 20;
				continue;
			}
			num2 = 22;
			continue;
			IL_0208:
			num2 = 25;
			continue;
			IL_02AF:
			this.ᜀ.ᜄ = this.ᜄ();
			this.ᜀ.ᜅ = 0;
			this.ᜀ.ᜆ = this.ᜇ.Length;
			num2 = 1;
			continue;
			IL_032B:
			flag = flag3;
			num2 = 12;
			continue;
			IL_0354:
			num4 = num3;
			if (true)
			{
			}
			num2 = 7;
			continue;
			IL_03F9:
			flag = flag2;
			num2 = 28;
			continue;
			IL_040A:
			num2 = 30;
			continue;
			IL_044C:
			this.ᜊ.Write(this.ᜇ, 0, this.ᜇ.Length - this.ᜀ.ᜆ);
			num2 = 23;
		}
		IL_0121:
		string text = PdfNamedAction.b("ᙾ\uef80", num);
		goto IL_039D;
		IL_0199:
		throw new spr\u2448(PdfNamedAction.b("㱾\ue080\ued82\ueb84\ue886ﶈꮊ\uda8cﶎ\uf890\ue792\uf094랖\uf898ﶚ\ue99c爵펠莢\uf7a4슦좨쾪쒬솮횰鶲", num));
		IL_039D:
		throw new spr\u2448(text + PdfNamedAction.b("\u197e\ued80\ue282\uf184\uee86\ue788\uec8a람꾎", num) + this.ᜀ.ᜈ);
		IL_0439:
		text = PdfNamedAction.b("᭾\ue480", num);
		goto IL_039D;
	}

	// Token: 0x06004F24 RID: 20260 RVA: 0x003FCAB0 File Offset: 0x003FBAB0
	private void ᜃ()
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 34;
			int num4;
			int num5;
			int num6;
			int num7;
			for (;;)
			{
				bool flag;
				bool flag2;
				int num3;
				bool flag3;
				int num8;
				byte[] array;
				switch (num2)
				{
				case 0:
					goto IL_022E;
				case 1:
					num2 = 3;
					continue;
				case 2:
					if (this.ᜌ())
					{
						num2 = 40;
						continue;
					}
					goto IL_0277;
				case 3:
					goto IL_0581;
				case 4:
					flag = this.ᜀ.ᜆ != 0;
					goto IL_06DE;
				case 5:
					this.Flush();
					num2 = 48;
					continue;
				case 6:
					return;
				case 7:
					flag2 = this.ᜀ.ᜆ != 0;
					goto IL_0446;
				case 8:
					num3 = this.ᜀ.ᜀ(FlushType.Finish);
					goto IL_04C4;
				case 9:
					if (this.ᜇ.Length - this.ᜀ.ᜆ > 0)
					{
						num2 = 46;
						continue;
					}
					goto IL_0618;
				case 10:
					goto IL_0618;
				case 11:
					flag = false;
					goto IL_06DE;
				case 12:
					num3 = this.ᜀ.ᜁ(FlushType.Finish);
					goto IL_04C4;
				case 13:
					if (num4 != num5)
					{
						num2 = 26;
						continue;
					}
					return;
				case 14:
					if (this.ᜃ == ZlibStreamFlavor.GZIP)
					{
						num2 = 15;
						continue;
					}
					goto IL_0357;
				case 15:
					num2 = 39;
					continue;
				case 16:
					num2 = 27;
					continue;
				case 17:
					goto IL_0357;
				case 18:
					if (this.ᜁ == spr\u2203.StreamMode.Writer)
					{
						num2 = 47;
						continue;
					}
					num2 = 50;
					continue;
				case 19:
					if (num6 != num7)
					{
						num2 = 30;
						continue;
					}
					num2 = 13;
					continue;
				case 20:
					if (flag3)
					{
						num2 = 5;
						continue;
					}
					goto IL_0686;
				case 21:
					num2 = 12;
					continue;
				case 22:
					if (this.ᜀ.ᜂ == 0)
					{
						num2 = 35;
						continue;
					}
					num2 = 11;
					continue;
				case 23:
					if (this.ᜌ())
					{
						goto IL_0645;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0241;
					default:
						if (false)
						{
						}
						num2 = 31;
						continue;
					}
					break;
				case 24:
					goto IL_0686;
				case 25:
					num2 = 7;
					continue;
				case 26:
					goto IL_072A;
				case 27:
					if (num8 != 0)
					{
						num2 = 52;
						continue;
					}
					goto IL_0150;
				case 28:
					if (!this.ᜌ())
					{
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 29:
					num2 = 23;
					continue;
				case 30:
					goto IL_03EF;
				case 31:
					num2 = 38;
					continue;
				case 32:
					if (this.ᜀ.ᜂ == 8)
					{
						num2 = 25;
						continue;
					}
					num2 = 51;
					continue;
				case 33:
					goto IL_0272;
				case 35:
					num2 = 4;
					continue;
				case 36:
					if (this.ᜀ.ᜂ != 8)
					{
						num2 = 33;
						continue;
					}
					Array.Copy(this.ᜀ.ᜀ, this.ᜀ.ᜁ, array, 0, array.Length);
					num7 = BitConverter.ToInt32(array, 0);
					num6 = this.ᜌ.ᜁ();
					num5 = BitConverter.ToInt32(array, 4);
					num4 = (int)(this.ᜀ.ᜇ & (long)((ulong)(-1)));
					num2 = 19;
					continue;
				case 37:
					num2 = 2;
					continue;
				case 38:
					if (this.ᜀ.ᜇ == 0L)
					{
						num2 = 6;
						continue;
					}
					goto IL_0241;
				case 39:
					if (!this.ᜌ())
					{
						num2 = 44;
						continue;
					}
					goto IL_0357;
				case 40:
					goto IL_021D;
				case 41:
					num2 = 45;
					continue;
				case 42:
					if (!this.ᜌ())
					{
						num2 = 21;
						continue;
					}
					num2 = 8;
					continue;
				case 43:
					return;
				case 44:
					num2 = 32;
					continue;
				case 45:
					if (true)
					{
					}
					if (this.ᜃ == ZlibStreamFlavor.GZIP)
					{
						num2 = 29;
						continue;
					}
					return;
				case 46:
					this.ᜊ.Write(this.ᜇ, 0, this.ᜇ.Length - this.ᜀ.ᜆ);
					num2 = 10;
					continue;
				case 47:
					flag3 = false;
					num2 = 24;
					continue;
				case 48:
					if (this.ᜃ == ZlibStreamFlavor.GZIP)
					{
						num2 = 37;
						continue;
					}
					return;
				case 49:
					if (num8 != 1)
					{
						num2 = 16;
						continue;
					}
					goto IL_0150;
				case 50:
					if (this.ᜁ == spr\u2203.StreamMode.Reader)
					{
						num2 = 41;
						continue;
					}
					return;
				case 51:
					flag2 = false;
					goto IL_0446;
				case 52:
					num2 = 28;
					continue;
				}
				if (this.ᜀ == null)
				{
					num2 = 43;
					continue;
				}
				num2 = 18;
				continue;
				IL_0150:
				num2 = 9;
				continue;
				IL_0241:
				array = new byte[8];
				num2 = 36;
				continue;
				IL_0357:
				num2 = 20;
				continue;
				IL_0446:
				flag3 = flag2;
				num2 = 17;
				continue;
				IL_04C4:
				num8 = num3;
				num2 = 49;
				continue;
				IL_0618:
				num2 = 22;
				continue;
				IL_0686:
				this.ᜀ.ᜄ = this.ᜄ();
				this.ᜀ.ᜅ = 0;
				this.ᜀ.ᜆ = this.ᜇ.Length;
				num2 = 42;
				continue;
				IL_06DE:
				flag3 = flag;
				num2 = 14;
			}
			return;
			IL_021D:
			int num9 = this.ᜌ.ᜁ();
			this.ᜊ.Write(BitConverter.GetBytes(num9), 0, 4);
			int num10 = (int)(this.ᜌ.ᜀ() & (long)((ulong)(-1)));
			this.ᜊ.Write(BitConverter.GetBytes(num10), 0, 4);
			return;
			IL_022E:
			string text = PdfNamedAction.b("\ue88b\ueb8d", num);
			goto IL_030A;
			IL_0272:
			throw new spr\u2448(string.Format(PdfNamedAction.b("\udc8bﲍﾏ\ue691ﮓ\uf595\uf797\uf699벛ﮝ튟킡쮣풥蚧誩\uedab\ud8ad톯\udbb1\ud8b3ힵ\udab7횹\ud9bbﲽ릿뛁ꇃ뗅臇\ua4c9\uf1cb뗍\ue0cf꿑\uf8d3\uf6d5뷗ꋙ곛믝菟雡臣若죧틩", num), this.ᜀ.ᜂ));
			IL_0277:
			throw new spr\u2448(PdfNamedAction.b("\udb8bﲍ憐\ue691ﶓ\uf895ﾗ몙\ueb9b\uf79d풟쪡蒣슥춧즩쎫쎭삯삱톳억쮷펹펻킽\ue0bfꯁ럃\ue6c5ꛇꗉ룋\ueecdꏏꟑꓓꛕ럗꣙\ua8db믝蓟쳡", num));
			IL_030A:
			throw new spr\u2448(text + PdfNamedAction.b("\uea8b\ue28d\uf18f\ue691ﶓ\uf895ﾗꂙ벛", num) + this.ᜀ.ᜈ);
			IL_03EF:
			throw new spr\u2448(string.Format(PdfNamedAction.b("캋\uef8d\uf48f늑힓쒕\udb97ꦙ꺛뺝즟첡蒣\ue1a5\uf2a7\ue3a9ﲫ躭쎯욱욳펵\ud9b7ힹ銻麽\ue8bfꏁꟃ닅뷇ꯉꃋ\ue6cdꯏ\ue2d1\ueed3軕\ue0d7ꟙ\uf5db\uffdd\udddf蟡鳣雥跧觩飫语铯\udaf1迳쟵싷ꋹ쓻菽⧿⬁", num), num6, num7));
			IL_0581:
			text = PdfNamedAction.b("\ue58b\ue08d", num);
			goto IL_030A;
			IL_0645:
			throw new spr\u2448(PdfNamedAction.b("\ude8b\ueb8d\uf18f\uf691ﶓ\uf895ﾗ몙\ueb9b\uf79d풟쪡蒣얥잧잩\udcab\udcad햯솱잳\udfb5ힷ풹鲻ힽ뎿\ue2c1\uaac3꧅볇\ueac9뿋믍ꃏꋑ믓ꓕ곗뿙룛\uf0dd", num));
			IL_072A:
			throw new spr\u2448(string.Format(PdfNamedAction.b("캋\uef8d\uf48f늑\ue793ﾕ\ue297ﾙ벛\uf79d캟芡\ue3a3ﲥ\ue1a7睊貫\uddad쒯삱톳ힵ햷钹鲻隽ꆿꇁ냃독꧇ꛉ\ue4cb뗍\ue0cf꿑\ufdd3\uf7d5\ue5d7뿙ꓛ껝藟臡郣菥賧싩韫\udfed路\udbf1\uddf3", num), num4, num5));
		}
		}
	}

	// Token: 0x06004F25 RID: 20261 RVA: 0x003FD218 File Offset: 0x003FC218
	private void ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0096;
			case 2:
				this.ᜀ.ᜁ();
				goto IL_004E;
			case 3:
				goto IL_0096;
			case 4:
				if (this.ᜌ())
				{
					num = 2;
					continue;
				}
				this.ᜀ.ᜀ();
				num = 3;
				continue;
			case 5:
				goto IL_0038;
			}
			if (this.ᜅ() == null)
			{
				num = 5;
				continue;
			}
			num = 4;
			continue;
			IL_004E:
			num = 1;
			continue;
			IL_0096:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004E;
			default:
				goto IL_00AC;
			}
		}
		IL_0038:
		if (true)
		{
		}
		return;
		IL_00AC:
		if (false)
		{
		}
		this.ᜀ = null;
	}

	// Token: 0x06004F26 RID: 20262 RVA: 0x003FD2E0 File Offset: 0x003FC2E0
	public virtual void ᜆ()
	{
		if (this.ᜊ != null)
		{
			try
			{
				this.ᜃ();
				return;
			}
			finally
			{
				for (;;)
				{
					if (true)
					{
					}
					this.ᜂ();
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								this.ᜊ.Close();
								num = 1;
								continue;
							}
							break;
						case 1:
							goto IL_0087;
						case 2:
							if (!this.ᜆ)
							{
								num = 0;
								continue;
							}
							goto IL_0089;
						}
						break;
					}
				}
				IL_0087:
				IL_0089:
				this.ᜊ = null;
			}
			return;
		}
	}

	// Token: 0x06004F27 RID: 20263 RVA: 0x003FD390 File Offset: 0x003FC390
	public virtual void ᜊ()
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
		this.ᜊ.Flush();
	}

	// Token: 0x06004F28 RID: 20264 RVA: 0x003FD3D8 File Offset: 0x003FC3D8
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004F29 RID: 20265 RVA: 0x003FD418 File Offset: 0x003FC418
	public virtual void ᜁ(long A_0)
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
		this.ᜊ.SetLength(A_0);
	}

	// Token: 0x06004F2A RID: 20266 RVA: 0x003FD460 File Offset: 0x003FC460
	private string ᜁ()
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				IL_0044:
				memoryStream = new MemoryStream();
				bool flag = false;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0092:
					goto IL_00F4;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 3;
					break;
				}
				for (;;)
				{
					IL_0019:
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_00F2;
					case 1:
						flag = true;
						num2 = 5;
						continue;
					case 2:
						if (num3 != 1)
						{
							num2 = 0;
							continue;
						}
						num2 = 6;
						continue;
					case 3:
						goto IL_00B8;
					case 4:
						if (flag)
						{
							num2 = 8;
							continue;
						}
						goto IL_00B8;
					case 5:
						goto IL_0133;
					case 6:
						if (this.ᜉ[0] == 0)
						{
							num2 = 1;
							continue;
						}
						memoryStream.WriteByte(this.ᜉ[0]);
						num2 = 7;
						continue;
					case 7:
						goto IL_0092;
					case 8:
						goto IL_010F;
					}
					goto IL_0044;
					IL_00B8:
					num3 = this.ᜊ.Read(this.ᜉ, 0, 1);
					num2 = 2;
				}
				IL_0133:
				IL_00F4:
				num2 = 4;
				goto IL_0019;
			}
			IL_00F2:
			throw new spr\u2448(PdfNamedAction.b("톃\ue885\ued87\uf289ﲋ\ueb8d\uf38f\ue691\uf193\uf295뢗\udf99펛\ud89d肟킡솣장첧쎩슫즭邯\uf5b1\ueeb3ﾵ\ue8b7骹풻\udbbdꆿꛁꇃ듅\ue6c7", num));
			IL_010F:
			byte[] array = memoryStream.ToArray();
			return spr᱂.ᜁ.GetString(array, 0, array.Length);
		}
		}
	}

	// Token: 0x06004F2B RID: 20267 RVA: 0x003FD5B8 File Offset: 0x003FC5B8
	private int ᜀ()
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				num2 = 0;
				byte[] array = new byte[10];
				int num3 = this.ᜊ.Read(array, 0, array.Length);
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 == 0)
						{
							num4 = 1;
							continue;
						}
						if (true)
						{
						}
						num4 = 4;
						continue;
					case 1:
						return 0;
					case 2:
						goto IL_016A;
					case 3:
						goto IL_018C;
					case 4:
						if (num3 != 10)
						{
							num4 = 2;
							continue;
						}
						num4 = 19;
						continue;
					case 5:
						if ((array[3] & 16) == 16)
						{
							num4 = 23;
							continue;
						}
						goto IL_018C;
					case 6:
						goto IL_0221;
					case 7:
						goto IL_02A8;
					case 8:
						if (array[1] == 139)
						{
							num4 = 9;
							continue;
						}
						goto IL_02C0;
					case 9:
						num4 = 13;
						continue;
					case 10:
						if ((array[3] & 2) == 2)
						{
							num4 = 17;
							continue;
						}
						return num2;
					case 11:
						if ((array[3] & 4) == 4)
						{
							num4 = 18;
							continue;
						}
						goto IL_00BE;
					case 12:
						goto IL_0282;
					case 13:
					{
						if (array[2] != 8)
						{
							num4 = 7;
							continue;
						}
						int num5 = BitConverter.ToInt32(array, 4);
						this.ᜏ = spr᱂.ᜀ.AddSeconds((double)num5);
						num2 += num3;
						num4 = 11;
						continue;
					}
					case 14:
						goto IL_00BE;
					case 15:
						this.ᜍ = this.ᜁ();
						num4 = 6;
						continue;
					case 16:
					{
						short num6;
						if (num3 != (int)num6)
						{
							num4 = 21;
							continue;
						}
						num2 += num3;
						num4 = 14;
						continue;
					}
					case 17:
						this.Read(this.ᜉ, 0, 1);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016A;
						default:
							if (false)
							{
							}
							num4 = 12;
							continue;
						}
						break;
					case 18:
					{
						num3 = this.ᜊ.Read(array, 0, 2);
						num2 += num3;
						short num6 = (short)((int)array[0] + (int)array[1] * 256);
						byte[] array2 = new byte[(int)num6];
						num3 = this.ᜊ.Read(array2, 0, array2.Length);
						num4 = 16;
						continue;
					}
					case 19:
						if (array[0] == 31)
						{
							num4 = 22;
							continue;
						}
						goto IL_02C0;
					case 20:
						if ((array[3] & 8) == 8)
						{
							num4 = 15;
							continue;
						}
						goto IL_0221;
					case 21:
						goto IL_0330;
					case 22:
						num4 = 8;
						continue;
					case 23:
						this.ᜎ = this.ᜁ();
						num4 = 3;
						continue;
					}
					break;
					IL_00BE:
					num4 = 20;
					continue;
					IL_018C:
					num4 = 10;
					continue;
					IL_0221:
					num4 = 5;
				}
			}
			return 0;
			IL_016A:
			throw new spr\u2448(PdfNamedAction.b("슋\ue18d\ue48f늑\uf593뚕\uee97ﮙ\uf09b\uf79d쒟芡\ue3a3ﲥ\ue1a7睊貫\uddad쒯삱톳ힵ햷钹", num));
			IL_0282:
			return num2;
			IL_02A8:
			IL_02C0:
			throw new spr\u2448(PdfNamedAction.b("캋\uef8d\uf48f늑펓첕톗쪙벛\uf69d얟쎡삣쎥\udaa7蒩", num));
			IL_0330:
			throw new spr\u2448(PdfNamedAction.b("\ud98b\ue08d\uf58f\uea91\ue493\uf395ﮗ\uee99鍊瞧肟잡쪣슥薧얩쪫莭횯\udbb1\ud8b3펵颷좹\ud9bb\udfbd꒿ꯁ\uaac3ꇅ\ue8c7跉雋蟍胏\uf2d1볓돕맗뻙맛곝컟", num));
		}
		}
	}

	// Token: 0x06004F2C RID: 20268 RVA: 0x003FD910 File Offset: 0x003FC910
	public virtual int ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 4;
		int num2 = 66;
		int num3;
		for (;;)
		{
			int num4;
			switch (num2)
			{
			case 0:
				if (this.ᜌ != null)
				{
					num2 = 64;
					continue;
				}
				return num3;
			case 1:
				if (num3 != 1)
				{
					num2 = 69;
					continue;
				}
				goto IL_025A;
			case 2:
				if (!this.ᜑ)
				{
					num2 = 28;
					continue;
				}
				goto IL_02D7;
			case 3:
				if (!this.ᜑ)
				{
					num2 = 55;
					continue;
				}
				goto IL_02FD;
			case 4:
				if (this.ᜀ.ᜂ == 0)
				{
					num2 = 39;
					continue;
				}
				goto IL_02D7;
			case 5:
				if (this.ᜌ())
				{
					num2 = 44;
					continue;
				}
				goto IL_01BE;
			case 6:
				if (true)
				{
				}
				num2 = 21;
				continue;
			case 7:
				goto IL_03C5;
			case 8:
				num2 = 5;
				continue;
			case 9:
				if (!this.ᜑ)
				{
					num2 = 20;
					continue;
				}
				goto IL_0653;
			case 10:
				goto IL_0653;
			case 11:
				this.ᜐ = this.ᜀ();
				num2 = 56;
				continue;
			case 12:
				if (this.ᜌ())
				{
					num2 = 34;
					continue;
				}
				goto IL_025A;
			case 13:
				goto IL_02FD;
			case 14:
				num4 = this.ᜀ.ᜁ(this.ᜂ);
				goto IL_0721;
			case 15:
				if (A_1 < A_0.GetLowerBound(0))
				{
					num2 = 61;
					continue;
				}
				num2 = 47;
				continue;
			case 16:
				if (num3 == 1)
				{
					num2 = 10;
					continue;
				}
				goto IL_0790;
			case 17:
				if (num3 != 1)
				{
					num2 = 43;
					continue;
				}
				goto IL_0177;
			case 18:
				if (!this.ᜊ.CanRead)
				{
					num2 = 42;
					continue;
				}
				this.ᜁ = spr\u2203.StreamMode.Reader;
				this.ᜅ().ᜂ = 0;
				num2 = 60;
				continue;
			case 19:
				goto IL_0521;
			case 20:
				num2 = 16;
				continue;
			case 21:
				if (num3 == -5)
				{
					num2 = 25;
					continue;
				}
				goto IL_0635;
			case 22:
				num2 = 3;
				continue;
			case 23:
				num2 = 63;
				continue;
			case 24:
				num2 = 2;
				continue;
			case 25:
				return 0;
			case 26:
				if (this.ᜑ)
				{
					num2 = 8;
					continue;
				}
				goto IL_01BE;
			case 27:
				if (this.ᜑ)
				{
					num2 = 6;
					continue;
				}
				goto IL_0635;
			case 28:
				this.ᜀ.ᜁ = 0;
				this.ᜀ.ᜂ = this.ᜊ.Read(this.ᜇ, 0, this.ᜇ.Length);
				num2 = 4;
				continue;
			case 29:
				if (A_0 == null)
				{
					num2 = 32;
					continue;
				}
				num2 = 73;
				continue;
			case 30:
				if (num3 != 0)
				{
					num2 = 13;
					continue;
				}
				goto IL_0521;
			case 31:
				if (num3 != 0)
				{
					num2 = 58;
					continue;
				}
				goto IL_025A;
			case 32:
				goto IL_01DA;
			case 33:
				if (this.ᜁ != spr\u2203.StreamMode.Reader)
				{
					num2 = 51;
					continue;
				}
				num2 = 40;
				continue;
			case 34:
				num3 = this.ᜀ.ᜀ(FlushType.Finish);
				num2 = 31;
				continue;
			case 35:
				goto IL_03B5;
			case 36:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_076A;
				default:
					if (false)
					{
					}
					goto IL_0790;
				}
				break;
			case 37:
				goto IL_02D7;
			case 38:
				num2 = 18;
				continue;
			case 39:
				this.ᜑ = true;
				num2 = 37;
				continue;
			case 40:
				if (A_2 == 0)
				{
					num2 = 45;
					continue;
				}
				num2 = 26;
				continue;
			case 41:
				if (this.ᜀ.ᜆ != A_2)
				{
					num2 = 36;
					continue;
				}
				goto IL_02FD;
			case 42:
				goto IL_0255;
			case 43:
				num2 = 7;
				continue;
			case 44:
				return 0;
			case 45:
				return 0;
			case 46:
				num2 = 12;
				continue;
			case 47:
				if (A_1 + A_2 > A_0.GetLength(0))
				{
					num2 = 35;
					continue;
				}
				num3 = 0;
				this.ᜀ.ᜄ = A_0;
				this.ᜀ.ᜅ = A_1;
				this.ᜀ.ᜆ = A_2;
				this.ᜀ.ᜀ = this.ᜄ();
				num2 = 19;
				continue;
			case 48:
				if (this.ᜀ.ᜂ == 0)
				{
					num2 = 24;
					continue;
				}
				goto IL_02D7;
			case 49:
				if (num3 != 0)
				{
					num2 = 52;
					continue;
				}
				goto IL_0177;
			case 50:
				num2 = 14;
				continue;
			case 51:
				goto IL_02B0;
			case 52:
				num2 = 17;
				continue;
			case 53:
				goto IL_06A6;
			case 54:
			{
				int num5 = this.ᜀ.ᜂ;
				num2 = 67;
				continue;
			}
			case 55:
				num2 = 30;
				continue;
			case 56:
				if (this.ᜐ == 0)
				{
					goto IL_076A;
				}
				goto IL_028E;
			case 57:
				if (this.ᜀ.ᜆ > 0)
				{
					num2 = 23;
					continue;
				}
				goto IL_025A;
			case 58:
				num2 = 1;
				continue;
			case 59:
				if (this.ᜑ)
				{
					num2 = 46;
					continue;
				}
				goto IL_025A;
			case 60:
				if (this.ᜃ == ZlibStreamFlavor.GZIP)
				{
					num2 = 11;
					continue;
				}
				goto IL_028E;
			case 61:
				goto IL_0718;
			case 62:
				return 0;
			case 63:
				if (num3 == 0)
				{
					num2 = 54;
					continue;
				}
				goto IL_07F6;
			case 64:
				this.ᜌ.ᜀ(A_0, A_1, num3);
				num2 = 68;
				continue;
			case 65:
				num4 = this.ᜀ.ᜀ(this.ᜂ);
				goto IL_0721;
			case 67:
				goto IL_07F6;
			case 68:
				goto IL_0342;
			case 69:
				goto IL_060E;
			case 70:
				if (!this.ᜌ())
				{
					num2 = 50;
					continue;
				}
				num2 = 65;
				continue;
			case 71:
				num2 = 53;
				continue;
			case 72:
				if (this.ᜀ.ᜆ > 0)
				{
					num2 = 22;
					continue;
				}
				goto IL_02FD;
			case 73:
				if (A_2 < 0)
				{
					num2 = 71;
					continue;
				}
				num2 = 15;
				continue;
			}
			if (this.ᜁ == spr\u2203.StreamMode.Undefined)
			{
				num2 = 38;
				continue;
			}
			goto IL_028E;
			IL_0177:
			num2 = 9;
			continue;
			IL_01BE:
			num2 = 29;
			continue;
			IL_025A:
			num3 = A_2 - this.ᜀ.ᜆ;
			num2 = 0;
			continue;
			IL_028E:
			num2 = 33;
			continue;
			IL_02D7:
			num2 = 70;
			continue;
			IL_02FD:
			num2 = 57;
			continue;
			IL_0521:
			num2 = 48;
			continue;
			IL_0635:
			num2 = 49;
			continue;
			IL_0653:
			num2 = 41;
			continue;
			IL_0721:
			num3 = num4;
			num2 = 27;
			continue;
			IL_076A:
			num2 = 62;
			continue;
			IL_0790:
			num2 = 72;
			continue;
			IL_07F6:
			num2 = 59;
		}
		IL_01DA:
		throw new ArgumentNullException(PdfNamedAction.b("\ue081\uf183\ue085\uee87\uef89ﺋ", num));
		IL_0255:
		throw new spr\u2448(PdfNamedAction.b("횁\uec83\ue385ꢇ黎\uf88bﲍ\uf58f\uf391煉뚕\uf197\ue999벛\uf09d쾟횡蒣풥춧쮩좫쾭튯\udeb1톳颵", num));
		IL_02B0:
		throw new spr\u2448(PdfNamedAction.b("솁\ue583\ue885\ue687\ue589\uf88b꺍슏\uf791\uf593\uf295뢗ﮙ瀞\uea9d얟킡蒣\uf1a5\udaa7쎩\ud8ab잭\udeaf햱骳", num));
		IL_0342:
		return num3;
		IL_03B5:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue181\ueb83\uf385\ue687ﺉ", num));
		IL_03C5:
		throw new spr\u2448(string.Format(PdfNamedAction.b("女뒃ﮅ\uee87\ue689\ued8b揄憐ﲑ\uf393겕뢗몙\uee9bﶝ鶟\ud9a1閣\udba5袧誩솫\uddad\ud7af辱쾳蒵얷", num), this.ᜌ() ? PdfNamedAction.b("\ue681\ue183", num) : PdfNamedAction.b("\ueb81\uea83", num), num3, this.ᜀ.ᜈ));
		IL_060E:
		throw new spr\u2448(string.Format(PdfNamedAction.b("욁\ue183\ue085\ue487\ueb89\uf88b\ue78dﺏ\uf591꺓뚕뢗\ue899ﾛꎝ\udb9f銡\ud9a3蚥袧잩\udfab즭趯즱薳쮵", num), num3, this.ᜀ.ᜈ));
		IL_06A6:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue181\ueb83\uf385\ue687ﺉ", num));
		IL_0718:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued81\ue283\ue085ﮇ\uef89\uf88b", num));
	}

	// Token: 0x06004F2D RID: 20269 RVA: 0x003FE1B8 File Offset: 0x003FD1B8
	public virtual bool ᜈ()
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
		return this.ᜊ.CanRead;
	}

	// Token: 0x06004F2E RID: 20270 RVA: 0x003FE200 File Offset: 0x003FD200
	public virtual bool ᜇ()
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
		return this.ᜊ.CanSeek;
	}

	// Token: 0x06004F2F RID: 20271 RVA: 0x003FE248 File Offset: 0x003FD248
	public virtual bool ᜍ()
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
		return this.ᜊ.CanWrite;
	}

	// Token: 0x06004F30 RID: 20272 RVA: 0x003FE290 File Offset: 0x003FD290
	public virtual long ᜋ()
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
		return this.ᜊ.Length;
	}

	// Token: 0x06004F31 RID: 20273 RVA: 0x003FE2D8 File Offset: 0x003FD2D8
	public virtual long ᜉ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06004F32 RID: 20274 RVA: 0x003FE318 File Offset: 0x003FD318
	public virtual void ᜀ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004F33 RID: 20275 RVA: 0x003FE358 File Offset: 0x003FD358
	public static byte[] ᜀ(string A_0, Type A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			Encoding utf = Encoding.UTF8;
			byte[] bytes = utf.GetBytes(A_0);
			MemoryStream memoryStream = new MemoryStream();
			byte[] array;
			try
			{
				Stream stream = (Stream)A_1.InvokeMember(PdfNamedAction.b("햀\ueb82\uec84\uf486ꦈ슊\ude8c꾎\ud890\uf492ﮔ\uf896\ueb98ﺚ列", num), BindingFlags.CreateInstance, null, null, new object[]
				{
					memoryStream,
					CompressionMode.Compress,
					CompressionLevel.BestCompression
				});
				Stream stream2 = stream;
				try
				{
					stream.Write(bytes, 0, bytes.Length);
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00DD;
						case 1:
							((IDisposable)stream2).Dispose();
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							if (false)
							{
							}
							if (stream2 == null)
							{
								goto IL_00DF;
							}
							num2 = 1;
							break;
						}
					}
					IL_00DD:
					IL_00DF:;
				}
				array = memoryStream.ToArray();
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						((IDisposable)memoryStream).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_0125;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_0125:;
			}
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x06004F34 RID: 20276 RVA: 0x003FE4C0 File Offset: 0x003FD4C0
	public static string ᜂ(byte[] A_0, Type A_1)
	{
		int num = 16;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			byte[] array = new byte[1024];
			Encoding utf = Encoding.UTF8;
			MemoryStream memoryStream = new MemoryStream();
			string text;
			try
			{
				MemoryStream memoryStream2 = new MemoryStream(A_0);
				goto IL_004B;
				try
				{
					for (;;)
					{
						IL_004B:
						Stream stream = (Stream)A_1.InvokeMember(PdfNamedAction.b("\uda8d\uf88fﮑ\ue793뚕톗즙벛힝잟첡쮣풥춧캩", num), BindingFlags.CreateInstance, null, null, new object[]
						{
							memoryStream2,
							CompressionMode.Decompress
						});
						Stream stream2 = stream;
						try
						{
							int num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									int num3;
									if ((num3 = stream.Read(array, 0, array.Length)) == 0)
									{
										num2 = 4;
										continue;
									}
									memoryStream.Write(array, 0, num3);
									num2 = 2;
									continue;
								}
								case 3:
									goto IL_00F7;
								case 4:
									num2 = 3;
									continue;
								}
								IL_00C9:
								num2 = 0;
								continue;
								goto IL_00C9;
							}
							IL_00F7:;
						}
						finally
						{
							int num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)stream2).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0136;
								}
								if (stream2 == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_0136:;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_014F;
						}
					}
					IL_014F:
					if (false)
					{
					}
					memoryStream.Seek(0L, SeekOrigin.Begin);
					StreamReader streamReader = new StreamReader(memoryStream, utf);
					text = streamReader.ReadToEnd();
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01AE;
						case 2:
							((IDisposable)memoryStream2).Dispose();
							num2 = 0;
							continue;
						}
						if (memoryStream2 == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_01AE:;
				}
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_01EC;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_01EC:;
			}
			return text;
		}
		}
	}

	// Token: 0x06004F35 RID: 20277 RVA: 0x003FE70C File Offset: 0x003FD70C
	public static byte[] ᜁ(byte[] A_0, Type A_1)
	{
		int num = 18;
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					Stream stream = (Stream)A_1.InvokeMember(PdfNamedAction.b("쒏晴ﶓ\ue595뢗펙쾛뺝\ue99f얡쪣즥\udaa7쾩좫", num), BindingFlags.CreateInstance, null, null, new object[]
					{
						memoryStream,
						CompressionMode.Compress,
						CompressionLevel.BestCompression
					});
					Stream stream2 = stream;
					try
					{
						stream.Write(A_0, 0, A_0.Length);
					}
					finally
					{
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								((IDisposable)stream2).Dispose();
								num2 = 2;
								continue;
							case 2:
								goto IL_00D4;
							}
							if (stream2 == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_00D4:;
					}
					array = memoryStream.ToArray();
				}
				finally
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							((IDisposable)memoryStream).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_011B;
						}
						if (memoryStream == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_011B:
					if (true)
					{
					}
				}
				break;
			}
			}
			break;
		}
		return array;
	}

	// Token: 0x06004F36 RID: 20278 RVA: 0x003FE85C File Offset: 0x003FD85C
	public static byte[] ᜀ(byte[] A_0, Type A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			byte[] array = new byte[1024];
			MemoryStream memoryStream = new MemoryStream();
			byte[] array2;
			try
			{
				MemoryStream memoryStream2 = new MemoryStream(A_0);
				try
				{
					Stream stream = (Stream)A_1.InvokeMember(PdfNamedAction.b("\udc87\ue289\ue58bﶍ낏\udb91잓뚕톗ﶙ\uf29b\uf19d튟잡삣", num), BindingFlags.CreateInstance, null, null, new object[]
					{
						memoryStream2,
						CompressionMode.Decompress
					});
					Stream stream2 = stream;
					try
					{
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int num3;
								if ((num3 = stream.Read(array, 0, array.Length)) == 0)
								{
									num2 = 3;
									continue;
								}
								memoryStream.Write(array, 0, num3);
								num2 = 1;
								continue;
							}
							case 2:
								goto IL_00E6;
							case 3:
								num2 = 2;
								continue;
							}
							IL_00B9:
							num2 = 0;
							continue;
							goto IL_00B9;
						}
						IL_00E6:;
					}
					finally
					{
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0125;
							case 2:
								((IDisposable)stream2).Dispose();
								num2 = 0;
								continue;
							}
							if (stream2 == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_0125:;
					}
					array2 = memoryStream.ToArray();
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0170;
						case 1:
							((IDisposable)memoryStream2).Dispose();
							num2 = 0;
							continue;
						}
						if (memoryStream2 == null)
						{
							goto IL_018E;
						}
						num2 = 1;
					}
					IL_0170:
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
					IL_018E:;
				}
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)memoryStream).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_01CA;
					}
					if (memoryStream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_01CA:;
			}
			if (true)
			{
			}
			return array2;
		}
		}
	}

	// Token: 0x04003951 RID: 14673
	protected internal spr\u24B8 ᜀ;

	// Token: 0x04003952 RID: 14674
	protected internal spr\u2203.StreamMode ᜁ = spr\u2203.StreamMode.Undefined;

	// Token: 0x04003953 RID: 14675
	protected internal FlushType ᜂ;

	// Token: 0x04003954 RID: 14676
	protected internal ZlibStreamFlavor ᜃ;

	// Token: 0x04003955 RID: 14677
	protected internal CompressionMode ᜄ;

	// Token: 0x04003956 RID: 14678
	protected internal CompressionLevel ᜅ;

	// Token: 0x04003957 RID: 14679
	protected internal bool ᜆ;

	// Token: 0x04003958 RID: 14680
	protected internal byte[] ᜇ;

	// Token: 0x04003959 RID: 14681
	protected internal int ᜈ = 8192;

	// Token: 0x0400395A RID: 14682
	protected internal byte[] ᜉ = new byte[1];

	// Token: 0x0400395B RID: 14683
	protected internal Stream ᜊ;

	// Token: 0x0400395C RID: 14684
	protected internal CompressionStrategy ᜋ;

	// Token: 0x0400395D RID: 14685
	private readonly sprὟ ᜌ;

	// Token: 0x0400395E RID: 14686
	protected internal string ᜍ;

	// Token: 0x0400395F RID: 14687
	protected internal string ᜎ;

	// Token: 0x04003960 RID: 14688
	protected internal DateTime ᜏ;

	// Token: 0x04003961 RID: 14689
	protected internal int ᜐ;

	// Token: 0x04003962 RID: 14690
	private bool ᜑ;

	// Token: 0x02000A07 RID: 2567
	internal enum StreamMode
	{
		// Token: 0x04003964 RID: 14692
		Writer,
		// Token: 0x04003965 RID: 14693
		Reader,
		// Token: 0x04003966 RID: 14694
		Undefined
	}
}
