using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents an action which resolves unique resource identifier.
	/// </summary>
	// Token: 0x02000F87 RID: 3975
	public class PdfUriAction : PdfAction
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06007567 RID: 30055 RVA: 0x005EF05C File Offset: 0x005EE05C
		public PdfUriAction()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="uri">The unique resource identifier.</param>
		// Token: 0x06007568 RID: 30056 RVA: 0x005EF07C File Offset: 0x005EE07C
		public PdfUriAction(string uri)
		{
			this.Uri = uri;
		}

		/// <summary>
		/// Gets or sets the unique resource identifier.
		/// </summary>
		/// <value>The unique resource identifier.</value>
		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06007569 RID: 30057 RVA: 0x005EF0A4 File Offset: 0x005EE0A4
		// (set) Token: 0x0600756A RID: 30058 RVA: 0x005EF0E8 File Offset: 0x005EE0E8
		public string Uri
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
				int num = 17;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0043;
					case 2:
						goto IL_00F6;
					case 3:
						this.ᜀ = value;
						base.Dictionary.ᜂ(PdfNamedAction.b("\uda8e쎐\uda92", num), this.ᜀ);
						num2 = 5;
						continue;
					case 4:
						if (value.Length == 0)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						num2 = 6;
						continue;
					case 5:
						goto IL_00C9;
					case 6:
						if (this.ᜀ != value)
						{
							num2 = 3;
							continue;
						}
						goto IL_00FB;
					}
					if (value == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 4;
					}
				}
				IL_0043:
				throw new ArgumentNullException(PdfNamedAction.b("搜\ue390朗", num));
				IL_00C9:
				goto IL_00FB;
				IL_00F6:
				throw new ArgumentException(PdfNamedAction.b("\uda8e\ue390朗떔\uf496\uf898\uf59a붜\uf19e캠힢薤얦첨讪첬솮醰횲\ud8b4잶춸슺鶼첾뗀뇂계꧆껈", num));
				IL_00FB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					if (false)
					{
					}
					return;
				}
			}
		}

		// Token: 0x0600756B RID: 30059 RVA: 0x005EF20C File Offset: 0x005EE20C
		protected override void Initialize()
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(PdfNamedAction.b("풆", num), new spr\u2017(PdfNamedAction.b("튆\udb88슊", num)));
		}

		// Token: 0x04006148 RID: 24904
		private int \u2609\u009A\u0084\u00A2;

		// Token: 0x04006149 RID: 24905
		private string ᜀ = string.Empty;
	}
}
