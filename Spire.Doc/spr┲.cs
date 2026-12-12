using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Spire.CompoundFile.Doc;

// Token: 0x020002B3 RID: 691
[CLSCompliant(false)]
internal class spr\u2532
{
	// Token: 0x06002548 RID: 9544 RVA: 0x00256AEC File Offset: 0x00255AEC
	internal Stream ᜀ()
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				spr\u2578 spr_u;
				sprṅ sprṅ;
				MemoryStream memoryStream;
				SHA1 sha;
				switch (num2)
				{
				case 1:
					try
					{
						for (;;)
						{
							byte[] array = new byte[8];
							spr_u.Read(array, 0, 8);
							int num3 = BitConverter.ToInt32(array, 0);
							int num4 = num3 % sprṅ.ᜁ();
							num2 = 2;
							for (;;)
							{
								int num6;
								int num5;
								byte[] array2;
								int num7;
								int num8;
								int num9;
								byte[] array4;
								byte[] array5;
								int num10;
								int num11;
								byte[] array7;
								switch (num2)
								{
								case 0:
									num5 = num6 / 4096 + 1;
									goto IL_0266;
								case 1:
									num2 = 7;
									continue;
								case 2:
									if (num4 <= 0)
									{
										num2 = 1;
										continue;
									}
									num2 = 9;
									continue;
								case 3:
									memoryStream.Write(array2, 0, num3);
									memoryStream.Position = 0L;
									num2 = 18;
									continue;
								case 4:
									if (num6 % 4096 != 0)
									{
										num2 = 10;
										continue;
									}
									num2 = 5;
									continue;
								case 5:
									num5 = num6 / 4096;
									goto IL_0266;
								case 6:
								{
									if (num7 >= num8)
									{
										num2 = 3;
										continue;
									}
									num9 = Math.Min(4096, num6 - num7 * 4096);
									byte[] array3 = new byte[num9];
									array4 = new byte[num9];
									Buffer.BlockCopy(array5, num7 * 4096, array3, 0, num9);
									byte[] array6 = sha.ComputeHash(this.ᜅ.ᜁ(sprṅ.ᜂ(), BitConverter.GetBytes(num7)));
									array4 = this.ᜀ(array3, sprṅ.ᜁ(), this.ᜄ, array6, num9);
									num2 = 16;
									continue;
								}
								case 7:
									num10 = num3;
									goto IL_01FF;
								case 8:
									goto IL_0249;
								case 9:
									num10 = num3 + sprṅ.ᜁ() - num4;
									goto IL_01FF;
								case 10:
									num2 = 0;
									continue;
								case 11:
									num11 = num9 - (num6 - num3);
									goto IL_012C;
								case 12:
									num11 = num9;
									goto IL_012C;
								case 13:
									if (!this.ᜀ(array7))
									{
										num2 = 8;
										continue;
									}
									array2 = new byte[num3];
									num2 = 4;
									continue;
								case 14:
									num2 = 12;
									continue;
								case 15:
									goto IL_0199;
								case 16:
									if (num7 != num8 - 1)
									{
										num2 = 14;
										continue;
									}
									num2 = 11;
									continue;
								case 17:
									goto IL_0199;
								case 18:
									goto IL_033A;
								}
								break;
								IL_012C:
								num9 = num11;
								Buffer.BlockCopy(array4, 0, array2, num7 * 4096, num9);
								num7++;
								num2 = 15;
								continue;
								IL_0199:
								num2 = 6;
								continue;
								IL_01FF:
								num6 = num10;
								array5 = new byte[num6];
								spr_u.Read(array5, 0, num6);
								array7 = this.ᜅ.ᜁ(array, array5);
								num2 = 13;
								continue;
								IL_0266:
								num8 = num5;
								num7 = 0;
								num2 = 17;
							}
						}
						IL_0249:
						throw new Exception(ClipboardData.b("㙲᭴ᑶ\u0b78ɺർ\u0b7e\ue480\ue782ꖄ\uf786\ue888\ue88a\ue68c\uee8e\uf690\uf692떔ﺖ\uea98뮚\uf49c\uf19e힠슢즤캦춨", num));
						IL_033A:
						return memoryStream;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)spr_u).Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0360;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							case 1:
								goto IL_0396;
							}
							goto IL_035D;
							IL_0360:
							num2 = 0;
							continue;
							IL_035D:
							if (spr_u != null)
							{
								goto IL_0360;
							}
							break;
						}
						IL_0396:;
					}
					goto IL_0399;
				case 2:
					goto IL_005B;
				}
				if (true)
				{
				}
				if (this.ᜄ == null)
				{
					num2 = 2;
					continue;
				}
				IL_0399:
				memoryStream = new MemoryStream();
				sprṅ = this.ᜂ.ᜁ().ᜁ();
				sha = new SHA1Managed();
				spr_u = this.ᜃ.ᜁ(ClipboardData.b("㙲᭴ᑶ\u0b78ɺർ\u0b7e\ue480\ue782햄\ue686\uea88\ue08a\uec8c\ue88e\uf490", num));
				num2 = 1;
			}
			IL_005B:
			throw new InvalidOperationException(ClipboardData.b("㩲᭴ᑶᙸॺ\u0f7c\u1a7e\ue280\uf782ꖄ\uf786\ue888\uf88aﺌ\uf88eﺐ\ue192\uf194릖", num));
		}
		}
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x00256F0C File Offset: 0x00255F0C
	internal void ᜃ(spr\u2547 A_0)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			spr\u2547 spr_u;
			switch (num2)
			{
			case 0:
				try
				{
					this.ᜁ(spr_u);
					this.ᜂ(spr_u);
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
							goto IL_00EB;
						case 1:
							spr_u.Dispose();
							num2 = 0;
							continue;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00EB:;
				}
				goto Block_3;
			case 1:
				goto IL_003E;
			case 3:
				goto IL_00EE;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			this.ᜃ = A_0;
			Stream stream = A_0.ᜁ(ClipboardData.b("⡬ŮተŲ\u0c74ݶ൸ቺቼᅾ좀\ued82\ue384\ue886", num));
			num2 = 3;
			continue;
			Block_3:
			try
			{
				IL_00EE:
				this.ᜂ = new spr\u2084(stream);
				goto IL_0048;
			}
			finally
			{
				num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0152;
					case 1:
						((IDisposable)stream).Dispose();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011E;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					goto IL_011B;
					IL_011E:
					num2 = 1;
					continue;
					IL_011B:
					if (stream != null)
					{
						goto IL_011E;
					}
					break;
				}
				IL_0152:;
			}
			return;
			IL_0048:
			spr_u = A_0.ᜅ(ClipboardData.b("歬⭮ၰݲᑴ⑶ॸ\u1a7aṼ\u1a7e\uf280", num));
			num2 = 0;
		}
		IL_003E:
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("Ṭ\u1b6eṰŲᑴၶᱸ", num));
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x0025708C File Offset: 0x0025608C
	internal bool ᜀ(string A_0)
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
		sprṅ sprṅ = this.ᜂ.ᜁ().ᜁ();
		sprḞ sprḞ = this.ᜂ.ᜁ().ᜂ().ᜀ();
		byte[] array = new byte[] { 254, 167, 210, 118, 59, 75, 158, 121 };
		byte[] array2 = this.ᜅ.ᜀ(A_0, sprḞ.ᜄ(), array, sprḞ.ᜆ() >> 3, sprḞ.ᜋ());
		byte[] array3 = this.ᜀ(sprḞ.ᜅ(), sprḞ.ᜂ(), array2, sprḞ.ᜄ(), sprḞ.ᜉ());
		byte[] array4 = new byte[] { 215, 170, 15, 109, 48, 97, 52, 78 };
		byte[] array5 = this.ᜅ.ᜀ(A_0, sprḞ.ᜄ(), array4, sprḞ.ᜆ() >> 3, sprḞ.ᜋ());
		byte[] array6 = this.ᜀ(sprḞ.ᜀ(), sprḞ.ᜂ(), array5, sprḞ.ᜄ(), sprḞ.ᜁ());
		SHA1 sha = new SHA1Managed();
		byte[] array7 = sha.ComputeHash(array3);
		bool flag = this.ᜅ.ᜀ(array6, array7);
		byte[] array8 = new byte[] { 20, 110, 11, 231, 171, 172, 208, 214 };
		byte[] array9 = this.ᜅ.ᜀ(A_0, sprḞ.ᜄ(), array8, sprḞ.ᜆ() >> 3, sprḞ.ᜋ());
		this.ᜄ = this.ᜀ(sprḞ.ᜃ(), sprḞ.ᜂ(), array9, sprḞ.ᜄ(), sprṅ.ᜇ() / 8);
		return flag;
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x00257220 File Offset: 0x00256220
	private bool ᜀ(byte[] A_0)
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
		sprṅ sprṅ = this.ᜂ.ᜁ().ᜁ();
		sprὅ sprὅ = this.ᜂ.ᜁ().ᜀ();
		SHA1 sha = new SHA1Managed();
		byte[] array = new byte[] { 95, 178, 173, 1, 12, 185, 225, 246 };
		byte[] array2 = sha.ComputeHash(this.ᜅ.ᜁ(sprṅ.ᜂ(), array));
		array2 = this.ᜅ.ᜀ(array2, sprṅ.ᜁ(), 0);
		byte[] array3 = this.ᜀ(sprὅ.ᜁ(), sprṅ.ᜁ(), this.ᜄ, array2, sprṅ.ᜀ());
		byte[] array4 = new HMACSHA1
		{
			Key = this.ᜅ.ᜀ(array3, sprṅ.ᜀ(), 0)
		}.ComputeHash(A_0);
		byte[] array5 = new byte[] { 160, 103, 127, 2, 178, 44, 132, 51 };
		byte[] array6 = sha.ComputeHash(this.ᜅ.ᜁ(sprṅ.ᜂ(), array5));
		array6 = this.ᜅ.ᜀ(array6, sprṅ.ᜁ(), 0);
		byte[] array7 = this.ᜀ(sprὅ.ᜀ(), sprṅ.ᜁ(), this.ᜄ, array6, sprṅ.ᜀ());
		return this.ᜅ.ᜀ(array4, array7);
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x0025738C File Offset: 0x0025638C
	private byte[] ᜀ(byte[] A_0, int A_1, byte[] A_2, byte[] A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				int num = A_0.Length;
				array = new byte[num];
				byte[] array2 = new byte[A_1];
				byte[] array3 = new byte[A_1];
				byte[] array4 = new byte[A_1];
				spr\u21ED spr_u21ED = new spr\u21ED(spr\u21ED.KeySize.Bits128, A_2);
				int num2 = 0;
				int num3 = 11;
				for (;;)
				{
					byte[] array5;
					switch (num3)
					{
					case 0:
						return array;
					case 1:
						if (array.Length > A_4)
						{
							goto IL_00FA;
						}
						return array;
					case 2:
						num3 = 1;
						continue;
					case 3:
						if (num2 == 0)
						{
							num3 = 8;
							continue;
						}
						Buffer.BlockCopy(array2, 0, array4, 0, A_1);
						num3 = 13;
						continue;
					case 4:
						num = (num / A_1 + 1) * A_1;
						array5 = this.ᜅ.ᜀ(A_0, num, 0);
						num3 = 5;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FA;
						default:
							if (false)
							{
							}
							goto IL_0099;
						}
						break;
					case 6:
						array2 = new byte[A_4];
						Buffer.BlockCopy(array, 0, array2, 0, A_4);
						array = array2;
						num3 = 0;
						continue;
					case 7:
						goto IL_0099;
					case 8:
						Buffer.BlockCopy(A_3, 0, array4, 0, A_1);
						num3 = 9;
						continue;
					case 9:
						goto IL_014F;
					case 10:
						goto IL_0099;
					case 11:
						if (num % A_1 != 0)
						{
							num3 = 4;
							continue;
						}
						array5 = A_0;
						num3 = 7;
						continue;
					case 12:
						if (num2 >= num)
						{
							num3 = 2;
							continue;
						}
						num3 = 3;
						continue;
					case 13:
						goto IL_014F;
					}
					break;
					IL_0099:
					num3 = 12;
					continue;
					IL_00FA:
					num3 = 6;
					continue;
					IL_014F:
					if (true)
					{
					}
					Buffer.BlockCopy(array5, num2, array2, 0, A_1);
					spr_u21ED.ᜀ(array2, array3);
					array3 = this.ᜅ.ᜂ(array3, array4);
					Buffer.BlockCopy(array3, 0, array, num2, A_1);
					num2 += A_1;
					num3 = 10;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x002575A8 File Offset: 0x002565A8
	private void ᜂ(spr\u2547 A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				List<spr\u226A> list = this.ᜁ.ᜀ();
				int num2 = 2;
				for (;;)
				{
					spr\u2547 spr_u2;
					switch (num2)
					{
					case 0:
						goto IL_0173;
					case 1:
						try
						{
							string text;
							spr\u2547 spr_u = spr_u2.ᜅ(text);
							try
							{
								this.ᜀ(spr_u);
							}
							finally
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										spr_u.Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_012B;
									}
									if (spr_u == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_012B:;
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
									goto IL_0170;
								case 1:
									spr_u2.Dispose();
									num2 = 0;
									continue;
								}
								if (spr_u2 == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_0170:;
						}
						goto Block_3;
					case 2:
					{
						if (true)
						{
						}
						if (list.Count != 1)
						{
							num2 = 3;
							continue;
						}
						spr\u226A spr_u226A = list[0];
						string text2 = spr_u226A.ᜁ();
						string text = null;
						spr\u2547 spr_u3 = A_0.ᜅ(ClipboardData.b("⍦ࡨὪ౬㱮Űቲᙴቶへᕺ᭼ၾ", num));
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_005F;
					}
					break;
					Block_3:
					try
					{
						IL_0173:
						string text2;
						spr\u2547 spr_u3;
						Stream stream = spr_u3.ᜁ(text2);
						try
						{
							for (;;)
							{
								spr\u1C3C spr_u1C3C = new spr\u1C3C(stream);
								List<string> list2 = spr_u1C3C.ᜀ();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
								{
									IL_01F4:
									string text = list2[0];
									num2 = 2;
									break;
								}
								default:
									if (false)
									{
									}
									num2 = 1;
									break;
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01DE;
									case 1:
										if (list2.Count != 1)
										{
											num2 = 0;
											continue;
										}
										goto IL_01F4;
									case 2:
										goto IL_0209;
									}
									break;
								}
							}
							IL_01DE:
							throw new Exception(ClipboardData.b("\u2e66ݨᵪ౬\u036eᡰ\u1772啴፶ᡸ\u0f7aᱼ", num));
							IL_0209:;
						}
						finally
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0248;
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
							IL_0248:;
						}
						goto IL_006B;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							spr\u2547 spr_u3;
							switch (num2)
							{
							case 0:
								goto IL_028D;
							case 2:
								spr_u3.Dispose();
								num2 = 0;
								continue;
							}
							if (spr_u3 == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_028D:;
					}
					return;
					IL_006B:
					spr_u2 = A_0.ᜅ(ClipboardData.b("㍦᭨੪\u036cᱮᝰᱲݴ\u1a76へᕺ᭼ၾ", num));
					num2 = 1;
				}
			}
			IL_005F:
			throw new Exception(ClipboardData.b("\u2e66ݨᵪ౬\u036eᡰ\u1772啴፶ᡸ\u0f7aᱼ", num));
		}
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x0025787C File Offset: 0x0025687C
	private void ᜁ(spr\u2547 A_0)
	{
		int num = 10;
		int num2 = 1;
		for (;;)
		{
			spr\u2578 spr_u;
			switch (num2)
			{
			case 0:
				try
				{
					this.ᜁ = new sprᢳ(spr_u);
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
							goto IL_00AB;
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
								((IDisposable)spr_u).Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_00AB:;
				}
				goto IL_00AE;
			case 2:
				goto IL_0042;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00AE:
			spr_u = A_0.ᜁ(ClipboardData.b("㑯፱s\u1775⭷\u0a79ᵻᵽ\ue57f쾁\ue583\uf685", num));
			num2 = 0;
		}
		IL_0042:
		throw new ArgumentNullException(ClipboardData.b("ᑯ፱s\u1775⭷\u0a79ᵻᵽ\ue57f\uf181", num));
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x00257980 File Offset: 0x00256980
	private void ᜀ(spr\u2547 A_0)
	{
		int num = 0;
		Stream stream = A_0.ᜁ(ClipboardData.b("恥㡧ᡩի\u036dᅯq൳", num));
		try
		{
			new sprᯗ(stream);
			new spr\u1D52(stream);
		}
		finally
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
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
						((IDisposable)stream).Dispose();
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_008B;
				}
				if (true)
				{
				}
				if (stream == null)
				{
					break;
				}
				num2 = 0;
			}
			IL_008B:;
		}
	}

	// Token: 0x040021DF RID: 8671
	private const int ᜀ = 4096;

	// Token: 0x040021E0 RID: 8672
	private sprᢳ ᜁ;

	// Token: 0x040021E1 RID: 8673
	private spr\u2084 ᜂ;

	// Token: 0x040021E2 RID: 8674
	private spr\u2547 ᜃ;

	// Token: 0x040021E3 RID: 8675
	private byte[] ᜄ;

	// Token: 0x040021E4 RID: 8676
	private spr\u1AED ᜅ = new spr\u1AED();
}
