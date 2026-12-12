using System;
using System.Collections;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Calculation
{
	// Token: 0x020001B0 RID: 432
	public class CalcSheetList : ArrayList
	{
		// Token: 0x06001761 RID: 5985 RVA: 0x000E18C0 File Offset: 0x000E08C0
		public CalcSheetList()
		{
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x000E18D4 File Offset: 0x000E08D4
		internal CalcSheetList(sprᦶ[] A_0, spr\u1AAC A_1)
		{
			if (A_0 != null)
			{
				foreach (sprᦶ sprᦶ in A_0)
				{
					base.Add(sprᦶ);
					CalcSheetList.ᜀ++;
				}
			}
			this.ᜁ = A_1;
		}

		// Token: 0x17000882 RID: 2178
		internal sprᦶ this[int A_0]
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
				return (sprᦶ)base[A_0];
			}
			set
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
				base[A_0] = value;
			}
		}

		// Token: 0x17000883 RID: 2179
		internal sprᦶ this[string A_0]
		{
			get
			{
				int num = 9;
				int num2 = this.NameToIndex(A_0);
				if (num2 == -1)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_002D;
						}
					}
					IL_002D:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new ArgumentOutOfRangeException(string.Format(RecordTableEnumerator.b("䐾煀㹂敄⥆♈㽊浌⥎㹐♒㭔㍖睘", num), A_0));
				}
				return (sprᦶ)base[num2];
			}
			set
			{
				int num = 1;
				int num2 = this.NameToIndex(A_0);
				if (num2 == -1)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_002D;
						}
					}
					IL_002D:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new ArgumentOutOfRangeException(string.Format(RecordTableEnumerator.b("䰶स䘺ᴼ儾⹀㝂敄ⅆ♈㹊⍌⭎罐", num), A_0));
				}
				base[num2] = value;
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x000E1A98 File Offset: 0x000E0A98
		public new int Add(object o)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				sprᦶ sprᦶ;
				FormulaEngine formulaEngine;
				for (;;)
				{
					sprᦶ = o as sprᦶ;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_007A;
						case 1:
							if (this.ᜁ.ᜃ == -1)
							{
								num2 = 3;
								continue;
							}
							goto IL_011D;
						case 2:
							goto IL_00EC;
						case 3:
							this.ᜁ.ᜃ = FormulaEngine.ᜁ();
							num2 = 0;
							continue;
						case 4:
							goto IL_005F;
						case 5:
							if (this.Count == 0)
							{
								num2 = 7;
								continue;
							}
							formulaEngine = this[0].ᜃ;
							num2 = 2;
							continue;
						case 6:
							if (sprᦶ == null)
							{
								num2 = 4;
								continue;
							}
							formulaEngine = null;
							num2 = 5;
							continue;
						case 7:
							FormulaEngine.ᜀ();
							formulaEngine = new FormulaEngine(sprᦶ);
							formulaEngine.ᜀ.ᜇ(true);
							num2 = 1;
							continue;
						}
						break;
					}
				}
				IL_005F:
				goto IL_00BF;
				IL_007A:
				goto IL_011D;
				IL_00BF:
				throw new ArgumentException(RecordTableEnumerator.b("焻䬽㌿㙁摃❅ⱇ⹉汋⽍灏ᅑ㕓㩕㭗ख़㑛㭝՟ᙡ䑣॥੧i५൭ѯ", num));
				IL_00EC:
				if (true)
				{
				}
				IL_011D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				}
				if (false)
				{
				}
				sprᦶ.ᜃ = formulaEngine;
				string text = sprᦶ.ᜄ();
				formulaEngine.ᜀ.ᜀ(text, sprᦶ, this.ᜁ.ᜃ);
				int num3 = CalcSheetList.ᜀ;
				CalcSheetList.ᜀ++;
				this.ᜁ.ᜂ.Add(text.ToLower(), num3);
				return base.Add(sprᦶ);
			}
			}
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000E1C44 File Offset: 0x000E0C44
		public new void Insert(int index, object o)
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new NotImplementedException(RecordTableEnumerator.b("\u0c44⥆㩈⹊㽌㭎", num));
		}

		// Token: 0x06001769 RID: 5993 RVA: 0x000E1C9C File Offset: 0x000E0C9C
		public new void InsertRange(int index, ICollection c)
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
			throw new NotImplementedException(RecordTableEnumerator.b("焷吹伻嬽㈿㙁ᙃ❅♇ⵉ⥋", num));
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000E1CF4 File Offset: 0x000E0CF4
		public int NameToIndex(string sheetName)
		{
			int num;
			for (;;)
			{
				num = -1;
				string text = sheetName.ToLower();
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00A5;
					case 1:
						goto IL_006D;
					case 2:
						num = num2;
						num3 = 1;
						continue;
					case 3:
						if (num2 >= this.Count)
						{
							num3 = 6;
							continue;
						}
						goto IL_0077;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							if (false)
							{
							}
							goto IL_00A5;
						}
						break;
					case 5:
						if (this[num2].ᜄ().ToLower() == text)
						{
							num3 = 2;
							continue;
						}
						num2++;
						num3 = 4;
						continue;
					case 6:
						return num;
					}
					break;
					IL_0077:
					num3 = 5;
					continue;
					IL_00A5:
					num3 = 3;
				}
			}
			IL_006D:
			if (true)
			{
			}
			return num;
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x000E1DD4 File Offset: 0x000E0DD4
		public new void Remove(object o)
		{
			int num = 11;
			for (;;)
			{
				sprᦶ sprᦶ = o as sprᦶ;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00D9;
					case 1:
					{
						spr\u22D9 spr_u22D;
						spr_u22D.ᜆ.Remove(sprᦶ.ᜄ().ToUpper());
						num2 = 0;
						continue;
					}
					case 2:
					{
						if (true)
						{
						}
						if (sprᦶ == null)
						{
							goto IL_003F;
						}
						this.ᜁ.ᜂ.Remove(sprᦶ.ᜄ().ToLower());
						spr\u22D9 spr_u22D = FormulaEngine.ᜀ(sprᦶ);
						num2 = 3;
						continue;
					}
					case 3:
					{
						spr\u22D9 spr_u22D;
						if (spr_u22D.ᜆ.ContainsKey(sprᦶ.ᜄ().ToUpper()))
						{
							num2 = 1;
							continue;
						}
						goto IL_00D9;
					}
					case 4:
						goto IL_0047;
					}
					break;
					IL_003F:
					num2 = 4;
					continue;
					IL_00D9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						goto IL_00EF;
					}
				}
			}
			IL_0047:
			throw new ArgumentException(RecordTableEnumerator.b("\u0c40㙂㙄㍆楈⩊⥌⭎煐㉒畔ᑖ㡘㝚㹜\u0c5eॠ٢d፦䥨Ѫཬծᑰ\u1072Ŵ", num));
			IL_00EF:
			if (false)
			{
			}
			base.Remove(o);
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x000E1EE0 File Offset: 0x000E0EE0
		public new void RemoveAt(int index)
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
			sprᦶ sprᦶ = this[index];
			this.Remove(sprᦶ);
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x000E1F2C File Offset: 0x000E0F2C
		internal sprᦶ[] ᜀ()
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
			return (sprᦶ[])base.ToArray(typeof(sprᦶ));
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x000E1F7C File Offset: 0x000E0F7C
		// Note: this type is marked as 'beforefieldinit'.
		static CalcSheetList()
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
		}

		// Token: 0x04000F9C RID: 3996
		private long \u25D8\u00A1\u009F\u0087;

		// Token: 0x04000F9D RID: 3997
		private static int ᜀ;

		// Token: 0x04000F9E RID: 3998
		private string \u25D9\u0086\u0090\u0089;

		// Token: 0x04000F9F RID: 3999
		private spr\u1AAC ᜁ;
	}
}
