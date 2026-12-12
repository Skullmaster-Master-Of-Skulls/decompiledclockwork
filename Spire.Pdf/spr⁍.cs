using System;
using System.Collections;
using Spire.Pdf.General.Paper.Word.Doc.Structures;

// Token: 0x02000765 RID: 1893
internal class spr\u204D
{
	// Token: 0x0600393E RID: 14654 RVA: 0x002E8744 File Offset: 0x002E7744
	public void ᜀ(sprម A_0, spr\u18AF A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01C2;
					case 1:
						num = 0;
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						spr\u249C spr_u249C = (spr\u249C)enumerator.Current;
						spr_u249C.ᜀ(A_1);
						spr\u23AE spr_u23AE = A_1.ᜁ().ᜅ().ᜄ();
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDxaAbs, (short)spr\u1AD4.ᜋ((double)A_0.ᜁ().Left)));
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPDyaAbs, (short)spr\u1AD4.ᜋ((double)A_0.ᜁ().Top)));
						spr_u23AE.ᜂ().Add(spr\u23AA.ᜀ(SprmEnum.sprmPPc, new byte[] { 240 }));
						ArrayList arrayList = spr_u23AE.ᜂ();
						SprmEnum sprmEnum = SprmEnum.sprmPFWidowControl;
						byte[] array = new byte[1];
						arrayList.Add(spr\u23AA.ᜀ(sprmEnum, array));
						ArrayList arrayList2 = spr_u23AE.ᜂ();
						SprmEnum sprmEnum2 = SprmEnum.sprmPFAutoSpaceDE;
						byte[] array2 = new byte[1];
						arrayList2.Add(spr\u23AA.ᜀ(sprmEnum2, array2));
						ArrayList arrayList3 = spr_u23AE.ᜂ();
						SprmEnum sprmEnum3 = SprmEnum.sprmPFAutoSpaceDN;
						byte[] array3 = new byte[1];
						arrayList3.Add(spr\u23AA.ᜀ(sprmEnum3, array3));
						ArrayList arrayList4 = spr_u23AE.ᜂ();
						SprmEnum sprmEnum4 = SprmEnum.sprmPFAdjustRight;
						byte[] array4 = new byte[1];
						arrayList4.Add(spr\u23AA.ᜀ(sprmEnum4, array4));
						spr_u23AE.ᜁ();
						num = 2;
						continue;
					}
					}
					IL_0191:
					num = 3;
					continue;
					goto IL_0191;
				}
				IL_01C2:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0227;
						case 1:
							goto IL_0225;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0225;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0225:
				IL_0227:;
			}
			return;
		}
		}
	}
}
