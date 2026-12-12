using System;
using System.IO;
using System.Security.Cryptography;
using Spire.CompoundFile.Doc;

// Token: 0x020003F5 RID: 1013
[CLSCompliant(false)]
internal class spr\u254C
{
	// Token: 0x060038BA RID: 14522 RVA: 0x0035029C File Offset: 0x0034F29C
	internal void ᜀ(Stream A_0, string A_1, spr\u2547 A_2)
	{
		int num = 16;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_007A;
			case 1:
				goto IL_003C;
			case 3:
				num2 = 4;
				continue;
			case 4:
				if (A_1.Length != 0)
				{
					goto IL_00B9;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0087;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 5:
				if (A_1 != null)
				{
					goto IL_0087;
				}
				goto IL_00A5;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 5;
			continue;
			IL_0087:
			num2 = 3;
		}
		IL_003C:
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("ት\u1977\u0e79ᵻ", num));
		IL_007A:
		IL_00A5:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ٵ\u1977ॹ\u0f7bॽ\uef7f\uf081\ue083", num));
		IL_00B9:
		this.ᜀ(A_0, A_2, A_1);
		this.ᜄ(A_2);
	}

	// Token: 0x060038BB RID: 14523 RVA: 0x0035037C File Offset: 0x0034F37C
	private void ᜀ(Stream A_0, spr\u2547 A_1, string A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			SHA1 sha = new SHA1Managed();
			spr\u2578 spr_u = A_1.ᜀ(ClipboardData.b("㍵ᙷ\u1979\u0e7bݽ\uf07f\uf681\ued83\ue985\ue687쎉\ue28b\ue88dﾏ", num));
			try
			{
				spr\u2084 spr_u2 = new spr\u2084();
				spr_u2.ᜁ(262148);
				spr_u2.ᜀ(64);
				sprṅ sprṅ = spr_u2.ᜁ().ᜁ();
				this.ᜀ(sprṅ);
				sprṅ.ᜀ(this.ᜀ(sprṅ.ᜅ()));
				sprḞ sprḞ = spr_u2.ᜁ().ᜂ().ᜀ();
				this.ᜀ(sprḞ);
				sprḞ.ᜂ(this.ᜀ(sprḞ.ᜉ()));
				byte[] array = this.ᜀ(sprḞ.ᜉ());
				byte[] array2 = new byte[] { 254, 167, 210, 118, 59, 75, 158, 121 };
				byte[] array3 = this.ᜃ.ᜀ(A_2, sprḞ.ᜄ(), array2, sprḞ.ᜆ() >> 3, sprḞ.ᜋ());
				sprḞ.ᜁ(this.ᜀ(array, sprḞ.ᜂ(), array3, sprḞ.ᜄ()));
				byte[] array4 = new byte[] { 215, 170, 15, 109, 48, 97, 52, 78 };
				array3 = this.ᜃ.ᜀ(A_2, sprḞ.ᜄ(), array4, sprḞ.ᜆ() >> 3, sprḞ.ᜋ());
				sprḞ.ᜀ(this.ᜀ(sha.ComputeHash(array), sprḞ.ᜂ(), array3, sprḞ.ᜄ()));
				byte[] array5 = this.ᜀ(sprṅ.ᜇ() / 8);
				byte[] array6 = new byte[] { 20, 110, 11, 231, 171, 172, 208, 214 };
				array3 = this.ᜃ.ᜀ(A_2, sprḞ.ᜄ(), array6, sprḞ.ᜆ() >> 3, sprḞ.ᜋ());
				sprḞ.ᜃ(this.ᜀ(array5, sprḞ.ᜂ(), array3, sprḞ.ᜄ()));
				sprὅ sprὅ = spr_u2.ᜁ().ᜀ();
				byte[] array7 = new byte[] { 95, 178, 173, 1, 12, 185, 225, 246 };
				byte[] array8 = sha.ComputeHash(this.ᜃ.ᜁ(sprṅ.ᜂ(), array7));
				array8 = this.ᜃ.ᜀ(array8, sprṅ.ᜁ(), 0);
				byte[] array9 = this.ᜀ(sprṅ.ᜀ());
				sprὅ.ᜀ(this.ᜀ(array9, sprṅ.ᜁ(), array5, array8));
				byte[] array10 = this.ᜀ(A_0, A_1, sprṅ, array5);
				HMACSHA1 hmacsha = new HMACSHA1();
				hmacsha.Key = this.ᜃ.ᜀ(array9, sprṅ.ᜀ(), 0);
				byte[] array11 = new byte[] { 160, 103, 127, 2, 178, 44, 132, 51 };
				byte[] array12 = sha.ComputeHash(this.ᜃ.ᜁ(sprṅ.ᜂ(), array11));
				array12 = this.ᜃ.ᜀ(array12, sprṅ.ᜁ(), 0);
				sprὅ.ᜁ(this.ᜀ(hmacsha.ComputeHash(array10), sprṅ.ᜁ(), array5, array12));
				spr_u2.ᜀ(spr_u);
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						for (;;)
						{
							((IDisposable)spr_u).Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0346;
							}
						}
						IL_0346:
						if (false)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_0355;
					}
					if (spr_u == null)
					{
						break;
					}
					num2 = 1;
				}
				IL_0355:;
			}
			return;
		}
		}
	}

	// Token: 0x060038BC RID: 14524 RVA: 0x00350700 File Offset: 0x0034F700
	private byte[] ᜀ(Stream A_0, spr\u2547 A_1, sprṅ A_2, byte[] A_3)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			byte[] array = BitConverter.GetBytes(A_0.Length);
			SHA1 sha = new SHA1Managed();
			spr\u2578 spr_u = A_1.ᜀ(ClipboardData.b("⩮ὰ\u1072ݴ\u0e76ॸ\u0f7a\u187c᭾톀\ue282\ue684\uec86\ue888\uec8a\ue88c", num));
			try
			{
				for (;;)
				{
					int num2 = (int)(A_0.Length / 4096L);
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00DF:
						num3 = 1;
						break;
					default:
						if (false)
						{
						}
						num3 = 3;
						break;
					}
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_01B0;
						case 1:
							spr_u.Write(array, 0, array.Length);
							num3 = 0;
							continue;
						case 2:
							goto IL_00CB;
						case 3:
							if (A_0.Length % 4096L != 0L)
							{
								num3 = 4;
								continue;
							}
							goto IL_00F0;
						case 4:
							num2++;
							num3 = 5;
							continue;
						case 5:
							goto IL_00F0;
						case 6:
						{
							if (num4 >= num2)
							{
								goto IL_00DF;
							}
							int num5 = Math.Min(4096, (int)(A_0.Length - (long)(num4 * 4096)));
							byte[] array2 = new byte[num5];
							byte[] array3 = new byte[num5];
							A_0.Read(array2, 0, num5);
							byte[] array4 = sha.ComputeHash(this.ᜃ.ᜁ(A_2.ᜂ(), BitConverter.GetBytes(num4)));
							array3 = this.ᜀ(array2, A_2.ᜁ(), A_3, array4);
							array = this.ᜃ.ᜁ(array, array3);
							num4++;
							num3 = 7;
							continue;
						}
						case 7:
							goto IL_00CB;
						}
						break;
						IL_00CB:
						num3 = 6;
						continue;
						IL_00F0:
						num4 = 0;
						num3 = 2;
					}
				}
				IL_01B0:;
			}
			finally
			{
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						((IDisposable)spr_u).Dispose();
						num3 = 1;
						continue;
					case 1:
						goto IL_01ED;
					}
					if (spr_u == null)
					{
						break;
					}
					num3 = 0;
				}
				IL_01ED:;
			}
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x060038BD RID: 14525 RVA: 0x0035092C File Offset: 0x0034F92C
	private void ᜀ(sprṅ A_0)
	{
		int num = 17;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.ᜂ(16);
		A_0.ᜃ(16);
		A_0.ᜀ(128);
		A_0.ᜁ(20);
		A_0.ᜁ(ClipboardData.b("㙶㱸⡺", num));
		A_0.ᜀ(ClipboardData.b("㑶ᅸ\u1a7aᑼᅾ\ue880\ued82\ue284쪆\ue688\uef8a\ue88c첎펐킒", num));
		A_0.ᜂ(ClipboardData.b("⑶ㅸ㩺䱼", num));
	}

	// Token: 0x060038BE RID: 14526 RVA: 0x003509D0 File Offset: 0x0034F9D0
	private void ᜀ(sprḞ A_0)
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		A_0.ᜀ(100000);
		A_0.ᜃ(16);
		A_0.ᜄ(16);
		A_0.ᜁ(128);
		A_0.ᜂ(20);
		A_0.ᜁ(ClipboardData.b("⭩⥫㵭", num));
		A_0.ᜀ(ClipboardData.b("⥩ѫ\u0f6d\u196fᱱᵳᡵί㝹፻\u1a7d\ue57f솁욃얅", num));
		A_0.ᜂ(ClipboardData.b("㥩⑫⽭䅯", num));
	}

	// Token: 0x060038BF RID: 14527 RVA: 0x00350A80 File Offset: 0x0034FA80
	private void ᜄ(spr\u2547 A_0)
	{
		int num = 18;
		int num2 = 1;
		for (;;)
		{
			spr\u2547 spr_u;
			switch (num2)
			{
			case 0:
				goto IL_003B;
			case 2:
				try
				{
					this.ᜁ(spr_u);
					this.ᜂ(spr_u);
					this.ᜃ(spr_u);
					this.ᜀ(spr_u);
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
							goto IL_00B4;
						case 1:
							for (;;)
							{
								spr_u.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_00A6;
								}
							}
							IL_00A6:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00B4:;
				}
				goto IL_00B7;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00B7:
			spr_u = A_0.ᜄ(ClipboardData.b("繷㹹ᵻ\u0a7d\ue17f톁\uf483\ue785\ueb87\uef89ﾋ", num));
			num2 = 2;
		}
		IL_003B:
		throw new ArgumentNullException(ClipboardData.b("\u0a77ᕹ፻\u0a7d", num));
	}

	// Token: 0x060038C0 RID: 14528 RVA: 0x00350B98 File Offset: 0x0034FB98
	private void ᜃ(spr\u2547 A_0)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			spr\u2578 spr_u;
			switch (num2)
			{
			case 0:
				goto IL_0038;
			case 2:
				try
				{
					sprᣳ sprᣳ = new sprᣳ();
					sprᣳ.ᜀ(spr_u);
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
							for (;;)
							{
								((IDisposable)spr_u).Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_0094;
								}
							}
							IL_0094:
							if (false)
							{
							}
							num2 = 1;
							continue;
						case 1:
							goto IL_00A2;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_00A2:;
				}
				goto IL_00A5;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00A5:
			spr_u = A_0.ᜀ(ClipboardData.b("⍴ቶ\u0b78ࡺᑼၾ\uef80", num));
			num2 = 2;
		}
		IL_0038:
		throw new ArgumentNullException(ClipboardData.b("ᅴᙶ൸\u1a7a\u2e7c\u0f7e\ue080\ue082\ue084\uf486", num));
	}

	// Token: 0x060038C1 RID: 14529 RVA: 0x00350CA0 File Offset: 0x0034FCA0
	private void ᜂ(spr\u2547 A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			spr\u2547 spr_u = A_0.ᜄ(ClipboardData.b("㍦᭨੪\u036cᱮᝰᱲݴ\u1a76へᕺ᭼ၾ", num));
			try
			{
				spr\u2547 spr_u2 = spr_u.ᜄ(ClipboardData.b("㑦ᵨᥪɬŮᙰ㙲᭴ᑶ\u0b78ɺർ\u0b7e\ue880\uec82\ueb84펆ﮈ\uea8a\ue38cﲎ\uf790ﲒ\ue794殺", num));
				try
				{
					spr\u2578 spr_u3 = spr_u2.ᜀ(ClipboardData.b("慦㥨ᥪѬɮၰŲ\u0c74", num));
					try
					{
						sprᯗ sprᯗ = new sprᯗ();
						sprᯗ.ᜀ(1);
						sprᯗ.ᜁ(ClipboardData.b("ᱦ⽨\u2d6a呬\u2e6e䉰㕲䕴䑶呸乺䭼㩾잀꺂놄놆뢈뢊ꂌ춎햐힒ꂔ몖겘\uda9aꦜ꺞\ue2a0銢\ue1a4鞦麨馪馬馮첰", num));
						sprᯗ.ᜀ(ClipboardData.b("⩦hࡪὬnɰᱲ፴Ͷ坸㡺ቼᅾ\uf580\ue282\uec84\ue986\uec88力ꎌ쪎ﾐ\uf092\ue794\uee96\ue998\uef9a\uf49c\uf09e쾠\uf7a2\ud7a4욦잨\ud8aa쮬삮쎰\udeb2", num));
						sprᯗ.ᜂ(1);
						sprᯗ.ᜁ(1);
						sprᯗ.ᜃ(1);
						sprᯗ.ᜀ(spr_u3);
						spr\u1D52 spr_u1D = new spr\u1D52();
						spr_u1D.ᜀ(string.Empty);
						spr_u1D.ᜀ(spr_u3);
					}
					finally
					{
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_010F;
							case 1:
								((IDisposable)spr_u3).Dispose();
								num2 = 0;
								continue;
							}
							if (spr_u3 == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_010F:;
					}
				}
				finally
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							spr_u2.Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_014F;
						}
						if (spr_u2 == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_014F:;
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
						for (;;)
						{
							spr_u.Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_01A4;
							}
						}
						IL_01A4:
						if (false)
						{
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_01B3;
					}
					if (true)
					{
					}
					if (spr_u == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_01B3:;
			}
			return;
		}
		}
	}

	// Token: 0x060038C2 RID: 14530 RVA: 0x00350EB0 File Offset: 0x0034FEB0
	private void ᜁ(spr\u2547 A_0)
	{
		int num = 16;
		spr\u2547 spr_u = A_0.ᜄ(ClipboardData.b("㉵\u1977\u0e79ᵻ\u2d7d\uf07f\ue381\ue783\ue385솇\ue489\uea8b\ue18d", num));
		try
		{
			spr\u2578 spr_u2 = spr_u.ᜀ(ClipboardData.b("╵౷ࡹ፻ၽ\ue77f잁\uea83\ue585慎\uf389ﲋ揄憐\ufd91望튕聯\uee99ﶛ춝킟쎡잣쎥", num));
			try
			{
				spr\u1C3C spr_u1C3C = new spr\u1C3C();
				spr_u1C3C.ᜀ().Add(ClipboardData.b("╵౷ࡹ፻ၽ\ue77f잁\uea83\ue585慎\uf389ﲋ揄憐\ufd91望슕\uea97ﮙ\uf29b\ued9d욟춡횣쮥", num));
				spr_u1C3C.ᜀ(spr_u2);
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B2;
					case 2:
						for (;;)
						{
							((IDisposable)spr_u2).Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_00A4;
							}
						}
						IL_00A4:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					if (spr_u2 == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_00B2:;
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
					spr_u.Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_00EE;
				}
				if (spr_u == null)
				{
					break;
				}
				num2 = 0;
			}
			IL_00EE:;
		}
		if (true)
		{
		}
	}

	// Token: 0x060038C3 RID: 14531 RVA: 0x00350FDC File Offset: 0x0034FFDC
	private void ᜀ(spr\u2547 A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				sprᢳ sprᢳ;
				spr\u2578 spr_u;
				switch (num2)
				{
				case 1:
					goto IL_0053;
				case 2:
					try
					{
						sprᢳ.ᜀ(spr_u);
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
								for (;;)
								{
									((IDisposable)spr_u).Dispose();
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_00AC;
									}
								}
								IL_00AC:
								if (false)
								{
								}
								num2 = 2;
								continue;
							case 2:
								goto IL_00BB;
							}
							if (spr_u == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_00BB:;
					}
					goto IL_00BE;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				IL_00BE:
				sprᢳ = new sprᢳ();
				spr\u226A spr_u226A = new spr\u226A();
				spr\u2105 spr_u2 = new spr\u2105(0, ClipboardData.b("㵷ᑹύ౽勵\uf281\uf083\ue385\uec87\uda89\ued8b\ued8dﮏ\uf391\uf393\uf395", num));
				sprᢳ.ᜀ().Add(spr_u226A);
				spr_u226A.ᜀ().Add(spr_u2);
				spr_u226A.ᜀ(ClipboardData.b("⭷\u0e79\u0e7bᅽ\uee7f\ue581솃\ue885\ueb87\uf889\uf58bﺍ\ue48fﮑﮓ\uf895\udc97ﮙ\ue89bﾝ\uf39f튡얣얥춧", num));
				spr_u = A_0.ᜀ(ClipboardData.b("㱷᭹ࡻώ퍿\uf281\ue583\ue585\ued87잉\ued8bﺍ", num));
				num2 = 2;
			}
			IL_0053:
			throw new ArgumentNullException(ClipboardData.b("ᱷ᭹ࡻώ퍿\uf281\ue583\ue585\ued87黎", num));
		}
		}
	}

	// Token: 0x060038C4 RID: 14532 RVA: 0x00351140 File Offset: 0x00350140
	private byte[] ᜀ(int A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num3;
				byte[] array;
				Random random;
				int num4;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						goto IL_00C4;
					}
					break;
				case 1:
					if (num3 >= A_0)
					{
						num2 = 2;
						continue;
					}
					array[num3] = (byte)random.Next(num4);
					num3++;
					num2 = 5;
					continue;
				case 2:
					return array;
				case 3:
					goto IL_00DE;
				case 5:
					goto IL_007A;
				}
				if (A_0 <= 0)
				{
					num2 = 0;
					continue;
				}
				array = new byte[A_0];
				random = new Random((int)DateTime.Now.Ticks);
				num4 = 256;
				num3 = 0;
				num2 = 3;
				continue;
				IL_00DE:
				num2 = 1;
				continue;
				IL_007A:
				goto IL_00DE;
			}
			IL_00C4:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(ClipboardData.b("ṱᅳᡵί\u0e79ᑻ", num));
		}
		}
	}

	// Token: 0x060038C5 RID: 14533 RVA: 0x00351250 File Offset: 0x00350250
	private byte[] ᜀ(byte[] A_0, int A_1, byte[] A_2, byte[] A_3)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				int num = A_0.Length;
				int num2 = 6;
				for (;;)
				{
					int num3;
					byte[] array3;
					byte[] array4;
					switch (num2)
					{
					case 0:
						goto IL_0182;
					case 1:
						goto IL_0129;
					case 2:
						goto IL_0182;
					case 3:
						return array;
					case 4:
					{
						if (num3 >= num)
						{
							goto IL_00F3;
						}
						byte[] array2;
						Buffer.BlockCopy(array2, num3, array3, 0, A_1);
						num2 = 5;
						continue;
					}
					case 5:
						if (num3 == 0)
						{
							num2 = 7;
							continue;
						}
						array3 = this.ᜃ.ᜂ(array3, array4);
						num2 = 9;
						continue;
					case 6:
					{
						if (num % A_1 != 0)
						{
							num2 = 10;
							continue;
						}
						byte[] array2 = A_0;
						num2 = 2;
						continue;
					}
					case 7:
						array3 = this.ᜃ.ᜂ(array3, A_3);
						num2 = 1;
						continue;
					case 8:
						goto IL_00E2;
					case 9:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F3;
						default:
							if (false)
							{
							}
							goto IL_0129;
						}
						break;
					case 10:
					{
						num = (num / A_1 + 1) * A_1;
						byte[] array2 = this.ᜃ.ᜀ(A_0, num, 0);
						num2 = 0;
						continue;
					}
					case 11:
						goto IL_00E2;
					}
					break;
					IL_00E2:
					num2 = 4;
					continue;
					IL_00F3:
					num2 = 3;
					continue;
					IL_0129:
					spr\u21ED spr_u21ED;
					spr_u21ED.ᜁ(array3, array4);
					Buffer.BlockCopy(array4, 0, array, num3, A_1);
					num3 += A_1;
					num2 = 8;
					continue;
					IL_0182:
					array = new byte[num];
					array3 = new byte[A_1];
					array4 = new byte[A_1];
					spr_u21ED = new spr\u21ED(spr\u21ED.KeySize.Bits128, A_2);
					num3 = 0;
					num2 = 11;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x04002A68 RID: 10856
	private const int ᜀ = 262148;

	// Token: 0x04002A69 RID: 10857
	private const int ᜁ = 64;

	// Token: 0x04002A6A RID: 10858
	private const int ᜂ = 4096;

	// Token: 0x04002A6B RID: 10859
	private spr\u1AED ᜃ = new spr\u1AED();
}
