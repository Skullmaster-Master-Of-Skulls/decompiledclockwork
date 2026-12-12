using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.HtmlToPdf;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Class representing metafiles.
	/// </summary>
	// Token: 0x02000EE6 RID: 3814
	public class PdfMetafile : PdfImage, sprℓ, IDisposable
	{
		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06007035 RID: 28725 RVA: 0x005B0980 File Offset: 0x005AF980
		// (set) Token: 0x06007036 RID: 28726 RVA: 0x005B09C4 File Offset: 0x005AF9C4
		internal bool IsTranparency
		{
			get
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
				return this.ᜍ;
			}
			set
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
				this.ᜍ = value;
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06007037 RID: 28727 RVA: 0x005B0A08 File Offset: 0x005AFA08
		// (set) Token: 0x06007038 RID: 28728 RVA: 0x005B0A4C File Offset: 0x005AFA4C
		internal float AlphaPen
		{
			get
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
				return this.ᜋ;
			}
			set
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
				this.ᜋ = value;
			}
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06007039 RID: 28729 RVA: 0x005B0A90 File Offset: 0x005AFA90
		// (set) Token: 0x0600703A RID: 28730 RVA: 0x005B0AD4 File Offset: 0x005AFAD4
		internal float AlphaBrush
		{
			get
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
				return this.ᜌ;
			}
			set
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
				this.ᜌ = value;
			}
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600703B RID: 28731 RVA: 0x005B0B18 File Offset: 0x005AFB18
		// (set) Token: 0x0600703C RID: 28732 RVA: 0x005B0B5C File Offset: 0x005AFB5C
		internal PdfBlendMode BlendMode
		{
			get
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
				return this.ᜎ;
			}
			set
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
				this.ᜎ = value;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x0600703D RID: 28733 RVA: 0x005B0BA0 File Offset: 0x005AFBA0
		internal override Image InternalImage
		{
			get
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
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x0600703E RID: 28734 RVA: 0x005B0BE4 File Offset: 0x005AFBE4
		internal spr\u1DE9 TextRegions
		{
			get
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x0600703F RID: 28735 RVA: 0x005B0C28 File Offset: 0x005AFC28
		internal spr\u257A ImageRegions
		{
			get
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
				return this.ᜄ;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06007040 RID: 28736 RVA: 0x005B0C6C File Offset: 0x005AFC6C
		internal PdfTemplate Template
		{
			get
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
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06007041 RID: 28737 RVA: 0x005B0CB0 File Offset: 0x005AFCB0
		// (set) Token: 0x06007042 RID: 28738 RVA: 0x005B0CF4 File Offset: 0x005AFCF4
		public long Quality
		{
			get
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
				return this.ᜇ;
			}
			set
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
				this.ᜇ = value;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06007043 RID: 28739 RVA: 0x005B0D38 File Offset: 0x005AFD38
		// (set) Token: 0x06007044 RID: 28740 RVA: 0x005B0D7C File Offset: 0x005AFD7C
		internal ArrayList HtmlHyperlinksCollection
		{
			get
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
				return this.ᜈ;
			}
			set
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
				this.ᜈ = value;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06007045 RID: 28741 RVA: 0x005B0DC0 File Offset: 0x005AFDC0
		// (set) Token: 0x06007046 RID: 28742 RVA: 0x005B0E04 File Offset: 0x005AFE04
		public float PageScale
		{
			get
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
				return this.ᜉ;
			}
			set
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
				this.ᜉ = value;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06007047 RID: 28743 RVA: 0x005B0E48 File Offset: 0x005AFE48
		// (set) Token: 0x06007048 RID: 28744 RVA: 0x005B0E8C File Offset: 0x005AFE8C
		public GraphicsUnit PageUnit
		{
			get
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
				return this.ᜊ;
			}
			set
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
				this.ᜊ = value;
			}
		}

		// Token: 0x06007049 RID: 28745 RVA: 0x005B0ED0 File Offset: 0x005AFED0
		public PdfMetafile(Metafile metafile)
		{
			int num = 3;
			this.ᜇ = 100L;
			this.ᜈ = new ArrayList();
			this.ᜉ = 1f;
			this.ᜊ = GraphicsUnit.Display;
			this.ᜋ = 1f;
			this.ᜌ = 1f;
			base..ctor();
			if (metafile == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uec80\ue682\uf184\ue686\uef88\ue28a\ue18c\uea8e", num));
			}
			this.ᜀ = PdfMetafile.ᜁ(metafile);
			this.ᜆ = metafile;
			base.SetResolution(PdfUnitConvertor.ᜀ, PdfUnitConvertor.ᜁ);
			this.ᜁ = new PdfTemplate((float)this.ᜀ.Width, (float)this.ᜀ.Height);
			base.ᜀ(((sprℓ)this.ᜁ).ᜀ());
		}

		// Token: 0x0600704A RID: 28746 RVA: 0x005B0F98 File Offset: 0x005AFF98
		public PdfMetafile(string path)
			: this(new Metafile(spr\u1A63.ᜀ(path)))
		{
		}

		// Token: 0x0600704B RID: 28747 RVA: 0x005B0FB8 File Offset: 0x005AFFB8
		public PdfMetafile(Stream stream)
			: this(Image.FromStream(PdfImage.ᜀ(stream)) as Metafile)
		{
		}

		// Token: 0x0600704C RID: 28748 RVA: 0x005B0FDC File Offset: 0x005AFFDC
		protected override void Finalize()
		{
			try
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜀ(false);
			}
			finally
			{
				if (true)
				{
				}
				base.Finalize();
			}
		}

		// Token: 0x0600704D RID: 28749 RVA: 0x005B1038 File Offset: 0x005B0038
		public void Dispose()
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
			this.ᜀ(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600704E RID: 28750 RVA: 0x005B1080 File Offset: 0x005B0080
		private void ᜀ(bool A_0)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_013C;
				case 1:
					if (this.ᜀ != this.ᜆ)
					{
						num = 6;
						continue;
					}
					goto IL_013C;
				case 2:
					return;
				case 3:
					if (A_0)
					{
						num = 14;
						continue;
					}
					num = 16;
					continue;
				case 4:
					if (this.ᜀ != null)
					{
						num = 9;
						continue;
					}
					goto IL_013C;
				case 6:
					this.ᜀ.Dispose();
					this.ᜀ = null;
					goto IL_00F1;
				case 7:
					this.ᜆ.Dispose();
					this.ᜆ = null;
					num = 12;
					continue;
				case 8:
					goto IL_013C;
				case 9:
					if (true)
					{
					}
					this.ᜀ.Dispose();
					this.ᜀ = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				case 10:
					num = 11;
					continue;
				case 11:
					if (this.ᜀ != null)
					{
						num = 15;
						continue;
					}
					goto IL_013C;
				case 12:
					goto IL_0153;
				case 13:
					if (this.ᜆ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0153;
				case 14:
					num = 13;
					continue;
				case 15:
					num = 1;
					continue;
				case 16:
					if (this.ᜆ != null)
					{
						num = 10;
						continue;
					}
					goto IL_013C;
				case 17:
					num = 3;
					continue;
				}
				if (!this.ᜅ)
				{
					num = 17;
					continue;
				}
				break;
				IL_00F1:
				num = 0;
				continue;
				IL_013C:
				this.ᜅ = true;
				num = 2;
				continue;
				IL_0153:
				num = 4;
			}
		}

		// Token: 0x0600704F RID: 28751 RVA: 0x005B1270 File Offset: 0x005B0270
		internal override void Save()
		{
			int num = 1;
			for (;;)
			{
				Metafile metafile;
				switch (num)
				{
				case 0:
					goto IL_01DD;
				case 1:
					IL_0008:
					break;
				case 2:
					try
					{
						spr\u1C3A spr_u1C3A = new spr\u1C3A(this.ᜁ.Graphics, this.ᜇ, base.EmbedFontResource, base.EmbeddedFontNameList);
						try
						{
							spr\u1CC4 spr_u1CC = new spr\u1CC4(spr_u1C3A, metafile);
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0129;
									case 2:
										goto IL_00D3;
									case 3:
										spr_u1C3A.ᜂ(this.AlphaBrush);
										spr_u1C3A.ᜁ(this.AlphaPen);
										spr_u1C3A.ᜀ(this.BlendMode);
										spr_u1C3A.ᜀ(this.IsTranparency);
										num = 2;
										continue;
									}
									if (this.IsTranparency)
									{
										num = 3;
										continue;
									}
									IL_00D3:
									spr_u1CC.ᜁ().ᜇ(this.ᜉ);
									spr_u1CC.ᜁ().ᜀ(this.ᜊ);
									spr_u1CC.ᜆ();
									this.ᜃ = spr_u1CC.ᜄ() as spr\u1DE9;
									this.ᜄ = spr_u1CC.ᜀ() as spr\u257A;
									num = 0;
								}
								IL_0129:;
							}
							finally
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0162;
									case 1:
										((IDisposable)spr_u1CC).Dispose();
										num = 0;
										continue;
									}
									if (spr_u1CC == null)
									{
										break;
									}
									num = 1;
								}
								IL_0162:;
							}
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									((IDisposable)spr_u1C3A).Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_019E;
								}
								if (spr_u1C3A == null)
								{
									break;
								}
								num = 1;
							}
							IL_019E:;
						}
						goto IL_021A;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								((IDisposable)metafile).Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_01DA;
							}
							if (metafile == null)
							{
								break;
							}
							num = 0;
						}
						IL_01DA:;
					}
					goto IL_01DD;
					IL_021A:
					this.ᜂ = true;
					num = 3;
					continue;
				case 3:
					goto IL_0236;
				}
				if (!this.ᜂ)
				{
					num = 0;
					continue;
				}
				break;
				IL_01DD:
				metafile = this.ᜀ.Clone() as Metafile;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
			IL_0236:
			if (true)
			{
			}
		}

		// Token: 0x06007050 RID: 28752 RVA: 0x005B150C File Offset: 0x005B050C
		internal override void Save(int compressionQuality)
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
			throw new NotImplementedException();
		}

		// Token: 0x06007051 RID: 28753 RVA: 0x005B154C File Offset: 0x005B054C
		protected override PdfLayoutResult Layout(PdfLayoutParams param)
		{
			int num = 12;
			for (;;)
			{
				this.ᜁ.Graphics.ColorSpace = param.Page.Document.ColorSpace;
				if (param == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_006A;
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("憎\ued8bﲍ\uf18fﾑ", num));
			IL_006A:
			if (false)
			{
			}
			this.Save();
			spr\u22D7 spr_u22D = new spr\u22D7(this);
			return spr_u22D.ᜃ(param);
		}

		// Token: 0x06007052 RID: 28754 RVA: 0x005B15E0 File Offset: 0x005B05E0
		protected override PdfLayoutResult Layout(HtmlToPdfLayoutParams param)
		{
			int num = 9;
			while (param != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					this.Save();
					spr\u22D7 spr_u22D = new spr\u22D7(this);
					return spr_u22D.ᜁ(param);
				}
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue888力\uec8c\ue28e", num));
		}

		// Token: 0x06007053 RID: 28755 RVA: 0x005B1654 File Offset: 0x005B0654
		internal static Metafile ᜁ(Metafile A_0)
		{
			int num = 2;
			int num2 = 5;
			for (;;)
			{
				Metafile metafile;
				MetafileHeader metafileHeader;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
						goto IL_0052;
					}
					break;
				case 1:
					if (true)
					{
					}
					metafile = PdfMetafile.ᜀ(A_0);
					num2 = 3;
					continue;
				case 2:
					if (!metafileHeader.IsEmfOrEmfPlus())
					{
						num2 = 1;
						continue;
					}
					return metafile;
				case 3:
					if (metafile == null)
					{
						goto IL_0076;
					}
					return metafile;
				case 4:
					goto IL_007E;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				metafile = A_0;
				metafileHeader = metafile.GetMetafileHeader();
				num2 = 2;
				continue;
				IL_0076:
				num2 = 4;
			}
			IL_0052:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ued7f\ue781\uf083\ue785\uee87\ue389\ue08b\ueb8d", num));
			IL_007E:
			throw new ArgumentException(PdfNamedAction.b("\ue37f\ue381\uea83ꚅ\ue687\ue589\uf88b꺍\ue08f\uf391\ue693\ue595ﶗ몙\uf19bﮝ풟쎡슣쾥쒧쾩芫躭\uf6af\uddb1욳\udbb5\ud9b7캹鲻ힽ뎿\ue2c1뇃\ua8c5ꏇ\ua4c9ꏋ맍뻏ﳑ", num));
		}

		// Token: 0x06007054 RID: 28756 RVA: 0x005B1738 File Offset: 0x005B0738
		private static Metafile ᜀ(Metafile A_0)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					Metafile metafile;
					IntPtr henhmetafile;
					int metaFileBitsEx;
					MetafileHeader metafileHeader;
					IntPtr intPtr2;
					byte[] array;
					int metaFileBitsEx2;
					switch (num2)
					{
					case 0:
						return metafile;
					case 1:
					{
						Rectangle rectangle = new Rectangle(0, 0, A_0.Width, A_0.Height);
						Bitmap bitmap = new Bitmap(1, 1);
						Graphics graphics = Graphics.FromImage(bitmap);
						IntPtr hdc = graphics.GetHdc();
						MemoryStream memoryStream = new MemoryStream();
						metafile = new Metafile(memoryStream, hdc, rectangle, MetafileFrameUnit.Pixel, EmfType.EmfOnly);
						graphics.Dispose();
						graphics = Graphics.FromImage(metafile);
						Rectangle rectangle2 = rectangle;
						graphics.DrawImage(A_0, rectangle2, rectangle2, GraphicsUnit.Pixel);
						graphics.Dispose();
						memoryStream.Dispose();
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0129;
					case 3:
					{
						A_0 = (Metafile)A_0.Clone();
						SizeF physicalDimension = A_0.PhysicalDimension;
						henhmetafile = A_0.GetHenhmetafile();
						metaFileBitsEx = sprᱚ.GetMetaFileBitsEx(henhmetafile, 0, null);
						num2 = 15;
						continue;
					}
					case 4:
						goto IL_0075;
					case 5:
						if (!metafileHeader.IsEmfOrEmfPlus())
						{
							num2 = 3;
							continue;
						}
						num2 = 9;
						continue;
					case 6:
					{
						IntPtr intPtr = IntPtr.Zero;
						intPtr2 = sprᱚ.CreateDC(PdfNamedAction.b("욁춃햅\ud887욉춋힍", num), null, null, IntPtr.Zero);
						float num3 = PdfUnitConvertor.ᜄ / PdfUnitConvertor.ᜂ * 25.4f;
						float num4 = PdfUnitConvertor.ᜅ / PdfUnitConvertor.ᜃ * 25.4f;
						float num5 = PdfUnitConvertor.ᜀ / num3;
						float num6 = PdfUnitConvertor.ᜁ / num4;
						spr\u2045 spr_u = default(spr\u2045);
						SizeF physicalDimension;
						spr_u.ᜁ = (int)(physicalDimension.Width * num5);
						spr_u.ᜂ = (int)(physicalDimension.Height * num6);
						spr_u.ᜀ = 8;
						intPtr = sprᱚ.SetWinMetaFileBits(metaFileBitsEx, array, intPtr2, ref spr_u);
						num2 = 13;
						continue;
					}
					case 8:
						return metafile;
					case 9:
						if (metafileHeader.Type == MetafileType.EmfPlusDual)
						{
							num2 = 1;
							continue;
						}
						return metafile;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C6;
						default:
						{
							if (false)
							{
							}
							IntPtr intPtr;
							metafile = new Metafile(intPtr, true);
							num2 = 2;
							continue;
						}
						}
						break;
					case 11:
						goto IL_01C6;
					case 12:
						if (metaFileBitsEx2 > 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_007A;
					case 13:
					{
						IntPtr intPtr;
						if (intPtr != IntPtr.Zero)
						{
							num2 = 10;
							continue;
						}
						goto IL_0129;
					}
					case 14:
						goto IL_007A;
					case 15:
						if (metaFileBitsEx > 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_007A;
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					metafileHeader = A_0.GetMetafileHeader();
					metafile = null;
					num2 = 5;
					continue;
					IL_007A:
					if (true)
					{
					}
					sprᱚ.DeleteEnhMetaFile(henhmetafile);
					A_0.Dispose();
					num2 = 8;
					continue;
					IL_0129:
					sprᱚ.DeleteDC(intPtr2);
					num2 = 14;
					continue;
					IL_01C6:
					array = new byte[metaFileBitsEx];
					metaFileBitsEx2 = sprᱚ.GetMetaFileBitsEx(henhmetafile, metaFileBitsEx, array);
					num2 = 12;
				}
				IL_0075:
				throw new ArgumentNullException(PdfNamedAction.b("\ueb81\ue983\ue785\uef87\uef89", num));
			}
			}
		}

		// Token: 0x06007055 RID: 28757 RVA: 0x005B1A74 File Offset: 0x005B0A74
		public void SetTransparency(float alphaPen, float alphaBrush, PdfBlendMode blendMode, bool transparency)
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
			this.ᜌ = alphaBrush;
			this.ᜋ = alphaPen;
			this.ᜎ = blendMode;
			this.ᜍ = transparency;
		}

		// Token: 0x04005D3E RID: 23870
		private new Metafile ᜀ;

		// Token: 0x04005D3F RID: 23871
		private PdfTemplate ᜁ;

		// Token: 0x04005D40 RID: 23872
		private bool ᜂ;

		// Token: 0x04005D41 RID: 23873
		private bool[] \u25D8\u0090\u0093\u008B;

		// Token: 0x04005D42 RID: 23874
		private spr\u1DE9 ᜃ;

		// Token: 0x04005D43 RID: 23875
		private spr\u257A ᜄ;

		// Token: 0x04005D44 RID: 23876
		private int[] \u2609\u0082\u00B0\u0096;

		// Token: 0x04005D45 RID: 23877
		private bool ᜅ;

		// Token: 0x04005D46 RID: 23878
		private Metafile ᜆ;

		// Token: 0x04005D47 RID: 23879
		private long ᜇ;

		// Token: 0x04005D48 RID: 23880
		private ArrayList ᜈ;

		// Token: 0x04005D49 RID: 23881
		private float ᜉ;

		// Token: 0x04005D4A RID: 23882
		private GraphicsUnit ᜊ;

		// Token: 0x04005D4B RID: 23883
		private float ᜋ;

		// Token: 0x04005D4C RID: 23884
		private float ᜌ;

		// Token: 0x04005D4D RID: 23885
		private bool ᜍ;

		// Token: 0x04005D4E RID: 23886
		private PdfBlendMode ᜎ;
	}
}
