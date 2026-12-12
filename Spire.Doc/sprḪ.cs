using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;

// Token: 0x02000277 RID: 631
internal class sprḪ
{
	// Token: 0x060021C8 RID: 8648 RVA: 0x00231F4C File Offset: 0x00230F4C
	internal static void ᜀ(spr᪑ A_0, SizeF A_1, Stream A_2, ImageType A_3, spr\u1808 A_4)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_3)
					{
					case ImageType.Emf:
					case ImageType.Metafile:
						goto IL_0279;
					case ImageType.Pict:
					case ImageType.Xaml:
					case ImageType.DrawingGroup:
						goto IL_022F;
					case ImageType.Jpeg:
					{
						spr\u2091 spr_u = sprḪ.ᜀ(A_0, A_1, A_4);
						num2 = 7;
						continue;
					}
					case ImageType.Png:
					{
						spr\u2091 spr_u2 = sprḪ.ᜀ(A_0, A_1, A_4);
						num2 = 1;
						continue;
					}
					case ImageType.Bitmap:
					{
						spr\u2091 spr_u3 = sprḪ.ᜀ(A_0, A_1, A_4);
						num2 = 9;
						continue;
					}
					case ImageType.Tiff:
					{
						spr\u2091 spr_u4 = sprḪ.ᜀ(A_0, A_1, A_4);
						num2 = 5;
						continue;
					}
					default:
						num2 = 6;
						continue;
					}
					break;
				case 1:
					goto IL_00CF;
				case 2:
					if (A_2 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0119;
				case 3:
					goto IL_02A2;
				case 4:
					goto IL_01D9;
				case 5:
					goto IL_0263;
				case 6:
					num2 = 4;
					continue;
				case 7:
					goto IL_0181;
				case 9:
					try
					{
						spr\u2091 spr_u3;
						spr_u3.ᜂ(A_2);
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
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00A1;
								default:
									goto IL_00C6;
								}
								break;
							case 1:
								goto IL_00A1;
							}
							spr\u2091 spr_u3;
							if (spr_u3 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00CE;
							IL_00A1:
							((IDisposable)spr_u3).Dispose();
							num2 = 0;
						}
						IL_00C6:
						if (false)
						{
						}
						IL_00CE:;
					}
					goto Block_3;
				case 10:
					goto IL_0064;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 2;
				continue;
				IL_0119:
				if (true)
				{
				}
				num2 = 0;
				continue;
				Block_3:
				try
				{
					IL_00CF:
					spr\u2091 spr_u2;
					spr_u2.ᜁ(A_2);
					return;
				}
				finally
				{
					num2 = 0;
					for (;;)
					{
						spr\u2091 spr_u2;
						switch (num2)
						{
						case 1:
							((IDisposable)spr_u2).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_0116;
						}
						if (spr_u2 == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_0116:;
				}
				goto IL_0119;
			}
			IL_0064:
			throw new ArgumentNullException(ClipboardData.b("\u0e6eŰr", num));
			IL_0181:
			try
			{
				spr\u2091 spr_u;
				spr_u.ᜀ(A_2, A_4.ᜋ());
				return;
			}
			finally
			{
				num2 = 1;
				for (;;)
				{
					spr\u2091 spr_u;
					switch (num2)
					{
					case 0:
						goto IL_022C;
					case 2:
						((IDisposable)spr_u).Dispose();
						num2 = 0;
						continue;
					}
					if (spr_u == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_022C:;
			}
			IL_01D9:
			IL_022F:
			throw new InvalidOperationException(ClipboardData.b("㩮ὰᙲ൴ݶᱸ\u187aॼ\u1a7e\ue580ꎂ\uec84\uea86\ue888\uec8a\ue88c꾎\ue290\uf292\ue394\uf296릘ﶚ\uf29c\ued9e철슢톤螦\udba8캪\udcac\udaae풰삲솴튶\uddb8閺", num));
			IL_0263:
			try
			{
				spr\u2091 spr_u4;
				spr_u4.ᜀ(A_2, A_4.ᜇ());
			}
			finally
			{
				num2 = 1;
				for (;;)
				{
					spr\u2091 spr_u4;
					switch (num2)
					{
					case 0:
						((IDisposable)spr_u4).Dispose();
						num2 = 2;
						continue;
					case 2:
						goto IL_02F2;
					}
					if (spr_u4 == null)
					{
						break;
					}
					num2 = 0;
				}
				IL_02F2:;
			}
			return;
			IL_0279:
			sprḪ.ᜀ(A_0, A_1, A_4, A_2);
			return;
			IL_02A2:
			throw new ArgumentNullException(ClipboardData.b("ᱮհŲ\u1074ᙶᑸ", num));
		}
		}
	}

	// Token: 0x060021C9 RID: 8649 RVA: 0x00232284 File Offset: 0x00231284
	internal static spr\u2091 ᜀ(spr᪑ A_0, SizeF A_1, spr\u1808 A_2)
	{
		Size size = spr\u23C4.ᜀ(A_1, A_2.ᜂ(), (double)A_2.ᜅ());
		spr\u2091 spr_u = new spr\u2091(size.Width, size.Height, A_2.ᜅ(), A_2.ᜅ(), A_2.ᜃ());
		spr\u2616 spr_u2 = new spr\u2616(spr_u);
		try
		{
			if (true)
			{
			}
			sprḪ.ᜀ(A_0, spr_u2, size, A_2);
		}
		finally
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
						goto IL_007F;
					default:
						goto IL_00A3;
					}
					break;
				case 2:
					goto IL_007F;
				}
				if (spr_u2 != null)
				{
					num = 2;
					continue;
				}
				goto IL_00AB;
				IL_007F:
				((IDisposable)spr_u2).Dispose();
				num = 1;
			}
			IL_00A3:
			if (false)
			{
			}
			IL_00AB:;
		}
		spr_u.ᜀ(new spr\u2010(A_2.ᜉ(), A_2.ᜁ(), A_2.ᜆ()));
		return spr_u;
	}

	// Token: 0x060021CA RID: 8650 RVA: 0x00232378 File Offset: 0x00231378
	private static void ᜀ(spr᪑ A_0, SizeF A_1, spr\u1808 A_2, Stream A_3)
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				Bitmap bitmap = null;
				Graphics graphics = null;
				IntPtr intPtr = IntPtr.Zero;
				Metafile metafile = null;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							bitmap = new Bitmap(1, 1);
							bitmap.SetResolution(96f, 96f);
							graphics = spr\u205F.ᜀ(bitmap);
							intPtr = graphics.GetHdc();
							Size size = spr\u23C4.ᜀ(A_1, A_2.ᜂ(), 96.0);
							metafile = new Metafile(A_3, intPtr, new RectangleF(0f, 0f, (float)size.Width, (float)size.Height), MetafileFrameUnit.Pixel, A_2.ᜈ());
							spr\u2616 spr_u = new spr\u2616(metafile);
							try
							{
								sprḪ.ᜀ(A_0, spr_u, size, A_2);
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0119;
									case 2:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0119;
										default:
											goto IL_013F;
										}
										break;
									}
									if (spr_u != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_0147;
									IL_0119:
									((IDisposable)spr_u).Dispose();
									num2 = 2;
								}
								IL_013F:
								if (false)
								{
								}
								IL_0147:;
							}
							goto IL_0043;
						}
						finally
						{
							num2 = 13;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (true)
									{
									}
									goto IL_01FA;
								case 1:
									graphics.Dispose();
									num2 = 0;
									continue;
								case 2:
									num2 = 12;
									continue;
								case 3:
									metafile.Dispose();
									num2 = 7;
									continue;
								case 4:
									goto IL_01B7;
								case 5:
									if (bitmap != null)
									{
										num2 = 11;
										continue;
									}
									goto IL_0282;
								case 6:
									if (intPtr != IntPtr.Zero)
									{
										num2 = 2;
										continue;
									}
									goto IL_01BC;
								case 7:
									goto IL_01D3;
								case 8:
									goto IL_01BC;
								case 9:
									graphics.ReleaseHdc(intPtr);
									num2 = 8;
									continue;
								case 10:
									if (graphics != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_01FA;
								case 11:
									bitmap.Dispose();
									num2 = 4;
									continue;
								case 12:
									if (graphics != null)
									{
										num2 = 9;
										continue;
									}
									goto IL_01BC;
								}
								if (metafile != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_01D3;
								IL_01BC:
								num2 = 10;
								continue;
								IL_01D3:
								num2 = 6;
								continue;
								IL_01FA:
								num2 = 5;
							}
							IL_01B7:
							IL_0282:;
						}
						goto IL_0283;
						IL_0043:
						num2 = 2;
						continue;
					case 1:
						goto IL_0065;
					case 2:
						if (A_3 == null)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					break;
				}
			}
			IL_0065:
			IL_0283:
			throw new ArgumentNullException(ClipboardData.b("յ౷ࡹ\u197bώ\ued7f", num));
		}
	}

	// Token: 0x060021CB RID: 8651 RVA: 0x00232650 File Offset: 0x00231650
	private static void ᜀ(spr᪑ A_0, spr\u2616 A_1, Size A_2, spr\u1808 A_3)
	{
		int num = 15;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_3.ᜀ())
				{
					goto IL_0082;
				}
				goto IL_00EA;
			case 1:
				goto IL_00A5;
			case 2:
				A_1.ᜀ();
				num2 = 3;
				continue;
			case 3:
				goto IL_00EA;
			case 5:
				if (A_3.ᜊ())
				{
					num2 = 7;
					continue;
				}
				goto IL_0128;
			case 6:
				goto IL_00D4;
			case 7:
				A_1.ᜃ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0082;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 8:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				if (true)
				{
				}
				A_1.ᜅ();
				num2 = 0;
				continue;
			case 9:
				goto IL_004C;
			}
			if (A_0 == null)
			{
				num2 = 9;
				continue;
			}
			num2 = 8;
			continue;
			IL_0082:
			num2 = 2;
			continue;
			IL_00EA:
			num2 = 5;
		}
		IL_004C:
		throw new ArgumentNullException(ClipboardData.b("ᑴݶ\u0a78", num));
		IL_00A5:
		throw new ArgumentNullException(ClipboardData.b("ቴᅶŸ", num));
		IL_00D4:
		IL_0128:
		A_1.ᜀ(A_3.ᜄ(), 0f, 0f, (float)A_2.Width, (float)A_2.Height);
		A_1.ᜀ(A_3.ᜂ());
		spr\u23A8 spr_u23A = new spr\u23A8();
		spr_u23A.ᜀ(A_0, A_1.ᜆ());
	}
}
