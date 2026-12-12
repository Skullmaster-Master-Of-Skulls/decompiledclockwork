using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents an indexed colorspace.
	/// </summary>
	// Token: 0x02000E1C RID: 3612
	public class PdfKnownColorSpace : PdfColorSpaces
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006B57 RID: 27479 RVA: 0x0056EA9C File Offset: 0x0056DA9C
		public PdfKnownColorSpace()
		{
			this.ᜃ.ᜁ(new sprỨ(this.ᜀ));
			this.ᜁ();
		}

		/// <summary>
		/// Gets or sets the base colorspace. 
		/// </summary>
		/// <value>The color space in which the values in the color table are to be interpreted.</value>
		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06006B58 RID: 27480 RVA: 0x0056EAE4 File Offset: 0x0056DAE4
		// (set) Token: 0x06006B59 RID: 27481 RVA: 0x0056EB28 File Offset: 0x0056DB28
		public PdfColorSpaces BaseColorSpace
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
				this.ᜀ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the index of the max color.
		/// </summary>
		/// <value>The maximum index that can be used to access the values in the color table.</value>
		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06006B5A RID: 27482 RVA: 0x0056EB70 File Offset: 0x0056DB70
		// (set) Token: 0x06006B5B RID: 27483 RVA: 0x0056EBB4 File Offset: 0x0056DBB4
		public int MaxColorIndex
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
				return this.ᜁ;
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
				this.ᜁ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the color table. 
		/// </summary>
		/// <value>The table of color components.</value>
		/// <remarks>The color table data must be m * (maxIndex + 1) bytes long, where m is the number of color components in the base color space. Each byte is an unsigned integer in the range 0 to 255 that is scaled to the range of the corresponding color component in the base color space; that is, 0 corresponds to the minimum value in the range for that component, and 255 corresponds to the maximum.</remarks>
		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06006B5C RID: 27484 RVA: 0x0056EBFC File Offset: 0x0056DBFC
		// (set) Token: 0x06006B5D RID: 27485 RVA: 0x0056EC40 File Offset: 0x0056DC40
		public byte[] IndexedColorTable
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
				return this.ᜂ;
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
				this.ᜂ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets the profile data.
		/// </summary>
		/// <returns>The profile data.</returns>
		// Token: 0x06006B5E RID: 27486 RVA: 0x0056EC88 File Offset: 0x0056DC88
		public byte[] GetProfileData()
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
			byte[] array = new byte[1000];
			return this.ᜂ;
		}

		// Token: 0x06006B5F RID: 27487 RVA: 0x0056ECD8 File Offset: 0x0056DCD8
		protected void Save()
		{
			byte[] array;
			for (;;)
			{
				array = null;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0071;
					case 1:
						goto IL_0082;
					case 2:
						array = this.GetProfileData();
						goto IL_007A;
					case 3:
						if (this.ᜂ == null)
						{
							num = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007A;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							array = this.ᜂ;
							num = 0;
							continue;
						}
						break;
					}
					break;
					IL_007A:
					num = 1;
				}
			}
			IL_0071:
			IL_0082:
			this.ᜃ.ᜋ();
			this.ᜃ.ᜆ().Write(array, 0, array.Length);
		}

		// Token: 0x06006B60 RID: 27488 RVA: 0x0056ED8C File Offset: 0x0056DD8C
		private void ᜁ()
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
				lock (PdfColorSpaces.s_syncObject)
				{
					for (;;)
					{
						spr\u24C6 spr_u24C = PdfNewDocument.Cache.ᜃ(this);
						spr\u23E2 spr_u23E = null;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AC;
							case 1:
								goto IL_009D;
							case 2:
								goto IL_009D;
							case 3:
								spr_u23E = this.ᜀ();
								num = 1;
								continue;
							case 4:
								if (spr_u24C == null)
								{
									num = 3;
									continue;
								}
								spr_u23E = spr_u24C.ᜀ();
								num = 2;
								continue;
							}
							break;
							IL_009D:
							((spr\u24C6)this).ᜀ(spr_u23E);
							num = 0;
						}
					}
					IL_00AC:;
				}
				break;
			}
		}

		// Token: 0x06006B61 RID: 27489 RVA: 0x0056EE60 File Offset: 0x0056DE60
		private new spr\u2077 ᜀ()
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				spr\u2077 spr_u;
				for (;;)
				{
					spr_u = new spr\u2077();
					int num2 = 5;
					for (;;)
					{
						spr\u1736 spr_u3;
						switch (num2)
						{
						case 0:
							if (this.ᜀ is PdfCalGrayColorSpace)
							{
								num2 = 23;
								continue;
							}
							num2 = 15;
							continue;
						case 1:
							goto IL_027B;
						case 2:
						{
							string text;
							if (text == PdfNamedAction.b("삂좄\ude86슈", num))
							{
								num2 = 7;
								continue;
							}
							num2 = 24;
							continue;
						}
						case 3:
							goto IL_027B;
						case 4:
						{
							spr\u2017 spr_u2 = new spr\u2017(PdfNamedAction.b("쪂\ueb84\ue386\uec88\uf38a\ue88c\ueb8e", num));
							spr_u.ᜃ(spr_u2);
							spr_u3 = new spr\u1736(this.ᜃ);
							if (true)
							{
							}
							num2 = 10;
							continue;
						}
						case 5:
							if (spr_u != null)
							{
								num2 = 4;
								continue;
							}
							return spr_u;
						case 6:
							goto IL_0212;
						case 7:
						{
							spr\u2017 spr_u4 = new spr\u2017(PdfNamedAction.b("잂\ue084\uf186\ue088\ue88a\ue88c첎\udc90쪒\ude94", num));
							spr_u.ᜃ(spr_u4);
							num2 = 14;
							continue;
						}
						case 8:
							if (this.ᜀ is PdfDeviceColorSpace)
							{
								num2 = 12;
								continue;
							}
							goto IL_027B;
						case 9:
							goto IL_027B;
						case 10:
							if (this.ᜀ != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_0212;
						case 11:
							goto IL_027B;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02F9;
							default:
							{
								if (false)
								{
								}
								PdfDeviceColorSpace pdfDeviceColorSpace = this.ᜀ as PdfDeviceColorSpace;
								string text = pdfDeviceColorSpace.DeviceColorSpaceType.ToString();
								num2 = 21;
								continue;
							}
							}
							break;
						case 13:
							return spr_u;
						case 14:
							goto IL_027B;
						case 15:
							if (this.ᜀ is PdfCalRGBColorSpace)
							{
								num2 = 16;
								continue;
							}
							num2 = 18;
							continue;
						case 16:
						{
							spr\u1736 spr_u5 = new spr\u1736(this.ᜀ);
							spr_u.ᜃ(spr_u5);
							num2 = 11;
							continue;
						}
						case 17:
							goto IL_02F9;
						case 18:
							if (this.ᜀ is PdfLabColorSpace)
							{
								num2 = 17;
								continue;
							}
							num2 = 8;
							continue;
						case 19:
						{
							spr\u2017 spr_u6 = new spr\u2017(PdfNamedAction.b("잂\ue084\uf186\ue088\ue88a\ue88c좎\ue390\uf292\uec94", num));
							spr_u.ᜃ(spr_u6);
							num2 = 9;
							continue;
						}
						case 20:
							num2 = 0;
							continue;
						case 21:
						{
							string text;
							if (text == PdfNamedAction.b("톂슄얆", num))
							{
								num2 = 25;
								continue;
							}
							num2 = 2;
							continue;
						}
						case 22:
							goto IL_027B;
						case 23:
						{
							spr\u1736 spr_u7 = new spr\u1736(this.ᜀ);
							spr_u.ᜃ(spr_u7);
							num2 = 22;
							continue;
						}
						case 24:
						{
							string text;
							if (text == PdfNamedAction.b("쒂\uf784\ue686\uf088\ud88a\uee8c\uee8e\ufd90\uf692", num))
							{
								num2 = 19;
								continue;
							}
							goto IL_027B;
						}
						case 25:
						{
							spr\u2017 spr_u8 = new spr\u2017(PdfNamedAction.b("잂\ue084\uf186\ue088\ue88a\ue88c\udd8e횐톒", num));
							spr_u.ᜃ(spr_u8);
							num2 = 1;
							continue;
						}
						}
						break;
						IL_0212:
						spr_u.ᜃ(spr_u3);
						num2 = 13;
						continue;
						IL_027B:
						spr_u.ᜃ(new spr\u22BC(this.ᜁ));
						num2 = 6;
						continue;
						IL_02F9:
						spr\u1736 spr_u9 = new spr\u1736(this.ᜀ);
						spr_u.ᜃ(spr_u9);
						num2 = 3;
					}
				}
				return spr_u;
			}
			}
		}

		// Token: 0x06006B62 RID: 27490 RVA: 0x0056F23C File Offset: 0x0056E23C
		private new void ᜀ(object A_0, spr\u2353 A_1)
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
			this.Save();
		}

		// Token: 0x0400554A RID: 21834
		private byte \u2609\u008D\u0093\u009D;

		// Token: 0x0400554B RID: 21835
		private new PdfColorSpaces ᜀ = new PdfDeviceColorSpace(PdfColorSpace.RGB);

		// Token: 0x0400554C RID: 21836
		private float \u25D9\u00A6\u0094\u008A;

		// Token: 0x0400554D RID: 21837
		private int ᜁ;

		// Token: 0x0400554E RID: 21838
		private byte \u25D8\u00A8\u0082\u0097;

		// Token: 0x0400554F RID: 21839
		private string[] \u25D9\u0089\u0098\u00AB;

		// Token: 0x04005550 RID: 21840
		private byte[] ᜂ;

		// Token: 0x04005551 RID: 21841
		private float[] \u25D8\u00AD\u009C\u00A4;

		// Token: 0x04005552 RID: 21842
		private long \u25D9\u009E\u00AB\u0084;

		// Token: 0x04005553 RID: 21843
		private sprᩏ ᜃ = new sprᩏ();
	}
}
