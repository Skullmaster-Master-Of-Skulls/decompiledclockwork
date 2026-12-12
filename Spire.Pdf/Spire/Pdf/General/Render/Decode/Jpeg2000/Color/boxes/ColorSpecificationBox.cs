using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color.boxes
{
	// Token: 0x02000D6E RID: 3438
	public sealed class ColorSpecificationBox : JP2Box
	{
		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x060066DE RID: 26334 RVA: 0x00531AC0 File Offset: 0x00530AC0
		public ColorSpace.MethodEnum Method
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

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060066DF RID: 26335 RVA: 0x00531B04 File Offset: 0x00530B04
		public ColorSpace.CSEnum ColorSpace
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

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x060066E0 RID: 26336 RVA: 0x00531B48 File Offset: 0x00530B48
		public string ColorSpaceString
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
				return this.ᜁ.ToString();
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x060066E1 RID: 26337 RVA: 0x00531B94 File Offset: 0x00530B94
		public string MethodString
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
				return this.ᜀ.ToString();
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x060066E2 RID: 26338 RVA: 0x00531BE0 File Offset: 0x00530BE0
		public byte[] ICCProfile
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
		}

		// Token: 0x060066E3 RID: 26339 RVA: 0x00531C24 File Offset: 0x00530C24
		public ColorSpecificationBox(RandomAccessIO in_Renamed, int boxStart)
			: base(in_Renamed, boxStart)
		{
			this.ᜀ();
		}

		// Token: 0x060066E4 RID: 26340 RVA: 0x00531C40 File Offset: 0x00530C40
		private void ᜀ()
		{
			int num = 12;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
				{
					byte[] array;
					int @int;
					for (;;)
					{
						array = new byte[256];
						this.in_Renamed.seek(this.dataStart);
						this.in_Renamed.readFully(array, 0, 11);
						byte b = array[0];
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int num3;
								switch (num3)
								{
								case 3:
									goto IL_0261;
								case 4:
									goto IL_021F;
								case 5:
								case 6:
								case 7:
								case 8:
								case 10:
									goto IL_0159;
								case 9:
									goto IL_02C4;
								case 11:
									goto IL_0193;
								case 12:
									goto IL_02E5;
								case 13:
									goto IL_00D5;
								case 14:
									goto IL_0306;
								case 15:
									goto IL_0138;
								case 16:
									goto IL_0251;
								case 17:
									goto IL_00FE;
								case 18:
									goto IL_01B4;
								case 19:
									goto IL_00B4;
								case 20:
									goto IL_0259;
								case 21:
									goto IL_02A3;
								case 22:
									goto IL_0282;
								case 23:
									goto IL_0106;
								case 24:
									goto IL_01BC;
								default:
									num2 = 3;
									continue;
								}
								break;
							}
							case 1:
								num2 = 5;
								continue;
							case 2:
								goto IL_0133;
							case 3:
								num2 = 2;
								continue;
							case 4:
								switch (b)
								{
								case 1:
								{
									this.ᜀ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.MethodEnum.ENUMERATED;
									@int = Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getInt(array, 3);
									int num3 = @int;
									num2 = 0;
									continue;
								}
								case 2:
									goto IL_01DD;
								default:
									num2 = 1;
									continue;
								}
								break;
							case 5:
								goto IL_024C;
							}
							break;
						}
					}
					IL_00B4:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb跍駏韑黓럕뫗龎뗛냝샟臡诣諥蟧飩쳫鷭胯韱音鿵黷鏹鿻鿽瓿欁欃栅⠇栉挋瘍", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_00FE:
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.GreyScale;
					return;
					IL_0106:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb韍胏냑蓓ꓕ\uf0d7\uebd9\ueedb\uebdd탟췡퇣훥쇧쫩藫胭탯釱鯳髵韷裹\udcfb跽烿朁會漅渇按漋漍搏笑笓砕㠗砙猛昝", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_0133:
					goto IL_0159;
					IL_0138:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb賍맏\uffd1飓돕껗뿙냛\uf6dd틟쯡쓣迥蛧쫩迫臭鳯鷱蛳훵请諹駻鷽槿搁洃攅椇縉攋愍縏㈑瘓礕怗", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_0159:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28b\ue58dﺏ\ufd91\ue393\uf895뢗ﾙ\uf29b\ueb9d춟잡횣장\udca7쾩좫躭펯\uddb1\ud8b3\ud9b5쪷즹첻\udfbdꎿꟁ\ue4c3\ueec5", num) + @int + PdfNamedAction.b("ꎉ겋\ue78dﺏ늑\uf793秊\uf497\uf599\uee9b뺝펟튡솣얥솧첩얫춭톯욱\uddb3\ud9b5횷骹\udebb톽뢿", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_0193:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb跍鷏译\uf4d3뿕뛗龎뿛뇝賟跡難웥鯧髩觫跭駯铱鷳闵駷軹闻釽滿∁昃椅瀇", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_01B4:
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.sYCC;
					return;
					IL_01BC:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccbꯍ﷏ꇑ跓闕鯗龎뗛냝샟臡诣諥蟧飩쳫鷭胯韱音鿵黷鏹鿻鿽瓿欁欃栅⠇栉挋瘍", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_01DD:
					this.ᜀ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.MethodEnum.ICC_PROFILED;
					int int2 = Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.ICCProfile.getInt(array, 3);
					this.ᜂ = new byte[int2];
					this.in_Renamed.seek(this.dataStart + 3);
					this.in_Renamed.readFully(this.ᜂ, 0, int2);
					return;
					IL_021F:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb韍鏏냑韓ꓕ\uf0d7\ue9d9\uf5dbﻝ觟賡쓣藥蟧蛩菫鳭탯臱蓳鏵鯷鏹髻韽揿持瀃漅朇搉Ⰻ氍缏樑", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_024C:
					throw new ColorSpaceException(string.Concat(new object[]
					{
						PdfNamedAction.b("좉\ued8b\uea8d낏\ue191\ue493\uf395ﮗ\uf399瀞\uf79d쎟쎡킣쾥잧쒩貫쎭햯욱\udcb3\ud9b5\udcb7骹钻", num),
						array[0],
						PdfNamedAction.b("ꎉ겋\ue78dﺏ늑", num),
						this
					}));
					IL_0251:
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.sRGB;
					return;
					IL_0259:
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.esRGB;
					return;
					IL_0261:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb韍鏏냑韓ꓕ\uf0d7\ue8d9\uf5dbﻝ觟賡쓣藥蟧蛩菫鳭탯臱蓳鏵鯷鏹髻韽揿持瀃漅朇搉Ⰻ氍缏樑", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_0282:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb韍胏냑蓓ꓕ\uf0d7\uebd9\ueddb\uecdd헟췡틣훥쇧쫩藫胭탯釱鯳髵韷裹\udcfb跽烿朁會漅渇按漋漍搏笑笓砕㠗砙猛昝", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_02A3:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb鳍鿏鿑駓ﯕ諗鷙黛ﻝ觟賡쓣藥蟧蛩菫鳭탯臱蓳鏵鯷鏹髻韽揿持瀃漅朇搉Ⰻ氍缏樑", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_02C4:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb黍룏뷑ꃓ맕臗駙鿛ﻝ觟賡쓣藥蟧蛩菫鳭탯臱蓳鏵鯷鏹髻韽揿持瀃漅朇搉Ⰻ氍缏樑", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_02E5:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb跍鷏译鿓\uf6d5뇗듙ﳛ뷝迟軡诣铥죧駩鳫语鏯鯱鋳鿵鯷鯹裻韽濿氁␃搅朇爉", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
					IL_0306:
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb跍駏韑飓럕뫗龎뗛냝샟臡诣諥蟧飩쳫鷭胯韱音鿵黷鏹鿻鿽瓿欁欃栅⠇栉挋瘍", num));
					this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
					return;
				}
				}
				break;
			}
			IL_00D5:
			if (true)
			{
			}
			FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟잡쪣펥얧쾩\udeab쾭쒯ힱ킳隵\udbb7햹킻톽늿뇁듃Ʂꯇ꿉\ueccb韍鏏金鿓\uf6d5뇗듙ﳛ뷝迟軡诣铥죧駩鳫语鏯鯱鋳鿵鯷鯹裻韽濿氁␃搅朇爉", num));
			this.ᜁ = Spire.Pdf.General.Render.Decode.Jpeg2000.Color.ColorSpace.CSEnum.Unknown;
		}

		// Token: 0x060066E5 RID: 26341 RVA: 0x00532050 File Offset: 0x00531050
		public override string ToString()
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("햍펏\ufd91\uf893秊\uea97즙\uec9bﮝ쎟쮡슣쾥쮧쮩\ud8ab잭\udfaf\udcb1\uf6b3\ud9b5삷骹", num));
			stringBuilder.Append(PdfNamedAction.b("\ue38d\uf58f\ue691ﲓ秊ﲗꞙ벛", num)).Append(Convert.ToString(this.ᜀ)).Append(PdfNamedAction.b("ꊍ낏", num));
			stringBuilder.Append(PdfNamedAction.b("\ued8dﾏﺑﮓ\ue495\ueb97\uea99ﶛﶝ얟龡蒣", num)).Append(Convert.ToString(this.ᜁ)).Append(PdfNamedAction.b("펍", num));
			return stringBuilder.ToString();
		}

		// Token: 0x060066E6 RID: 26342 RVA: 0x00532128 File Offset: 0x00531128
		static ColorSpecificationBox()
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
			JP2Box.type = 1668246642;
		}

		// Token: 0x04004EB3 RID: 20147
		private ColorSpace.MethodEnum ᜀ;

		// Token: 0x04004EB4 RID: 20148
		private ColorSpace.CSEnum ᜁ;

		// Token: 0x04004EB5 RID: 20149
		private int \u25D8\u0097\u009D\u0084;

		// Token: 0x04004EB6 RID: 20150
		private bool[] \u25D8\u0087\u0098\u0097;

		// Token: 0x04004EB7 RID: 20151
		private string \u25D8\u008C\u00A1\u0094;

		// Token: 0x04004EB8 RID: 20152
		private byte[] ᜂ;
	}
}
