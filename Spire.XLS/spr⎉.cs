using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003B8 RID: 952
internal class spr\u2389
{
	// Token: 0x06003A52 RID: 14930 RVA: 0x0020CED4 File Offset: 0x0020BED4
	protected spr\u20C3 ᜁ()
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

	// Token: 0x06003A53 RID: 14931 RVA: 0x0020CF18 File Offset: 0x0020BF18
	public virtual Stream ᜀ()
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				spr\u1FDC spr_u1FDC;
				MemoryStream memoryStream;
				switch (num2)
				{
				case 1:
					goto IL_005B;
				case 2:
					try
					{
						for (;;)
						{
							int num3;
							int num4;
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
								byte[] array = new byte[8];
								spr_u1FDC.Read(array, 0, 8);
								num3 = BitConverter.ToInt32(array, 0);
								num4 = num3 % this.ᜀ;
								num2 = 2;
								break;
							}
							}
							for (;;)
							{
								int num5;
								switch (num2)
								{
								case 0:
									goto IL_013E;
								case 1:
									num2 = 4;
									continue;
								case 2:
									if (num4 <= 0)
									{
										num2 = 1;
										continue;
									}
									num2 = 3;
									continue;
								case 3:
									num5 = num3 + this.ᜀ - num4;
									goto IL_00FA;
								case 4:
									num5 = num3;
									goto IL_00FA;
								}
								break;
								IL_00FA:
								int num6 = num5;
								byte[] array2 = new byte[num6];
								spr_u1FDC.Read(array2, 0, num6);
								byte[] array3 = spr\u2389.ᜀ(array2, this.ᜄ);
								memoryStream.Write(array3, 0, num3);
								memoryStream.Position = 0L;
								num2 = 0;
							}
						}
						IL_013E:
						return memoryStream;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_017E;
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
						IL_017E:;
					}
					goto IL_0181;
				}
				if (true)
				{
				}
				if (this.ᜄ == null)
				{
					num2 = 1;
					continue;
				}
				IL_0181:
				memoryStream = new MemoryStream();
				spr_u1FDC = this.ᜃ.ᜁ(RecordTableEnumerator.b("Ń⡅⭇㡉㕋㹍\u244f㝑こ\u0655㥗㥙㝛㽝ݟݡ", num));
				num2 = 2;
			}
			IL_005B:
			throw new InvalidOperationException(RecordTableEnumerator.b("\u0d43⡅⭇╉㹋㱍㕏ㅑ⁓癕⡗㭙⽛ⵝ\u175fൡᙣɥ䙧", num));
		}
		}
	}

	// Token: 0x06003A54 RID: 14932 RVA: 0x0020D0FC File Offset: 0x0020C0FC
	public void ᜄ(spr\u20C3 A_0)
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			spr\u20C3 spr_u20C;
			switch (num2)
			{
			case 1:
				goto IL_010D;
			case 2:
				goto IL_0034;
			case 3:
				try
				{
					this.ᜁ(spr_u20C);
					this.ᜂ(spr_u20C);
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
							goto IL_010A;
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
								spr_u20C.Dispose();
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						IL_00CB:
						if (spr_u20C != null)
						{
							num2 = 1;
							continue;
						}
						break;
						goto IL_00CB;
					}
					IL_010A:;
				}
				goto Block_3;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			this.ᜃ = A_0;
			Stream stream = A_0.ᜁ(RecordTableEnumerator.b("縺匼尾㍀㩂㕄㍆⁈⑊⍌\u064e㽐㕒㩔", num));
			num2 = 1;
			continue;
			Block_3:
			try
			{
				IL_010D:
				stream.Position = 0L;
				this.ᜂ = new spr\u2256(stream);
				goto IL_0036;
			}
			finally
			{
				num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						((IDisposable)stream).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_015D;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_015D:;
			}
			return;
			IL_0036:
			spr_u20C = A_0.ᜅ(RecordTableEnumerator.b("㴺礼帾㕀≂ᙄ㝆⡈⡊⡌㱎", num));
			num2 = 3;
		}
		IL_0034:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺䤼倾㍀≂≄≆", num));
	}

	// Token: 0x06003A55 RID: 14933 RVA: 0x0020D288 File Offset: 0x0020C288
	public static bool ᜃ(spr\u20C3 A_0)
	{
		int num = 2;
		if (A_0.ᜃ(RecordTableEnumerator.b("紷吹弻䰽㤿㉁ぃ⽅❇⑉Ջ⁍㙏㵑", num)))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0041;
				}
			}
			IL_0041:
			if (true)
			{
			}
			if (false)
			{
			}
			return A_0.ᜇ(RecordTableEnumerator.b("㸷縹崻䨽ℿᅁ㑃❅⭇⽉㽋", num));
		}
		return false;
	}

	// Token: 0x06003A56 RID: 14934 RVA: 0x0020D2FC File Offset: 0x0020C2FC
	public virtual bool ᜀ(string A_0)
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
		spr\u241D spr_u241D = this.ᜂ.ᜁ();
		this.ᜄ = this.ᜀ(A_0, spr_u241D);
		return this.ᜄ != null;
	}

	// Token: 0x06003A57 RID: 14935 RVA: 0x0020D360 File Offset: 0x0020C360
	private byte[] ᜀ(string A_0, spr\u241D A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A9:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				goto IL_0047;
			}
			byte[] array;
			byte[] array2;
			byte[] array3;
			for (;;)
			{
				IL_0034:
				switch (num)
				{
				case 0:
					return array;
				case 1:
					if (!BiffRecordRaw.CompareArrays(array2, 0, array3, 0, array2.Length))
					{
						num = 2;
						continue;
					}
					return array;
				case 2:
					goto IL_00A5;
				}
				goto IL_0047;
			}
			IL_00A5:
			array = null;
			goto IL_00A9;
			IL_0047:
			byte[] array4 = A_1.ᜁ();
			array = sprṯ.ᜀ(A_0, array4, 16);
			byte[] array5 = spr\u2389.ᜀ(A_1.ᜀ(), array);
			array3 = spr\u2389.ᜀ(A_1.ᜂ(), array);
			SHA1 sha = new SHA1CryptoServiceProvider();
			array2 = sha.ComputeHash(array5);
			num = 1;
			goto IL_0034;
		}
		}
	}

	// Token: 0x06003A58 RID: 14936 RVA: 0x0020D42C File Offset: 0x0020C42C
	private static byte[] ᜀ(byte[] A_0, byte[] A_1)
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
		spr\u1C4C spr_u1C4C = new spr\u1C4C(spr\u1C4C.KeySize.Bits128, A_1);
		return sprṯ.ᜀ(A_0, new sprṯ.ᜀ(spr_u1C4C.ᜀ), A_1.Length);
	}

	// Token: 0x06003A59 RID: 14937 RVA: 0x0020D484 File Offset: 0x0020C484
	private void ᜂ(spr\u20C3 A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				List<spr\u2340> list = this.ᜁ.ᜀ();
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					spr\u20C3 spr_u20C3;
					switch (num2)
					{
					case 0:
						goto IL_005F;
					case 1:
					{
						if (list.Count != 1)
						{
							num2 = 0;
							continue;
						}
						spr\u2340 spr_u = list[0];
						string text = spr_u.ᜁ();
						string text2 = null;
						spr\u20C3 spr_u20C = A_0.ᜅ(RecordTableEnumerator.b("Ʌ⥇㹉ⵋᵍ⁏㍑㝓㍕ᅗ㑙㩛ㅝ", num));
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_0181;
					case 3:
						try
						{
							string text2;
							spr\u20C3 spr_u20C2 = spr_u20C3.ᜅ(text2);
							try
							{
								this.ᜀ(spr_u20C2);
							}
							finally
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0139;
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
											spr_u20C2.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
									IL_00FE:
									if (spr_u20C2 != null)
									{
										num2 = 1;
										continue;
									}
									break;
									goto IL_00FE;
								}
								IL_0139:;
							}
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
									goto IL_017E;
								case 1:
									spr_u20C3.Dispose();
									num2 = 0;
									continue;
								}
								if (spr_u20C3 == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_017E:;
						}
						goto Block_3;
					}
					break;
					Block_3:
					try
					{
						IL_0181:
						string text;
						spr\u20C3 spr_u20C;
						Stream stream = spr_u20C.ᜁ(text);
						try
						{
							for (;;)
							{
								spr\u234F spr_u234F = new spr\u234F(stream);
								List<string> list2 = spr_u234F.ᜀ();
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01EA;
									case 1:
										goto IL_01D0;
									case 2:
									{
										if (list2.Count != 1)
										{
											num2 = 1;
											continue;
										}
										string text2 = list2[0];
										num2 = 0;
										continue;
									}
									}
									break;
								}
							}
							IL_01D0:
							throw new InvalidDataException();
							IL_01EA:;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0229;
								case 2:
									((IDisposable)stream).Dispose();
									num2 = 0;
									continue;
								}
								if (stream == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_0229:;
						}
						goto IL_0061;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							spr\u20C3 spr_u20C;
							switch (num2)
							{
							case 0:
								goto IL_026E;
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
						IL_026E:;
					}
					return;
					IL_0061:
					spr_u20C3 = A_0.ᜅ(RecordTableEnumerator.b("ቅ㩇⭉≋㵍㙏㵑♓㭕ᅗ㑙㩛ㅝ", num));
					num2 = 3;
				}
			}
			IL_005F:
			throw new InvalidDataException();
		}
	}

	// Token: 0x06003A5A RID: 14938 RVA: 0x0020D738 File Offset: 0x0020C738
	private void ᜁ(spr\u20C3 A_0)
	{
		int num = 10;
		int num2 = 1;
		for (;;)
		{
			spr\u1FDC spr_u1FDC;
			switch (num2)
			{
			case 0:
				try
				{
					this.ᜁ = new spr\u1AB4(spr_u1FDC);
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
							((IDisposable)spr_u1FDC).Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_007D;
						}
						if (spr_u1FDC == null)
						{
							break;
						}
						num2 = 0;
					}
					IL_007D:;
				}
				goto IL_0080;
			case 1:
				IL_0011:
				break;
			case 2:
				goto IL_0030;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_0080:
			spr_u1FDC = A_0.ᜁ(RecordTableEnumerator.b("п⍁ぃ❅ᭇ㩉ⵋⵍ㕏ὑ㕓♕", num));
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0011;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = 0;
				break;
			}
		}
		IL_0030:
		throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⍁ぃ❅ᭇ㩉ⵋⵍ㕏⅑", num));
	}

	// Token: 0x06003A5B RID: 14939 RVA: 0x0020D83C File Offset: 0x0020C83C
	private void ᜀ(spr\u20C3 A_0)
	{
		int num = 16;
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
			Stream stream = A_0.ᜁ(RecordTableEnumerator.b("䁅ᡇ㡉╋⍍ㅏ⁑ⵓ", num));
			try
			{
				new spr\u1932(stream);
				new sprộ(stream);
			}
			finally
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0095;
					case 2:
						((IDisposable)stream).Dispose();
						num2 = 0;
						continue;
					}
					if (stream == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_0095:;
			}
			break;
		}
		}
	}

	// Token: 0x04001964 RID: 6500
	private int ᜀ = 16;

	// Token: 0x04001965 RID: 6501
	private spr\u1AB4 ᜁ;

	// Token: 0x04001966 RID: 6502
	protected spr\u2256 ᜂ;

	// Token: 0x04001967 RID: 6503
	private spr\u20C3 ᜃ;

	// Token: 0x04001968 RID: 6504
	protected byte[] ᜄ;
}
