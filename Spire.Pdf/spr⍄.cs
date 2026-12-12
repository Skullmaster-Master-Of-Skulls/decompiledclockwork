using System;
using Spire.Pdf.General.Paper.Word.Doc.Structures;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.Format;

// Token: 0x02000766 RID: 1894
internal class spr\u2344
{
	// Token: 0x06003940 RID: 14656 RVA: 0x002E89AC File Offset: 0x002E79AC
	public void ᜀ(spr\u249C A_0, spr\u18AF A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u23AE spr_u23AE;
			byte b;
			for (;;)
			{
				int num = 0;
				int num2 = 17;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_03FC;
					case 1:
						goto IL_00AB;
					case 2:
						A_1.ᜁ().ᜁ().ᜀ(A_1.ᜀ());
						A_1.ᜁ().ᜂ().ᜀ(A_1.ᜁ().ᜁ().ᜂ());
						num2 = 22;
						continue;
					case 3:
					{
						if (num >= A_0.ᜀ().Count)
						{
							num2 = 4;
							continue;
						}
						spr\u2536 spr_u = (spr\u2536)A_0.ᜀ()[num];
						spr_u.ᜀ(A_1);
						num++;
						num2 = 1;
						continue;
					}
					case 4:
						num2 = 12;
						continue;
					case 5:
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDxaLeft, (A_0.ᜈ() > 1f) ? ((short)spr\u1AD4.ᜋ((double)A_0.ᜈ())) : 0));
						num2 = 19;
						continue;
					case 6:
						goto IL_03C9;
					case 7:
						goto IL_03DA;
					case 8:
						num3 = 65536 - (int)((short)spr\u1AD4.ᜋ((double)A_0.ᜄ()));
						goto IL_02E3;
					case 9:
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDxaRight, (A_0.ᜇ() != 0f) ? ((short)spr\u1AD4.ᜋ((double)A_0.ᜇ())) : 0));
						num2 = 5;
						continue;
					case 10:
					{
						HorizontalAlignmentEnum horizontalAlignmentEnum;
						switch (horizontalAlignmentEnum)
						{
						case HorizontalAlignmentEnum.Left:
							b = 0;
							num2 = 18;
							continue;
						case HorizontalAlignmentEnum.Center:
							b = 1;
							num2 = 7;
							continue;
						case HorizontalAlignmentEnum.Right:
							b = 2;
							goto IL_03F0;
						default:
							num2 = 20;
							continue;
						}
						break;
					}
					case 11:
						num2 = 14;
						continue;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03F0;
						default:
							if (false)
							{
							}
							if (A_0.ᜇ)
							{
								num2 = 2;
								continue;
							}
							goto IL_0155;
						}
						break;
					case 13:
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDyaLine, (A_0.ᜄ() != 0f) ? num4 : 0));
						num2 = 16;
						continue;
					case 14:
						num3 = (int)((short)spr\u1AD4.ᜋ((double)A_0.ᜄ()));
						goto IL_02E3;
					case 15:
						if (A_0.ᜄ() <= 1f)
						{
							num2 = 11;
							continue;
						}
						num2 = 8;
						continue;
					case 16:
					{
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDyaAfter, (A_0.ᜆ() != 0f) ? ((short)spr\u1AD4.ᜋ((double)A_0.ᜆ())) : 0));
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPRsid, new byte[] { 32, 75, 221, 0 }));
						b = 0;
						HorizontalAlignmentEnum horizontalAlignmentEnum = A_0.ᜁ();
						num2 = 10;
						continue;
					}
					case 17:
						goto IL_00AB;
					case 18:
						goto IL_03EB;
					case 19:
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDyaBefore, (A_0.ᜂ() > 0f) ? ((short)spr\u1AD4.ᜋ((double)A_0.ᜂ())) : 0));
						num2 = 15;
						continue;
					case 20:
						num2 = 6;
						continue;
					case 21:
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDxaLeft180, (A_0.ᜃ() != 0f) ? ((short)spr\u1AD4.ᜋ((double)A_0.ᜃ())) : 0));
						num2 = 9;
						continue;
					case 22:
						goto IL_0155;
					}
					break;
					IL_00AB:
					num2 = 3;
					continue;
					IL_0155:
					spr_u23AE = new spr\u23AE();
					spr_u23AE.ᜁ(0);
					if (true)
					{
					}
					num2 = 21;
					continue;
					IL_02E3:
					num4 = num3;
					num2 = 13;
					continue;
					IL_03F0:
					num2 = 0;
				}
			}
			IL_03C9:
			IL_03DA:
			IL_03EB:
			IL_03FC:
			spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPJc, new byte[] { b }));
			spr_u23AE.ᜁ();
			A_1.ᜁ().ᜅ().ᜀ(spr_u23AE, A_1.ᜁ().ᜁ().ᜂ());
			return;
		}
		}
	}
}
