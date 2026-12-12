using System;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents an action which launches an application or opens or prints a document.
	/// </summary>
	// Token: 0x02000F84 RID: 3972
	public class PdfLaunchAction : PdfAction
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fileName">Name of the file to be launched.</param>       
		// Token: 0x0600754E RID: 30030 RVA: 0x005EE3F4 File Offset: 0x005ED3F4
		public PdfLaunchAction(string fileName)
		{
			int num = 5;
			this.ᜁ = PdfFilePathType.Absolute;
			base..ctor();
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue582\uec84\ueb86\uec88얊\uec8c\ue28e\uf490", num));
			}
			this.ᜀ = new sprẗ(fileName, this.ᜁ);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fileName">Name of the file to be launched.</param>    
		/// <param name="fileName">Name of the file to be launched.</param>
		/// <param name="path">Name of the path type.</param>
		// Token: 0x0600754F RID: 30031 RVA: 0x005EE444 File Offset: 0x005ED444
		public PdfLaunchAction(string fileName, PdfFilePathType path)
		{
			int num = 16;
			this.ᜁ = PdfFilePathType.Absolute;
			base..ctor();
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue88d憐ﺑ\uf193\ud895聯\uf799鍊", num));
			}
			this.ᜁ = path;
			this.ᜀ = new sprẗ(fileName, this.ᜁ);
		}

		/// <summary>
		/// Gets or sets file to be launched.
		/// </summary>
		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06007550 RID: 30032 RVA: 0x005EE49C File Offset: 0x005ED49C
		// (set) Token: 0x06007551 RID: 30033 RVA: 0x005EE4E4 File Offset: 0x005ED4E4
		public string FileName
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
				return this.ᜀ.FileName;
			}
			set
			{
				int num = 18;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0055;
					case 1:
						this.ᜀ.FileName = value;
						num2 = 5;
						continue;
					case 2:
						goto IL_0043;
					case 4:
						goto IL_00FD;
					case 5:
						goto IL_00BE;
					case 6:
						if (value.Length == 0)
						{
							num2 = 4;
							continue;
						}
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					if (value == null)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					IL_0055:
					if (!(this.ᜀ.FileName != value))
					{
						return;
					}
					num2 = 1;
				}
				IL_0043:
				throw new ArgumentNullException(PdfNamedAction.b("횏ﮑ\uf893\uf395횗ﮙ\uf19bﮝ", num));
				IL_00BE:
				return;
				IL_00FD:
				throw new ArgumentException(PdfNamedAction.b("횏ﮑ\uf893\uf395뢗\uf499ﶛ\uf39d얟芡잣장욧誩슫솭쒯銱횳펵颷\udfb9톻캽뒿믁", num));
			}
		}

		// Token: 0x06007552 RID: 30034 RVA: 0x005EE5F4 File Offset: 0x005ED5F4
		protected override void Initialize()
		{
			int num = 15;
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
			base.Dictionary.ᜁ(PdfNamedAction.b("\ude8c", num), new spr\u2017(PdfNamedAction.b("소\uee8e\ue490ﶒ\uf694ﾖ", num)));
		}

		// Token: 0x06007553 RID: 30035 RVA: 0x005EE684 File Offset: 0x005ED684
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.Dictionary.ᜁ(PdfNamedAction.b("쮌", num), new spr\u1736(this.ᜀ));
		}

		// Token: 0x0400613A RID: 24890
		private sprẗ ᜀ;

		// Token: 0x0400613B RID: 24891
		private float[] \u2593\u008C\u00A0\u0085;

		// Token: 0x0400613C RID: 24892
		private PdfFilePathType ᜁ;
	}
}
