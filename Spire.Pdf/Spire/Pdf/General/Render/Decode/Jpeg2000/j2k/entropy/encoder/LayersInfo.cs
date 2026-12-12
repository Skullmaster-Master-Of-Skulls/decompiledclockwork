using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder
{
	// Token: 0x02000D2E RID: 3374
	public class LayersInfo
	{
		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x0600663A RID: 26170 RVA: 0x0052823C File Offset: 0x0052723C
		public virtual float TotBitrate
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
				return this.ᜃ;
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x0600663B RID: 26171 RVA: 0x00528280 File Offset: 0x00527280
		public virtual int TotNumLayers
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

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600663C RID: 26172 RVA: 0x005282C4 File Offset: 0x005272C4
		public virtual int NOptPoints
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
				return this.ᜄ + 1;
			}
		}

		// Token: 0x0600663D RID: 26173 RVA: 0x00528308 File Offset: 0x00527308
		public LayersInfo(float brate)
		{
			int num = 15;
			this.ᜂ = 1;
			this.ᜅ = new float[10];
			this.ᜆ = new int[10];
			base..ctor();
			if (brate <= 0f)
			{
				throw new ArgumentException(PdfNamedAction.b("슌年\uf490\ue192\uf494ﮖ\uf598뮚\ue99cﺞ펠쒢삤펦覨즪쒬\udbae쎰튲솴튶馸횺좼첾뗀\ue3c2Ꞔꋆ\ue9c8\uaaca\uedcc뿎뻐ꃒ볔ꏖ냘귚룜\uffde迠離裤藦賨駪", num));
			}
			this.ᜃ = brate;
		}

		// Token: 0x0600663E RID: 26174 RVA: 0x0052836C File Offset: 0x0052736C
		public virtual float getTargetBitrate(int n)
		{
			if (n >= this.ᜄ)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0021;
					}
				}
				IL_0021:
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜃ;
			}
			return this.ᜅ[n];
		}

		// Token: 0x0600663F RID: 26175 RVA: 0x005283C4 File Offset: 0x005273C4
		public virtual int getExtraLayers(int n)
		{
			if (n >= this.ᜄ)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0021;
					}
				}
				IL_0021:
				if (true)
				{
				}
				if (false)
				{
				}
				return 0;
			}
			return this.ᜆ[n];
		}

		// Token: 0x06006640 RID: 26176 RVA: 0x00528414 File Offset: 0x00527414
		public virtual void addOptPoint(float brate, int elyrs)
		{
			int num = 8;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A8;
				case 1:
					num2 = 3;
					continue;
				case 2:
					goto IL_0055;
				case 3:
					if (this.ᜅ[this.ᜄ - 1] >= brate)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_0169;
				case 4:
					goto IL_0153;
				case 6:
					goto IL_00C7;
				case 7:
					if (this.ᜄ > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0169;
				case 8:
					if (this.ᜅ.Length == this.ᜄ)
					{
						num2 = 10;
						continue;
					}
					goto IL_01CC;
				case 9:
					if (elyrs < 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 7;
					continue;
				case 10:
				{
					float[] array = this.ᜅ;
					int[] array2 = this.ᜆ;
					this.ᜅ = new float[this.ᜅ.Length + 5];
					this.ᜆ = new int[this.ᜆ.Length + 5];
					Array.Copy(array, 0, this.ᜅ, 0, this.ᜄ);
					Array.Copy(array2, 0, this.ᜆ, 0, this.ᜄ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				}
				IL_0045:
				if (brate <= 0f)
				{
					num2 = 2;
					continue;
				}
				num2 = 9;
				continue;
				goto IL_0045;
				IL_0169:
				num2 = 8;
			}
			IL_0055:
			throw new ArgumentException(PdfNamedAction.b("튅\ue987\uf889\ueb8b\ueb8d\ue48f늑\uf693ﾕ\uec97\ue899ﶛ\uea9d얟芡즣펥\udba7\udea9貫청햯銱쒳\ud9b5쮷펹좻ힽ뚿ꟁ", num));
			IL_00A8:
			throw new ArgumentException(PdfNamedAction.b("종\ued87ﶉ겋\ue18d\ue08f\ue691ﶓﮕ\uf197\ue099ﶛ\uea9d즟춡쪣蚥\ud8a7얩얫삭쒯銱\ud9b3쎵쮷캹鲻횽ꆿ듁ꇃ\ue6c5꧇\ueac9룋꿍ꋏ뗑뇓ꋕ\uf8d7룙뗛ꫝ鋟菡郣菥죧苩藫觭飯韱蛳훵賷鋹鷻都\u20ff瘁氃挅⠇稉縋欍猏眑瀓缕瘗紙㰛焝丟䜡", num));
			IL_00C7:
			throw new ArgumentException(PdfNamedAction.b("튅\ue087\uef89겋\ue08d\ue58fﾑ\uf693\uf395\uea97몙\uf39b\uf89d肟잡\udca3튥\udaa7쮩貫슭톯쮱톳쒵쮷骹톻쮽뎿뛁\ue4c3꓅귇\ueac9ﳋ\ueecd뿏ꃑ\uf4d3믕럗꣙맛", num));
			IL_0153:
			IL_01CC:
			this.ᜅ[this.ᜄ] = brate;
			this.ᜆ[this.ᜄ] = elyrs;
			this.ᜄ++;
			this.ᜂ += 1 + elyrs;
		}

		// Token: 0x04004CCF RID: 19663
		private const int ᜀ = 10;

		// Token: 0x04004CD0 RID: 19664
		private const int ᜁ = 5;

		// Token: 0x04004CD1 RID: 19665
		private float \u2593\u007F\u00AF\u00AC;

		// Token: 0x04004CD2 RID: 19666
		internal int ᜂ;

		// Token: 0x04004CD3 RID: 19667
		private int \u2460\u007F\u0091\u00A8;

		// Token: 0x04004CD4 RID: 19668
		internal float ᜃ;

		// Token: 0x04004CD5 RID: 19669
		internal int ᜄ;

		// Token: 0x04004CD6 RID: 19670
		internal float[] ᜅ;

		// Token: 0x04004CD7 RID: 19671
		internal int[] ᜆ;
	}
}
