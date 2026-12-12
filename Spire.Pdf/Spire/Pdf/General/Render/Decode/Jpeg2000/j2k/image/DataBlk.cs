using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000138 RID: 312
	public abstract class DataBlk
	{
		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060009E4 RID: 2532
		public abstract int DataType { get; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060009E5 RID: 2533
		// (set) Token: 0x060009E6 RID: 2534
		public abstract object Data { get; set; }

		// Token: 0x060009E7 RID: 2535 RVA: 0x000B3A4C File Offset: 0x000B2A4C
		public static int getSize(int type)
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
						goto IL_0061;
					case 2:
						if (true)
						{
						}
						switch (type)
						{
						case 0:
							return 8;
						case 1:
							return 16;
						case 2:
							goto IL_0066;
						case 3:
						case 4:
							return 32;
						default:
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			return 16;
			IL_0061:
			IL_0066:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return 32;
			default:
				if (false)
				{
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x000B3AE0 File Offset: 0x000B2AE0
		public override string ToString()
		{
			int num = 1;
			string text;
			for (;;)
			{
				IL_0049:
				text = "";
				int dataType = this.DataType;
				int num2 = 6;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010F;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_010F;
						case 1:
							goto IL_00F3;
						case 2:
							goto IL_00C0;
						case 3:
							goto IL_00A4;
						case 4:
							num2 = 5;
							continue;
						case 5:
							goto IL_00D7;
						case 6:
							if (true)
							{
							}
							switch (dataType)
							{
							case 0:
								text = PdfNamedAction.b("⩾\uef80\uf082\uec84\ue086\ue788\uee8a\ue98c꾎펐\uea92\ue194\uf296", num);
								num2 = 0;
								continue;
							case 1:
								text = PdfNamedAction.b("Ȿ\ue980\uec82\uf784\uf386", num);
								num2 = 2;
								continue;
							case 2:
								goto IL_0111;
							case 3:
								text = PdfNamedAction.b("㙾\uef80\uf782\ue084\ue086\uec88力", num);
								num2 = 3;
								continue;
							case 4:
								text = PdfNamedAction.b("㥾\ued80\uec82\ue484\uf386", num);
								num2 = 1;
								continue;
							default:
								num2 = 4;
								continue;
							}
							break;
						}
						goto IL_0049;
					}
				}
			}
			IL_00A4:
			IL_00C0:
			IL_00D7:
			IL_00F3:
			IL_010F:
			IL_0111:
			return string.Concat(new object[]
			{
				PdfNamedAction.b("㭾\ue080\uf782\ue484얆\ue588\ue08a람꾎\ue490\ue392\ue594\uf296\ueb98뚚\uf19c爵잠힢趤", num),
				this.ulx,
				PdfNamedAction.b("卾", num),
				this.uly,
				PdfNamedAction.b("噾궀ꎂ\uf284\uee86\ued88ﾊ\ue58c늎", num),
				this.w,
				PdfNamedAction.b("卾ꆀ\ueb82\ue084\uee86\uee88\ue38a歷늎", num),
				this.h,
				PdfNamedAction.b("卾ꆀ\uf382\uf784\ue886\uee88力\ue88cﲎ\ue290朗\ue394\uf296꒘", num),
				this.progressive,
				PdfNamedAction.b("卾ꆀ\uec82\ue384\ue186愈\uee8a歷늎", num),
				this.offset,
				PdfNamedAction.b("卾ꆀ\uf082\ue684\ue686\ue788ﲊ낌", num),
				this.scanw,
				PdfNamedAction.b("卾ꆀ\uf782ﲄ\uf786\uec88뚊", num),
				text
			});
		}

		// Token: 0x04000938 RID: 2360
		public const int TYPE_BYTE = 0;

		// Token: 0x04000939 RID: 2361
		private int[] \u25D8\u00A2\u008F\u00AD;

		// Token: 0x0400093A RID: 2362
		public const int TYPE_SHORT = 1;

		// Token: 0x0400093B RID: 2363
		public const int TYPE_INT = 3;

		// Token: 0x0400093C RID: 2364
		public const int TYPE_FLOAT = 4;

		// Token: 0x0400093D RID: 2365
		public int ulx;

		// Token: 0x0400093E RID: 2366
		public int uly;

		// Token: 0x0400093F RID: 2367
		public int w;

		// Token: 0x04000940 RID: 2368
		public int h;

		// Token: 0x04000941 RID: 2369
		private int \u25D8\u007Fª\u00A7;

		// Token: 0x04000942 RID: 2370
		public int offset;

		// Token: 0x04000943 RID: 2371
		public int scanw;

		// Token: 0x04000944 RID: 2372
		public bool progressive;
	}
}
