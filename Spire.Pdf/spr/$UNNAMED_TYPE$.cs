using System;
using System.Collections;
using System.Drawing;
using System.Reflection;

namespace spr
{
	// Token: 0x02000D74 RID: 3444
	[DefaultMember("Item")]
	internal class $UNNAMED_TYPE$
	{
		// Token: 0x060066FD RID: 26365 RVA: 0x00532EAC File Offset: 0x00531EAC
		internal $UNNAMED_TYPE$(spr\u259F A_0, spr\u259F A_1, spr\u259F A_2, spr\u259F A_3, bool A_4)
		{
			this.ᜃ = A_0;
			this.ᜄ = A_2;
			this.ᜅ = A_1;
			this.ᜆ = A_3;
			this.ᜊ = A_4;
			this.ᜂ = RectangleF.FromLTRB(A_0.ᜌ().X, A_1.ᜉ().Y, A_2.ᜍ().X, A_3.ᜅ().Y);
		}

		// Token: 0x060066FE RID: 26366 RVA: 0x00532F3C File Offset: 0x00531F3C
		internal void ᜀ(spr\u259F A_0, spr\u259F A_1, spr\u259F A_2, spr\u259F A_3)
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
			this.ᜃ = A_0;
			this.ᜄ = A_2;
			this.ᜅ = A_1;
			this.ᜆ = A_3;
			this.ᜂ = RectangleF.FromLTRB(A_0.ᜌ().X, A_1.ᜉ().Y, A_2.ᜍ().X, A_3.ᜅ().Y);
		}

		// Token: 0x060066FF RID: 26367 RVA: 0x00532FD8 File Offset: 0x00531FD8
		internal void ᜀ($UNNAMED_TYPE$ A_0)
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
			this.ᜉ.Add(A_0);
			A_0.ᜈ = this;
		}

		// Token: 0x06006700 RID: 26368 RVA: 0x00533028 File Offset: 0x00532028
		internal $UNNAMED_TYPE$ ᜀ(int A_0)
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
			return ($UNNAMED_TYPE$)this.ᜉ[A_0];
		}

		// Token: 0x06006701 RID: 26369 RVA: 0x00533074 File Offset: 0x00532074
		internal int ᜉ()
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
			return this.ᜉ.Count;
		}

		// Token: 0x06006702 RID: 26370 RVA: 0x005330BC File Offset: 0x005320BC
		internal bool ᜁ()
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
			return this.ᜊ;
		}

		// Token: 0x06006703 RID: 26371 RVA: 0x00533100 File Offset: 0x00532100
		internal spr\u259F ᜆ()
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

		// Token: 0x06006704 RID: 26372 RVA: 0x00533144 File Offset: 0x00532144
		internal spr\u259F ᜈ()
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
			return this.ᜄ;
		}

		// Token: 0x06006705 RID: 26373 RVA: 0x00533188 File Offset: 0x00532188
		internal spr\u259F ᜇ()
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
			return this.ᜅ;
		}

		// Token: 0x06006706 RID: 26374 RVA: 0x005331CC File Offset: 0x005321CC
		internal spr\u259F ᜄ()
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
			return this.ᜆ;
		}

		// Token: 0x06006707 RID: 26375 RVA: 0x00533210 File Offset: 0x00532210
		internal RectangleF ᜅ()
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
			return this.ᜂ;
		}

		// Token: 0x06006708 RID: 26376 RVA: 0x00533254 File Offset: 0x00532254
		internal spr\u1924 ᜃ()
		{
			if (true)
			{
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
				if (this.ᜁ != null)
				{
					return this.ᜁ;
				}
				break;
			}
			throw new ArgumentNullException("");
		}

		// Token: 0x06006709 RID: 26377 RVA: 0x005332AC File Offset: 0x005322AC
		internal void ᜀ(spr\u1924 A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x0600670A RID: 26378 RVA: 0x005332F0 File Offset: 0x005322F0
		internal bool ᜀ()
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

		// Token: 0x0600670B RID: 26379 RVA: 0x00533334 File Offset: 0x00532334
		internal void ᜀ(bool A_0)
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
			this.ᜀ = A_0;
		}

		// Token: 0x0600670C RID: 26380 RVA: 0x00533378 File Offset: 0x00532378
		public bool ᜂ()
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
			return this.ᜇ;
		}

		// Token: 0x0600670D RID: 26381 RVA: 0x005333BC File Offset: 0x005323BC
		public void ᜁ(bool A_0)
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
			this.ᜇ = A_0;
		}

		// Token: 0x04004EE6 RID: 20198
		private bool ᜀ = true;

		// Token: 0x04004EE7 RID: 20199
		private spr\u1924 ᜁ;

		// Token: 0x04004EE8 RID: 20200
		private RectangleF ᜂ;

		// Token: 0x04004EE9 RID: 20201
		private spr\u259F ᜃ;

		// Token: 0x04004EEA RID: 20202
		private spr\u259F ᜄ;

		// Token: 0x04004EEB RID: 20203
		private spr\u259F ᜅ;

		// Token: 0x04004EEC RID: 20204
		private spr\u259F ᜆ;

		// Token: 0x04004EED RID: 20205
		private bool ᜇ;

		// Token: 0x04004EEE RID: 20206
		private $UNNAMED_TYPE$ ᜈ;

		// Token: 0x04004EEF RID: 20207
		private readonly ArrayList ᜉ = new ArrayList();

		// Token: 0x04004EF0 RID: 20208
		private readonly bool ᜊ;
	}
}
