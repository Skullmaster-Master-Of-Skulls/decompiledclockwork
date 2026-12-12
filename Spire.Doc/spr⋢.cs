using System;
using System.IO;
using System.Security.Cryptography;
using Spire.CompoundFile.Doc;

// Token: 0x020001D1 RID: 465
[CLSCompliant(false)]
internal class spr\u22E2
{
	// Token: 0x0600140F RID: 5135 RVA: 0x0014C2A0 File Offset: 0x0014B2A0
	internal void ᜀ(Stream A_0, string A_1, spr\u2547 A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_008B;
				case 1:
				{
					if (A_1.Length == 0)
					{
						num2 = 6;
						continue;
					}
					byte[] array = this.ᜀ(A_2, A_1);
					this.ᜄ(A_2);
					spr\u2578 spr_u = A_2.ᜀ(ClipboardData.b("㵷ᑹύ౽勵\uf281\uf083\ue385\uec87\uda89\ued8b\ued8dﮏ\uf391\uf393\uf395", num));
					num2 = 4;
					continue;
				}
				case 3:
					goto IL_0152;
				case 4:
					try
					{
						long length = A_0.Length;
						byte[] bytes = BitConverter.GetBytes(length);
						spr\u2578 spr_u;
						spr_u.Write(bytes, 0, 8);
						byte[] array;
						this.ᜀ(A_0, array, spr_u);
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
								goto IL_014F;
							case 2:
								goto IL_013E;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
							{
								IL_013E:
								spr\u2578 spr_u;
								((IDisposable)spr_u).Dispose();
								num2 = 0;
								break;
							}
							default:
							{
								if (false)
								{
								}
								spr\u2578 spr_u;
								if (spr_u == null)
								{
									goto IL_0151;
								}
								num2 = 2;
								break;
							}
							}
						}
						IL_014F:
						IL_0151:;
					}
					goto IL_0152;
				case 5:
					goto IL_0051;
				case 6:
					goto IL_017F;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
				IL_0152:
				num2 = 1;
			}
			IL_0051:
			if (true)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("ᱷ᭹ࡻώ", num));
			IL_008B:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ࡷ᭹\u0f7bൽ\uf77f\ued81\uf683\ue285", num));
			IL_017F:
			goto IL_008B;
		}
		}
	}

	// Token: 0x06001410 RID: 5136 RVA: 0x0014C444 File Offset: 0x0014B444
	private void ᜄ(spr\u2547 A_0)
	{
		int num = 0;
		int num2 = 0;
		for (;;)
		{
			spr\u2547 spr_u;
			switch (num2)
			{
			case 1:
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
							goto IL_00A4;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_00A4:
							spr_u.Dispose();
							num2 = 0;
							break;
						default:
							if (false)
							{
							}
							if (spr_u == null)
							{
								goto IL_00B6;
							}
							num2 = 1;
							break;
						}
					}
					IL_00B4:
					IL_00B6:;
				}
				goto IL_00B7;
			case 2:
				goto IL_003B;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00B7:
			spr_u = A_0.ᜄ(ClipboardData.b("恥Ⱨ୩ᡫ\u0f6d⍯ɱᕳᕵᵷॹ", num));
			num2 = 1;
		}
		IL_003B:
		throw new ArgumentNullException(ClipboardData.b("ᑥݧթᡫ", num));
	}

	// Token: 0x06001411 RID: 5137 RVA: 0x0014C55C File Offset: 0x0014B55C
	private void ᜃ(spr\u2547 A_0)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			spr\u2578 spr_u;
			switch (num2)
			{
			case 0:
				goto IL_0030;
			case 1:
				if (true)
				{
				}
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
							goto IL_008A;
						case 1:
							goto IL_009A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_008A:
							((IDisposable)spr_u).Dispose();
							num2 = 1;
							break;
						default:
							if (false)
							{
							}
							if (spr_u == null)
							{
								goto IL_009C;
							}
							num2 = 0;
							break;
						}
					}
					IL_009A:
					IL_009C:;
				}
				goto IL_009D;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_009D:
			spr_u = A_0.ᜀ(ClipboardData.b("ⅶᱸॺ\u0e7cᙾ\uee80\ued82", num));
			num2 = 1;
		}
		IL_0030:
		throw new ArgumentNullException(ClipboardData.b("፶ᡸ\u0f7aᱼⱾ\uf180\ue282\ue684\ue286愈", num));
	}

	// Token: 0x06001412 RID: 5138 RVA: 0x0014C664 File Offset: 0x0014B664
	private void ᜂ(spr\u2547 A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2547 spr_u = A_0.ᜄ(ClipboardData.b("❲ݴᙶ\u1778ࡺ᭼ၾ\uf380\uee82첄\ue986\uef88\ue48a", num));
				try
				{
					spr\u2547 spr_u2 = spr_u.ᜄ(ClipboardData.b("\u2072Ŵնᙸᕺ\u1a7c㩾\uef80\ue082\uf784ﺆ麗ﾊ\ue48c\ue08eﾐ잒\ue794\uf696\uf798\ue89aﮜ\uf09e펠캢", num));
					try
					{
						spr\u2578 spr_u3 = spr_u2.ᜀ(ClipboardData.b("畲╴նၸᙺᱼൾ\uf880", num));
						try
						{
							sprᯗ sprᯗ = new sprᯗ();
							sprᯗ.ᜀ(1);
							sprᯗ.ᜁ(ClipboardData.b("ࡲ㍴ㅶ䁸㩺乼㥾놀낂ꢄ늆뾈캊쮌ꊎꖐꖒ꒔꒖뒘\ud99a\ud99c\udb9e钠躢邤\ue6a6鶨骪\ueeac麮\uf5b0莲芴薶趸趺삼", num));
							sprᯗ.ᜀ(ClipboardData.b("㹲ᱴᑶ\u0b78ᑺ\u0e7cၾ\ue780\uf782ꮄ쒆\ue688\ue58a歷\uee8e\uf890ﶒ\uf094\ue596래\ude9a\uf39cﲞ펠\udaa2햤펦삨쒪쎬ﮮ쎰튲\udbb4쒶\udfb8풺쾼튾", num));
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
							int num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)spr_u3).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_0105;
								}
								if (spr_u3 == null)
								{
									break;
								}
								num2 = 0;
							}
							IL_0105:;
						}
					}
					finally
					{
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_0145;
							case 2:
								spr_u2.Dispose();
								num2 = 1;
								continue;
							}
							if (spr_u2 == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_0145:;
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
							goto IL_0185;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0185:;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06001413 RID: 5139 RVA: 0x0014C874 File Offset: 0x0014B874
	private void ᜁ(spr\u2547 A_0)
	{
		int num = 9;
		spr\u2547 spr_u = A_0.ᜄ(ClipboardData.b("⭮ၰݲᑴ⑶ॸ\u1a7aṼ\u1a7e좀\ued82\ue384\ue886", num));
		goto IL_0020;
		try
		{
			for (;;)
			{
				IL_0020:
				spr\u2578 spr_u2 = spr_u.ᜀ(ClipboardData.b("㱮հŲ\u1a74\u1976Ṹ㹺፼᱾\uf380廒\uf584\uf386\ue088\ue48a\ue38c쮎\uf090\ue792\uf494쒖\ue998漢ﺜ爵", num));
				try
				{
					spr\u1C3C spr_u1C3C = new spr\u1C3C();
					spr_u1C3C.ᜀ().Add(ClipboardData.b("㱮հŲ\u1a74\u1976Ṹ㹺፼᱾\uf380廒\uf584\uf386\ue088\ue48a\ue38c\udb8e\ue390\uf292ﮔ\ue496ﾘ\uf49a\uef9c\uf29e", num));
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
							((IDisposable)spr_u2).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_0096;
						}
						if (spr_u2 == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_0096:;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00AF;
				}
			}
			IL_00AF:
			if (false)
			{
			}
		}
		finally
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					spr_u.Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_00F6;
				}
				if (true)
				{
				}
				if (spr_u == null)
				{
					break;
				}
				num2 = 1;
			}
			IL_00F6:;
		}
	}

	// Token: 0x06001414 RID: 5140 RVA: 0x0014C9A0 File Offset: 0x0014B9A0
	private void ᜀ(spr\u2547 A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				sprᢳ sprᢳ;
				spr\u2578 spr_u;
				switch (num2)
				{
				case 0:
					goto IL_0053;
				case 1:
					try
					{
						sprᢳ.ᜀ(spr_u);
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
								goto IL_00AA;
							case 2:
								goto IL_00BB;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_00AA:
								((IDisposable)spr_u).Dispose();
								num2 = 2;
								break;
							default:
								if (false)
								{
								}
								if (spr_u == null)
								{
									goto IL_00BD;
								}
								num2 = 0;
								break;
							}
						}
						IL_00BB:
						IL_00BD:;
					}
					goto IL_00BE;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				IL_00BE:
				sprᢳ = new sprᢳ();
				spr\u226A spr_u226A = new spr\u226A();
				spr\u2105 spr_u2 = new spr\u2105(0, ClipboardData.b("㍵ᙷ\u1979\u0e7bݽ\uf07f\uf681\ue183\ue285\ud887\ueb89\uef8b\ue58d\uf18f\uf591\uf193", num));
				sprᢳ.ᜀ().Add(spr_u226A);
				spr_u226A.ᜀ().Add(spr_u2);
				spr_u226A.ᜀ(ClipboardData.b("╵౷ࡹ፻ၽ\ue77f잁\uea83\ue585慎\uf389ﲋ揄憐\ufd91望튕聯\uee99ﶛ춝킟쎡잣쎥", num));
				spr_u = A_0.ᜀ(ClipboardData.b("㉵\u1977\u0e79ᵻ\u2d7d\uf07f\ue381\ue783\ue385얇\ueb89ﲋ", num));
				num2 = 1;
			}
			IL_0053:
			throw new ArgumentNullException(ClipboardData.b("ት\u1977\u0e79ᵻ\u2d7d\uf07f\ue381\ue783\ue385ﮇ", num));
		}
		}
	}

	// Token: 0x06001415 RID: 5141 RVA: 0x0014CB04 File Offset: 0x0014BB04
	private byte[] ᜀ(spr\u2547 A_0, string A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			byte[] array = this.ᜀ(16);
			byte[] array2 = this.ᜇ.ᜀ(A_1, array, 16);
			byte[] array3 = this.ᜀ(16);
			SHA1 sha = new SHA1Managed();
			spr\u2578 spr_u = A_0.ᜀ(ClipboardData.b("⥫m፯q൳ٵ౷፹፻ၽ쥿\uec81\ue283\ue985", num));
			try
			{
				for (;;)
				{
					spr\u2505 spr_u2 = new spr\u2505();
					spr_u2.ᜁ(131075);
					spr_u2.ᜀ(36);
					spr\u2258 spr_u3 = spr_u2.ᜃ();
					spr_u3.ᜄ(36);
					spr_u3.ᜅ(26126);
					spr_u3.ᜁ(32772);
					spr_u3.ᜆ(128);
					spr_u3.ᜃ(24);
					spr_u3.ᜀ(0);
					spr_u3.ᜂ(0);
					spr_u3.ᜀ(ClipboardData.b("Ⅻݭ፯q\u1b73յ\u1777ᱹࡻ幽앿\uec81\uec83\ue785\ue687\ue989\ue98b\uea8d낏삑잓힕뢗ﮙ\uf29b瞧肟\ue3a1\ue1a3\uf5a5袧\ue9a9\udeab\ud7ad삯욱\udbb3통쪷\udbb9첻횽\ua9bfꇁ\ue4c3雅뫇ꗉ뫋ꟍ듏럑ꛓ\uf6d5\uf0d7諙껛뇝铟跡郣鿥飧迩엫", num));
					sprẰ sprẰ = spr_u2.ᜁ();
					sprẰ.ᜁ(array);
					sprẰ.ᜂ(this.ᜀ(array3, array2));
					byte[] array4 = sha.ComputeHash(array3);
					int num2 = array4.Length % 16;
					sprẰ.ᜀ(array4.Length);
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							array4 = this.ᜇ.ᜁ(array4, new byte[16 - num2]);
							num3 = 2;
							continue;
						case 1:
							goto IL_0197;
						case 2:
							goto IL_0172;
						case 3:
							if (num2 != 0)
							{
								num3 = 0;
								continue;
							}
							goto IL_0172;
						}
						break;
						IL_0172:
						sprẰ.ᜀ(this.ᜀ(array4, array2));
						spr_u2.ᜀ(spr_u);
						num3 = 1;
					}
				}
				IL_0197:;
			}
			finally
			{
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_01E8;
					case 1:
						goto IL_01FA;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01E8:
						((IDisposable)spr_u).Dispose();
						num3 = 1;
						break;
					default:
						if (false)
						{
						}
						if (spr_u == null)
						{
							goto IL_01FC;
						}
						num3 = 0;
						break;
					}
				}
				IL_01FA:
				IL_01FC:;
			}
			return array2;
		}
		}
	}

	// Token: 0x06001416 RID: 5142 RVA: 0x0014CD38 File Offset: 0x0014BD38
	private byte[] ᜀ(int A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				int num3;
				byte[] array;
				Random random;
				int num4;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B8;
					default:
						if (false)
						{
						}
						goto IL_00CC;
					}
					break;
				case 1:
					if (num3 >= A_0)
					{
						num2 = 4;
						continue;
					}
					array[num3] = (byte)random.Next(num4);
					num3++;
					num2 = 0;
					continue;
				case 2:
					goto IL_004E;
				case 3:
					goto IL_00CC;
				case 4:
					return array;
				}
				if (A_0 <= 0)
				{
					num2 = 2;
					continue;
				}
				array = new byte[A_0];
				random = new Random((int)DateTime.Now.Ticks);
				num4 = 256;
				num3 = 0;
				num2 = 3;
				continue;
				IL_00CC:
				if (true)
				{
				}
				num2 = 1;
			}
			IL_004E:
			IL_00B8:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ṱᅳᡵί\u0e79ᑻ", num));
		}
		}
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0014CE48 File Offset: 0x0014BE48
	private byte[] ᜀ(byte[] A_0, byte[] A_1)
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
		spr\u21ED spr_u21ED = new spr\u21ED(spr\u21ED.KeySize.Bits128, A_1);
		return this.ᜇ.ᜀ(A_0, new spr\u1AED.ᜀ(spr_u21ED.ᜁ), A_1.Length);
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x0014CEA8 File Offset: 0x0014BEA8
	private void ᜀ(Stream A_0, byte[] A_1, Stream A_2)
	{
		for (;;)
		{
			spr\u21ED spr_u21ED = new spr\u21ED(spr\u21ED.KeySize.Bits128, A_1);
			byte[] array = new byte[16];
			byte[] array2 = new byte[16];
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0042;
				case 1:
					goto IL_0042;
				case 2:
					if (A_0.Read(array, 0, 16) <= 0)
					{
						num = 3;
						continue;
					}
					goto IL_0087;
				case 3:
					return;
				}
				break;
				IL_0042:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0087:
					spr_u21ED.ᜁ(array, array2);
					A_2.Write(array2, 0, 16);
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
		}
	}

	// Token: 0x040018F5 RID: 6389
	private const int ᜀ = 16;

	// Token: 0x040018F6 RID: 6390
	private const int ᜁ = 131075;

	// Token: 0x040018F7 RID: 6391
	private const int ᜂ = 36;

	// Token: 0x040018F8 RID: 6392
	private const int ᜃ = 26126;

	// Token: 0x040018F9 RID: 6393
	private const int ᜄ = 32772;

	// Token: 0x040018FA RID: 6394
	private const int ᜅ = 24;

	// Token: 0x040018FB RID: 6395
	private const string ᜆ = "Microsoft Enhanced RSA and AES Cryptographic Provider (Prototype)";

	// Token: 0x040018FC RID: 6396
	private spr\u1AED ᜇ = new spr\u1AED();
}
