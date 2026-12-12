using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents base class for all action types.
	/// </summary>
	// Token: 0x02000F82 RID: 3970
	public abstract class PdfAction : sprℓ
	{
		// Token: 0x06007542 RID: 30018 RVA: 0x005EDF38 File Offset: 0x005ECF38
		protected PdfAction()
		{
			this.Initialize();
		}

		/// <summary>
		/// Gets or sets the next action to be performed after the action represented by this instance.
		/// </summary>
		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06007543 RID: 30019 RVA: 0x005EDF5C File Offset: 0x005ECF5C
		// (set) Token: 0x06007544 RID: 30020 RVA: 0x005EDFA0 File Offset: 0x005ECFA0
		public PdfAction NextAction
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
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
							goto IL_00C3;
						}
						break;
					case 1:
						this.ᜀ = value;
						this.Dictionary.ᜀ(PdfNamedAction.b("ぽ\ue57f嬨\uf083", num), new spr\u23E2[]
						{
							new spr\u1736(this.ᜀ)
						});
						num2 = 3;
						continue;
					case 2:
						goto IL_0097;
					case 3:
						goto IL_008A;
					}
					if (value == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					continue;
					IL_0097:
					if (this.ᜀ == value)
					{
						break;
					}
					num2 = 1;
				}
				IL_008A:
				return;
				IL_00C3:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ぽ\ue57f嬨\uf083입\ueb87ﺉ\ue58b\ue18dﺏ", num));
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06007545 RID: 30021 RVA: 0x005EE08C File Offset: 0x005ED08C
		internal spr\u1C3E Dictionary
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
		}

		// Token: 0x06007546 RID: 30022 RVA: 0x005EE0D0 File Offset: 0x005ED0D0
		protected virtual void Initialize()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.Dictionary.ᜁ(PdfNamedAction.b("\udc87\uf389ﲋ\ueb8d", num), new spr\u2017(PdfNamedAction.b("즇\ue989\uf88b\ue78dﾏﲑ", num)));
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06007547 RID: 30023 RVA: 0x005EE140 File Offset: 0x005ED140
		spr\u23E2 sprℓ.Element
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

		// Token: 0x0400612D RID: 24877
		private bool \u25D8\u009C\u00AF\u0081;

		// Token: 0x0400612E RID: 24878
		private long[] \u2460\u008D\u0085\u0084;

		// Token: 0x0400612F RID: 24879
		private int \u2460\u0088\u0091\u009D;

		// Token: 0x04006130 RID: 24880
		private float \u25D8\u0090\u0087\u007F;

		// Token: 0x04006131 RID: 24881
		private float \u25D9\u008A\u0085\u00A6;

		// Token: 0x04006132 RID: 24882
		private PdfAction ᜀ;

		// Token: 0x04006133 RID: 24883
		private spr\u1C3E ᜁ = new spr\u1C3E();
	}
}
