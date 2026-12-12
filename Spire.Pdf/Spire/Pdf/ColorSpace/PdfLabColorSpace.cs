using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.ColorSpace
{
	/// <summary>
	/// Represents a Lab colorspace
	/// </summary>
	// Token: 0x02000E19 RID: 3609
	public class PdfLabColorSpace : PdfColorSpaces, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006B3F RID: 27455 RVA: 0x0056D0D8 File Offset: 0x0056C0D8
		public PdfLabColorSpace()
		{
			this.ᜁ();
		}

		/// <summary>
		/// Gets or sets BlackPoint
		/// </summary>
		/// <value>An array of three numbers [XB YB ZB] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse black point.</value>
		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06006B40 RID: 27456 RVA: 0x0056D108 File Offset: 0x0056C108
		// (set) Token: 0x06006B41 RID: 27457 RVA: 0x0056D14C File Offset: 0x0056C14C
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
				return this.ᜁ;
			}
			set
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value.Length != 3)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A1;
					case 2:
						num2 = 1;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_005E;
						}
						break;
					}
					IL_0029:
					if (value != null)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_00A1;
					goto IL_0029;
				}
				IL_005E:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("㱽\uec7f\ue381\ue783\ued85\ud887\ue589\ue58b\ue08d\ue48f", num), PdfNamedAction.b("㱽\uec7f\ue381\ue783\ued85\ud887\ue589\ue58b\ue08d\ue48f늑\uf593\ue495\uea97ﮙ\ue59b뺝캟잡솣슥袧잩쎫\udcad햯銱삳\udeb5\ud9b7풹鲻趽\ue0bf듁ꗃ\uaac5뷇꿉뿋\ue0cd", num));
				IL_00A1:
				this.ᜁ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the Range
		/// </summary>
		/// <value>An array of three numbers [XB YB ZB] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse black point.</value>
		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06006B42 RID: 27458 RVA: 0x0056D208 File Offset: 0x0056C208
		// (set) Token: 0x06006B43 RID: 27459 RVA: 0x0056D24C File Offset: 0x0056C24C
		public double[] Range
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
				return this.ᜂ;
			}
			set
			{
				int num = 10;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0011;
						}
						goto Block_2;
					case 1:
						num2 = 3;
						continue;
					case 3:
						if (value.Length != 4)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						goto IL_00A1;
					}
					IL_0029:
					if (value != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
					IL_0011:
					goto IL_0029;
				}
				Block_2:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uda87\ueb89\ue28b\ue98d\uf58f", num), PdfNamedAction.b("\uda87\ueb89\ue28b\ue98d\uf58f늑\uf593\ue495\uea97ﮙ\ue59b뺝캟잡솣슥袧잩쎫\udcad햯銱삳\udeb5\ud9b7풹鲻趽\ue0bf듁ꗃ\uaac5뷇꿉뿋\ue0cd", num));
				IL_00A1:
				this.ᜂ = value;
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the white point
		/// </summary>
		/// <value>An array of three numbers [XW YW ZW] specifying the tristimulus value, in the CIE 1931 XYZ space, of the diffuse white point. </value>
		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06006B44 RID: 27460 RVA: 0x0056D308 File Offset: 0x0056C308
		// (set) Token: 0x06006B45 RID: 27461 RVA: 0x0056D34C File Offset: 0x0056C34C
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
				int num = 7;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0080;
					case 2:
						if (value.Length != 3)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00BA;
						}
						break;
					case 3:
						goto IL_0046;
					}
					if (value == null)
					{
						if (true)
						{
						}
						num2 = 3;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_0046:
				throw new ArgumentNullException(PdfNamedAction.b("튄\uef86\ue088ﾊ\ue88c\udf8eﺐ朗ﮔ\ue396", num), PdfNamedAction.b("튄\uef86\ue088ﾊ\ue88c\udf8eﺐ朗ﮔ\ue396릘漢\uef9c\ued9e삠\udaa2薤쒦좨얪쎬삮얰鎲ힴ튶馸햺좼펾귀\uedc2", num));
				IL_0080:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("튄\uef86\ue088ﾊ\ue88c\udf8eﺐ朗ﮔ\ue396", num), PdfNamedAction.b("튄\uef86\ue088ﾊ\ue88c\udf8eﺐ朗ﮔ\ue396릘漢\uef9c\ued9e삠\udaa2薤즦첨캪즬辮\udcb0\udcb2잴튶馸쾺햼\udebe꿀\ue3c2\uf6c4\ue7c6뿈\uaacaꇌ뫎듐ꃒﯔ", num));
				IL_00BA:
				if (false)
				{
				}
				this.ᜀ = value;
				this.ᜁ();
			}
		}

		// Token: 0x06006B46 RID: 27462 RVA: 0x0056D428 File Offset: 0x0056C428
		private void ᜁ()
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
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
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (spr_u24C == null)
							{
								num = 4;
								continue;
							}
							spr_u23E = spr_u24C.ᜀ();
							num = 1;
							continue;
						case 1:
							goto IL_009D;
						case 2:
							goto IL_009D;
						case 3:
							goto IL_00AC;
						case 4:
							spr_u23E = this.ᜀ();
							num = 2;
							continue;
						}
						break;
						IL_009D:
						((spr\u24C6)this).ᜀ(spr_u23E);
						num = 3;
					}
				}
				IL_00AC:;
			}
		}

		// Token: 0x06006B47 RID: 27463 RVA: 0x0056D4FC File Offset: 0x0056C4FC
		private new spr\u2077 ᜀ()
		{
			int num = 18;
			spr\u2077 spr_u;
			for (;;)
			{
				spr_u = new spr\u2077();
				int num2 = 4;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					switch (num2)
					{
					case 0:
						goto IL_009E;
					case 1:
						goto IL_0126;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							spr_u1C3E.ᜁ(PdfNamedAction.b("슏\uf391望\uf195ﶗ", num), new spr\u2077(this.ᜂ));
							num2 = 1;
							continue;
						}
						break;
					case 3:
						if (this.ᜂ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0126;
					case 4:
						if (spr_u != null)
						{
							num2 = 8;
							continue;
						}
						return spr_u;
					case 5:
						spr_u1C3E.ᜁ(PdfNamedAction.b("튏ﺑ\uf593\uf595\uf397쪙\uf39b\uf79d캟횡", num), new spr\u2077(this.ᜁ));
						num2 = 0;
						continue;
					case 6:
						return spr_u;
					case 7:
						if (this.ᜁ != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_009E;
					case 8:
					{
						if (true)
						{
						}
						spr\u2017 spr_u2 = new spr\u2017(PdfNamedAction.b("\udc8f\uf391\uf693", num));
						spr_u.ᜃ(spr_u2);
						spr_u1C3E = new spr\u1C3E();
						spr_u1C3E.ᜁ(PdfNamedAction.b("잏晴ﶓ\ue295ﶗ쪙\uf39b\uf79d캟횡", num), new spr\u2077(this.ᜀ));
						num2 = 7;
						continue;
					}
					}
					break;
					IL_009E:
					num2 = 3;
					continue;
					IL_0126:
					spr_u.ᜃ(spr_u1C3E);
					num2 = 6;
				}
			}
			return spr_u;
		}

		// Token: 0x04005536 RID: 21814
		private new double[] ᜀ = new double[] { 0.9505, 1.0, 1.089 };

		// Token: 0x04005537 RID: 21815
		private bool[] \u2609\u0080\u00AC\u0089;

		// Token: 0x04005538 RID: 21816
		private double[] ᜁ;

		// Token: 0x04005539 RID: 21817
		private bool[] \u25D9\u00AD\u00A9\u009E;

		// Token: 0x0400553A RID: 21818
		private byte \u25D9\u0095\u00A2\u00A1;

		// Token: 0x0400553B RID: 21819
		private int[] \u25D8\u0097ª\u0098;

		// Token: 0x0400553C RID: 21820
		private int \u25D8\u008D\u00AB\u0096;

		// Token: 0x0400553D RID: 21821
		private string \u2460\u0097\u0081\u0093;

		// Token: 0x0400553E RID: 21822
		private double[] ᜂ;
	}
}
