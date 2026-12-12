using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Spire.CompoundFile.Doc;

// Token: 0x020003BB RID: 955
[CLSCompliant(false)]
internal class spr\u19E4
{
	// Token: 0x06003601 RID: 13825 RVA: 0x0032B9C4 File Offset: 0x0032A9C4
	internal Stream ᜀ()
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				spr\u2578 spr_u;
				MemoryStream memoryStream;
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
							int num4 = num3 % this.ᜀ;
							num2 = 0;
							for (;;)
							{
								int num5;
								switch (num2)
								{
								case 0:
									if (num4 <= 0)
									{
										num2 = 1;
										continue;
									}
									num2 = 4;
									continue;
								case 1:
									num2 = 2;
									continue;
								case 2:
									num5 = num3;
									goto IL_00D1;
								case 3:
									goto IL_0116;
								case 4:
									num5 = num3 + this.ᜀ - num4;
									goto IL_00D1;
								}
								break;
								IL_00D1:
								int num6 = num5;
								byte[] array2 = new byte[num6];
								spr_u.Read(array2, 0, num6);
								byte[] array3 = this.ᜀ(array2, this.ᜄ);
								memoryStream.Write(array3, 0, num3);
								memoryStream.Position = 0L;
								num2 = 3;
							}
						}
						IL_0116:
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
								goto IL_0172;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0172;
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
							num2 = 1;
						}
						IL_0172:;
					}
					goto IL_0175;
				case 2:
					goto IL_0051;
				}
				if (true)
				{
				}
				if (this.ᜄ == null)
				{
					num2 = 2;
					continue;
				}
				IL_0175:
				memoryStream = new MemoryStream();
				spr_u = this.ᜃ.ᜁ(ClipboardData.b("㍵ᙷ\u1979\u0e7bݽ\uf07f\uf681\ue183\ue285\ud887\ueb89\uef8b\ue58d\uf18f\uf591\uf193", num));
				num2 = 1;
			}
			IL_0051:
			throw new InvalidOperationException(ClipboardData.b("㽵ᙷ\u1979፻౽\uf27f\ue781\ue783\uf285ꢇ憎\ued8bﶍ\ue38f\ue591ﮓ\ue495ﲗ뒙", num));
		}
		}
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x0032BBA8 File Offset: 0x0032ABA8
	internal void ᜃ(spr\u2547 A_0)
	{
		int num = 3;
		int num2 = 3;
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
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00EB;
						case 2:
							spr_u.Dispose();
							num2 = 0;
							continue;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 2;
					}
					IL_00EB:;
				}
				goto Block_3;
			case 1:
				goto IL_00EE;
			case 2:
				goto IL_003E;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			this.ᜃ = A_0;
			Stream stream = A_0.ᜁ(ClipboardData.b("ⱨժ\u0e6cᵮࡰͲŴṶᙸᕺ㑼ᅾ\ue780\uec82", num));
			num2 = 1;
			continue;
			Block_3:
			try
			{
				IL_00EE:
				this.ᜂ = new spr\u2505(stream);
				goto IL_0048;
			}
			finally
			{
				num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014A;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						((IDisposable)stream).Dispose();
						goto IL_014A;
					case 2:
						goto IL_0152;
					}
					if (stream != null)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_014A:
					num2 = 2;
				}
				IL_0152:;
			}
			return;
			IL_0048:
			spr_u = A_0.ᜅ(ClipboardData.b("潨⽪౬\u1b6eၰ\u2072մᙶ\u1a78Ṻ\u0e7c", num));
			num2 = 0;
		}
		IL_003E:
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("\u1a68Ὢɬᵮၰᑲ\u1074", num));
	}

	// Token: 0x06003603 RID: 13827 RVA: 0x0032BD28 File Offset: 0x0032AD28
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
		sprẰ sprẰ = this.ᜂ.ᜁ();
		this.ᜄ = this.ᜀ(A_0, sprẰ);
		return this.ᜄ != null;
	}

	// Token: 0x06003604 RID: 13828 RVA: 0x0032BD8C File Offset: 0x0032AD8C
	private byte[] ᜀ(string A_0, sprẰ A_1)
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
		byte[] array = A_1.ᜁ();
		byte[] array2 = this.ᜅ.ᜀ(A_0, array, 16);
		byte[] array3 = this.ᜀ(A_1.ᜀ(), array2);
		this.ᜀ(A_1.ᜂ(), array2);
		SHA1 sha = new SHA1Managed();
		sha.ComputeHash(array3);
		return array2;
	}

	// Token: 0x06003605 RID: 13829 RVA: 0x0032BE0C File Offset: 0x0032AE0C
	private byte[] ᜀ(byte[] A_0, byte[] A_1)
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
		spr\u21ED spr_u21ED = new spr\u21ED(spr\u21ED.KeySize.Bits128, A_1);
		return this.ᜅ.ᜀ(A_0, new spr\u1AED.ᜀ(spr_u21ED.ᜀ), A_1.Length);
	}

	// Token: 0x06003606 RID: 13830 RVA: 0x0032BE6C File Offset: 0x0032AE6C
	private void ᜂ(spr\u2547 A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				List<spr\u226A> list = this.ᜁ.ᜀ();
				int num2 = 0;
				for (;;)
				{
					spr\u2547 spr_u3;
					switch (num2)
					{
					case 0:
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
						string text = spr_u226A.ᜁ();
						string text2 = null;
						spr\u2547 spr_u = A_0.ᜅ(ClipboardData.b("㝲ᑴͶᡸ⡺ർṾ\ue280\ue682첄\ue986\uef88\ue48a", num));
						num2 = 2;
						continue;
					}
					case 1:
						try
						{
							string text2;
							spr\u2547 spr_u2 = spr_u3.ᜅ(text2);
							try
							{
								this.ᜀ(spr_u2);
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_012B;
									case 2:
										spr_u2.Dispose();
										num2 = 0;
										continue;
									}
									if (spr_u2 == null)
									{
										break;
									}
									num2 = 2;
								}
								IL_012B:;
							}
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
									goto IL_0170;
								case 2:
									spr_u3.Dispose();
									num2 = 1;
									continue;
								}
								if (spr_u3 == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_0170:;
						}
						goto Block_3;
					case 2:
						goto IL_0173;
					case 3:
						goto IL_0069;
					}
					break;
					Block_3:
					try
					{
						IL_0173:
						string text;
						spr\u2547 spr_u;
						Stream stream = spr_u.ᜁ(text);
						try
						{
							for (;;)
							{
								List<string> list2;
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
									spr\u1C3C spr_u1C3C = new spr\u1C3C(stream);
									list2 = spr_u1C3C.ᜀ();
									num2 = 0;
									break;
								}
								}
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										if (list2.Count != 1)
										{
											num2 = 2;
											continue;
										}
										string text2 = list2[0];
										num2 = 1;
										continue;
									}
									case 1:
										goto IL_0209;
									case 2:
										goto IL_01DE;
									}
									break;
								}
							}
							IL_01DE:
							throw new Exception(ClipboardData.b("㩲᭴Ŷᡸ\u177aᑼ᭾ꆀ\ue782\ue484\uf386\ue888", num));
							IL_0209:;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0248;
								case 1:
									((IDisposable)stream).Dispose();
									num2 = 0;
									continue;
								}
								if (stream == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_0248:;
						}
						goto IL_006B;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							spr\u2547 spr_u;
							switch (num2)
							{
							case 1:
								goto IL_028D;
							case 2:
								spr_u.Dispose();
								num2 = 1;
								continue;
							}
							if (spr_u == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_028D:;
					}
					return;
					IL_006B:
					spr_u3 = A_0.ᜅ(ClipboardData.b("❲ݴᙶ\u1778ࡺ᭼ၾ\uf380\uee82첄\ue986\uef88\ue48a", num));
					num2 = 1;
				}
			}
			IL_0069:
			throw new Exception(ClipboardData.b("㩲᭴Ŷᡸ\u177aᑼ᭾ꆀ\ue782\ue484\uf386\ue888", num));
		}
	}

	// Token: 0x06003607 RID: 13831 RVA: 0x0032C140 File Offset: 0x0032B140
	private void ᜁ(spr\u2547 A_0)
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			spr\u2578 spr_u;
			switch (num2)
			{
			case 0:
				goto IL_0038;
			case 1:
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
							((IDisposable)spr_u).Dispose();
							goto IL_0099;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0099;
							default:
								if (false)
								{
								}
								break;
							}
							break;
						case 2:
							goto IL_00A1;
						}
						if (spr_u != null)
						{
							num2 = 0;
							continue;
						}
						break;
						IL_0099:
						num2 = 2;
					}
					IL_00A1:;
				}
				goto IL_00A4;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00A4:
			spr_u = A_0.ᜁ(ClipboardData.b("⥬\u0e6eհቲ♴ݶᡸ\u187a\u187c㉾\ue080\uf382", num));
			num2 = 1;
		}
		IL_0038:
		throw new ArgumentNullException(ClipboardData.b("६\u0e6eհቲ♴ݶᡸ\u187a\u187c౾", num));
	}

	// Token: 0x06003608 RID: 13832 RVA: 0x0032C244 File Offset: 0x0032B244
	private void ᜀ(spr\u2547 A_0)
	{
		int num = 7;
		Stream stream = A_0.ᜁ(ClipboardData.b("歬㽮Ͱ\u1a72ᡴᙶ\u0b78ɺ", num));
		try
		{
			new sprᯗ(stream);
			new spr\u1D52(stream);
		}
		finally
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0083;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					((IDisposable)stream).Dispose();
					goto IL_0083;
				case 2:
					goto IL_008B;
				}
				if (stream != null)
				{
					num2 = 1;
					continue;
				}
				break;
				IL_0083:
				num2 = 2;
			}
			IL_008B:;
		}
	}

	// Token: 0x04002965 RID: 10597
	private int ᜀ = 16;

	// Token: 0x04002966 RID: 10598
	private sprᢳ ᜁ;

	// Token: 0x04002967 RID: 10599
	private spr\u2505 ᜂ;

	// Token: 0x04002968 RID: 10600
	private spr\u2547 ᜃ;

	// Token: 0x04002969 RID: 10601
	private byte[] ᜄ;

	// Token: 0x0400296A RID: 10602
	private spr\u1AED ᜅ = new spr\u1AED();
}
