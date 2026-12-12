using System;
using System.IO;
using System.Security.Cryptography;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200024C RID: 588
internal class spr\u237F
{
	// Token: 0x06002387 RID: 9095 RVA: 0x0014C2F0 File Offset: 0x0014B2F0
	public virtual void ᜀ(Stream A_0, string A_1, spr\u20C3 A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_015C;
				case 1:
					if (A_1 != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_008B;
				case 2:
					goto IL_0051;
				case 3:
				{
					if (A_1.Length == 0)
					{
						num2 = 4;
						continue;
					}
					byte[] array = this.ᜁ(A_2, A_1);
					this.ᜀ(A_2);
					spr\u1FDC spr_u1FDC = A_2.ᜀ(RecordTableEnumerator.b("\u0345♇⥉㹋㝍⁏♑ㅓ㉕ࡗ㭙㽛㕝şաţ", num));
					num2 = 6;
					continue;
				}
				case 4:
					goto IL_017F;
				case 6:
					try
					{
						long length = A_0.Length;
						byte[] bytes = BitConverter.GetBytes(length);
						spr\u1FDC spr_u1FDC;
						spr_u1FDC.Write(bytes, 0, 8);
						byte[] array;
						this.ᜀ(A_0, array, spr_u1FDC);
						return;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							spr\u1FDC spr_u1FDC;
							switch (num2)
							{
							case 0:
								goto IL_0159;
							case 1:
								((IDisposable)spr_u1FDC).Dispose();
								num2 = 0;
								continue;
							}
							IL_0120:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0120;
							default:
								if (false)
								{
								}
								if (spr_u1FDC == null)
								{
									goto IL_015B;
								}
								num2 = 1;
								break;
							}
						}
						IL_0159:
						IL_015B:;
					}
					goto IL_015C;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 1;
				continue;
				IL_015C:
				num2 = 3;
			}
			IL_0051:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("≅⥇㹉ⵋ", num));
			IL_008B:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㙅⥇㥉㽋㥍㽏⁑こ", num));
			IL_017F:
			goto IL_008B;
		}
		}
	}

	// Token: 0x06002388 RID: 9096 RVA: 0x0014C494 File Offset: 0x0014B494
	private void ᜀ(spr\u20C3 A_0)
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			spr\u20C3 spr_u20C;
			switch (num2)
			{
			case 1:
				goto IL_003B;
			case 2:
				try
				{
					this.ᜄ(spr_u20C);
					this.ᜂ(spr_u20C);
					this.ᜃ(spr_u20C);
					this.ᜁ(spr_u20C);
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
							spr_u20C.Dispose();
							num2 = 0;
							continue;
						}
						IL_007D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007D;
						default:
							if (false)
							{
							}
							if (spr_u20C == null)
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
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_00B7:
			spr_u20C = A_0.ᜄ(RecordTableEnumerator.b("ㄶ紸娺䤼帾ቀ㍂⑄⑆ⱈ㡊", num));
			num2 = 2;
		}
		IL_003B:
		throw new ArgumentNullException(RecordTableEnumerator.b("䔶嘸吺䤼", num));
	}

	// Token: 0x06002389 RID: 9097 RVA: 0x0014C5AC File Offset: 0x0014B5AC
	protected void ᜃ(spr\u20C3 A_0)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			spr\u1FDC spr_u1FDC;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				try
				{
					spr\u252F spr_u252F = new spr\u252F();
					spr_u252F.ᜀ(spr_u1FDC);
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
							((IDisposable)spr_u1FDC).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_009A;
						}
						IL_0063:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0063;
						default:
							if (false)
							{
							}
							if (spr_u1FDC == null)
							{
								goto IL_009C;
							}
							num2 = 1;
							break;
						}
					}
					IL_009A:
					IL_009C:;
				}
				goto IL_009D;
			case 1:
				goto IL_0030;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_009D:
			spr_u1FDC = A_0.ᜀ(RecordTableEnumerator.b("ᘿ❁㙃㕅ⅇ╉≋", num));
			num2 = 0;
		}
		IL_0030:
		throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⍁ぃ❅ᭇ㩉ⵋⵍ㕏⅑", num));
	}

	// Token: 0x0600238A RID: 9098 RVA: 0x0014C6B4 File Offset: 0x0014B6B4
	protected void ᜂ(spr\u20C3 A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			spr\u20C3 spr_u20C = A_0.ᜄ(RecordTableEnumerator.b("漺似帾⽀あ⍄⡆㭈♊ьⅎ㝐㱒", num));
			goto IL_002E;
			try
			{
				for (;;)
				{
					IL_002E:
					spr\u20C3 spr_u20C2 = spr_u20C.ᜄ(RecordTableEnumerator.b("栺䤼䴾⹀ⵂ≄Ɇ❈⡊㽌㙎⅐❒㱔㡖㝘ཚ⽜㹞འ\u1062\u0364ࡦ᭨٪", num));
					try
					{
						spr\u1FDC spr_u1FDC = spr_u20C2.ᜀ(RecordTableEnumerator.b("㴺洼䴾⡀⹂⑄㕆え", num));
						try
						{
							spr\u1932 spr_u = new spr\u1932();
							spr_u.ᜀ(1);
							spr_u.ᜁ(RecordTableEnumerator.b("䀺笼社础ɂ癄ņ祈硊恌穎材ᙒፔ穖浘浚汜汞䱠ⅢⅤ⍦屨䙪塬\u2e6e䕰䉲㙴䙶㵸䭺䩼䵾떀떂\uf884", num));
							spr_u.ᜀ(RecordTableEnumerator.b("瘺吼尾㍀ⱂ㙄⡆⽈㽊捌\u0c4e㹐㵒⅔㙖じ㕚㡜ⵞ你♢\u0b64Ѧ᭨ቪᵬ\u1b6eᡰᱲ᭴⍶\u0b78\u1a7a፼౾\ue780\uec82\uf784\uea86", num));
							spr_u.ᜂ(1);
							spr_u.ᜁ(1);
							spr_u.ᜃ(1);
							spr_u.ᜀ(spr_u1FDC);
							sprộ sprộ = new sprộ();
							sprộ.ᜀ(RecordTableEnumerator.b("稺砼氾灀煂組", num));
							sprộ.ᜀ(spr_u1FDC);
						}
						finally
						{
							int num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_010E;
								case 1:
									((IDisposable)spr_u1FDC).Dispose();
									num2 = 0;
									continue;
								}
								if (spr_u1FDC == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_010E:;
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
								goto IL_014E;
							case 2:
								spr_u20C2.Dispose();
								num2 = 1;
								continue;
							}
							if (spr_u20C2 == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_014E:;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0167;
					}
				}
				IL_0167:
				if (false)
				{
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
						goto IL_01AA;
					case 2:
						spr_u20C.Dispose();
						num2 = 0;
						continue;
					}
					if (spr_u20C == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_01AA:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600238B RID: 9099 RVA: 0x0014C8CC File Offset: 0x0014B8CC
	protected void ᜄ(spr\u20C3 A_0)
	{
		int num = 7;
		spr\u20C3 spr_u20C = A_0.ᜄ(RecordTableEnumerator.b("礼帾㕀≂ᙄ㝆⡈⡊⡌\u064e㽐㕒㩔", num));
		try
		{
			spr\u1FDC spr_u1FDC = spr_u20C.ᜀ(RecordTableEnumerator.b("渼䬾㍀ⱂ⭄⁆\u0c48╊⹌㵎⡐⍒⅔㹖㙘㕚ᥜ㹞ᕠɢ㙤ᝦࡨࡪ\u086c", num));
			try
			{
				spr\u234F spr_u234F = new spr\u234F();
				spr_u234F.ᜀ().Add(RecordTableEnumerator.b("渼䬾㍀ⱂ⭄⁆\u0c48╊⹌㵎⡐⍒⅔㹖㙘㕚ड़ⵞ`\u0d62ᙤŦ٨ᥪl", num));
				spr_u234F.ᜀ(spr_u1FDC);
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0096;
					case 2:
						((IDisposable)spr_u1FDC).Dispose();
						num2 = 0;
						continue;
					}
					if (spr_u1FDC == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_0096:;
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
					spr_u20C.Dispose();
					num2 = 2;
					continue;
				case 2:
					goto IL_00F6;
				}
				IL_00B7:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B7;
				default:
					if (false)
					{
					}
					if (spr_u20C == null)
					{
						goto IL_00F8;
					}
					num2 = 1;
					break;
				}
			}
			IL_00F6:
			IL_00F8:;
		}
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x0014C9F8 File Offset: 0x0014B9F8
	protected void ᜁ(spr\u20C3 A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				spr\u1AB4 spr_u1AB;
				spr\u1FDC spr_u1FDC;
				switch (num2)
				{
				case 0:
					goto IL_0049;
				case 2:
					try
					{
						spr_u1AB.ᜀ(spr_u1FDC);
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
								goto IL_00B1;
							case 2:
								((IDisposable)spr_u1FDC).Dispose();
								num2 = 1;
								continue;
							}
							IL_0078:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0078;
							default:
								if (false)
								{
								}
								if (spr_u1FDC == null)
								{
									goto IL_00B3;
								}
								num2 = 2;
								break;
							}
						}
						IL_00B1:
						IL_00B3:;
					}
					goto IL_00B4;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				IL_00B4:
				spr_u1AB = new spr\u1AB4();
				spr\u2340 spr_u = new spr\u2340();
				spr\u22B9 spr_u22B = new spr\u22B9(0, RecordTableEnumerator.b("\u0741⩃╅㩇㍉㱋㩍㕏㙑ѓ㝕㭗ㅙ㵛㥝՟", num));
				spr_u1AB.ᜀ().Add(spr_u);
				spr_u.ᜀ().Add(spr_u22B);
				spr_u.ᜀ(RecordTableEnumerator.b("ᅁぃ㑅❇⑉⭋\u0b4d㹏ㅑ♓⽕⡗⹙㕛ㅝ\u0e5f♡գብ१㥩ᱫ\u0f6d፯\u1771", num));
				spr_u1FDC = A_0.ᜀ(RecordTableEnumerator.b("ف╃㉅⥇᥉㱋⽍㍏㝑ᥓ㝕⡗", num));
				num2 = 2;
			}
			IL_0049:
			throw new ArgumentNullException(RecordTableEnumerator.b("♁╃㉅⥇᥉㱋⽍㍏㝑❓", num));
		}
		}
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x0014CB5C File Offset: 0x0014BB5C
	protected virtual byte[] ᜁ(spr\u20C3 A_0, string A_1)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			byte[] array = this.ᜀ(16);
			byte[] array2 = sprṯ.ᜀ(A_1, array, 16);
			byte[] array3 = this.ᜀ(16);
			SHA1 sha = new SHA1CryptoServiceProvider();
			spr\u1FDC spr_u1FDC = A_0.ᜀ(RecordTableEnumerator.b("\u0c48╊⹌㵎⡐⍒⅔㹖㙘㕚ᑜㅞݠ\u0c62", num));
			try
			{
				for (;;)
				{
					spr\u2256 spr_u = new spr\u2256();
					spr_u.ᜁ(131075);
					spr_u.ᜀ(36);
					spr\u21E7 spr_u21E = spr_u.ᜀ();
					spr_u21E.ᜄ(36);
					spr_u21E.ᜅ(26126);
					spr_u21E.ᜁ(32772);
					spr_u21E.ᜆ(128);
					spr_u21E.ᜃ(24);
					spr_u21E.ᜀ(0);
					spr_u21E.ᜂ(0);
					spr_u21E.ᜀ(RecordTableEnumerator.b("ш≊⹌㵎㹐⁒㩔ㅖⵘ筚ᡜㅞॠɢ\u0b64Ѧ౨ཪ䵬㵮≰㉲啴ᙶ\u1778ὺ嵼㹾쒀킂ꖄ쒆ﮈ\uf28aﶌﮎﺐ\uf492\ue794\uf696\ue998\uf39a\uf49cﲞ膠\uf3a2\ud7a4좦\udfa8슪즬쪮쎰鎲鶴\ue7b6쮸풺즼킾뗀뫂뗄ꋆ\ue0c8", num));
					spr\u241D spr_u241D = spr_u.ᜁ();
					spr_u241D.ᜁ(array);
					spr_u241D.ᜂ(this.ᜀ(array3, array2));
					byte[] array4 = sha.ComputeHash(array3);
					int num2 = array4.Length % 16;
					spr_u241D.ᜀ(array4.Length);
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							IL_013D:
							if (num2 != 0)
							{
								num3 = 1;
								continue;
							}
							goto IL_0170;
						case 1:
							array4 = sprṯ.ᜀ(array4, new byte[16 - num2]);
							num3 = 2;
							continue;
						case 2:
							goto IL_0170;
						case 3:
							goto IL_01B1;
						}
						break;
						IL_0170:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013D;
						default:
							if (false)
							{
							}
							spr_u241D.ᜀ(this.ᜀ(array4, array2));
							spr_u.ᜀ(spr_u1FDC);
							num3 = 3;
							break;
						}
					}
				}
				IL_01B1:;
			}
			finally
			{
				int num3 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num3)
					{
					case 0:
						goto IL_01F8;
					case 1:
						((IDisposable)spr_u1FDC).Dispose();
						num3 = 0;
						continue;
					}
					if (spr_u1FDC == null)
					{
						break;
					}
					num3 = 1;
				}
				IL_01F8:;
			}
			return array2;
		}
		}
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x0014CD84 File Offset: 0x0014BD84
	protected byte[] ᜀ(int A_0)
	{
		int num = 6;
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
				{
					byte[] array;
					return array;
				}
				case 1:
					goto IL_00CC;
				case 2:
				{
					int num3;
					if (num3 >= A_0)
					{
						num2 = 0;
						continue;
					}
					byte[] array;
					Random random;
					int num4;
					array[num3] = (byte)random.Next(num4);
					num3++;
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_00CC;
				case 5:
					goto IL_006A;
				}
				if (A_0 > 0)
				{
					byte[] array = new byte[A_0];
					Random random = new Random((int)DateTime.Now.Ticks);
					int num4 = 256;
					int num3 = 0;
					num2 = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				IL_00CC:
				if (true)
				{
				}
				num2 = 2;
			}
			IL_006A:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倻嬽⸿╁ぃ⹅", num));
		}
		}
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x0014CE94 File Offset: 0x0014BE94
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
		spr\u1C4C spr_u1C4C = new spr\u1C4C(spr\u1C4C.KeySize.Bits128, A_1);
		return sprṯ.ᜀ(A_0, new sprṯ.ᜀ(spr_u1C4C.ᜁ), A_1.Length);
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x0014CEEC File Offset: 0x0014BEEC
	private void ᜀ(Stream A_0, byte[] A_1, Stream A_2)
	{
		for (;;)
		{
			spr\u1C4C spr_u1C4C = new spr\u1C4C(spr\u1C4C.KeySize.Bits128, A_1);
			byte[] array = new byte[16];
			byte[] array2 = new byte[16];
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.Read(array, 0, 16) <= 0)
					{
						num = 2;
						continue;
					}
					spr_u1C4C.ᜁ(array, array2);
					A_2.Write(array2, 0, 16);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 1:
					goto IL_0042;
				case 2:
					return;
				case 3:
					goto IL_004C;
				}
				break;
				IL_004C:
				num = 0;
				continue;
				IL_0042:
				if (true)
				{
				}
				goto IL_004C;
			}
		}
	}

	// Token: 0x04001232 RID: 4658
	internal const int ᜀ = 16;

	// Token: 0x04001233 RID: 4659
	private const int ᜁ = 131075;

	// Token: 0x04001234 RID: 4660
	private const int ᜂ = 36;

	// Token: 0x04001235 RID: 4661
	private const int ᜃ = 26126;

	// Token: 0x04001236 RID: 4662
	private const int ᜄ = 32772;

	// Token: 0x04001237 RID: 4663
	private const int ᜅ = 24;

	// Token: 0x04001238 RID: 4664
	private const string ᜆ = "Microsoft Enhanced RSA and AES Cryptographic Provider (Prototype)";
}
