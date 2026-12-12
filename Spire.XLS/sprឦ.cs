using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003E3 RID: 995
[DefaultMember("Item")]
internal class sprឦ : CollectionExtended<INamedRange>, INameRanges
{
	// Token: 0x06003BEC RID: 15340 RVA: 0x00217630 File Offset: 0x00216630
	internal sprឦ(spr\u1DF5 A_0, object A_1)
		: base(A_0, A_1)
	{
		this.ᜁ();
	}

	// Token: 0x06003BED RID: 15341 RVA: 0x00217658 File Offset: 0x00216658
	public new INamedRange ᜁ(int A_0)
	{
		int num = 10;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				num2 = 2;
				continue;
			case 2:
				if (A_0 >= base.List.Count)
				{
					num2 = 3;
					continue;
				}
				goto IL_009B;
			case 3:
				goto IL_0099;
			}
			if (true)
			{
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 1;
		}
		IL_0049:
		throw new ArgumentOutOfRangeException(string.Format(RecordTableEnumerator.b("⤿ⱁ⁃⍅ぇ橉╋㵍灏㵑⅓≕硗㕙㩛繝\u125f\u0361\u0a63ť൧䑩", num), A_0, base.List.Count));
		IL_0099:
		goto IL_0049;
		IL_009B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0099;
		default:
			if (false)
			{
			}
			return base.List[A_0];
		}
	}

	// Token: 0x06003BEE RID: 15342 RVA: 0x00217728 File Offset: 0x00216728
	public INamedRange ᜅ(string A_0)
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
		INamedRange namedRange;
		this.ᜀ.TryGetValue(A_0, out namedRange);
		return namedRange;
	}

	// Token: 0x06003BEF RID: 15343 RVA: 0x00217774 File Offset: 0x00216774
	public INamedRange ᜃ(string A_0)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C4;
				case 1:
					if (true)
					{
					}
					if (num >= base.List.Count)
					{
						num2 = 0;
						continue;
					}
					num2 = 5;
					continue;
				case 2:
					goto IL_007C;
				case 3:
					goto IL_007C;
				case 4:
					goto IL_007A;
				case 5:
					if (base.List[num].Name == A_0)
					{
						num2 = 4;
						continue;
					}
					num++;
					num2 = 3;
					continue;
				}
				break;
				IL_007C:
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
					break;
				}
			}
		}
		IL_007A:
		return base.List[num];
		IL_00C4:
		return null;
	}

	// Token: 0x06003BF0 RID: 15344 RVA: 0x00217848 File Offset: 0x00216848
	public IWorksheet ᜇ()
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
		return null;
	}

	// Token: 0x06003BF1 RID: 15345 RVA: 0x00217884 File Offset: 0x00216884
	int INameRanges.ᜄ()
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
		return this.ᜀ();
	}

	// Token: 0x06003BF2 RID: 15346 RVA: 0x002178C8 File Offset: 0x002168C8
	public int ᜊ()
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
		return base.List.Count;
	}

	// Token: 0x06003BF3 RID: 15347 RVA: 0x00217910 File Offset: 0x00216910
	public new INamedRange ᜁ(string A_0)
	{
		int num = 10;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006A;
			case 1:
				goto IL_003C;
			case 3:
				if (A_0.Length != 0)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00A0;
					}
				}
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("⸿⍁⥃⍅", num));
		IL_006A:
		throw new ArgumentException(RecordTableEnumerator.b("⸿⍁⥃⍅", num));
		IL_00A0:
		if (false)
		{
		}
		XlsName xlsName = new XlsName(base.ReservedHandle, this.ᜁ, A_0, base.List.Count);
		this.ᜁ(xlsName);
		return xlsName;
	}

	// Token: 0x06003BF4 RID: 15348 RVA: 0x002179EC File Offset: 0x002169EC
	protected virtual void ᜅ()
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
		this.ᜀ.Clear();
	}

	// Token: 0x06003BF5 RID: 15349 RVA: 0x00217A34 File Offset: 0x00216A34
	public new INamedRange ᜀ(string A_0, IXLSRange A_1)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.Length == 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00DD;
			case 2:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				goto IL_00DB;
			case 4:
				goto IL_0044;
			case 5:
				goto IL_0068;
			}
			IL_0031:
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 4;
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
				num2 = 2;
				continue;
			}
			goto IL_0031;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("❈⩊⁌⩎", num));
		IL_0068:
		throw new ArgumentException(RecordTableEnumerator.b("❈⩊⁌⩎", num));
		IL_00DB:
		throw new ArgumentNullException(RecordTableEnumerator.b("❈⩊⁌⩎㕐Œ㑔㥖㹘㹚", num));
		IL_00DD:
		XlsName xlsName = new XlsName(base.ReservedHandle, this, A_0, A_1, base.List.Count, true);
		this.ᜁ(xlsName);
		return xlsName;
	}

	// Token: 0x06003BF6 RID: 15350 RVA: 0x00217B44 File Offset: 0x00216B44
	public new INamedRange ᜁ(INamedRange A_0)
	{
		int num = 14;
		for (;;)
		{
			XlsName xlsName = A_0 as XlsName;
			bool isExternName = xlsName.IsExternName;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00D2;
				case 1:
					if (true)
					{
					}
					if (!isExternName)
					{
						num2 = 4;
						continue;
					}
					goto IL_0109;
				case 2:
					if (!xlsName.IsLocal)
					{
						num2 = 3;
						continue;
					}
					goto IL_0109;
				case 3:
					num2 = 7;
					continue;
				case 4:
					num2 = 2;
					continue;
				case 5:
					if (!this.ᜁ.Loading)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D2;
						}
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_0109;
				case 6:
					goto IL_00B0;
				case 7:
					if (this.ᜀ.ContainsKey(A_0.Name))
					{
						num2 = 6;
						continue;
					}
					goto IL_0109;
				}
				break;
				IL_00D2:
				num2 = 1;
			}
		}
		IL_00B0:
		throw new ArgumentException(RecordTableEnumerator.b("\u0a43❅╇⽉汋⅍㙏牑⁓㹕㵗穙ቛ㽝ൟݡ䑣॥੧i५൭ѯ剱ᥳ\u0375୷\u0e79屻ᱽ\ue57fꊁ\uf183\ue885\ue187ﮉ曆\ueb8d뺏", num));
		IL_0109:
		this.ᜀ(A_0);
		this.ᜀ(true);
		return A_0;
	}

	// Token: 0x06003BF7 RID: 15351 RVA: 0x00217C6C File Offset: 0x00216C6C
	public new void ᜂ(string A_0)
	{
		if (true)
		{
		}
		int num = 0;
		for (;;)
		{
			INamedRange namedRange;
			switch (num)
			{
			case 1:
				this.ᜀ(namedRange.Index);
				num = 2;
				continue;
			case 2:
				return;
			}
			if (!this.ᜀ.TryGetValue(A_0, out namedRange))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
		}
	}

	// Token: 0x06003BF8 RID: 15352 RVA: 0x00217CF4 File Offset: 0x00216CF4
	public new void ᜀ(int A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			Dictionary<int, int> dictionary;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					goto IL_0151;
				case 2:
				{
					if (A_0 > this.ᜊ() - 1)
					{
						num2 = 4;
						continue;
					}
					INamedRange namedRange = this.ᜁ(A_0);
					this.ᜀ.Remove(namedRange.Name);
					IList<INamedRange> list = base.List;
					list.RemoveAt(A_0);
					this.ᜀ(true);
					dictionary = new Dictionary<int, int>();
					int num3 = A_0;
					int count = list.Count;
					num2 = 3;
					continue;
				}
				case 3:
					goto IL_0115;
				case 4:
					goto IL_0113;
				case 6:
					goto IL_0115;
				case 7:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 1;
						continue;
					}
					IList<INamedRange> list;
					XlsName xlsName = (XlsName)list[num3];
					dictionary.Add(xlsName.Index, num3);
					xlsName.SetIndex(num3);
					num3++;
					if (true)
					{
					}
					num2 = 6;
					continue;
				}
				}
				IL_0049:
				if (A_0 >= 0)
				{
					num2 = 0;
					continue;
				}
				break;
				IL_0115:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0049;
				default:
					if (false)
					{
					}
					num2 = 7;
					break;
				}
			}
			IL_0113:
			goto IL_0153;
			IL_0151:
			this.ᜁ.UpdateNamedRangeIndexes(dictionary);
			return;
			IL_0153:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽅♇⹉⥋㙍", num), RecordTableEnumerator.b("၅⥇♉㥋⭍灏ㅑ㕓㡕㙗㕙⡛繝ɟݡ䑣\u0a65൧ᥩὫ乭ѯ\u1a71ᕳᡵ塷䩹屻ώ\uee7f\ue681ꒃ\ue185慎\uef89\ued8b揄\uf58f\ue091뒓\ue295\uf097ﮙ\uf29b뺝쎟춡톣좥\udca7蒩", num));
		}
		}
	}

	// Token: 0x06003BF9 RID: 15353 RVA: 0x00217E84 File Offset: 0x00216E84
	public new void ᜁ(int[] A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			Dictionary<int, int> dictionary;
			for (;;)
			{
				List<int> list = new List<int>(A_0);
				list.Sort();
				int count = base.List.Count;
				int num2 = list.Count - 1;
				int num3 = 0;
				for (;;)
				{
					int num5;
					int num6;
					switch (num3)
					{
					case 0:
						goto IL_00AD;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D1;
						default:
							if (false)
							{
							}
							num3 = 7;
							continue;
						}
						break;
					case 2:
						goto IL_00D1;
					case 3:
					{
						if (num2 < 0)
						{
							num3 = 2;
							continue;
						}
						int num4 = list[num2];
						num3 = 4;
						continue;
					}
					case 4:
					{
						int num4;
						if (num4 >= 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_01EA;
					}
					case 5:
						goto IL_0113;
					case 6:
						goto IL_0113;
					case 7:
					{
						int num4;
						if (num4 >= count)
						{
							num3 = 11;
							continue;
						}
						INamedRange namedRange = base.List[num4];
						this.ᜀ.Remove(namedRange.Name);
						base.RemoveAt(num4);
						this.ᜀ(true);
						num2--;
						num3 = 10;
						continue;
					}
					case 8:
						goto IL_0131;
					case 9:
					{
						if (num5 >= num6)
						{
							num3 = 8;
							continue;
						}
						XlsName xlsName = (XlsName)base.List[num5];
						dictionary.Add(xlsName.Index, num5);
						xlsName.SetIndex(num5);
						num5++;
						num3 = 5;
						continue;
					}
					case 10:
						goto IL_00AD;
					case 11:
						goto IL_010E;
					}
					break;
					IL_00AD:
					if (true)
					{
					}
					num3 = 3;
					continue;
					IL_00D1:
					dictionary = new Dictionary<int, int>();
					num5 = list[0];
					num6 = this.ᜊ();
					num3 = 6;
					continue;
					IL_0113:
					num3 = 9;
				}
			}
			IL_010E:
			goto IL_01EA;
			IL_0131:
			this.ᜁ.UpdateNamedRangeIndexes(dictionary);
			return;
			IL_01EA:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ⑉⡋⭍⡏", num));
		}
		}
	}

	// Token: 0x06003BFA RID: 15354 RVA: 0x0021809C File Offset: 0x0021709C
	public bool ᜄ(string A_0)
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
		return this.ᜀ.ContainsKey(A_0);
	}

	// Token: 0x06003BFB RID: 15355 RVA: 0x002180E4 File Offset: 0x002170E4
	public new void ᜁ(int A_0, int A_1, string A_2)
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
		this.ᜀ(A_2, A_0, false, true, A_1);
	}

	// Token: 0x06003BFC RID: 15356 RVA: 0x0021812C File Offset: 0x0021712C
	public new void ᜀ(int A_0, string A_1)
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
		this.ᜀ(A_1, A_0, true, true, 1);
	}

	// Token: 0x06003BFD RID: 15357 RVA: 0x00218174 File Offset: 0x00217174
	public new void ᜀ(int A_0, string A_1, int A_2)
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
		this.ᜀ(A_1, A_0, true, true, A_2);
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x002181BC File Offset: 0x002171BC
	public new void ᜀ(int A_0, int A_1, string A_2)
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
		this.ᜀ(A_2, A_0, false, false, A_1);
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x00218204 File Offset: 0x00217204
	public new void ᜁ(int A_0, string A_1)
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
		this.ᜁ(A_0, A_1, 1);
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x00218248 File Offset: 0x00217248
	public new void ᜁ(int A_0, string A_1, int A_2)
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
		this.ᜀ(A_1, A_0, true, false, A_2);
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x00218290 File Offset: 0x00217290
	internal new INamedRange ᜀ(sprῚ A_0)
	{
		int num = 16;
		while (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				XlsName xlsName = new XlsName(base.ReservedHandle, this, A_0.ᜊ(), base.List.Count);
				this.ᜁ(xlsName);
				xlsName.ᜀ(A_0);
				return xlsName;
			}
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⡅⥇❉⥋", num));
	}

	// Token: 0x06003C02 RID: 15362 RVA: 0x0021831C File Offset: 0x0021731C
	internal new void ᜀ(sprῚ[] A_0)
	{
		int num = 0;
		int num2 = 4;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 0:
				goto IL_003C;
			case 1:
				if (true)
				{
				}
				if (num3 >= num4)
				{
					num2 = 2;
					continue;
				}
				this.ᜀ(A_0[num3]);
				num3++;
				num2 = 3;
				continue;
			case 2:
				return;
			case 3:
				goto IL_0096;
			case 5:
				goto IL_0096;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num3 = 0;
			num4 = A_0.Length;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				if (false)
				{
				}
				num2 = 5;
				continue;
			}
			IL_0096:
			num2 = 1;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("堵夷圹夻䴽", num));
	}

	// Token: 0x06003C03 RID: 15363 RVA: 0x002183F0 File Offset: 0x002173F0
	public new void ᜀ(RecordArrayList A_0)
	{
		int num = 0;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_00EA;
			case 2:
				goto IL_0099;
			case 3:
				if (A_0 != null)
				{
					this.ᜆ();
					int num3 = 0;
					int num4 = this.ᜊ();
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0049;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 4:
				return;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
				goto IL_0099;
			case 7:
			{
				int num3;
				int num4;
				if (num3 >= num4)
				{
					num2 = 4;
					continue;
				}
				XlsName xlsName = (XlsName)base.InnerList[num3];
				xlsName.ᜀ(A_0);
				num3++;
				num2 = 6;
				continue;
			}
			}
			goto IL_0041;
			IL_0049:
			num2 = 0;
			continue;
			IL_0041:
			if (this.ᜊ() == 0)
			{
				goto IL_0049;
			}
			num2 = 3;
			continue;
			IL_0099:
			num2 = 7;
		}
		return;
		IL_00EA:
		throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷夹医䰽\u243fㅁ", num));
	}

	// Token: 0x06003C04 RID: 15364 RVA: 0x00218508 File Offset: 0x00217508
	public new void ᜀ(INamedRange A_0)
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
		this.ᜀ(A_0, true);
	}

	// Token: 0x06003C05 RID: 15365 RVA: 0x0021854C File Offset: 0x0021754C
	public new void ᜀ(INamedRange A_0, bool A_1)
	{
		for (;;)
		{
			((XlsName)A_0).SetIndex(this.ᜊ());
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_1)
					{
						goto IL_0034;
					}
					base.InnerList.Add(A_0);
					num = 1;
					continue;
				case 1:
					goto IL_0078;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						if (false)
						{
						}
						base.Add(A_0);
						num = 3;
						continue;
					}
					break;
				case 3:
					goto IL_008C;
				}
				break;
				IL_0034:
				num = 2;
			}
		}
		IL_0078:
		IL_008C:
		if (true)
		{
		}
		this.ᜀ(true);
	}

	// Token: 0x06003C06 RID: 15366 RVA: 0x002185F8 File Offset: 0x002175F8
	internal void ᜆ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
			{
				SortedList<string, object> sortedList = this.ᜃ();
				int[] array = this.ᜀ(sortedList);
				this.ᜀ(array);
				this.ᜂ();
				this.ᜀ(false);
				num = 2;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0079;
				}
				break;
			}
			IL_001C:
			if (this.ᜂ)
			{
				num = 1;
				continue;
			}
			return;
			goto IL_001C;
		}
		IL_0079:
		if (false)
		{
		}
		if (true)
		{
		}
	}

	// Token: 0x06003C07 RID: 15367 RVA: 0x00218690 File Offset: 0x00217690
	private SortedList<string, object> ᜃ()
	{
		switch (0)
		{
		default:
		{
			SortedList<string, object> sortedList;
			for (;;)
			{
				IWorksheets worksheets = this.ᜁ.Worksheets;
				int count = worksheets.Count;
				sortedList = new SortedList<string, object>(count);
				int num = 0;
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0056;
					case 1:
						if (num >= count)
						{
							num2 = 2;
							continue;
						}
						sortedList.Add(worksheets[num].Name, null);
						num++;
						num2 = 0;
						continue;
					case 2:
						return sortedList;
					case 3:
						IL_0054:
						goto IL_0056;
					}
					break;
					IL_0056:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0054;
					default:
						if (false)
						{
						}
						num2 = 1;
						break;
					}
				}
			}
			return sortedList;
		}
		}
	}

	// Token: 0x06003C08 RID: 15368 RVA: 0x0021875C File Offset: 0x0021775C
	private new int[] ᜀ(SortedList<string, object> A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				bool[] array;
				int num3;
				int index;
				int num4;
				int[] array2;
				List<INamedRange> list;
				string text;
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_0162;
				case 1:
					goto IL_0162;
				case 2:
					if (!array[num3])
					{
						num2 = 8;
						continue;
					}
					goto IL_00C3;
				case 3:
					goto IL_020F;
				case 4:
				{
					XlsName xlsName;
					index = xlsName.Index;
					num2 = 6;
					continue;
				}
				case 5:
				{
					XlsName xlsName;
					base.InnerList[num4] = xlsName;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0142;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				case 6:
					if (!array[index])
					{
						num2 = 13;
						continue;
					}
					goto IL_0082;
				case 7:
					return array2;
				case 8:
				{
					XlsName xlsName2 = (XlsName)list[num3];
					XlsWorksheet worksheet = xlsName2.Worksheet;
					SortedList<string, XlsName> sortedList = this.ᜀ(xlsName2, text);
					int count = sortedList.Count;
					IList<XlsName> values = sortedList.Values;
					num5 = 0;
					num2 = 3;
					continue;
				}
				case 9:
					if (num3 >= num6)
					{
						num2 = 7;
						continue;
					}
					num2 = 2;
					continue;
				case 10:
					goto IL_0082;
				case 11:
					if (num4 < base.InnerList.Count)
					{
						num2 = 5;
						continue;
					}
					goto IL_0096;
				case 12:
					goto IL_007D;
				case 13:
					goto IL_0142;
				case 14:
					goto IL_00C3;
				case 15:
				{
					if (true)
					{
					}
					int count;
					if (num5 >= count)
					{
						num2 = 14;
						continue;
					}
					IList<XlsName> values;
					XlsName xlsName = values[num5];
					num2 = 11;
					continue;
				}
				case 17:
					goto IL_020F;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				num6 = this.ᜊ();
				list = new List<INamedRange>(base.InnerList);
				array2 = new int[num6];
				num4 = 0;
				array = new bool[num6];
				int count2 = A_0.Count;
				string text2 = A_0.Keys[count2 - 1];
				text = text2 + RecordTableEnumerator.b("昸\u0a3a", num);
				num3 = 0;
				num2 = 0;
				continue;
				IL_0082:
				num5++;
				num2 = 17;
				continue;
				IL_00C3:
				num3++;
				num2 = 1;
				continue;
				IL_0142:
				array2[index] = num4;
				array[index] = true;
				num4++;
				num2 = 10;
				continue;
				IL_0162:
				num2 = 9;
				continue;
				IL_020F:
				num2 = 15;
			}
			IL_007D:
			throw new ArgumentNullException(RecordTableEnumerator.b("唸刺丼䬾", num));
			IL_0096:
			throw new ApplicationException();
		}
		}
	}

	// Token: 0x06003C09 RID: 15369 RVA: 0x00218A24 File Offset: 0x00217A24
	private new SortedList<string, XlsName> ᜀ(XlsName A_0, string A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			SortedList<string, XlsName> sortedList;
			for (;;)
			{
				IWorksheet worksheet;
				string name;
				int num3;
				int count;
				IWorksheets worksheets;
				int num4;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0094;
				case 1:
				{
					IWorksheet worksheet2;
					if (worksheet != worksheet2)
					{
						num2 = 9;
						continue;
					}
					goto IL_0094;
				}
				case 2:
					goto IL_006F;
				case 3:
					this.ᜀ(sortedList, this.ᜁ.Names, name, A_1);
					A_1 = worksheet.Name;
					num2 = 4;
					continue;
				case 4:
					goto IL_0136;
				case 5:
					goto IL_0074;
				case 6:
				{
					if (num3 >= count)
					{
						num2 = 7;
						continue;
					}
					IWorksheet worksheet2 = worksheets[num3];
					num2 = 1;
					continue;
				}
				case 7:
					num2 = 10;
					continue;
				case 9:
				{
					IWorksheet worksheet2;
					this.ᜀ(sortedList, (worksheet2 as XlsWorksheet).Names, name, worksheet2.Name);
					num2 = 0;
					continue;
				}
				case 10:
					if (num4 != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_01CD;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009A;
					default:
						if (false)
						{
						}
						goto IL_0074;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				sortedList = new SortedList<string, XlsName>();
				name = A_0.Name;
				worksheets = this.ᜁ.Worksheets;
				num4 = (int)A_0.Record.ᜃ();
				worksheet = A_0.Worksheet;
				num3 = 0;
				count = worksheets.Count;
				num2 = 5;
				continue;
				IL_0074:
				num2 = 6;
				continue;
				IL_009A:
				num2 = 11;
				continue;
				IL_0094:
				num3++;
				goto IL_009A;
			}
			IL_006F:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⱁ╃⭅ⵇ", num));
			IL_0136:
			IL_01CD:
			sortedList.Add(A_1, A_0);
			return sortedList;
		}
		}
	}

	// Token: 0x06003C0A RID: 15370 RVA: 0x00218C08 File Offset: 0x00217C08
	private new void ᜀ(SortedList<string, XlsName> A_0, INameRanges A_1, string A_2, string A_3)
	{
		int num = 13;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00FD;
			case 1:
				goto IL_0116;
			case 2:
				goto IL_0157;
			case 3:
				if (A_2 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 10;
				continue;
			case 4:
			{
				XlsName xlsName;
				A_0.Add(A_3, xlsName);
				num2 = 1;
				continue;
			}
			case 5:
			{
				XlsName xlsName;
				if (xlsName != null)
				{
					num2 = 4;
					continue;
				}
				return;
			}
			case 7:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CB;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 8:
				goto IL_009B;
			case 9:
				goto IL_0058;
			case 10:
			{
				if (A_2.Length == 0)
				{
					num2 = 0;
					continue;
				}
				XlsName xlsName = (XlsName)A_1[A_2];
				num2 = 5;
				continue;
			}
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 9;
			}
			else
			{
				num2 = 7;
			}
		}
		IL_0058:
		goto IL_00CB;
		IL_009B:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ㡊", num));
		IL_00CB:
		throw new ArgumentNullException(RecordTableEnumerator.b("⽂ⱄ㑆㵈", num));
		IL_00FD:
		throw new ArgumentException(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ歊⹌⹎㽐㵒㩔⍖祘㥚㡜罞Ѡ\u0e62ᕤ፦\u1068", num));
		IL_0116:
		return;
		IL_0157:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⵂ⑄⩆ⱈ", num));
	}

	// Token: 0x06003C0B RID: 15371 RVA: 0x00218D88 File Offset: 0x00217D88
	private new void ᜀ(int[] A_0)
	{
		int num = 10;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0040;
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃ࡅⵇ㵉Ջ⁍㑏㝑ⱓ", num));
		IL_0040:
		if (false)
		{
		}
		this.ᜁ.UpdateNamedRangeIndexes(A_0);
	}

	// Token: 0x06003C0C RID: 15372 RVA: 0x00218DF4 File Offset: 0x00217DF4
	private new void ᜂ()
	{
		for (;;)
		{
			IL_0034:
			int num = 0;
			int num2 = this.ᜊ();
			int num3 = 0;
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
					switch (num3)
					{
					case 0:
						goto IL_0047;
					case 1:
						return;
					case 2:
					{
						if (num >= num2)
						{
							if (true)
							{
							}
							num3 = 1;
							continue;
						}
						XlsName xlsName = (XlsName)base.InnerList[num];
						xlsName.SetIndex(num, false);
						num++;
						num3 = 3;
						continue;
					}
					case 3:
						goto IL_0047;
					}
					goto IL_0034;
				}
				IL_0047:
				num3 = 2;
			}
		}
	}

	// Token: 0x06003C0D RID: 15373 RVA: 0x00218E9C File Offset: 0x00217E9C
	public void ᜈ()
	{
		for (;;)
		{
			IL_003C:
			int num = 0;
			int num2 = this.ᜊ();
			int num3 = 3;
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
					if (true)
					{
					}
					switch (num3)
					{
					case 0:
						return;
					case 1:
						goto IL_004F;
					case 2:
					{
						if (num >= num2)
						{
							num3 = 0;
							continue;
						}
						spr\u1D46 spr_u1D = (spr\u1D46)this.ᜁ(num);
						spr_u1D.ᜀ();
						num++;
						num3 = 1;
						continue;
					}
					case 3:
						goto IL_004F;
					}
					goto IL_003C;
				}
				IL_004F:
				num3 = 2;
			}
		}
	}

	// Token: 0x06003C0E RID: 15374 RVA: 0x00218F3C File Offset: 0x00217F3C
	public new int ᜀ(string A_0)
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
		sprῚ sprῚ = (sprῚ)spr\u175E.ᜀ(TBIFFRecord.Name);
		sprῚ.ᜅ(true);
		sprῚ.ᜆ(true);
		sprῚ.ᜄ(true);
		sprῚ.ᜆ(A_0);
		INamedRange namedRange = this.ᜀ(sprῚ);
		return namedRange.Index;
	}

	// Token: 0x06003C0F RID: 15375 RVA: 0x00218FB0 File Offset: 0x00217FB0
	internal new sprῚ ᜂ(int A_0)
	{
		int num = 4;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0 >= this.ᜊ())
				{
					num2 = 3;
					continue;
				}
				goto IL_0094;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_0092;
			}
			if (A_0 < 0)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0094;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = 2;
				break;
			}
		}
		IL_005B:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("匹刻娽┿㩁", num));
		IL_0092:
		goto IL_005B;
		IL_0094:
		XlsName xlsName = (XlsName)this.ᜁ(A_0);
		return xlsName.Record;
	}

	// Token: 0x06003C10 RID: 15376 RVA: 0x00219064 File Offset: 0x00218064
	public new INamedRange ᜀ(INamedRange A_0, IWorksheet A_1, Dictionary<int, int> A_2, IDictionary A_3)
	{
		int num = 6;
		INamedRange namedRange;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						string name = A_0.Name;
						namedRange = null;
						this.ᜁ.AddSheetReference(A_1);
						XlsName xlsName = (XlsName)A_0;
						sprῚ sprῚ = xlsName.Record.Clone() as sprῚ;
						XlsWorkbook xlsWorkbook = xlsName.Workbook;
						sprᤗ.ᜀ(sprῚ, xlsWorkbook, A_3, A_2, this.ᜁ);
						num2 = 2;
						continue;
					}
					case 2:
					{
						string name;
						if (this.ᜄ(name))
						{
							num2 = 5;
							continue;
						}
						sprῚ sprῚ;
						namedRange = this.ᜀ(sprῚ);
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_00BF;
					case 4:
						goto IL_0100;
					case 5:
					{
						sprῚ sprῚ;
						sprῚ.ᜀ((ushort)(A_1.Index + 1));
						sprᤗ sprᤗ = (sprᤗ)((XlsWorksheet)A_1).Names;
						namedRange = sprᤗ.ᜀ(sprῚ, false);
						num2 = 3;
						continue;
					}
					case 6:
						goto IL_0120;
					case 7:
						goto IL_0060;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 7;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_0060:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0080;
				}
				break;
			}
			}
		}
		IL_0080:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("刻弽ⴿ❁၃⥅\u0b47╉㱋㝍", num));
		IL_00BF:
		IL_0100:
		return namedRange;
		IL_0120:
		throw new ArgumentNullException(RecordTableEnumerator.b("堻嬽㌿㙁ᝃ⹅ⵇ⽉㡋", num));
	}

	// Token: 0x06003C11 RID: 15377 RVA: 0x00219204 File Offset: 0x00218204
	private new void ᜀ(sprῚ A_0, int A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				int num3;
				int num4;
				Ptg[] array;
				switch (num2)
				{
				case 0:
				{
					if (num3 >= num4)
					{
						num2 = 1;
						continue;
					}
					Ptg ptg = array[num3];
					sprẄ sprẄ = ptg as sprẄ;
					num2 = 4;
					continue;
				}
				case 1:
					return;
				case 3:
					goto IL_00AA;
				case 4:
				{
					sprẄ sprẄ;
					if (sprẄ != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_005B;
				}
				case 5:
					goto IL_00AA;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						goto IL_005B;
					}
					break;
				case 7:
					goto IL_0059;
				case 8:
				{
					if (true)
					{
					}
					sprẄ sprẄ;
					sprẄ.ᜂ((ushort)A_1);
					num2 = 6;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				array = A_0.ᜈ();
				num3 = 0;
				num4 = array.Length;
				num2 = 5;
				continue;
				IL_005B:
				num3++;
				num2 = 3;
				continue;
				IL_00AA:
				num2 = 0;
			}
			IL_0059:
			throw new ArgumentNullException(RecordTableEnumerator.b("堵夷圹夻", num));
		}
		}
	}

	// Token: 0x06003C12 RID: 15378 RVA: 0x00219334 File Offset: 0x00218334
	public virtual object ᜀ(object A_0)
	{
		int num = 18;
		for (;;)
		{
			if (true)
			{
			}
			if (A_0 != null)
			{
				goto IL_0050;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0034;
			}
		}
		IL_0034:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("㡇⭉㹋⭍㹏♑", num));
		IL_0050:
		sprឦ sprឦ = (sprឦ)base.Clone(A_0);
		sprឦ.ᜂ = this.ᜂ;
		return sprឦ;
	}

	// Token: 0x06003C13 RID: 15379 RVA: 0x002193AC File Offset: 0x002183AC
	protected virtual void ᜀ(int A_0, INamedRange A_1)
	{
		for (;;)
		{
			XlsName xlsName = (XlsName)A_1;
			base.OnInsertComplete(A_0, A_1);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!xlsName.IsExternName)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (!xlsName.IsBuiltIn)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					goto IL_00D5;
				case 3:
					if (true)
					{
					}
					this.ᜀ[xlsName.Name] = xlsName;
					num = 5;
					continue;
				case 4:
					num = 0;
					continue;
				case 5:
					return;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D5;
					default:
						if (false)
						{
						}
						if (!xlsName.IsLocal)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
				break;
				IL_00D5:
				num = 6;
			}
		}
	}

	// Token: 0x06003C14 RID: 15380 RVA: 0x00219490 File Offset: 0x00218490
	public new void ᜀ(ExcelVersion A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = this.ᜊ();
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					goto IL_002B;
				case 2:
					if (num >= num2)
					{
						num3 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (false)
						{
						}
						XlsName xlsName = (XlsName)this.ᜁ(num);
						xlsName.ConvertFullRowColumnName(A_0);
						num++;
						num3 = 1;
						continue;
					}
					}
					break;
				case 3:
					goto IL_002B;
				}
				break;
				IL_002B:
				num3 = 2;
			}
		}
	}

	// Token: 0x06003C15 RID: 15381 RVA: 0x00219530 File Offset: 0x00218530
	public bool ᜉ()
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
		return this.ᜂ;
	}

	// Token: 0x06003C16 RID: 15382 RVA: 0x00219574 File Offset: 0x00218574
	public new void ᜀ(bool A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					this.ᜂ = A_0;
					num = 1;
					continue;
				case 1:
					goto IL_004A;
				}
				if (this.ᜁ.Loading)
				{
					break;
				}
				num = 0;
			}
			IL_004C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_0062;
			}
			IL_004A:
			goto IL_004C;
		}
		IL_0062:
		if (false)
		{
		}
	}

	// Token: 0x06003C17 RID: 15383 RVA: 0x002195F4 File Offset: 0x002185F4
	private new void ᜁ()
	{
		int num = 11;
		for (;;)
		{
			this.ᜁ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜁ != null)
			{
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_004C;
			}
		}
		IL_004C:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("ᅀ≂㝄≆❈㽊浌⁎㍐㥒ご㑖ⵘ筚㹜㹞འ\u0d62\u0a64፦䥨४\u086c佮ᝰᱲt\u1976ᵸ啺", num));
	}

	// Token: 0x06003C18 RID: 15384 RVA: 0x00219674 File Offset: 0x00218674
	private new void ᜀ(string A_0, int A_1, bool A_2, bool A_3, int A_4)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				int num3;
				Ptg[] array;
				int num5;
				XlsName xlsName;
				int num7;
				spr\u2590 spr_u;
				Ptg ptg;
				int num8;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_037B;
					default:
						if (false)
						{
						}
						goto IL_0339;
					}
					break;
				case 1:
					goto IL_02D0;
				case 2:
				{
					sprẄ sprẄ;
					if (!this.ᜁ.IsExternalReference((int)sprẄ.ᜁ()))
					{
						num2 = 1;
						continue;
					}
					goto IL_01C6;
				}
				case 3:
					goto IL_03FC;
				case 4:
				{
					num3 = 0;
					int num4 = array.Length;
					num2 = 0;
					continue;
				}
				case 5:
					if (array != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_022F;
				case 7:
				{
					int num6;
					if (num5 >= num6)
					{
						num2 = 23;
						continue;
					}
					List<INamedRange> innerList;
					xlsName = (XlsName)innerList[num5];
					sprῚ sprῚ = xlsName.Record;
					array = sprῚ.ᜈ();
					num2 = 5;
					continue;
				}
				case 8:
					num7 = this.ᜁ.MaxRowCount;
					goto IL_0284;
				case 9:
					goto IL_0380;
				case 10:
					ptg = spr_u.ᜀ();
					num2 = 27;
					continue;
				case 11:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 28;
						continue;
					}
					spr_u = array[num3] as spr\u2590;
					num2 = 24;
					continue;
				}
				case 12:
					num7 = this.ᜁ.MaxColumnCount;
					goto IL_0284;
				case 13:
					num2 = 12;
					continue;
				case 14:
				{
					sprẄ sprẄ = spr_u as sprẄ;
					num2 = 26;
					continue;
				}
				case 15:
					if (ptg == null)
					{
						num2 = 10;
						continue;
					}
					goto IL_026C;
				case 16:
					goto IL_00FF;
				case 17:
					num2 = 2;
					continue;
				case 18:
					if (A_1 > num8)
					{
						num2 = 32;
						continue;
					}
					num2 = 21;
					continue;
				case 19:
					goto IL_0339;
				case 20:
					if (true)
					{
					}
					num2 = 18;
					continue;
				case 21:
					if (A_0 == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 34;
					continue;
				case 22:
					goto IL_022F;
				case 23:
					return;
				case 24:
					if (spr_u != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_01C6;
				case 25:
					if (A_1 >= 1)
					{
						num2 = 20;
						continue;
					}
					goto IL_0258;
				case 26:
				{
					sprẄ sprẄ;
					if (sprẄ != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_02D0;
				}
				case 27:
					goto IL_037B;
				case 28:
				{
					sprῚ sprῚ;
					sprῚ.ᜀ(array);
					num2 = 22;
					continue;
				}
				case 29:
					goto IL_0380;
				case 30:
					goto IL_01C6;
				case 31:
				{
					if (A_4 == 0)
					{
						num2 = 33;
						continue;
					}
					this.ᜀ(true);
					A_1--;
					num5 = 0;
					int count;
					int num6 = count;
					num2 = 9;
					continue;
				}
				case 32:
					goto IL_0214;
				case 33:
					return;
				case 34:
				{
					if (A_0.Length == 0)
					{
						num2 = 3;
						continue;
					}
					List<INamedRange> innerList = base.InnerList;
					int count = innerList.Count;
					num2 = 31;
					continue;
				}
				}
				if (!A_3)
				{
					num2 = 13;
					continue;
				}
				num2 = 8;
				continue;
				IL_01C6:
				num3++;
				num2 = 19;
				continue;
				IL_022F:
				num5++;
				num2 = 29;
				continue;
				IL_026C:
				array[num3] = ptg;
				num2 = 30;
				continue;
				IL_037B:
				goto IL_026C;
				IL_0284:
				num8 = num7;
				num2 = 25;
				continue;
				IL_02D0:
				ptg = this.ᜀ(spr_u, A_0, A_1, A_2, A_3, A_4, xlsName.Worksheet);
				num2 = 15;
				continue;
				IL_0339:
				num2 = 11;
				continue;
				IL_0380:
				num2 = 7;
			}
			IL_00FF:
			throw new ArgumentNullException(RecordTableEnumerator.b("䬷丹主洽⠿❁⅃㉅ه⭉⅋⭍", num));
			IL_0214:
			IL_0258:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷吹堻嬽㠿", num));
			IL_03FC:
			throw new ArgumentException(RecordTableEnumerator.b("䬷丹主洽⠿❁⅃㉅ه⭉⅋⭍", num));
		}
		}
	}

	// Token: 0x06003C19 RID: 15385 RVA: 0x00219AB0 File Offset: 0x00218AB0
	private new Ptg ᜀ(spr\u2590 A_0, string A_1, int A_2, bool A_3, bool A_4, int A_5, IWorksheet A_6)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					Ptg ptg;
					return ptg;
				}
				default:
				{
					if (false)
					{
					}
					Ptg ptg;
					IXLSRange ixlsrange;
					spr\u25A6.ᜀ ᜀ;
					spr\u25A6.ᜀ ᜀ2;
					Ptg ptg2;
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						if (ixlsrange.Worksheet.Name == A_1)
						{
							num2 = 9;
							continue;
						}
						return ptg;
					case 2:
						if (ᜀ == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 14;
						continue;
					case 3:
						if (!A_4)
						{
							num2 = 6;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
					{
						spr\u25A6.ᜀ ᜀ3;
						ᜀ2 = spr\u1FBC.ᜁ(ᜀ3, A_2, A_3, A_5, this.ᜁ);
						goto IL_013E;
					}
					case 5:
						goto IL_008D;
					case 6:
						num2 = 12;
						continue;
					case 7:
						return ptg;
					case 8:
						num2 = 10;
						continue;
					case 9:
					{
						Rectangle rectangle = A_0.ᜀ();
						spr\u25A6.ᜀ ᜀ3 = new spr\u25A6.ᜀ(rectangle.Top, rectangle.Bottom, rectangle.Left, rectangle.Right);
						ptg = null;
						num2 = 3;
						continue;
					}
					case 10:
						ptg2 = null;
						goto IL_015F;
					case 12:
					{
						spr\u25A6.ᜀ ᜀ3;
						ᜀ2 = spr\u1FBC.ᜀ(ᜀ3, A_2, A_3, A_5, this.ᜁ);
						goto IL_013E;
					}
					case 13:
						if (ixlsrange != null)
						{
							num2 = 0;
							continue;
						}
						return ptg;
					case 14:
						if (true)
						{
						}
						ptg2 = (ptg = A_0.ᜀ(ᜀ.ᜁ()));
						goto IL_015F;
					}
					if (A_0 == null)
					{
						num2 = 5;
						break;
					}
					ᜀ = null;
					ptg = (Ptg)A_0;
					ixlsrange = A_0.ᜀ(this.ᜁ, A_6);
					num2 = 13;
					break;
					IL_013E:
					ᜀ = ᜀ2;
					num2 = 2;
					break;
					IL_015F:
					ptg = ptg2;
					num2 = 7;
					break;
				}
				}
			}
			IL_008D:
			throw new ArgumentNullException(RecordTableEnumerator.b("㉅❇ⅉ⥋⁍", num));
		}
		}
	}

	// Token: 0x06003C1A RID: 15386 RVA: 0x00219CCC File Offset: 0x00218CCC
	internal new void ᜀ(bool[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				List<INamedRange> innerList = base.InnerList;
				int num = 0;
				int num2 = this.ᜊ();
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_004A;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004A;
						default:
							if (false)
							{
							}
							goto IL_004C;
						}
						break;
					case 2:
						return;
					case 3:
					{
						if (num >= num2)
						{
							num3 = 2;
							continue;
						}
						XlsName xlsName = (XlsName)innerList[num];
						sprῚ sprῚ = xlsName.Record;
						Ptg[] array = sprῚ.ᜈ();
						FormulaUtil.ᜀ(array, A_0);
						num++;
						num3 = 1;
						continue;
					}
					}
					break;
					IL_004C:
					if (true)
					{
					}
					num3 = 3;
					continue;
					IL_004A:
					goto IL_004C;
				}
			}
			return;
		}
	}

	// Token: 0x06003C1B RID: 15387 RVA: 0x00219D9C File Offset: 0x00218D9C
	internal new void ᜂ(int[] A_0)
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
			switch (0)
			{
			default:
				for (;;)
				{
					List<INamedRange> innerList = base.InnerList;
					int num = 0;
					int num2 = this.ᜊ();
					int num3 = 6;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00E1;
						case 1:
						{
							sprῚ sprῚ;
							Ptg[] array;
							sprῚ.ᜀ(array);
							num3 = 4;
							continue;
						}
						case 2:
						{
							if (num >= num2)
							{
								num3 = 3;
								continue;
							}
							XlsName xlsName = (XlsName)innerList[num];
							sprῚ sprῚ = xlsName.Record;
							Ptg[] array = sprῚ.ᜈ();
							num3 = 5;
							continue;
						}
						case 3:
							return;
						case 4:
							goto IL_0074;
						case 5:
						{
							Ptg[] array;
							if (FormulaUtil.ᜀ(array, A_0))
							{
								num3 = 1;
								continue;
							}
							goto IL_0074;
						}
						case 6:
							goto IL_00E1;
						}
						break;
						IL_0074:
						if (true)
						{
						}
						num++;
						num3 = 0;
						continue;
						IL_00E1:
						num3 = 2;
					}
				}
				break;
			}
			break;
		}
	}

	// Token: 0x06003C1C RID: 15388 RVA: 0x00219EA8 File Offset: 0x00218EA8
	private new int ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return num;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		num = 0;
		IEnumerator<INamedRange> enumerator = base.List.GetEnumerator();
		try
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 2:
				{
					INamedRange namedRange;
					if (namedRange.RefersToRange != null)
					{
						num2 = 6;
						continue;
					}
					break;
				}
				case 3:
					num2 = 5;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num2 = 3;
						continue;
					}
					INamedRange namedRange = enumerator.Current;
					num2 = 2;
					continue;
				}
				case 5:
					goto IL_00BD;
				case 6:
					num++;
					num2 = 1;
					continue;
				}
				IL_008D:
				num2 = 4;
				continue;
				goto IL_008D;
			}
			IL_00BD:;
		}
		finally
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00F6;
				case 2:
					enumerator.Dispose();
					num2 = 0;
					continue;
				}
				if (enumerator == null)
				{
					break;
				}
				num2 = 2;
			}
			IL_00F6:;
		}
		return num;
	}

	// Token: 0x04001A0B RID: 6667
	private new Dictionary<string, INamedRange> ᜀ = new Dictionary<string, INamedRange>();

	// Token: 0x04001A0C RID: 6668
	private new XlsWorkbook ᜁ;

	// Token: 0x04001A0D RID: 6669
	private new bool ᜂ;
}
