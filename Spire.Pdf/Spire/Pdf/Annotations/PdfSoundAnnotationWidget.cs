using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations.Appearance;
using Spire.Pdf.General;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the loaded sound annotation class.
	/// </summary>
	// Token: 0x020000AF RID: 175
	public class PdfSoundAnnotationWidget : PdfStyledAnnotationWidget
	{
		/// <summary>
		/// Gets or sets the sound of the annotation.
		/// </summary>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0009A510 File Offset: 0x00099510
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0009A554 File Offset: 0x00099554
		public PdfSound Sound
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
				return this.ᜀ();
			}
			set
			{
				int num = 8;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜁ = value;
				base.Dictionary.ᜇ(PdfNamedAction.b("햅\ue787ﾉ\ue28b\uea8d", num));
				spr\u1736 spr_u = new spr\u1736(this.ᜁ);
				base.Dictionary.ᜁ(PdfNamedAction.b("햅\ue787ﾉ\ue28b\uea8d", num), spr_u);
				base.Dictionary.\u1718();
			}
		}

		/// <summary>
		/// Gets the filename of the annotation.
		/// </summary>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0009A5EC File Offset: 0x000995EC
		public string FileName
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
				return this.ᜂ();
			}
		}

		/// <summary>
		/// Gets or sets the icon of the annotation.
		/// </summary>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0009A630 File Offset: 0x00099630
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0009A674 File Offset: 0x00099674
		public PdfSoundIcon Icon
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
				return this.ᜁ();
			}
			set
			{
				int num = 10;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
				base.Dictionary.ᜀ(PdfNamedAction.b("욇\ueb89\ue18b\ueb8d", num), this.ᜃ.ToString());
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0009A6E8 File Offset: 0x000996E8
		private string ᜂ()
		{
			int num = 14;
			string text;
			for (;;)
			{
				IL_001D:
				text = string.Empty;
				for (;;)
				{
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00C0;
						case 1:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("\udf8b\ue18d\ue58fﲑ\uf093", num)))
							{
								num2 = 2;
								continue;
							}
							return text;
						case 2:
						{
							spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("\udf8b\ue18d\ue58fﲑ\uf093", num))) as spr\u1C3E;
							sprᡧ sprᡧ = spr_u1C3E.ᜈ(PdfNamedAction.b("\ud88b", num)) as sprᡧ;
							text = sprᡧ.ᜋ().ToString();
							num2 = 0;
							continue;
						}
						}
						goto IL_001D;
					}
					IL_00C0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00D6;
					}
				}
			}
			IL_00D6:
			if (false)
			{
			}
			return text;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0009A7D4 File Offset: 0x000997D4
		private PdfSoundIcon ᜁ()
		{
			int num = 5;
			PdfSoundIcon pdfSoundIcon;
			for (;;)
			{
				IL_001D:
				pdfSoundIcon = PdfSoundIcon.Mic;
				for (;;)
				{
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u2017 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("춂\ue484\uea86\uec88", num)) as spr\u2017;
							pdfSoundIcon = this.ᜁ(spr_u.ᜅ().ToString());
							num2 = 2;
							continue;
						}
						case 1:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("춂\ue484\uea86\uec88", num)))
							{
								num2 = 0;
								continue;
							}
							return pdfSoundIcon;
						case 2:
							goto IL_009A;
						}
						goto IL_001D;
					}
					IL_009A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00B0;
					}
				}
			}
			IL_00B0:
			if (false)
			{
			}
			return pdfSoundIcon;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0009A89C File Offset: 0x0009989C
		private PdfSoundIcon ᜁ(string A_0)
		{
			int num = 5;
			PdfSoundIcon pdfSoundIcon;
			for (;;)
			{
				pdfSoundIcon = PdfSoundIcon.Mic;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return pdfSoundIcon;
					case 1:
						num2 = 3;
						continue;
					case 2:
						return pdfSoundIcon;
					case 3:
						return pdfSoundIcon;
					case 4:
						num2 = 5;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0047;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							if (!(A_0 == PdfNamedAction.b("캂\uec84\ue486", num)))
							{
								num2 = 7;
								continue;
							}
							pdfSoundIcon = PdfSoundIcon.Mic;
							num2 = 2;
							continue;
						}
						break;
					case 6:
						if (A_0 != null)
						{
							goto IL_0047;
						}
						return pdfSoundIcon;
					case 7:
						num2 = 8;
						continue;
					case 8:
						if (!(A_0 == PdfNamedAction.b("킂\uf584\ue286\ue888\ue08a\ue88cﶎ", num)))
						{
							num2 = 1;
							continue;
						}
						pdfSoundIcon = PdfSoundIcon.Speaker;
						num2 = 0;
						continue;
					}
					break;
					IL_0047:
					num2 = 4;
				}
			}
			return pdfSoundIcon;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0009A9B0 File Offset: 0x000999B0
		private new PdfSound ᜀ()
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				PdfSound pdfSound;
				for (;;)
				{
					string text = this.ᜂ();
					pdfSound = new PdfSound(text);
					int num2 = 8;
					for (;;)
					{
						spr\u1C3E spr_u1C3E;
						switch (num2)
						{
						case 0:
							pdfSound.Bits = (spr_u1C3E.ᜈ(PdfNamedAction.b("좉", num)) as spr\u22BC).ᜀ();
							num2 = 9;
							continue;
						case 1:
							pdfSound.Channels = PdfSoundChannels.Mono;
							num2 = 11;
							continue;
						case 2:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\ud889", num)))
							{
								num2 = 14;
								continue;
							}
							goto IL_0297;
						case 3:
							goto IL_0297;
						case 4:
						{
							int num3;
							if (num3 == 1)
							{
								num2 = 1;
								continue;
							}
							pdfSound.Channels = PdfSoundChannels.Stereo;
							num2 = 10;
							continue;
						}
						case 5:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쾉", num)))
							{
								num2 = 12;
								continue;
							}
							return pdfSound;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016D;
							default:
								if (false)
								{
								}
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("즉", num)))
								{
									num2 = 13;
									continue;
								}
								goto IL_013C;
							}
							break;
						case 7:
							spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("\ud989\ue38bﮍﺏ\uf691", num))) as spr\u1C3E;
							num2 = 16;
							continue;
						case 8:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("\ud989\ue38bﮍﺏ\uf691", num)))
							{
								num2 = 7;
								continue;
							}
							return pdfSound;
						case 9:
							goto IL_0267;
						case 10:
							goto IL_013C;
						case 11:
							goto IL_013C;
						case 12:
							goto IL_016D;
						case 13:
						{
							int num3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("즉", num)) as spr\u22BC).ᜀ();
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						case 14:
							pdfSound.Rate = (spr_u1C3E.ᜈ(PdfNamedAction.b("\ud889", num)) as spr\u22BC).ᜀ();
							num2 = 3;
							continue;
						case 15:
							return pdfSound;
						case 16:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("좉", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_0267;
						}
						break;
						IL_013C:
						num2 = 5;
						continue;
						IL_016D:
						spr\u2017 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("쾉", num)) as spr\u2017;
						pdfSound.Encoding = this.ᜀ(spr_u.ᜅ().ToString());
						num2 = 15;
						continue;
						IL_0267:
						num2 = 2;
						continue;
						IL_0297:
						num2 = 6;
					}
				}
				return pdfSound;
			}
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0009ACA8 File Offset: 0x00099CA8
		private new PdfSoundEncoding ᜀ(string A_0)
		{
			int num = 11;
			PdfSoundEncoding pdfSoundEncoding;
			for (;;)
			{
				pdfSoundEncoding = PdfSoundEncoding.Raw;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!(A_0 == PdfNamedAction.b("쒈ﺊ소\uee8e\ue690", num)))
						{
							goto IL_019D;
						}
						pdfSoundEncoding = PdfSoundEncoding.MuLaw;
						num2 = 14;
						continue;
					case 1:
						return pdfSoundEncoding;
					case 2:
						if (A_0 != null)
						{
							num2 = 13;
							continue;
						}
						return pdfSoundEncoding;
					case 3:
						return pdfSoundEncoding;
					case 4:
						if (true)
						{
						}
						if (!(A_0 == PdfNamedAction.b("좈잊\uec8c\uf88e", num)))
						{
							num2 = 9;
							continue;
						}
						pdfSoundEncoding = PdfSoundEncoding.ALaw;
						num2 = 10;
						continue;
					case 5:
						return pdfSoundEncoding;
					case 6:
						num2 = 11;
						continue;
					case 7:
						num2 = 4;
						continue;
					case 8:
						if (!(A_0 == PdfNamedAction.b("\udb88\uea8a戴", num)))
						{
							num2 = 6;
							continue;
						}
						pdfSoundEncoding = PdfSoundEncoding.Raw;
						num2 = 1;
						continue;
					case 9:
						num2 = 3;
						continue;
					case 10:
						return pdfSoundEncoding;
					case 11:
						if (!(A_0 == PdfNamedAction.b("\uda88\ue28a\uea8c\ue18e\uf490\uf792", num)))
						{
							num2 = 12;
							continue;
						}
						pdfSoundEncoding = PdfSoundEncoding.Signed;
						num2 = 5;
						continue;
					case 12:
						num2 = 0;
						continue;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019D;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 14:
						return pdfSoundEncoding;
					}
					break;
					IL_019D:
					num2 = 7;
				}
			}
			return pdfSoundEncoding;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0009AE60 File Offset: 0x00099E60
		internal PdfSoundAnnotationWidget(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
		{
			int num = 8;
			base..ctor(A_0, A_1);
			spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(A_0.ᜈ(PdfNamedAction.b("햅\ue787ﾉ\ue28b\uea8d", num))) as spr\u1C3E;
			sprᡧ sprᡧ = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("튅", num))) as sprᡧ;
			if (sprᡧ != null)
			{
				string text = sprᡧ.ᜋ();
				spr\u1736 spr_u = A_0.ᜈ(PdfNamedAction.b("햅\ue787ﾉ\ue28b\uea8d", num)) as spr\u1736;
				if (spr\u1736.ᜁ(spr_u, null))
				{
					throw new ArgumentNullException();
				}
				sprᩏ sprᩏ = spr_u.ᜅ() as sprᩏ;
				byte[] array = sprᩏ.ᜃ();
				string fileName = Path.GetFileName(text);
				FileStream fileStream = File.Create(fileName);
				fileStream.Write(array, 0, array.Length);
				fileStream.Close();
				this.ᜂ = A_0;
				this.ᜀ = A_1;
				this.ᜁ = new PdfSound(text, true);
				return;
			}
			else
			{
				spr\u1736 spr_u2 = A_0.ᜈ(PdfNamedAction.b("햅\ue787ﾉ\ue28b\uea8d", num)) as spr\u1736;
				if (spr\u1736.ᜁ(spr_u2, null))
				{
					throw new ArgumentNullException();
				}
				this.ᜂ = A_0;
				this.ᜀ = A_1;
				this.ᜁ = new PdfSound();
				return;
			}
		}

		// Token: 0x040005FD RID: 1533
		private bool \u2460\u0083\u00A4\u0094;

		// Token: 0x040005FE RID: 1534
		private float \u25D8\u00A4\u008D\u00A7;

		// Token: 0x040005FF RID: 1535
		private new spr\u202B ᜀ;

		// Token: 0x04000600 RID: 1536
		private string[] \u2609\u0094\u0090\u007F;

		// Token: 0x04000601 RID: 1537
		private new PdfSound ᜁ;

		// Token: 0x04000602 RID: 1538
		private spr\u1C3E ᜂ;

		// Token: 0x04000603 RID: 1539
		private PdfSoundIcon ᜃ;

		// Token: 0x04000604 RID: 1540
		private PdfAppearance ᜄ;
	}
}
