using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a CalGray colorspace.
	/// </summary>
	// Token: 0x02000E17 RID: 3607
	public class PdfCalGrayColorSpace : PdfColorSpaces, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006B32 RID: 27442 RVA: 0x0056CA3C File Offset: 0x0056BA3C
		public PdfCalGrayColorSpace()
		{
			this.ᜁ();
		}

		/// <summary>
		/// Gets or sets the black point. 
		/// </summary>
		/// <value>An array of three numbers [XB YB ZB] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse black point. Default value: [ 0.0 0.0 0.0 ].</value>
		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06006B33 RID: 27443 RVA: 0x0056CA7C File Offset: 0x0056BA7C
		// (set) Token: 0x06006B34 RID: 27444 RVA: 0x0056CAC0 File Offset: 0x0056BAC0
		public double[] BlackPoint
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
				int num = 18;
				int num2 = 3;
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
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_009C;
						case 1:
							goto IL_0086;
						case 2:
							if (value.Length != 3)
							{
								num2 = 0;
								continue;
							}
							goto IL_009E;
						}
						if (value != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_009E;
					}
					IL_0086:
					num2 = 2;
				}
				IL_009C:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("튏ﺑ\uf593\uf595\uf397쪙\uf39b\uf79d캟횡", num), PdfNamedAction.b("튏ﺑ\uf593\uf595\uf397쪙\uf39b\uf79d캟횡蒣장\udaa7\ud8a9춫\ud7ad邯\udcb1톳펵\udcb7骹톻톽늿ꟁ\ue4c3닅ꃇꯉꋋ\ueecd\ue3cf\uf2d1ꋓ럕듗꿙맛귝컟", num));
				IL_009E:
				this.ᜂ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the gamma.
		/// </summary>
		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06006B35 RID: 27445 RVA: 0x0056CB78 File Offset: 0x0056BB78
		// (set) Token: 0x06006B36 RID: 27446 RVA: 0x0056CBBC File Offset: 0x0056BBBC
		public double Gamma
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
		/// Gets or sets the white point.
		/// </summary>
		/// <value>An array of three numbers [XW YW ZW] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse white point. The numbers XW and ZW must be positive, and YW must be equal to 1.0.</value>
		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06006B37 RID: 27447 RVA: 0x0056CC04 File Offset: 0x0056BC04
		// (set) Token: 0x06006B38 RID: 27448 RVA: 0x0056CC48 File Offset: 0x0056BC48
		public double[] WhitePoint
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
				int num = 4;
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (value.Length != 3)
						{
							num2 = 3;
							continue;
						}
						goto IL_00C0;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						goto IL_0062;
					case 3:
						goto IL_009C;
					}
					if (value == null)
					{
						num2 = 2;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_0062:
				goto IL_009E;
				IL_009C:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("햁\uec83\uef85ﲇ\uef89\udc8b\ue18d憐ﲑ\ue093", num), PdfNamedAction.b("햁\uec83\uef85ﲇ\uef89\udc8b\ue18d憐ﲑ\ue093뚕聯\ue899\uee9bﾝ\ud99f芡쪣쎥춧캩貫쎭\udfaf삱톳隵첷특\uddbb킽\ue0bf\uf1c1\ue4c3냅꧇ꛉ맋ꯍꏏﳑ", num));
				IL_009E:
				throw new ArgumentNullException(PdfNamedAction.b("햁\uec83\uef85ﲇ\uef89\udc8b\ue18d憐ﲑ\ue093", num), PdfNamedAction.b("햁\uec83\uef85ﲇ\uef89\udc8b\ue18d憐ﲑ\ue093뚕聯\ue899\uee9bﾝ\ud99f芡잣장욧쒩쎫\udaad邯킱톳隵횷쾹킻튽\ueebf", num));
				IL_00C0:
				this.ᜀ = value;
				this.ᜁ();
			}
		}

		// Token: 0x06006B39 RID: 27449 RVA: 0x0056CD24 File Offset: 0x0056BD24
		private void ᜁ()
		{
			lock (PdfColorSpaces.s_syncObject)
			{
				for (;;)
				{
					IL_0046:
					spr\u24C6 spr_u24C = PdfNewDocument.Cache.ᜃ(this);
					spr\u23E2 spr_u23E = null;
					for (;;)
					{
						IL_0054:
						int num = 0;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0054;
							default:
								if (false)
								{
								}
								switch (num)
								{
								case 0:
									if (spr_u24C == null)
									{
										num = 4;
										continue;
									}
									spr_u23E = spr_u24C.ᜀ();
									num = 2;
									continue;
								case 1:
									goto IL_00A8;
								case 2:
									goto IL_0096;
								case 3:
									goto IL_0096;
								case 4:
									spr_u23E = this.ᜀ();
									if (true)
									{
									}
									num = 3;
									continue;
								}
								goto IL_0046;
								IL_0096:
								((spr\u24C6)this).ᜀ(spr_u23E);
								num = 1;
								break;
							}
						}
					}
				}
				IL_00A8:;
			}
		}

		// Token: 0x06006B3A RID: 27450 RVA: 0x0056CDFC File Offset: 0x0056BDFC
		private new spr\u2077 ᜀ()
		{
			int num = 19;
			spr\u2077 spr_u;
			for (;;)
			{
				IL_0029:
				spr_u = new spr\u2077();
				int num2 = 3;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					switch (num2)
					{
					case 0:
						goto IL_004F;
					case 1:
						goto IL_005E;
					case 2:
						spr_u1C3E.ᜁ(PdfNamedAction.b("펐ﾒ\uf494\uf496\uf298쮚\uf29c\uf69e쾠힢", num), new spr\u2077(this.ᜂ));
						num2 = 0;
						continue;
					case 3:
						if (spr_u != null)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						return spr_u;
					case 4:
					{
						spr\u2017 spr_u2 = new spr\u2017(PdfNamedAction.b("튐\uf292璉킖\ueb98漢\ue49c", num));
						spr_u.ᜃ(spr_u2);
						spr_u1C3E = new spr\u1C3E();
						spr_u1C3E.ᜁ(PdfNamedAction.b("욐ﮒﲔ\ue396ﲘ쮚\uf29c\uf69e쾠힢", num), new spr\u2077(this.ᜀ));
						spr_u1C3E.ᜁ(PdfNamedAction.b("횐\uf292\uf894殺\uf898", num), new spr\u22BC(this.ᜁ));
						num2 = 5;
						continue;
					}
					case 5:
						if (this.ᜂ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_004F;
					}
					goto IL_0029;
					IL_004F:
					spr_u.ᜃ(spr_u1C3E);
					num2 = 1;
				}
				IL_005E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0074;
				}
			}
			IL_0074:
			if (false)
			{
			}
			return spr_u;
		}

		// Token: 0x0400552B RID: 21803
		private bool \u25D8\u0087\u00AF\u0090;

		// Token: 0x0400552C RID: 21804
		private new double[] ᜀ = new double[] { 0.9505, 1.0, 1.089 };

		// Token: 0x0400552D RID: 21805
		private double ᜁ = 1.0;

		// Token: 0x0400552E RID: 21806
		private int \u25D9\u0096\u00A3\u0098;

		// Token: 0x0400552F RID: 21807
		private double[] ᜂ;
	}
}
