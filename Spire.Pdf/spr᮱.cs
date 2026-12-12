using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Word.Base;

// Token: 0x02000843 RID: 2115
internal class spr᮱ : spr\u1924
{
	// Token: 0x060040EF RID: 16623 RVA: 0x00345418 File Offset: 0x00344418
	internal spr᮱()
	{
	}

	// Token: 0x060040F0 RID: 16624 RVA: 0x0034542C File Offset: 0x0034442C
	internal bool ᜀ(sprᾖ A_0, sprᾖ A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0043;
			case 2:
				goto IL_0073;
			case 3:
				goto IL_007E;
			}
			if (true)
			{
			}
			if (sprᱦ.ᜀ(A_0.\u1714(), A_1.\u1714()))
			{
				num = 0;
				continue;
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
				num = 2;
				continue;
			}
			IL_0043:
			num = 3;
		}
		IL_0073:
		return false;
		IL_007E:
		return sprᱦ.ᜀ(A_0.ᜆ(), A_1.ᜆ(), A_1.\u1714());
	}

	// Token: 0x060040F1 RID: 16625 RVA: 0x003454D4 File Offset: 0x003444D4
	internal spr᮱(spr\u250B A_0)
	{
		ArrayList arrayList = new ArrayList();
		sprẝ sprẝ = new sprẝ();
		ArrayList arrayList2 = new ArrayList();
		bool flag = sprᱦ.ᜀ();
		sprᱦ.ᜀ(true);
		int num = 0;
		for (;;)
		{
			if (num >= A_0.ᜉ())
			{
				sprẝ.ᜁ(arrayList2);
				using (IEnumerator enumerator = arrayList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						sprᾖ sprᾖ = (sprᾖ)obj;
						if (sprᾖ.ᜋ().Length != 0)
						{
							if (sprᾖ.ᜋ().Trim(new char[] { ' ' }).Length > 0)
							{
								ArrayList arrayList3 = new ArrayList();
								sprẝ.ᜀ(RectangleF.FromLTRB(sprᾖ.ᜆ().Left, sprᾖ.ᜆ().Top, sprᾖ.ᜆ().Right, sprᾖ.ᜆ().Bottom), arrayList3);
								if (arrayList3.Count > 1)
								{
									foreach (object obj2 in arrayList3)
									{
										sprᾖ sprᾖ2 = (sprᾖ)obj2;
										if (sprᾖ != sprᾖ2 && this.ᜀ(sprᾖ, sprᾖ2) && sprᾖ.ᜋ().Trim(new char[] { ' ' }).IndexOf(sprᾖ2.ᜋ().Trim(new char[] { ' ' })) != -1)
										{
											sprᾖ2.\u1712();
										}
									}
								}
							}
							this.ᜇ.ᜀ(sprᾖ, true);
							if (sprᾖ.ᜋ() == "")
							{
								this.ᜇ.ᜅ(sprᾖ);
							}
						}
					}
					break;
				}
			}
			else
			{
				spr᪑ spr᪑ = A_0.ᜀ(num);
				spr\u23EB spr_u23EB = spr᪑ as spr\u23EB;
				if (spr_u23EB != null && this.ᜀ(spr_u23EB))
				{
					sprᾖ sprᾖ3 = new sprᾖ(spr_u23EB);
					arrayList2.Add(new sprẝ.ᜁ(RectangleF.FromLTRB(sprᾖ3.ᜆ().Left, sprᾖ3.ᜆ().Top, sprᾖ3.ᜆ().Right, sprᾖ3.ᜆ().Bottom), sprᾖ3));
					arrayList.Add(sprᾖ3);
				}
			}
			num++;
		}
		sprᱦ.ᜀ(flag);
	}

	// Token: 0x060040F2 RID: 16626 RVA: 0x003457CC File Offset: 0x003447CC
	internal static spr᮱.ᜀ ᜂ(spr\u250B A_0)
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
		spr᮱.ᜀ ᜀ = new spr᮱.ᜀ();
		A_0.ᜀ(ᜀ);
		return ᜀ;
	}

	// Token: 0x060040F3 RID: 16627 RVA: 0x00345818 File Offset: 0x00344818
	internal static spr᮱ ᜁ(spr\u250B A_0)
	{
		switch (0)
		{
		default:
		{
			spr᮱ spr᮱;
			bool flag;
			for (;;)
			{
				spr᮱ = new spr᮱();
				flag = sprᱦ.ᜀ();
				sprᱦ.ᜀ(true);
				spr\u248A spr_u248A = A_0;
				int num = 1;
				for (;;)
				{
					spr\u1DB3 spr_u1DB;
					int num2;
					switch (num)
					{
					case 0:
						num = 11;
						continue;
					case 1:
						if (spr_u248A.ᜉ() > 0)
						{
							num = 0;
							continue;
						}
						goto IL_01CB;
					case 2:
						spr_u1DB = spr᮱.ᜀ(spr_u1DB);
						num = 12;
						continue;
					case 3:
					{
						RectangleF rectangleF = spr_u1DB.ᜉ();
						num = 7;
						continue;
					}
					case 4:
						goto IL_00ED;
					case 5:
						spr_u248A = spr_u248A.ᜀ(0) as spr\u248A;
						num = 6;
						continue;
					case 6:
						goto IL_01CB;
					case 7:
					{
						RectangleF rectangleF;
						if (rectangleF.IsEmpty)
						{
							num = 2;
							continue;
						}
						goto IL_0087;
					}
					case 8:
						goto IL_018B;
					case 9:
						if (num2 < spr_u248A.ᜉ())
						{
							if (true)
							{
							}
							spr᪑ spr᪑ = spr_u248A.ᜀ(num2);
							spr_u1DB = spr᪑ as spr\u1DB3;
							num = 10;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0095;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					case 10:
						if (spr_u1DB != null)
						{
							num = 3;
							continue;
						}
						goto IL_00ED;
					case 11:
						if (spr_u248A.ᜀ(0) is spr\u24A6)
						{
							num = 5;
							continue;
						}
						goto IL_01CB;
					case 12:
						goto IL_0087;
					case 13:
						goto IL_0144;
					case 14:
						goto IL_0144;
					}
					break;
					IL_0095:
					num = 4;
					continue;
					IL_0087:
					spr᮱.ᜀ(new spr\u1758(spr_u1DB));
					goto IL_0095;
					IL_00ED:
					num2++;
					num = 13;
					continue;
					IL_0144:
					num = 9;
					continue;
					IL_01CB:
					num2 = 0;
					num = 14;
				}
			}
			IL_018B:
			sprᱦ.ᜀ(flag);
			return spr᮱;
		}
		}
	}

	// Token: 0x060040F4 RID: 16628 RVA: 0x00345A0C File Offset: 0x00344A0C
	private static ImageFormat ᜀ(ImageTypeCore A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_007A;
				case 2:
					switch (A_0)
					{
					case ImageTypeCore.Emf:
						goto IL_00A6;
					case ImageTypeCore.Wmf:
						goto IL_0060;
					case ImageTypeCore.Pict:
						goto IL_00B2;
					case ImageTypeCore.Jpeg:
						goto IL_0066;
					case ImageTypeCore.Png:
						goto IL_00AC;
					case ImageTypeCore.Bmp:
						goto IL_005A;
					case ImageTypeCore.Gif:
						goto IL_0098;
					case ImageTypeCore.Tiff:
						goto IL_006C;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_005A:
		return ImageFormat.Bmp;
		IL_0060:
		return ImageFormat.Wmf;
		IL_0066:
		return ImageFormat.Jpeg;
		IL_006C:
		return ImageFormat.Tiff;
		IL_007A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_006C;
		default:
			if (false)
			{
			}
			goto IL_00B2;
		}
		IL_0098:
		if (true)
		{
		}
		return ImageFormat.Gif;
		IL_00A6:
		return ImageFormat.Emf;
		IL_00AC:
		return ImageFormat.Png;
		IL_00B2:
		return ImageFormat.Png;
	}

	// Token: 0x060040F5 RID: 16629 RVA: 0x00345AD0 File Offset: 0x00344AD0
	private static ImageFormat ᜀ(FileFormat A_0)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (A_0)
					{
					case FileFormat.Emf:
						goto IL_00A6;
					case FileFormat.Wmf:
						goto IL_0060;
					case FileFormat.Pict:
						goto IL_00B2;
					case FileFormat.Jpeg:
						goto IL_0066;
					case FileFormat.Png:
						goto IL_00AC;
					case FileFormat.Bmp:
						goto IL_005A;
					case FileFormat.Tiff:
						goto IL_006C;
					case FileFormat.Gif:
						goto IL_00A0;
					default:
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_007A;
				case 2:
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_005A:
		return ImageFormat.Bmp;
		IL_0060:
		return ImageFormat.Wmf;
		IL_0066:
		return ImageFormat.Jpeg;
		IL_006C:
		return ImageFormat.Tiff;
		IL_007A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_006C;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_00B2;
		}
		IL_00A0:
		return ImageFormat.Gif;
		IL_00A6:
		return ImageFormat.Emf;
		IL_00AC:
		return ImageFormat.Png;
		IL_00B2:
		return ImageFormat.Png;
	}

	// Token: 0x060040F6 RID: 16630 RVA: 0x00345B94 File Offset: 0x00344B94
	private static spr\u1DB3 ᜀ(spr\u1DB3 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = A_0.ᜂ().Width < 0f;
				bool flag2 = A_0.ᜂ().Height < 0f;
				RotateFlipType rotateFlipType = RotateFlipType.RotateNoneFlipNone;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (flag)
						{
							num = 9;
							continue;
						}
						goto IL_023E;
					case 1:
						rotateFlipType = RotateFlipType.Rotate180FlipX;
						num = 12;
						continue;
					case 2:
						goto IL_025B;
					case 3:
						if (true)
						{
						}
						rotateFlipType = RotateFlipType.Rotate180FlipNone;
						num = 2;
						continue;
					case 4:
						if (flag2)
						{
							num = 3;
							continue;
						}
						goto IL_023E;
					case 5:
					{
						if (rotateFlipType == RotateFlipType.RotateNoneFlipNone)
						{
							num = 11;
							continue;
						}
						Image image = Image.FromStream(new MemoryStream(A_0.ᜅ()));
						num = 10;
						continue;
					}
					case 6:
						goto IL_025B;
					case 7:
						rotateFlipType = RotateFlipType.RotateNoneFlipX;
						num = 6;
						continue;
					case 8:
						if (flag2)
						{
							num = 1;
							continue;
						}
						num = 13;
						continue;
					case 9:
						goto IL_01DC;
					case 10:
						try
						{
							Image image;
							image.RotateFlip(rotateFlipType);
							MemoryStream memoryStream = new MemoryStream();
							try
							{
								image.Save(memoryStream, spr᮱.ᜀ(A_0.ᜁ()));
								return new spr\u1DB3(A_0.ᜊ(), new SizeF(Math.Abs(A_0.ᜂ().Width), Math.Abs(A_0.ᜂ().Height)), memoryStream.ToArray());
							}
							finally
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										for (;;)
										{
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
												goto IL_0185;
											}
										}
										IL_0185:
										if (false)
										{
										}
										((IDisposable)memoryStream).Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_019B;
									}
									if (memoryStream == null)
									{
										break;
									}
									num = 0;
								}
								IL_019B:;
							}
						}
						finally
						{
							num = 2;
							for (;;)
							{
								Image image;
								switch (num)
								{
								case 0:
									goto IL_01D9;
								case 1:
									((IDisposable)image).Dispose();
									num = 0;
									continue;
								}
								if (image == null)
								{
									break;
								}
								num = 1;
							}
							IL_01D9:;
						}
						goto IL_01DC;
					case 11:
						return A_0;
					case 12:
						goto IL_025B;
					case 13:
						if (flag)
						{
							num = 7;
							continue;
						}
						goto IL_025B;
					}
					break;
					IL_01DC:
					num = 4;
					continue;
					IL_023E:
					num = 8;
					continue;
					IL_025B:
					num = 5;
				}
			}
			return A_0;
		}
	}

	// Token: 0x060040F7 RID: 16631 RVA: 0x00345E4C File Offset: 0x00344E4C
	internal void ᜀ(spr᮱ A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0094;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 1:
					if (num3 >= A_0.ᜀ(num).ᜌ())
					{
						num2 = 0;
						continue;
					}
					this.ᜀ(A_0.ᜀ(num).ᜀ(num3));
					num3++;
					num2 = 5;
					continue;
				case 2:
					return;
				case 3:
					goto IL_00A3;
				case 4:
					goto IL_00A3;
				case 5:
					goto IL_0070;
				case 6:
					if (num >= A_0.\u1712())
					{
						num2 = 2;
						continue;
					}
					goto IL_0094;
				case 7:
					goto IL_0070;
				}
				break;
				IL_0070:
				num2 = 1;
				continue;
				IL_0094:
				num3 = 0;
				num2 = 7;
				continue;
				IL_00A3:
				num2 = 6;
			}
		}
	}

	// Token: 0x060040F8 RID: 16632 RVA: 0x00345F44 File Offset: 0x00344F44
	internal override float ᜅ()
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

	// Token: 0x060040F9 RID: 16633 RVA: 0x00345F84 File Offset: 0x00344F84
	private bool ᜀ(spr\u23EB A_0)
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
		return A_0.\u1713().Width != 0f;
	}

	// Token: 0x02000844 RID: 2116
	internal new class ᜀ : sprᢿ
	{
		// Token: 0x060040FA RID: 16634 RVA: 0x00345FD8 File Offset: 0x00344FD8
		public override void ᜀ(spr\u250B A_0)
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
			spr\u24A6 spr_u24A = new spr\u24A6();
			spr_u24A.ᜀ(new spr\u25FD(1f, 0f, 0f, 1f, 0f, 0f));
			this.ᜂ.Push(spr_u24A);
		}

		// Token: 0x060040FB RID: 16635 RVA: 0x00346050 File Offset: 0x00345050
		public override void ᜁ(spr\u250B A_0)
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
			this.ᜁ.ᜀ(this.ᜂ.Pop() as spr\u24A6);
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x003460A8 File Offset: 0x003450A8
		public override void ᜀ(spr\u24A6 A_0)
		{
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 1:
						goto IL_0081;
					case 2:
						((spr\u24A6)this.ᜂ.Peek()).ᜁ(A_0);
						if (true)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				if (this.ᜂ.Count != 1)
				{
					break;
				}
				num = 2;
			}
			IL_0081:
			this.ᜂ.Push(A_0);
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x00346144 File Offset: 0x00345144
		public override void ᜁ(spr\u24A6 A_0)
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
			this.ᜂ.Pop();
		}

		// Token: 0x060040FE RID: 16638 RVA: 0x0034618C File Offset: 0x0034518C
		public override void ᜀ(spr\u1DB3 A_0)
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
			this.ᜁ().ᜀ(new spr\u1758(A_0, ++this.ᜃ));
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x003461EC File Offset: 0x003451EC
		public override void ᜀ(spr\u1B70 A_0)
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
						((spr\u24A6)this.ᜂ.Peek()).ᜁ(A_0);
						num = 1;
						continue;
					case 1:
						goto IL_0081;
					}
					break;
				}
				if (this.ᜂ.Count != 1)
				{
					break;
				}
				num = 0;
			}
			IL_0081:
			this.ᜀ().ᜀ(A_0, ++this.ᜃ);
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x0034629C File Offset: 0x0034529C
		public spr᮱ ᜁ()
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
			return this.ᜀ;
		}

		// Token: 0x06004101 RID: 16641 RVA: 0x003462E0 File Offset: 0x003452E0
		public spr\u20E6 ᜀ()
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

		// Token: 0x04002E49 RID: 11849
		private new spr᮱ ᜀ = new spr᮱();

		// Token: 0x04002E4A RID: 11850
		private new spr\u20E6 ᜁ = new spr\u20E6();

		// Token: 0x04002E4B RID: 11851
		private new Stack ᜂ = new Stack();

		// Token: 0x04002E4C RID: 11852
		private int ᜃ;
	}
}
