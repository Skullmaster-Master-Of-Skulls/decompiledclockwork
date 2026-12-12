using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Security;
using Spire.Pdf.Widget;

// Token: 0x02000625 RID: 1573
internal class spr\u2425
{
	// Token: 0x06002D2E RID: 11566 RVA: 0x0022BFD8 File Offset: 0x0022AFD8
	internal spr\u2425()
	{
		this.ᜀ = new List<object>();
		this.ᜁ = default(spr\u2030);
	}

	// Token: 0x06002D2F RID: 11567 RVA: 0x0022C004 File Offset: 0x0022B004
	public byte[] ᜀ(PdfDocumentBase A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			spr\u23B5 spr_u23B;
			for (;;)
			{
				PdfNewDocument pdfNewDocument;
				byte[] array;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_005E;
				case 1:
					if (pdfNewDocument != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0295;
				case 2:
					this.ᜁ(pdfNewDocument.Pages, ref spr_u23B, this.ᜀ);
					spr\u2336.MD5Update(ref spr_u23B, array, num3);
					this.ᜀ(pdfNewDocument.Pages, ref spr_u23B, this.ᜀ);
					spr\u2336.MD5Update(ref spr_u23B, array, num3);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_00C7;
				}
				IL_0047:
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				spr_u23B = default(spr\u23B5);
				spr\u23B5 spr_u23B2 = default(spr\u23B5);
				spr\u2336.MD5Init(ref spr_u23B);
				spr\u2336.MD5Init(ref spr_u23B2);
				spr\u21D8 spr_u21D = A_0.Catalog;
				this.ᜀ(spr_u21D, PdfNamedAction.b("쮉춋", num), ref spr_u23B2, this.ᜀ, false, false);
				this.ᜀ(spr_u21D, PdfNamedAction.b("욉\ue98b\ue98d\uf18fﺑ", num), ref spr_u23B2, this.ᜀ, false, false);
				this.ᜀ(spr_u21D, PdfNamedAction.b("\uda89\ue98bﲍﶏ\ue191", num), ref spr_u23B2, this.ᜀ, false, false);
				spr\u2336.MD5Final(ref spr_u23B2);
				array = spr_u23B2.ᜃ;
				num3 = array.Length;
				spr\u2336.MD5Update(ref spr_u23B, array, num3);
				spr_u23B2 = default(spr\u23B5);
				spr\u2336.MD5Init(ref spr_u23B2);
				spr\u1C3E spr_u1C3E = A_0.DocumentInformation.Dictionary;
				this.ᜀ(spr_u1C3E, PdfNamedAction.b("\ude89\ue58b揄ﲏ\uf791", num), ref spr_u23B2, this.ᜀ, false, false);
				this.ᜀ(spr_u1C3E, PdfNamedAction.b("쮉曆揄\uf88f\ufd91\ue693", num), ref spr_u23B2, this.ᜀ, false, false);
				this.ᜀ(spr_u1C3E, PdfNamedAction.b("솉\ue98b\uf78d\ue78f\ufd91\ue693\uf295\ueb97", num), ref spr_u23B2, this.ᜀ, false, false);
				this.ᜀ(spr_u1C3E, PdfNamedAction.b("\ud989曆\uec8d摒\uf791\uf793\ue295", num), ref spr_u23B2, this.ᜀ, false, false);
				spr\u2336.MD5Final(ref spr_u23B2);
				array = spr_u23B2.ᜃ;
				num3 = array.Length;
				spr\u2336.MD5Update(ref spr_u23B, array, num3);
				spr_u23B2 = default(spr\u23B5);
				spr\u2336.MD5Init(ref spr_u23B2);
				spr\u2336.MD5Final(ref spr_u23B2);
				array = spr_u23B2.ᜃ;
				num3 = array.Length;
				spr\u2336.MD5Update(ref spr_u23B, array, num3);
				pdfNewDocument = A_0 as PdfNewDocument;
				num2 = 1;
				continue;
				goto IL_0047;
			}
			IL_005E:
			throw new ArgumentNullException(PdfNamedAction.b("\uee89\ue38b\ued8d", num));
			IL_00C7:
			IL_0295:
			spr\u2336.MD5Final(ref spr_u23B);
			return spr_u23B.ᜃ;
		}
		}
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x0022C2B4 File Offset: 0x0022B2B4
	public byte[] ᜀ(PdfNewPage A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				array = new byte[16];
				int num = 10;
				for (;;)
				{
					int num3;
					switch (num)
					{
					case 0:
						goto IL_0078;
					case 1:
						goto IL_0089;
					case 2:
					{
						spr\u23B5 spr_u23B = default(spr\u23B5);
						spr\u2336.MD5Init(ref spr_u23B);
						spr\u2077 spr_u;
						int num2 = spr_u.ᜈ();
						spr\u23B5 spr_u23B2 = default(spr\u23B5);
						spr\u2336.MD5Init(ref spr_u23B2);
						num3 = 0;
						num = 11;
						continue;
					}
					case 3:
						goto IL_00F8;
					case 4:
					{
						object obj;
						if (!(obj is spr\u1736))
						{
							goto IL_0089;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0129;
						default:
							if (false)
							{
							}
							num = 13;
							continue;
						}
						break;
					}
					case 5:
					{
						spr\u2077 spr_u = A_0.Annotations.Annotations;
						goto IL_0129;
					}
					case 6:
					{
						object obj;
						if (obj is PdfSignature)
						{
							if (true)
							{
							}
							num = 8;
							continue;
						}
						goto IL_0078;
					}
					case 7:
					{
						spr\u2077 spr_u;
						if (spr_u != null)
						{
							num = 2;
							continue;
						}
						return array;
					}
					case 8:
					{
						object obj;
						PdfSignature pdfSignature = obj as PdfSignature;
						spr\u23B5 spr_u23B2;
						this.ᜀ(pdfSignature.Field, ref spr_u23B2, this.ᜀ);
						num = 0;
						continue;
					}
					case 9:
					{
						spr\u23B5 spr_u23B2;
						spr\u2336.MD5Final(ref spr_u23B2);
						byte[] ᜃ = spr_u23B2.ᜃ;
						int num4 = ᜃ.Length;
						spr\u23B5 spr_u23B;
						spr\u2336.MD5Update(ref spr_u23B, ᜃ, num4);
						spr\u2336.MD5Final(ref spr_u23B);
						array = spr_u23B.ᜃ;
						num = 12;
						continue;
					}
					case 10:
						if (A_0 != null)
						{
							num = 5;
							continue;
						}
						return array;
					case 11:
						goto IL_00F8;
					case 12:
						return array;
					case 13:
					{
						object obj = (obj as spr\u1736).ᜅ();
						num = 1;
						continue;
					}
					case 14:
					{
						int num2;
						if (num3 >= num2)
						{
							num = 9;
							continue;
						}
						spr\u2077 spr_u;
						object obj = spr_u.ᜂ(num3);
						num = 4;
						continue;
					}
					}
					break;
					IL_0078:
					num3++;
					num = 3;
					continue;
					IL_0089:
					num = 6;
					continue;
					IL_00F8:
					num = 14;
					continue;
					IL_0129:
					num = 7;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06002D31 RID: 11569 RVA: 0x0022C4E8 File Offset: 0x0022B4E8
	private int ᜀ(spr\u1C3E A_0, string A_1, ref spr\u23B5 A_2, List<object> A_3)
	{
		object obj;
		for (;;)
		{
			obj = A_0.ᜈ(A_1);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (obj != null)
					{
						num = 4;
						continue;
					}
					return 0;
				case 1:
					if (!(obj is spr\u1736))
					{
						goto IL_003C;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
					goto IL_009A;
				case 3:
					obj = (obj as spr\u1736).ᜅ();
					num = 2;
					continue;
				case 4:
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_003C:
		spr\u2336.MD5Update(ref A_2, this.ᜁ.ᜃ(), 1);
		int length = A_1.Length;
		spr\u2336.MD5Update(ref A_2, this.ᜀ(BitConverter.GetBytes(length)), 4);
		byte[] array = sprᡧ.ᜀ(A_1);
		spr\u2336.MD5Update(ref A_2, array, length);
		this.ᜀ(obj, ref A_2, A_3);
		return 1;
		IL_009A:
		goto IL_003C;
	}

	// Token: 0x06002D32 RID: 11570 RVA: 0x0022C5E0 File Offset: 0x0022B5E0
	private bool ᜀ(spr\u1C3E A_0, string A_1, ref spr\u23B5 A_2, List<object> A_3, bool A_4, bool A_5)
	{
		int num = 9;
		bool flag;
		for (;;)
		{
			flag = false;
			object obj = A_0.ᜈ(A_1);
			int num2 = 17;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 == null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0220;
				case 1:
					goto IL_0148;
				case 2:
					if (A_4)
					{
						num2 = 21;
						continue;
					}
					goto IL_0107;
				case 3:
					goto IL_01AE;
				case 4:
					obj = (obj as spr\u1736).ᜅ();
					num2 = 11;
					continue;
				case 5:
					num2 = 16;
					continue;
				case 6:
					if (obj is spr\u1C3E)
					{
						num2 = 8;
						continue;
					}
					A_0 = null;
					num2 = 14;
					continue;
				case 7:
					num2 = 18;
					continue;
				case 8:
					A_0 = obj as spr\u1C3E;
					num2 = 1;
					continue;
				case 9:
					if (obj != null)
					{
						num2 = 5;
						continue;
					}
					num2 = 2;
					continue;
				case 10:
					goto IL_0170;
				case 11:
					goto IL_00C8;
				case 12:
					goto IL_0107;
				case 13:
					if (!flag)
					{
						num2 = 7;
						continue;
					}
					return flag;
				case 14:
					goto IL_0148;
				case 15:
					goto IL_0107;
				case 16:
					if (obj is spr\u1736)
					{
						num2 = 23;
						continue;
					}
					goto IL_01AE;
				case 17:
					if (A_0 == null)
					{
						goto IL_0107;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0170;
					default:
						if (false)
						{
						}
						num2 = 20;
						continue;
					}
					break;
				case 18:
					if (A_5)
					{
						num2 = 10;
						continue;
					}
					return flag;
				case 19:
					if (obj is spr\u1736)
					{
						num2 = 4;
						continue;
					}
					goto IL_00C8;
				case 20:
					goto IL_0220;
				case 21:
					obj = A_0.ᜈ(PdfNamedAction.b("힆\ue888力\ue88c\ue18e\ue590", num));
					num2 = 19;
					continue;
				case 22:
					return flag;
				case 23:
					obj = (obj as spr\u1736).ᜅ();
					num2 = 3;
					continue;
				}
				break;
				IL_00C8:
				num2 = 6;
				continue;
				IL_0107:
				num2 = 13;
				continue;
				IL_0148:
				num2 = 0;
				continue;
				IL_0170:
				spr\u2336.MD5Update(ref A_2, this.ᜁ.ᜁ(), 1);
				num2 = 22;
				continue;
				IL_01AE:
				flag = true;
				this.ᜀ(obj, ref A_2, A_3);
				num2 = 12;
				continue;
				IL_0220:
				if (true)
				{
				}
				num2 = 9;
			}
		}
		return flag;
	}

	// Token: 0x06002D33 RID: 11571 RVA: 0x0022C870 File Offset: 0x0022B870
	private void ᜀ(object A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			spr\u23B5 spr_u23B;
			spr\u23B5 spr_u23B2;
			byte[] array2;
			int num5;
			spr\u22BC spr_u22BC;
			spr\u1C3E spr_u1C3E2;
			sprᩏ sprᩏ;
			spr\u23B5 spr_u23B4;
			int num6;
			byte[] array4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					spr\u1DD5 spr_u1DD;
					if (spr_u1DD.ᜃ())
					{
						num2 = 5;
						continue;
					}
					goto IL_05FF;
				}
				case 1:
					goto IL_06C9;
				case 2:
				{
					spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜀ(), 1);
					spr\u1DD5 spr_u1DD = A_0 as spr\u1DD5;
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_032F;
				case 4:
					spr_u23B = default(spr\u23B5);
					spr\u2336.MD5Update(ref spr_u23B, this.ᜁ.ᜉ(), 1);
					num2 = 18;
					continue;
				case 5:
					goto IL_0448;
				case 6:
					goto IL_0521;
				case 7:
					goto IL_01AF;
				case 8:
					if (A_0 is sprᩏ)
					{
						num2 = 24;
						continue;
					}
					return;
				case 9:
					if (!A_2.Contains(A_0))
					{
						num2 = 13;
						continue;
					}
					spr\u2336.MD5Update(ref spr_u23B2, this.ᜁ.ᜅ(), 4);
					num2 = 43;
					continue;
				case 10:
					A_0 = (A_0 as spr\u1736).ᜅ();
					num2 = 34;
					continue;
				case 11:
					goto IL_05D9;
				case 13:
				{
					spr\u23B5 spr_u23B3 = default(spr\u23B5);
					spr\u2336.MD5Init(ref spr_u23B3);
					A_2.Add(A_0);
					spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
					int num3 = spr_u1C3E.\u1712();
					byte[] array = BitConverter.GetBytes(num3);
					array = this.ᜀ(array);
					spr\u2336.MD5Update(ref spr_u23B2, array, 4);
					ArrayList arrayList = new ArrayList();
					arrayList.AddRange(spr_u1C3E.\u1715());
					int num4 = 0;
					num2 = 32;
					continue;
				}
				case 14:
				{
					int num3;
					int num4;
					if (num4 >= num3)
					{
						num2 = 15;
						continue;
					}
					spr\u23B5 spr_u23B3;
					spr\u2336.MD5Update(ref spr_u23B3, this.ᜁ.ᜃ(), 1);
					ArrayList arrayList;
					spr\u2017 spr_u = arrayList[num4] as spr\u2017;
					string text = spr_u.ᜅ();
					byte[] array = BitConverter.GetBytes(text.Length);
					array = this.ᜀ(array);
					spr\u2336.MD5Update(ref spr_u23B3, array, 4);
					array = sprᡧ.ᜀ(text);
					spr\u2336.MD5Update(ref spr_u23B3, array, array.Length);
					spr\u1C3E spr_u1C3E;
					this.ᜀ(spr_u1C3E.ᜀ(spr_u), ref spr_u23B3, A_2);
					num4++;
					num2 = 11;
					continue;
				}
				case 15:
				{
					spr\u23B5 spr_u23B3;
					spr\u2336.MD5Final(ref spr_u23B3);
					array2 = spr_u23B3.ᜃ;
					num5 = array2.Length;
					spr\u2336.MD5Update(ref spr_u23B2, array2, num5);
					A_2.Remove(A_0);
					num2 = 7;
					continue;
				}
				case 16:
					goto IL_06C4;
				case 17:
					goto IL_03E0;
				case 18:
					if (!A_2.Contains(A_0))
					{
						num2 = 30;
						continue;
					}
					spr\u2336.MD5Update(ref spr_u23B, this.ᜁ.ᜅ(), 4);
					num2 = 36;
					continue;
				case 19:
					if (A_0 is PdfNewPage)
					{
						num2 = 38;
						continue;
					}
					num2 = 29;
					continue;
				case 20:
					goto IL_069F;
				case 21:
					goto IL_025D;
				case 22:
					if (A_0 is sprᡧ)
					{
						num2 = 6;
						continue;
					}
					num2 = 26;
					continue;
				case 23:
					spr_u22BC = A_0 as spr\u22BC;
					num2 = 35;
					continue;
				case 24:
					spr_u1C3E2 = A_0 as spr\u1C3E;
					sprᩏ = A_0 as sprᩏ;
					spr_u23B4 = default(spr\u23B5);
					spr\u2336.MD5Update(ref spr_u23B4, this.ᜁ.ᜋ(), 1);
					num2 = 37;
					continue;
				case 25:
					spr_u23B2 = default(spr\u23B5);
					spr\u2336.MD5Init(ref spr_u23B2);
					spr\u2336.MD5Update(ref spr_u23B2, this.ᜁ.ᜈ(), 1);
					num2 = 9;
					continue;
				case 26:
					if (A_0 is spr\u2077)
					{
						num2 = 4;
						continue;
					}
					num2 = 42;
					continue;
				case 27:
					goto IL_0635;
				case 28:
					if (A_0 is spr\u1DD5)
					{
						num2 = 2;
						continue;
					}
					num2 = 41;
					continue;
				case 29:
					if (A_0 is spr\u22BC)
					{
						num2 = 23;
						continue;
					}
					num2 = 28;
					continue;
				case 30:
				{
					spr\u23B5 spr_u23B5 = default(spr\u23B5);
					spr\u2336.MD5Init(ref spr_u23B5);
					spr\u2077 spr_u2 = A_0 as spr\u2077;
					num6 = spr_u2.ᜈ();
					byte[] array3 = BitConverter.GetBytes(num6);
					array3 = this.ᜀ(array3);
					spr\u2336.MD5Update(ref spr_u23B, array3, 4);
					A_2.Add(A_0);
					int num7 = 0;
					num2 = 1;
					continue;
				}
				case 31:
				{
					int num7;
					if (num7 >= num6)
					{
						num2 = 39;
						continue;
					}
					spr\u23B5 spr_u23B5;
					spr\u2077 spr_u2;
					this.ᜀ(spr_u2.ᜂ(num7), ref spr_u23B5, A_2);
					num7++;
					num2 = 40;
					continue;
				}
				case 32:
					goto IL_05D9;
				case 33:
					if (A_0 is spr\u23C6)
					{
						num2 = 16;
						continue;
					}
					if (true)
					{
					}
					num2 = 19;
					continue;
				case 34:
					goto IL_06A4;
				case 35:
					if (spr_u22BC.ᜃ())
					{
						num2 = 17;
						continue;
					}
					goto IL_02BA;
				case 36:
					goto IL_059C;
				case 37:
					if (!A_2.Contains(A_0))
					{
						num2 = 21;
						continue;
					}
					spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜅ(), 4);
					goto IL_0323;
				case 38:
					goto IL_0665;
				case 39:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0323;
					default:
					{
						if (false)
						{
						}
						spr\u23B5 spr_u23B5;
						spr\u2336.MD5Final(ref spr_u23B5);
						array4 = spr_u23B5.ᜃ;
						num6 = array4.Length;
						spr\u2336.MD5Update(ref spr_u23B, array4, num6);
						A_2.Remove(A_0);
						num2 = 20;
						continue;
					}
					}
					break;
				case 40:
					goto IL_06C9;
				case 41:
					if (A_0 is spr\u2017)
					{
						num2 = 27;
						continue;
					}
					num2 = 22;
					continue;
				case 42:
					if (A_0 is spr\u1C3E)
					{
						num2 = 25;
						continue;
					}
					num2 = 8;
					continue;
				case 43:
					goto IL_046C;
				}
				if (A_0 is spr\u1736)
				{
					num2 = 10;
					continue;
				}
				goto IL_06A4;
				IL_0323:
				num2 = 3;
				continue;
				IL_05D9:
				num2 = 14;
				continue;
				IL_06A4:
				num2 = 33;
				continue;
				IL_06C9:
				num2 = 31;
			}
			IL_01AF:
			goto IL_02F0;
			IL_025D:
			spr\u23B5 spr_u23B6 = default(spr\u23B5);
			spr\u2336.MD5Init(ref spr_u23B6);
			A_2.Add(A_0);
			int num8 = this.ᜀ(spr_u1C3E2, PdfNamedAction.b("슃", num), ref spr_u23B6, A_2);
			num8 += this.ᜀ(spr_u1C3E2, PdfNamedAction.b("슃\uef85\ue487ﺉ\ue98bﲍ", num), ref spr_u23B6, A_2);
			num8 += this.ᜀ(spr_u1C3E2, PdfNamedAction.b("좃\ue385\ue687\ued89\uf88b\ue68d", num), ref spr_u23B6, A_2);
			num8 += this.ᜀ(spr_u1C3E2, PdfNamedAction.b("슃삅\ue187\ue689\uf88b\ueb8d\ue28f", num), ref spr_u23B6, A_2);
			spr\u2336.MD5Update(ref spr_u23B6, this.ᜀ(BitConverter.GetBytes(num8)), 4);
			spr\u2336.MD5Final(ref spr_u23B6);
			byte[] array5 = spr_u23B6.ᜃ;
			int num9 = array5.Length;
			spr\u2336.MD5Update(ref spr_u23B4, array5, num9);
			A_2.Remove(A_0);
			byte[] array6 = sprᩏ.ᜃ();
			byte[] array7 = BitConverter.GetBytes(sprᩏ.ᜃ().Length);
			array7 = this.ᜀ(array7);
			spr\u2336.MD5Update(ref spr_u23B4, array7, array7.Length);
			spr\u2336.MD5Update(ref spr_u23B4, array6, array6.Length);
			spr\u2336.MD5Final(ref spr_u23B4);
			array5 = spr_u23B4.ᜃ;
			num9 = array5.Length;
			spr\u2336.MD5Update(ref A_1, array5, num9);
			this.ᜀ(spr_u1C3E2, PdfNamedAction.b("횃\ue385ﮇ\ue589曆ﲍ\uf38f\uf791\ue793", num), ref A_1, A_2, false, false);
			return;
			IL_02BA:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜄ(), 1);
			int num10 = (int)spr_u22BC.ᜂ();
			byte[] array8 = BitConverter.GetBytes(num10);
			array8 = this.ᜀ(array8);
			spr\u2336.MD5Update(ref A_1, array8, 4);
			return;
			IL_02F0:
			spr\u2336.MD5Final(ref spr_u23B2);
			array2 = spr_u23B2.ᜃ;
			num5 = array2.Length;
			spr\u2336.MD5Update(ref A_1, array2, num5);
			return;
			IL_032F:
			return;
			IL_03E0:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜂ(), 1);
			int num11 = spr_u22BC.ᜀ();
			byte[] array9 = BitConverter.GetBytes(num11);
			array9 = this.ᜀ(array9);
			spr\u2336.MD5Update(ref A_1, array9, 4);
			return;
			IL_0448:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜆ(), 1);
			return;
			IL_046C:
			goto IL_02F0;
			IL_0521:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜊ(), 1);
			string text2 = (A_0 as sprᡧ).ᜋ();
			int length = text2.Length;
			byte[] array10 = BitConverter.GetBytes(length);
			array10 = this.ᜀ(array10);
			spr\u2336.MD5Update(ref A_1, array10, 4);
			array10 = sprᡧ.ᜀ(text2);
			spr\u2336.MD5Update(ref A_1, array10, array10.Length);
			return;
			IL_059C:
			goto IL_08F4;
			IL_05FF:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜇ(), 1);
			return;
			IL_0635:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜃ(), 1);
			string text3 = (A_0 as spr\u2017).ᜅ();
			int length2 = text3.Length;
			byte[] array11 = BitConverter.GetBytes(length2);
			array11 = this.ᜀ(array11);
			spr\u2336.MD5Update(ref A_1, array11, 4);
			array11 = sprᡧ.ᜀ(text3);
			spr\u2336.MD5Update(ref A_1, array11, array11.Length);
			return;
			IL_0665:
			this.ᜁ(A_0 as PdfNewPage, ref A_1, A_2);
			return;
			IL_069F:
			goto IL_08F4;
			IL_06C4:
			spr\u2336.MD5Update(ref A_1, this.ᜁ.ᜁ(), 1);
			return;
			IL_08F4:
			spr\u2336.MD5Final(ref spr_u23B);
			array4 = spr_u23B.ᜃ;
			num6 = array4.Length;
			spr\u2336.MD5Update(ref A_1, array4, num6);
			return;
		}
		}
	}

	// Token: 0x06002D34 RID: 11572 RVA: 0x0022D200 File Offset: 0x0022C200
	private void ᜁ(PdfPageBase A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		int num = 19;
		spr\u23B5 spr_u23B;
		for (;;)
		{
			A_2.Add(A_0);
			spr_u23B = default(spr\u23B5);
			spr\u2336.MD5Init(ref spr_u23B);
			this.ᜀ(A_0.Dictionary, PdfNamedAction.b("\udc90\uf692\uf194ﺖ\uf898\ud99a\uf29c\ue79e", num), ref spr_u23B, A_2, true, false);
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜀ(A_0.Dictionary, PdfNamedAction.b("\udc90\uf692\uf194ﺖ\uf898\ud99a\uf29c\ue79e", num), ref spr_u23B, A_2, true, false);
					num2 = 2;
					continue;
				case 1:
					if (!this.ᜀ(A_0.Dictionary, PdfNamedAction.b("튐\ue192杖\ue796\udb98\uf49a\ue59c", num), ref spr_u23B, A_2, true, false))
					{
						num2 = 0;
						continue;
					}
					goto IL_00E4;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_00DC;
					}
					break;
				}
				break;
			}
		}
		IL_00DC:
		if (false)
		{
		}
		IL_00E4:
		this.ᜀ(A_0.Dictionary, PdfNamedAction.b("쎐\uf692\ue694\uf896\uec98\ue99aﺜ爵튠", num), ref spr_u23B, A_2, true, true);
		this.ᜀ(A_0.Dictionary, PdfNamedAction.b("튐ﲒﮔ\ue396ﲘ\uf59a\ue99c\uec9e", num), ref spr_u23B, A_2, false, true);
		this.ᜀ(A_0.Dictionary, PdfNamedAction.b("쎐ﲒ\ue194\uf696\ued98ﺚ", num), ref spr_u23B, A_2, true, true);
		this.ᜀ(A_0.Dictionary, PdfNamedAction.b("킐튒", num), ref spr_u23B, A_2, false, false);
		spr\u2336.MD5Final(ref spr_u23B);
		byte[] ᜃ = spr_u23B.ᜃ;
		int num3 = ᜃ.Length;
		spr\u2336.MD5Update(ref A_1, ᜃ, num3);
		A_2.Remove(A_0);
	}

	// Token: 0x06002D35 RID: 11573 RVA: 0x0022D394 File Offset: 0x0022C394
	private void ᜁ(PdfPageCollection A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		for (;;)
		{
			int num = 0;
			int count = A_0.Count;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_003D;
				case 1:
					return;
				case 2:
					if (num >= count)
					{
						num2 = 1;
						continue;
					}
					this.ᜁ(A_0[num], ref A_1, A_2);
					this.ᜀ(A_0[num], ref A_1, A_2);
					num++;
					num2 = 3;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_003D;
					}
					break;
				}
				break;
				IL_003D:
				num2 = 2;
			}
		}
	}

	// Token: 0x06002D36 RID: 11574 RVA: 0x0022D43C File Offset: 0x0022C43C
	private void ᜀ(PdfField A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 17;
			for (;;)
			{
				object obj;
				spr\u1C3E spr_u1C3E;
				spr\u23B5 spr_u23B;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					obj = new spr\u23C6();
					num2 = 29;
					continue;
				case 1:
					if (obj is spr\u1C3E)
					{
						num2 = 10;
						continue;
					}
					goto IL_0471;
				case 2:
					goto IL_038D;
				case 3:
					obj = spr_u1C3E.ᜈ(PdfNamedAction.b("\udf88", num));
					num2 = 33;
					continue;
				case 4:
					obj = spr_u1C3E.ᜈ(PdfNamedAction.b("좈\ud88a", num));
					num2 = 22;
					continue;
				case 5:
					goto IL_0375;
				case 6:
					obj = new spr\u22BC(0);
					num2 = 25;
					continue;
				case 7:
					return;
				case 8:
					goto IL_0262;
				case 9:
					if (obj is spr\u1736)
					{
						num2 = 26;
						continue;
					}
					goto IL_044C;
				case 10:
					this.ᜁ(obj as spr\u1C3E, ref spr_u23B, A_2);
					num2 = 31;
					continue;
				case 11:
				{
					if (!(spr_u1C3E.ᜈ(PdfNamedAction.b("쾈\ued8a", num)) is spr\u22BC))
					{
						num2 = 23;
						continue;
					}
					int num3 = (int)(obj as spr\u22BC).ᜂ();
					num3 &= -2;
					(obj as spr\u22BC).ᜁ((float)num3);
					num2 = 13;
					continue;
				}
				case 12:
					if (obj is spr\u1C3E)
					{
						num2 = 27;
						continue;
					}
					goto IL_0262;
				case 13:
					goto IL_01AC;
				case 14:
					if (obj is spr\u1736)
					{
						num2 = 32;
						continue;
					}
					goto IL_0240;
				case 15:
					goto IL_01AC;
				case 16:
					goto IL_0240;
				case 18:
					if (obj == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_016C;
				case 19:
					goto IL_03D4;
				case 20:
					goto IL_044C;
				case 21:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F1;
					default:
						if (false)
						{
						}
						obj = new spr\u23C6();
						num2 = 5;
						continue;
					}
					break;
				case 22:
					if (obj == null)
					{
						num2 = 21;
						continue;
					}
					goto IL_0375;
				case 23:
					obj = new spr\u22BC(0);
					num2 = 15;
					continue;
				case 24:
					if (spr_u1C3E.ᜈ(PdfNamedAction.b("얈\ue48a\uee8c\ue48e", num)) == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_038D;
				case 25:
					goto IL_03D4;
				case 26:
					obj = (obj as spr\u1736).ᜅ();
					num2 = 20;
					continue;
				case 27:
					goto IL_01F1;
				case 28:
				{
					if (!(spr_u1C3E.ᜈ(PdfNamedAction.b("쾈", num)) is spr\u22BC))
					{
						num2 = 6;
						continue;
					}
					int num4 = (int)(obj as spr\u22BC).ᜂ();
					num4 &= 127;
					(obj as spr\u22BC).ᜁ((float)num4);
					num2 = 19;
					continue;
				}
				case 29:
					goto IL_016C;
				case 30:
					spr_u23B = default(spr\u23B5);
					spr\u2336.MD5Init(ref spr_u23B);
					spr_u1C3E = A_0.Dictionary;
					this.ᜀ(spr_u1C3E.ᜈ(PdfNamedAction.b("\udd88", num)), ref spr_u23B, A_2);
					this.ᜀ(spr_u1C3E.ᜈ(PdfNamedAction.b("쾈\udf8a", num)), ref spr_u23B, A_2);
					obj = spr_u1C3E.ᜈ(PdfNamedAction.b("춈\udd8a", num));
					num2 = 18;
					continue;
				case 31:
					goto IL_0471;
				case 32:
					obj = (obj as spr\u1736).ᜅ();
					num2 = 16;
					continue;
				case 33:
					if (obj == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0375;
				}
				if (A_0 != null)
				{
					num2 = 30;
					continue;
				}
				break;
				IL_016C:
				this.ᜀ(obj, ref spr_u23B, A_2);
				num2 = 24;
				continue;
				IL_01AC:
				this.ᜀ(obj, ref spr_u23B, A_2);
				num2 = 28;
				continue;
				IL_01F1:
				this.ᜀ(obj, ref spr_u23B, A_2);
				num2 = 8;
				continue;
				IL_0240:
				num2 = 12;
				continue;
				IL_0262:
				spr\u2336.MD5Final(ref spr_u23B);
				byte[] ᜃ = spr_u23B.ᜃ;
				int num5 = ᜃ.Length;
				spr\u2336.MD5Update(ref A_1, ᜃ, num5);
				num2 = 7;
				continue;
				IL_0375:
				this.ᜀ(obj, ref spr_u23B, A_2);
				num2 = 2;
				continue;
				IL_038D:
				obj = spr_u1C3E.ᜈ(PdfNamedAction.b("좈", num));
				num2 = 9;
				continue;
				IL_03D4:
				this.ᜀ(obj, ref spr_u23B, A_2);
				obj = spr_u1C3E.ᜈ(PdfNamedAction.b("얈\ue48a\uee8c\ue48e", num));
				num2 = 14;
				continue;
				IL_044C:
				num2 = 1;
				continue;
				IL_0471:
				num2 = 11;
			}
			return;
		}
		}
	}

	// Token: 0x06002D37 RID: 11575 RVA: 0x0022D93C File Offset: 0x0022C93C
	private void ᜁ(spr\u1C3E A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u23B5 spr_u23B = default(spr\u23B5);
		spr\u2336.MD5Init(ref spr_u23B);
		this.ᜀ(A_0, PdfNamedAction.b("퍿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("쑿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("왿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("칿\ue781\uf383톅\ue187\ue489\ue88b\ue18d\ue78f", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("콿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("큿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("쉿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("쉿\ue381\uf783\ue385", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("퍿\ued81\uf183\ue885\uec87", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("홿\ued81\ue883", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("셿\uec81\uea83\ue985ﲇ", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("푿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("졿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("칿", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("쩿톁", num), ref spr_u23B, A_2, false, false);
		this.ᜀ(A_0, PdfNamedAction.b("핿킁춃", num), ref spr_u23B, A_2, false, false);
		spr\u2336.MD5Final(ref spr_u23B);
		byte[] ᜃ = spr_u23B.ᜃ;
		int num2 = ᜃ.Length;
		spr\u2336.MD5Update(ref A_1, ᜃ, num2);
	}

	// Token: 0x06002D38 RID: 11576 RVA: 0x0022DB5C File Offset: 0x0022CB5C
	private void ᜀ(PdfPageBase A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2077 spr_u = null;
				int num = 9;
				for (;;)
				{
					object obj;
					int num2;
					switch (num)
					{
					case 0:
						goto IL_012E;
					case 1:
						spr_u = (A_0 as PdfNewPage).Annotations.Annotations;
						num = 13;
						continue;
					case 2:
						if (obj is spr\u1736)
						{
							num = 7;
							continue;
						}
						goto IL_012E;
					case 3:
						goto IL_0153;
					case 4:
						goto IL_0186;
					case 5:
						num2 = 0;
						num = 8;
						continue;
					case 6:
						if (num2 >= spr_u.ᜈ())
						{
							num = 15;
							continue;
						}
						obj = spr_u.ᜂ(num2);
						num = 2;
						continue;
					case 7:
						obj = (obj as spr\u1736).ᜅ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0078;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 8:
						goto IL_0153;
					case 9:
						if (A_0 is PdfNewPage)
						{
							num = 1;
							continue;
						}
						spr_u = (A_0 as PdfPageWidget).AnnotationsWidget.Annotations;
						num = 4;
						continue;
					case 10:
						if (obj is PdfSignature)
						{
							num = 12;
							continue;
						}
						goto IL_00FD;
					case 11:
						if (spr_u != null)
						{
							num = 5;
							continue;
						}
						return;
					case 12:
						goto IL_0078;
					case 13:
						goto IL_0186;
					case 14:
						goto IL_00FD;
					case 15:
						return;
					}
					break;
					IL_0078:
					PdfSignature pdfSignature = obj as PdfSignature;
					this.ᜀ(pdfSignature.Field, ref A_1, A_2);
					num = 14;
					continue;
					IL_00FD:
					num2++;
					num = 3;
					continue;
					IL_012E:
					num = 10;
					continue;
					IL_0153:
					num = 6;
					continue;
					IL_0186:
					if (true)
					{
					}
					num = 11;
				}
			}
			return;
		}
	}

	// Token: 0x06002D39 RID: 11577 RVA: 0x0022DD44 File Offset: 0x0022CD44
	private void ᜀ(spr\u1C3E A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			spr\u23B5 spr_u23B;
			for (;;)
			{
				if (true)
				{
				}
				A_2.Add(A_0);
				spr_u23B = default(spr\u23B5);
				spr\u2336.MD5Init(ref spr_u23B);
				this.ᜀ(A_0, PdfNamedAction.b("\udd88", num), ref spr_u23B, A_2, false, false);
				int num2 = 3;
				for (;;)
				{
					object obj;
					switch (num2)
					{
					case 0:
						goto IL_0108;
					case 1:
						goto IL_01C9;
					case 2:
						if (obj is spr\u1C3E)
						{
							num2 = 4;
							continue;
						}
						goto IL_0253;
					case 3:
						if (!this.ᜀ(A_0, PdfNamedAction.b("쾈", num), ref spr_u23B, A_2, false, false))
						{
							num2 = 5;
							continue;
						}
						goto IL_0108;
					case 4:
						this.ᜁ(obj as spr\u1C3E, ref spr_u23B, A_2);
						num2 = 13;
						continue;
					case 5:
					{
						byte[] array = new byte[5];
						array[0] = 1;
						byte[] array2 = array;
						spr\u2336.MD5Update(ref spr_u23B, array2, 5);
						num2 = 0;
						continue;
					}
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C9;
						default:
							if (false)
							{
							}
							if (obj is spr\u1C3E)
							{
								num2 = 8;
								continue;
							}
							goto IL_0194;
						}
						break;
					case 7:
						obj = (obj as spr\u1736).ᜅ();
						num2 = 10;
						continue;
					case 8:
						this.ᜁ(obj as spr\u1C3E, ref spr_u23B, A_2);
						num2 = 11;
						continue;
					case 9:
						goto IL_0145;
					case 10:
						goto IL_01EB;
					case 11:
						goto IL_0194;
					case 12:
						if (obj is spr\u1736)
						{
							num2 = 1;
							continue;
						}
						goto IL_0145;
					case 13:
						goto IL_01E9;
					case 14:
						if (obj is spr\u1736)
						{
							num2 = 7;
							continue;
						}
						goto IL_01EB;
					}
					break;
					IL_0108:
					obj = A_0.ᜈ(PdfNamedAction.b("좈", num));
					num2 = 14;
					continue;
					IL_0145:
					num2 = 2;
					continue;
					IL_0194:
					obj = A_0.ᜈ(PdfNamedAction.b("좈쪊", num));
					num2 = 12;
					continue;
					IL_01C9:
					obj = (obj as spr\u1736).ᜅ();
					num2 = 9;
					continue;
					IL_01EB:
					num2 = 6;
				}
			}
			IL_01E9:
			IL_0253:
			this.ᜀ(A_0, PdfNamedAction.b("춈\uee8aﺌﮎ", num), ref spr_u23B, A_2, false, false);
			this.ᜀ(A_0, PdfNamedAction.b("\ud888ﺊ\uec8c\ueb8e손ﲒﲔ練\ued98\ue89a", num), ref spr_u23B, A_2, false, false);
			this.ᜀ(A_0, PdfNamedAction.b("삈\ue58a\ue68c\ue38e\uf890\ue092\ue194", num), ref spr_u23B, A_2, false, false);
			this.ᜀ(A_0, PdfNamedAction.b("있\uea8a\ue08c\uea8e", num), ref spr_u23B, A_2, false, false);
			this.ᜀ(A_0, PdfNamedAction.b("쾈\ud88a", num), ref spr_u23B, A_2, false, false);
			this.ᜀ(A_0, PdfNamedAction.b("\uda88\ue48a\uf88c\ue18e\uf590", num), ref spr_u23B, A_2, false, false);
			this.ᜀ(A_0, PdfNamedAction.b("좈\udb8a", num), ref spr_u23B, A_2, false, false);
			spr\u2336.MD5Final(ref spr_u23B);
			byte[] ᜃ = spr_u23B.ᜃ;
			int num3 = ᜃ.Length;
			spr\u2336.MD5Update(ref A_1, ᜃ, num3);
			A_2.Remove(A_0);
			return;
		}
		}
	}

	// Token: 0x06002D3A RID: 11578 RVA: 0x0022E088 File Offset: 0x0022D088
	private void ᜀ(PdfPageCollection A_0, ref spr\u23B5 A_1, List<object> A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			spr\u23B5 spr_u23B;
			for (;;)
			{
				spr_u23B = default(spr\u23B5);
				spr\u2336.MD5Init(ref spr_u23B);
				int count = A_0.Count;
				int num2 = 0;
				int num3 = 7;
				for (;;)
				{
					object obj;
					switch (num3)
					{
					case 0:
						if (obj is spr\u1C3E)
						{
							num3 = 8;
							continue;
						}
						goto IL_018F;
					case 1:
						A_2.Add(obj);
						this.ᜀ(obj, ref spr_u23B, A_2);
						A_2.Remove(obj);
						num3 = 10;
						continue;
					case 2:
						if (obj != null)
						{
							num3 = 5;
							continue;
						}
						goto IL_018F;
					case 3:
						goto IL_0112;
					case 4:
						obj = (obj as spr\u1736).ᜅ();
						num3 = 9;
						continue;
					case 5:
						num3 = 3;
						continue;
					case 6:
						goto IL_012E;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						default:
							if (false)
							{
							}
							goto IL_012E;
						}
						break;
					case 8:
						obj = (obj as spr\u1C3E).ᜈ(PdfNamedAction.b("풐ﺒ\uf794\uf296ﶘﾚ\uf89cﮞ\ue7a0쪢즤슦\udaa8", num));
						if (true)
						{
						}
						num3 = 11;
						continue;
					case 9:
						goto IL_01A1;
					case 10:
						goto IL_018F;
					case 11:
						if (obj != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_018F;
					case 12:
						goto IL_014A;
					case 13:
						if (num2 >= count)
						{
							num3 = 12;
							continue;
						}
						obj = A_0[num2].Dictionary.ᜈ(PdfNamedAction.b("\udf90\uf292\uf894\uf296\uea98", num));
						num3 = 2;
						continue;
					}
					break;
					IL_0112:
					if (obj is spr\u1736)
					{
						num3 = 4;
						continue;
					}
					goto IL_01A1;
					IL_012E:
					num3 = 13;
					continue;
					IL_018F:
					num2++;
					num3 = 6;
					continue;
					IL_01A1:
					num3 = 0;
				}
			}
			IL_014A:
			spr\u2336.MD5Final(ref spr_u23B);
			byte[] ᜃ = spr_u23B.ᜃ;
			int num4 = ᜃ.Length;
			spr\u2336.MD5Update(ref A_1, ᜃ, num4);
			return;
		}
		}
	}

	// Token: 0x06002D3B RID: 11579 RVA: 0x0022E2A0 File Offset: 0x0022D2A0
	private byte[] ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					byte[] array;
					A_0 = array;
					num = 3;
					continue;
				}
				case 2:
					goto IL_005F;
				case 3:
					return A_0;
				case 4:
					goto IL_005F;
				case 5:
				{
					if (true)
					{
					}
					int num2 = A_0.Length;
					byte[] array = new byte[num2];
					int num3 = num2 - 1;
					int num4 = num3;
					num = 4;
					continue;
				}
				case 6:
				{
					int num4;
					if (num4 >= 0)
					{
						byte[] array;
						int num3;
						array[num3 - num4] = A_0[num4];
						num4--;
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				}
				if (A_0 != null)
				{
					num = 5;
					continue;
				}
				break;
				IL_005F:
				num = 6;
			}
			return A_0;
		}
		}
	}

	// Token: 0x040023A4 RID: 9124
	private List<object> ᜀ;

	// Token: 0x040023A5 RID: 9125
	private spr\u2030 ᜁ;
}
