using System;
using Spire.Pdf.General;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents an action which goes to a destination in the current document.
	/// </summary>
	// Token: 0x02000F83 RID: 3971
	public class PdfGoToAction : PdfAction
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="destination">The destination to jump to.</param>
		// Token: 0x06007548 RID: 30024 RVA: 0x005EE184 File Offset: 0x005ED184
		public PdfGoToAction(PdfDestination destination)
		{
			int num = 3;
			base..ctor();
			if (destination == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue580\ue682\uf684\uf386\ue088\ue58a\uec8cﮎ\uf890ﲒﮔ", num));
			}
			this.ᜀ = destination;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">The page to jump to.</param>
		// Token: 0x06007549 RID: 30025 RVA: 0x005EE1C0 File Offset: 0x005ED1C0
		public PdfGoToAction(PdfNewPage page)
		{
			int num = 7;
			base..ctor();
			if (page == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686\uee88\uee8a", num));
			}
			this.ᜀ = new PdfDestination(page);
		}

		/// <summary>
		/// Gets or sets the destination.
		/// </summary>
		/// <value>The destination.</value>
		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x0600754A RID: 30026 RVA: 0x005EE204 File Offset: 0x005ED204
		// (set) Token: 0x0600754B RID: 30027 RVA: 0x005EE248 File Offset: 0x005ED248
		public PdfDestination Destination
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
				int num = 19;
				int num2 = 3;
				for (;;)
				{
					IL_0013:
					switch (num2)
					{
					case 0:
						goto IL_0038;
					case 1:
						if (value != this.ᜀ)
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						this.ᜀ = value;
						num2 = 4;
						continue;
					case 4:
						return;
					}
					while (value != null)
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
							num2 = 1;
							goto IL_0013;
						}
					}
					num2 = 0;
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("햐\uf692\ue694\ue396\uf098\uf59aﲜ\ueb9e좠첢쮤", num));
			}
		}

		// Token: 0x0600754C RID: 30028 RVA: 0x005EE300 File Offset: 0x005ED300
		protected override void Initialize()
		{
			int num = 1;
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
			base.Dictionary.ᜁ(new sprỨ(this.ᜀ));
			base.Dictionary.ᜁ(PdfNamedAction.b("Ȿ", num), new spr\u2017(PdfNamedAction.b("㡾\uee80힂\uea84", num)));
		}

		// Token: 0x0600754D RID: 30029 RVA: 0x005EE390 File Offset: 0x005ED390
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Dictionary.ᜀ(PdfNamedAction.b("솄", num), this.ᜀ);
		}

		// Token: 0x04006134 RID: 24884
		private bool \u2460\u0089\u0084ª;

		// Token: 0x04006135 RID: 24885
		private float \u25D9\u00AC\u0080\u00A1;

		// Token: 0x04006136 RID: 24886
		private float \u25D9\u00A5\u008F\u0089;

		// Token: 0x04006137 RID: 24887
		private byte[] \u2460ª\u00A5\u009B;

		// Token: 0x04006138 RID: 24888
		private string \u2593\u0087\u0090\u0088;

		// Token: 0x04006139 RID: 24889
		private PdfDestination ᜀ;
	}
}
