using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents an action which performs java script action in pdf document.
	/// </summary>
	// Token: 0x02000F86 RID: 3974
	public class PdfJavaScriptAction : PdfAction
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="javaScript">The java script code.</param>
		/// <value>A string value representing valid javascript code to be executed.</value>
		// Token: 0x06007563 RID: 30051 RVA: 0x005EEE88 File Offset: 0x005EDE88
		public PdfJavaScriptAction(string javaScript)
		{
			int num = 4;
			this.ᜀ = string.Empty;
			base..ctor();
			if (javaScript == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue881\ue583\uf085\ue987\ud989\uef8bﲍ憐\ue291\ue093", num));
			}
			this.Script = javaScript;
		}

		/// <summary>
		///             Gets or sets the javascript code to be executed when this action is executed. 
		/// </summary>
		/// <value>A string value representing valid javascript code to be executed. </value>
		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06007564 RID: 30052 RVA: 0x005EEED0 File Offset: 0x005EDED0
		// (set) Token: 0x06007565 RID: 30053 RVA: 0x005EEF14 File Offset: 0x005EDF14
		public string Script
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
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜀ = value;
						base.Dictionary.ᜂ(PdfNamedAction.b("㑽퍿", num), this.ᜀ);
						num2 = 2;
						continue;
					case 2:
						return;
					}
					IL_0025:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0025;
					default:
						if (false)
						{
						}
						if (!(this.ᜀ != value))
						{
							return;
						}
						num2 = 0;
						break;
					}
				}
			}
		}

		// Token: 0x06007566 RID: 30054 RVA: 0x005EEFC0 File Offset: 0x005EDFC0
		protected override void Initialize()
		{
			int num = 17;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\udc8e", num), new spr\u2017(PdfNamedAction.b("얎\uf090\ue592\uf494쒖滛\ue99a\uf49c\uef9e햠", num)));
			base.Dictionary.ᜁ(PdfNamedAction.b("얎슐", num), new sprᡧ(this.ᜀ));
		}

		// Token: 0x04006144 RID: 24900
		private bool \u2460\u009B\u0090\u009E;

		// Token: 0x04006145 RID: 24901
		private float[] \u25D8\u009C\u00A7\u00A4;

		// Token: 0x04006146 RID: 24902
		private byte \u2593\u00A3\u00AC\u0081;

		// Token: 0x04006147 RID: 24903
		private string ᜀ;
	}
}
