using System;
using Spire.Pdf.General;

namespace Spire.Pdf.Actions
{
	/// <summary>
	/// Represents the sound action.
	/// </summary>
	// Token: 0x02000F85 RID: 3973
	public class PdfSoundAction : PdfAction
	{
		/// <summary>
		///  Initializes a new instance of the  class.
		/// </summary>
		/// <param name="fileName">Name of the sound file.</param>
		// Token: 0x06007554 RID: 30036 RVA: 0x005EE6EC File Offset: 0x005ED6EC
		public PdfSoundAction(string fileName)
		{
			int num = 2;
			this.ᜀ = 1f;
			base..ctor();
			if (fileName == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue67f\ueb81\ue883\ue385욇\ueb89\ue18b\ueb8d", num));
			}
			this.ᜁ = new PdfSound(fileName);
		}

		/// <summary>
		/// Gets or sets the volume at which to play the sound, in the range -1.0 to 1.0.
		/// </summary>
		/// <value>The volume of the sound.</value>
		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06007555 RID: 30037 RVA: 0x005EE738 File Offset: 0x005ED738
		// (set) Token: 0x06007556 RID: 30038 RVA: 0x005EE77C File Offset: 0x005ED77C
		public float Volume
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
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value < -1f)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 1:
						if (this.ᜀ != value)
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						this.ᜀ = value;
						base.Dictionary.ᜀ(PdfNamedAction.b("자ﲒ璉\ue296\uf498ﺚ", num), this.ᜀ);
						num2 = 6;
						continue;
					case 3:
						goto IL_00C5;
					case 5:
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_00A1;
							}
						}
						IL_00A1:
						if (false)
						{
						}
						num2 = 0;
						continue;
					case 6:
						return;
					}
					if (value > 1f)
					{
						break;
					}
					num2 = 5;
				}
				IL_0077:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("자ﲒ璉\ue296\uf498ﺚ", num));
				IL_00C5:
				goto IL_0077;
			}
		}

		/// <value>The name of the sound file.</value>
		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06007557 RID: 30039 RVA: 0x005EE884 File Offset: 0x005ED884
		// (set) Token: 0x06007558 RID: 30040 RVA: 0x005EE8CC File Offset: 0x005ED8CC
		public string FileName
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
				return this.ᜁ.FileName;
			}
			set
			{
				int num = 5;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0045;
						default:
							goto IL_00CC;
						}
						break;
					case 2:
						if (true)
						{
						}
						if (value.Length == 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0045;
					case 3:
						this.ᜁ.FileName = value;
						num2 = 0;
						continue;
					case 4:
						if (value != this.ᜁ.FileName)
						{
							num2 = 3;
							continue;
						}
						return;
					case 5:
						goto IL_00FD;
					case 6:
						goto IL_0043;
					}
					if (value == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 2;
					continue;
					IL_0045:
					num2 = 4;
				}
				IL_0043:
				throw new ArgumentNullException(PdfNamedAction.b("얂\uec84\ueb86\uec88얊\uec8c\ue28e\uf490", num));
				IL_00CC:
				if (false)
				{
				}
				return;
				IL_00FD:
				throw new ArgumentException(PdfNamedAction.b("얂\uec84\ueb86\uec88얊\uec8c\ue28e\uf490뎒\uf694\uf696\uf798뮚\uf39c\uf09e햠莢잤슦覨쪪쎬辮풰\udeb2어쎶삸鮺캼쮾돀ꫂꯄꃆ\ue7c8", num));
			}
		}

		/// <summary>
		/// Gets or sets the sound.
		/// </summary>
		/// <value> represents the sound.</value>
		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06007559 RID: 30041 RVA: 0x005EE9DC File Offset: 0x005ED9DC
		// (set) Token: 0x0600755A RID: 30042 RVA: 0x005EEA20 File Offset: 0x005EDA20
		public PdfSound Sound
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
			set
			{
				int num = 5;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (value != this.ᜁ)
						{
							num2 = 4;
							continue;
						}
						return;
					case 2:
						goto IL_005C;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0065;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						this.ᜁ = value;
						goto IL_0065;
					}
					if (true)
					{
					}
					if (value == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
					IL_0065:
					num2 = 0;
				}
				IL_005C:
				throw new ArgumentNullException(PdfNamedAction.b("킂\uea84\uf286\ue788\uef8a", num));
			}
		}

		/// <summary>
		/// Gets or sets a value whether to play the sound synchronously or asynchronously.
		/// If this flag is true, the viewer application retains control, allowing no further 
		/// user interaction other than canceling the sound, until the sound has been 
		/// completely played. Default value: false.
		/// </summary>
		/// <value><c>true</c> if synchronous; otherwise, <c>false</c>.</value>
		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x0600755B RID: 30043 RVA: 0x005EEAD8 File Offset: 0x005EDAD8
		// (set) Token: 0x0600755C RID: 30044 RVA: 0x005EEB1C File Offset: 0x005EDB1C
		public bool Synchronous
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
			set
			{
				int num = 19;
				int num2 = 1;
				for (;;)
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
						switch (num2)
						{
						case 0:
							this.ᜂ = value;
							base.Dictionary.ᜀ(PdfNamedAction.b("슐\uea92ﮔ\uf496\uf198\ue99a\uf29c\uf19e캠횢횤", num), this.ᜂ);
							num2 = 2;
							continue;
						case 2:
							return;
						}
						if (this.ᜂ == value)
						{
							return;
						}
						break;
					}
					if (true)
					{
					}
					num2 = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to repeat the sound indefinitely. 
		/// If this entry is present, the  property is ignored. Default value: false.
		/// </summary>
		/// <value><c>true</c> if repeat; otherwise, <c>false</c>.</value>
		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600755D RID: 30045 RVA: 0x005EEBC0 File Offset: 0x005EDBC0
		// (set) Token: 0x0600755E RID: 30046 RVA: 0x005EEC04 File Offset: 0x005EDC04
		public bool Repeat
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
			set
			{
				int num = 17;
				int num2 = 1;
				for (;;)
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
						switch (num2)
						{
						case 0:
							this.ᜃ = value;
							base.Dictionary.ᜀ(PdfNamedAction.b("\udd8e\uf490\ue392\uf094\uf696\ued98", num), this.ᜃ);
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 2:
							return;
						}
						if (this.ᜃ == value)
						{
							return;
						}
						break;
					}
					num2 = 0;
				}
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to mix this sound with any other 
		/// sound already playing. If this flag is false, any previously playing sound is 
		/// stopped before starting this sound; this can be used to stop a repeating 
		/// sound. Default value: false.
		/// </summary>
		/// <value><c>true</c> if mix; otherwise, <c>false</c>.</value>
		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x0600755F RID: 30047 RVA: 0x005EECA8 File Offset: 0x005EDCA8
		// (set) Token: 0x06007560 RID: 30048 RVA: 0x005EECEC File Offset: 0x005EDCEC
		public bool Mix
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜄ;
			}
			set
			{
				int num = 17;
				int num2 = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						switch (num2)
						{
						case 1:
							this.ᜄ = value;
							base.Dictionary.ᜀ(PdfNamedAction.b("슎\uf890\ueb92", num), this.ᜄ);
							num2 = 2;
							continue;
						case 2:
							return;
						}
						if (value == this.ᜄ)
						{
							return;
						}
						break;
					}
					num2 = 1;
				}
			}
		}

		// Token: 0x06007561 RID: 30049 RVA: 0x005EED90 File Offset: 0x005EDD90
		protected override void Initialize()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Initialize();
			base.Dictionary.ᜁ(new sprỨ(this.ᜀ));
			base.Dictionary.ᜁ(PdfNamedAction.b("\udc8e", num), new spr\u2017(PdfNamedAction.b("\udc8eﺐ\ue692ﮔ\uf396", num)));
		}

		// Token: 0x06007562 RID: 30050 RVA: 0x005EEE20 File Offset: 0x005EDE20
		private void ᜀ(object A_0, spr\u2353 A_1)
		{
			int num = 3;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Dictionary.ᜁ(PdfNamedAction.b("튀\uec82\uf084\ue986\ued88", num), new spr\u1736(this.ᜁ));
		}

		// Token: 0x0400613D RID: 24893
		private float ᜀ;

		// Token: 0x0400613E RID: 24894
		private PdfSound ᜁ;

		// Token: 0x0400613F RID: 24895
		private bool ᜂ;

		// Token: 0x04006140 RID: 24896
		private byte[] \u2609\u009B\u00AC\u009D;

		// Token: 0x04006141 RID: 24897
		private float[] \u25D8\u0085\u009A\u009F;

		// Token: 0x04006142 RID: 24898
		private bool ᜃ;

		// Token: 0x04006143 RID: 24899
		private bool ᜄ;
	}
}
