using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

// Token: 0x02000313 RID: 787
internal class sprᱧ : IDisposable, IRecordStorage, spr\u2502
{
	// Token: 0x0600304B RID: 12363 RVA: 0x001B7944 File Offset: 0x001B6944
	public sprᱧ(int A_0, int A_1, int A_2)
	{
		int num = 19;
		this.ᜅ = -1;
		this.ᜆ = -1;
		this.ᜊ = -1;
		this.ᜋ = -1;
		this.ᜏ = new string[]
		{
			RecordTableEnumerator.b("ⵈ", num),
			RecordTableEnumerator.b("ⵈ⽊", num),
			RecordTableEnumerator.b("⑈", num),
			RecordTableEnumerator.b("⑈♊", num),
			RecordTableEnumerator.b("え㉊", num),
			RecordTableEnumerator.b("え㉊㑌㙎", num)
		};
		this.\u1712 = spr\u20BA.OptionFlags.ShowOutlineGroups;
		base..ctor();
		this.ᜑ = (ushort)A_1;
		this.ᜀ((ushort)A_2);
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x001B7A0C File Offset: 0x001B6A0C
	public void ᜋ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0061;
			case 2:
				if (this.ᜈ != null)
				{
					num = 4;
					continue;
				}
				goto IL_0061;
			case 3:
				num = 2;
				continue;
			case 4:
				this.ᜈ.Dispose();
				this.ᜈ = null;
				this.ᜅ = -1;
				this.ᜆ = -1;
				this.ᜇ = -1;
				num = 0;
				continue;
			case 5:
				return;
			}
			if (this.ᜄ())
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = 3;
				continue;
			}
			IL_0061:
			this.ᜀ(true);
			GC.SuppressFinalize(this);
			num = 5;
		}
	}

	// Token: 0x0600304D RID: 12365 RVA: 0x001B7AF0 File Offset: 0x001B6AF0
	protected virtual void ᜡ()
	{
		try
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
			this.ᜋ();
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x0600304E RID: 12366 RVA: 0x001B7B4C File Offset: 0x001B6B4C
	public int \u171C()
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
		return this.ᜅ;
	}

	// Token: 0x0600304F RID: 12367 RVA: 0x001B7B90 File Offset: 0x001B6B90
	public void \u1715(int A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06003050 RID: 12368 RVA: 0x001B7BD4 File Offset: 0x001B6BD4
	public int \u171E()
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

	// Token: 0x06003051 RID: 12369 RVA: 0x001B7C18 File Offset: 0x001B6C18
	public void ᜎ(int A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06003052 RID: 12370 RVA: 0x001B7C5C File Offset: 0x001B6C5C
	public int ᜈ()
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

	// Token: 0x06003053 RID: 12371 RVA: 0x001B7CA0 File Offset: 0x001B6CA0
	public int ᜠ()
	{
		while (this.ᜈ == null)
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
				return 0;
			}
		}
		return this.ᜈ.Capacity;
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x001B7CF4 File Offset: 0x001B6CF4
	public bool ᜤ()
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
		return (this.ᜉ & sprᱧ.StorageOptions.HasRKBlank) != sprᱧ.StorageOptions.None;
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x001B7D40 File Offset: 0x001B6D40
	public void ᜆ(bool A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			if (!A_0)
			{
				goto IL_0042;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0023;
			}
		}
		IL_0023:
		if (false)
		{
		}
		this.ᜉ |= sprᱧ.StorageOptions.HasRKBlank;
		return;
		IL_0042:
		this.ᜉ &= ~sprᱧ.StorageOptions.HasRKBlank;
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x001B7DA0 File Offset: 0x001B6DA0
	public bool ᜏ()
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
		return (this.ᜉ & sprᱧ.StorageOptions.HasMultiRKBlank) != sprᱧ.StorageOptions.None;
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x001B7DEC File Offset: 0x001B6DEC
	public void ᜈ(bool A_0)
	{
		while (A_0)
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
				this.ᜉ |= sprᱧ.StorageOptions.HasMultiRKBlank;
				return;
			}
		}
		this.ᜉ &= ~sprᱧ.StorageOptions.HasMultiRKBlank;
	}

	// Token: 0x06003058 RID: 12376 RVA: 0x001B7E4C File Offset: 0x001B6E4C
	private bool ᜄ()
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
		return (this.ᜉ & sprᱧ.StorageOptions.Disposed) != sprᱧ.StorageOptions.None;
	}

	// Token: 0x06003059 RID: 12377 RVA: 0x001B7E98 File Offset: 0x001B6E98
	private void ᜀ(bool A_0)
	{
		while (A_0)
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
				this.ᜉ |= sprᱧ.StorageOptions.Disposed;
				return;
			}
		}
		this.ᜉ &= ~sprᱧ.StorageOptions.Disposed;
	}

	// Token: 0x0600305A RID: 12378 RVA: 0x001B7EF8 File Offset: 0x001B6EF8
	public DataProvider \u171D()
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
		return this.ᜈ;
	}

	// Token: 0x0600305B RID: 12379 RVA: 0x001B7F3C File Offset: 0x001B6F3C
	public int \u1712()
	{
		while (this.ᜌ != ExcelVersion.Version97to2003)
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
				return 8;
			}
		}
		return 4;
	}

	// Token: 0x0600305C RID: 12380 RVA: 0x001B7F84 File Offset: 0x001B6F84
	public ExcelVersion ᜆ()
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
		return this.ᜌ;
	}

	// Token: 0x0600305D RID: 12381 RVA: 0x001B7FC8 File Offset: 0x001B6FC8
	internal bool ᜌ()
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
		return this.ᜐ;
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x001B800C File Offset: 0x001B700C
	internal void ᜃ(bool A_0)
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
		this.ᜐ = A_0;
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x001B8050 File Offset: 0x001B7050
	public IEnumerator ᜀ(RecordExtractor A_0)
	{
		int num = 16;
		while (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏ᝑⱓ≕⩗㭙㽛⩝ཟၡ", num));
			}
		}
		return new RowStorageEnumerator(this, A_0);
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x001B80B4 File Offset: 0x001B70B4
	public void ᜁ(int A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				bool flag;
				num = this.ᜀ(A_1, out flag);
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.MulBlank)
						{
							num2 = 4;
							continue;
						}
						goto IL_00E5;
					}
					case 1:
						goto IL_004E;
					case 2:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.MulRK)
						{
							num2 = 5;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 3:
					{
						if (!flag)
						{
							num2 = 1;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num2 = 2;
						continue;
					}
					case 4:
						goto IL_0074;
					case 5:
						goto IL_00DB;
					}
					break;
				}
			}
			IL_004E:
			spr\u23A5 spr_u23A = UtilityMethods.ᜀ(A_0, A_1, TBIFFRecord.Blank);
			spr_u23A.ᜀ((ushort)A_2);
			this.ᜁ(A_1, spr_u23A, A_3);
			return;
			IL_0074:
			this.ᜀ(num, (ushort)A_2, A_1, 2);
			return;
			IL_0076:
			this.ᜀ(num, (ushort)A_2, A_1, 6);
			return;
			IL_00DB:
			if (true)
			{
			}
			goto IL_0076;
			IL_00E5:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0076;
			default:
				if (false)
				{
				}
				this.ᜀ(num, (ushort)A_2);
				return;
			}
			break;
		}
		}
	}

	// Token: 0x06003061 RID: 12385 RVA: 0x001B81CC File Offset: 0x001B71CC
	[CLSCompliant(false)]
	public BiffRecordRaw ᜈ(int A_0)
	{
		int num = 18;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_0092;
				case 2:
					num2 = 3;
					continue;
				case 3:
					if (A_0 >= this.ᜇ)
					{
						num2 = 1;
						continue;
					}
					goto IL_0094;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0009;
				default:
					if (false)
					{
					}
					if (A_0 < 0)
					{
						goto IL_0065;
					}
					num2 = 2;
					break;
				}
			}
		}
		IL_0065:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇՉ⩋⡍⍏㝑⁓", num));
		IL_0092:
		goto IL_0065;
		IL_0094:
		return spr\u175E.ᜀ(this.ᜈ, A_0, this.ᜆ());
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x001B8280 File Offset: 0x001B7280
	[CLSCompliant(false)]
	public spr\u23A5 ᜆ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			BiffRecordRaw biffRecordRaw;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 10;
					continue;
				case 1:
					if (this.ᜅ >= 0)
					{
						num = 7;
						continue;
					}
					goto IL_0066;
				case 2:
					goto IL_00FA;
				case 3:
				{
					bool flag;
					if (flag)
					{
						num = 11;
						continue;
					}
					goto IL_0191;
				}
				case 4:
					goto IL_0086;
				case 5:
					goto IL_0088;
				case 7:
					num = 8;
					continue;
				case 8:
					if (A_0 >= this.ᜅ)
					{
						num = 0;
						continue;
					}
					goto IL_0066;
				case 9:
					this.ᜀ(false, A_1);
					num = 5;
					continue;
				case 10:
				{
					if (A_0 > this.ᜆ)
					{
						num = 4;
						continue;
					}
					bool flag;
					int num2 = this.ᜀ(A_0, out flag);
					biffRecordRaw = null;
					num = 3;
					continue;
				}
				case 11:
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
						int num2;
						int num3 = (int)this.ᜈ.ReadInt16(num2);
						int num4 = (int)this.ᜈ.ReadInt16(num2 + 2);
						biffRecordRaw = spr\u175E.ᜀ(num3);
						biffRecordRaw.Length = num4;
						biffRecordRaw.ParseStructure(this.ᜈ, num2 + 4, num4, this.ᜆ());
						num = 2;
						continue;
					}
					}
					break;
				}
				IL_0050:
				if (this.ᜏ())
				{
					num = 9;
					continue;
				}
				goto IL_0088;
				goto IL_0050;
				IL_0088:
				num = 1;
			}
			IL_0066:
			return null;
			IL_0086:
			goto IL_0066;
			IL_00FA:
			IL_0191:
			return biffRecordRaw as spr\u23A5;
		}
		}
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x001B8430 File Offset: 0x001B7430
	[CLSCompliant(false)]
	public spr\u23A5 ᜀ(int A_0, int A_1, RecordExtractor A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			BiffRecordRaw biffRecordRaw;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ(false, A_1);
					num = 5;
					continue;
				case 1:
					goto IL_00FB;
				case 2:
				{
					if (A_0 > this.ᜆ)
					{
						num = 11;
						continue;
					}
					bool flag;
					int num2 = this.ᜀ(A_0, out flag);
					biffRecordRaw = null;
					num = 10;
					continue;
				}
				case 3:
					if (this.ᜅ >= 0)
					{
						num = 6;
						continue;
					}
					goto IL_0066;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num2;
						int num3 = (int)this.ᜈ.ReadInt16(num2);
						int num4 = (int)this.ᜈ.ReadInt16(num2 + 2);
						biffRecordRaw = A_2.ᜀ(num3);
						biffRecordRaw.Length = num4;
						biffRecordRaw.ParseStructure(this.ᜈ, num2 + 4, num4, this.ᜆ());
						num = 1;
						continue;
					}
					}
					break;
				case 5:
					goto IL_0088;
				case 6:
					num = 9;
					continue;
				case 7:
					if (true)
					{
					}
					num = 2;
					continue;
				case 9:
					if (A_0 >= this.ᜅ)
					{
						num = 7;
						continue;
					}
					goto IL_0066;
				case 10:
				{
					bool flag;
					if (flag)
					{
						num = 4;
						continue;
					}
					goto IL_0192;
				}
				case 11:
					goto IL_0086;
				}
				IL_0050:
				if (this.ᜏ())
				{
					num = 0;
					continue;
				}
				goto IL_0088;
				goto IL_0050;
				IL_0088:
				num = 3;
			}
			IL_0066:
			return null;
			IL_0086:
			goto IL_0066;
			IL_00FB:
			IL_0192:
			return biffRecordRaw as spr\u23A5;
		}
		}
	}

	// Token: 0x06003064 RID: 12388 RVA: 0x001B85E0 File Offset: 0x001B75E0
	[CLSCompliant(false)]
	public void ᜁ(int A_0, spr\u23A5 A_1, int A_2)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0040;
			case 1:
				this.ᜀ(false, A_2);
				num = 0;
				continue;
			}
			IL_001C:
			if (this.ᜏ())
			{
				num = 1;
				continue;
			}
			IL_0040:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_001C;
			default:
				goto IL_0060;
			}
		}
		IL_0060:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x001B8664 File Offset: 0x001B7664
	public void \u1716()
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
		this.ᜅ = -1;
		this.ᜆ = -1;
		this.ᜇ = 0;
		this.ᜀ(0);
	}

	// Token: 0x06003066 RID: 12390 RVA: 0x001B86BC File Offset: 0x001B76BC
	public void ᜀ(int A_0, string A_1, int A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num3;
			int num2;
			for (;;)
			{
				num2 = this.ᜀ(A_0, out num3);
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_00AC;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							if (num2 < 0)
							{
								num4 = 0;
								continue;
							}
							goto IL_00AF;
						}
						break;
					case 2:
						return;
					case 3:
						if (A_1 == null)
						{
							num4 = 2;
							continue;
						}
						num4 = 1;
						continue;
					}
					break;
				}
			}
			return;
			IL_00AC:
			throw new NotSupportedException(RecordTableEnumerator.b("\u0946ⱈ⹊⥌潎㝐㱒❔㩖ⱘ㝚㱜罞ɠ٢।୦䥨Ὢɬ佮ɰᙲŴ坶㽸ᑺ\u0f7cቾ\uf480\uef82\ue484풆ﶈ力\ue48c\ue18e\uf690얒\uf494ﮖ\uec98ﺚ뎜", num));
			IL_00AF:
			spr᱒.ᜆ(this.ᜈ, num3, this.ᜆ());
			spr\u21DF spr_u21DF = (spr\u21DF)spr\u175E.ᜀ(TBIFFRecord.String);
			spr_u21DF.ᜀ(A_1);
			int num5 = spr_u21DF.GetStoreSize(this.ᜆ()) + 4;
			this.ᜀ(num2, 0, num5, spr_u21DF, A_2);
			return;
		}
		}
	}

	// Token: 0x06003067 RID: 12391 RVA: 0x001B87BC File Offset: 0x001B77BC
	[CLSCompliant(false)]
	internal void ᜀ(int A_0, spr\u225F A_1, int A_2)
	{
		int num = 11;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag;
				int num2 = this.ᜀ(A_0, out flag);
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						this.ᜄ(num2);
						num3 = 3;
						continue;
					case 1:
						if (A_1 != null)
						{
							num3 = 11;
							continue;
						}
						goto IL_01B5;
					case 2:
					{
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
						num3 = 10;
						continue;
					}
					case 3:
						IL_0084:
						goto IL_0140;
					case 4:
						goto IL_00EE;
					case 5:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Array)
						{
							num3 = 0;
							continue;
						}
						goto IL_0140;
					}
					case 6:
						goto IL_006F;
					case 7:
						goto IL_01B5;
					case 8:
					{
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
						num3 = 5;
						continue;
					}
					case 9:
						if (num2 < this.ᜇ)
						{
							if (true)
							{
							}
							num3 = 8;
							continue;
						}
						goto IL_0140;
					case 10:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.Formula)
						{
							num3 = 4;
							continue;
						}
						num2 = this.ᜃ(num2);
						num3 = 9;
						continue;
					}
					case 11:
					{
						int num4 = 4 + A_1.GetStoreSize(this.ᜆ());
						this.ᜀ(num2, 0, num4, A_1, A_2);
						num3 = 7;
						continue;
					}
					}
					break;
					IL_0140:
					num3 = 1;
					continue;
					IL_01B5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0084;
					default:
						goto IL_01CB;
					}
				}
			}
			IL_006F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀B⩄⭆㱈♊⍌\u064e㽐㝒ご⽖", num), RecordTableEnumerator.b("ɀ≂⭄⥆♈㽊浌⥎㡐㵒ㅔ睖⭘㹚㹜ぞ፠ݢ䕤ၦhὪլ佮ɰͲ\u1074ᑶၸᵺᑼ\u1a7e\ue580ꎂ\uec84\ue986\ued88\uee8a\uf58c", num));
			IL_00EE:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ፀ♂♄⡆㭈⽊\u0e4c⁎㕐㙒", num), RecordTableEnumerator.b("ɀ≂⭄⥆♈㽊浌⥎㡐㵒ㅔ睖\u1f58㑚⽜㉞ᑠརѤ㕦౨ࡪɬᵮᕰ卲ɴṶ൸፺嵼౾\uf180\ue682\ue684\uee86\uef88\ue28a\ue88c\ueb8e놐\uf092杖ﮖ\uec98\uf69a\uf39c뾞좠춢솤슦톨", num));
			IL_01CB:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06003068 RID: 12392 RVA: 0x001B899C File Offset: 0x001B799C
	[CLSCompliant(false)]
	public spr\u225F ᜑ(int A_0)
	{
		for (;;)
		{
			TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
			if (true)
			{
			}
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						if (false)
						{
						}
						if (A_0 < this.ᜇ)
						{
							num = 5;
							continue;
						}
						goto IL_00DC;
					}
					break;
				case 2:
					goto IL_0049;
				case 3:
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num = 0;
						continue;
					}
					goto IL_00DC;
				case 4:
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num = 2;
						continue;
					}
					A_0 = this.ᜃ(A_0);
					num = 1;
					continue;
				case 5:
					tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
					num = 3;
					continue;
				}
				break;
			}
		}
		IL_0049:
		return null;
		IL_007A:
		return (spr\u225F)spr\u175E.ᜀ(this.ᜈ, A_0, this.ᜆ());
		IL_00DC:
		return null;
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x001B8A88 File Offset: 0x001B7A88
	[CLSCompliant(false)]
	internal spr\u225F \u1713(int A_0)
	{
		int num = 17;
		int num2;
		for (;;)
		{
			if (true)
			{
			}
			bool flag;
			num2 = this.ᜀ(A_0, out flag);
			if (!flag)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0062;
			}
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹆\u0a48⑊⅌㩎㱐㵒᱔㥖㵘㹚╜", num), RecordTableEnumerator.b("ц⡈╊⍌⁎═獒㍔㹖㝘㽚絜ⵞѠb\u0a64ᕦ൨䭪\u1a6cٮհ\u1b72啴ѶॸṺṼᙾ\ue780\uea82\ue084\ue386ꦈ\ue28a\ue38c\ueb8e\uf490\ueb92", num));
		IL_0062:
		if (false)
		{
		}
		return this.ᜑ(num2);
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x001B8B04 File Offset: 0x001B7B04
	public object ᜍ()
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
		IntPtr intPtr = this.ᜃ();
		return this.ᜀ(intPtr);
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x001B8B50 File Offset: 0x001B7B50
	private IntPtr ᜃ()
	{
		sprᰟ sprᰟ;
		for (;;)
		{
			sprᰟ = this.ᜈ as sprᰟ;
			if (sprᰟ == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003F;
			}
		}
		if (true)
		{
		}
		return IntPtr.Zero;
		IL_003F:
		if (false)
		{
		}
		return sprᰟ.ᜁ();
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x001B8BA8 File Offset: 0x001B7BA8
	public object ᜀ(IntPtr A_0)
	{
		sprᱧ sprᱧ;
		for (;;)
		{
			sprᱧ = new sprᱧ(0, (int)this.ᜑ, (int)this.\u1713);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜅ >= 0)
					{
						goto IL_00CE;
					}
					goto IL_0109;
				case 1:
					if (this.ᜈ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0109;
				case 2:
					goto IL_00B8;
				case 3:
					if (this.ᜇ > 0)
					{
						num = 4;
						continue;
					}
					goto IL_0109;
				case 4:
					num = 0;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CE;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						sprᱧ.ᜈ = spr\u17FF.ᜀ(A_0);
						sprᱧ.ᜅ(this.ᜠ(), 1);
						this.ᜈ.CopyTo(0, sprᱧ.ᜈ, 0, this.ᜇ);
						num = 2;
						continue;
					}
					break;
				case 6:
					num = 3;
					continue;
				}
				break;
				IL_00CE:
				num = 5;
			}
		}
		IL_00B8:
		IL_0109:
		sprᱧ.ᜅ = this.ᜅ;
		sprᱧ.ᜆ = this.ᜆ;
		sprᱧ.ᜇ = this.ᜇ;
		sprᱧ.ᜉ = this.ᜉ;
		sprᱧ.\u1712 = this.\u1712;
		sprᱧ.ᜌ = this.ᜌ;
		sprᱧ.\u1713 = this.\u1713;
		return sprᱧ;
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x001B8D14 File Offset: 0x001B7D14
	public sprᱧ ᜃ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			sprᱧ sprᱧ;
			for (;;)
			{
				sprᱧ = new sprᱧ(0, (int)this.ᜑ, (int)this.\u1713);
				sprᱧ.ᜉ = this.ᜉ;
				sprᱧ.\u1712 = this.\u1712;
				sprᱧ.ᜌ = this.ᜌ;
				sprᱧ.\u1713 = this.\u1713;
				int num = 0;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (this.ᜇ > 0)
						{
							num = 7;
							continue;
						}
						goto IL_01D6;
					case 1:
						goto IL_0144;
					case 2:
					{
						if (A_0 < 0)
						{
							num = 4;
							continue;
						}
						Point point;
						int x = point.X;
						int y = point.Y;
						num2 = y - x;
						num = 3;
						continue;
					}
					case 3:
						if (num2 > 0)
						{
							num = 9;
							continue;
						}
						goto IL_00DD;
					case 4:
						goto IL_01D1;
					case 5:
						goto IL_00FF;
					case 6:
						if (A_0 > A_1)
						{
							num = 1;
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
							this.ᜀ(false, A_2);
							Point point = this.ᜀ(A_0, A_1, out A_0, out A_1);
							num = 2;
							continue;
						}
						}
						break;
					case 7:
						A_0 = Math.Max(this.ᜅ, A_0);
						A_1 = Math.Min(this.ᜆ, A_1);
						if (true)
						{
						}
						num = 6;
						continue;
					case 8:
						goto IL_00DD;
					case 9:
					{
						sprᱧ.ᜁ(this.ᜃ());
						sprᱧ.ᜅ(num2, A_2);
						int x;
						this.ᜈ.CopyTo(x, sprᱧ.ᜈ, 0, num2);
						num = 8;
						continue;
					}
					}
					break;
					IL_00DD:
					sprᱧ.ᜅ = A_0;
					sprᱧ.ᜆ = A_1;
					sprᱧ.ᜇ = num2;
					num = 5;
				}
			}
			IL_00FF:
			goto IL_01D6;
			IL_0144:
			return null;
			IL_01D1:
			return null;
			IL_01D6:
			sprᱧ.ᜊ = -1;
			sprᱧ.ᜋ = -1;
			return sprᱧ;
		}
		}
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x001B8F10 File Offset: 0x001B7F10
	public sprᱧ ᜁ(SSTDictionary A_0, SSTDictionary A_1, Dictionary<int, int> A_2, Dictionary<string, string> A_3, Dictionary<int, int> A_4, Dictionary<int, int> A_5, Dictionary<int, int> A_6)
	{
		sprᱧ sprᱧ;
		for (;;)
		{
			spr\u17FF spr_u17FF = A_1.Workbook.AppImplementation;
			sprᱧ = new sprᱧ(0, spr_u17FF.ᜅ(), (int)this.\u1713);
			sprᱧ.ᜅ = this.ᜅ;
			sprᱧ.ᜆ = this.ᜆ;
			sprᱧ.ᜇ = this.ᜇ;
			sprᱧ.ᜉ = this.ᜉ;
			sprᱧ.ᜑ = this.ᜑ;
			sprᱧ.\u1712 = this.\u1712;
			sprᱧ.ᜌ = this.ᜌ;
			sprᱧ.\u1713 = this.\u1713;
			if (true)
			{
			}
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜇ > 0)
					{
						num = 3;
						continue;
					}
					goto IL_0189;
				case 1:
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014E;
					default:
						if (false)
						{
						}
						sprᱧ.ᜈ = spr\u17FF.ᜀ(A_1.Workbook.HeapHandle);
						sprᱧ.ᜈ.EnsureCapacity(this.ᜇ);
						this.ᜈ.CopyTo(0, sprᱧ.ᜈ, 0, this.ᜇ);
						num = 5;
						continue;
					}
					break;
				case 3:
					num = 6;
					continue;
				case 4:
					if (this.ᜈ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0189;
				case 5:
					goto IL_0138;
				case 6:
					if (this.ᜅ >= 0)
					{
						goto IL_014E;
					}
					goto IL_0189;
				}
				break;
				IL_014E:
				num = 2;
			}
		}
		IL_0138:
		IL_0189:
		sprᱧ.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
		sprᱧ.ᜊ = -1;
		sprᱧ.ᜋ = -1;
		return sprᱧ;
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x001B90C8 File Offset: 0x001B80C8
	public void ᜁ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			int num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (A_0 <= A_1)
					{
						this.ᜀ(false, A_2);
						Point point = this.ᜀ(A_0, A_1, out A_0, out A_1);
						int x = point.X;
						int y = point.Y;
						num2 = y - x;
						num = 4;
						continue;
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
						num = 5;
						continue;
					}
					break;
				case 2:
					goto IL_0126;
				case 3:
				{
					int num3;
					if (num3 > 0)
					{
						num = 7;
						continue;
					}
					goto IL_0153;
				}
				case 4:
				{
					if (num2 <= 0)
					{
						num = 8;
						continue;
					}
					int y;
					int num3 = this.ᜇ - y;
					num = 3;
					continue;
				}
				case 5:
					return;
				case 6:
					return;
				case 7:
				{
					int x;
					int y;
					int num3;
					this.ᜈ.MoveMemory(x, y, num3);
					num = 2;
					continue;
				}
				case 8:
					goto IL_00AB;
				}
				if (this.ᜅ < 0)
				{
					num = 6;
				}
				else
				{
					A_0 = Math.Max(this.ᜅ, A_0);
					A_1 = Math.Min(this.ᜆ, A_1);
					num = 0;
				}
			}
			return;
			IL_00AB:
			return;
			IL_0126:
			IL_0153:
			this.ᜇ -= num2;
			this.ᜂ();
			return;
		}
		}
	}

	// Token: 0x06003070 RID: 12400 RVA: 0x001B923C File Offset: 0x001B823C
	public void ᜀ(int A_0, int A_1, int A_2, int A_3)
	{
		for (;;)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0036;
				}
				break;
			}
		}
		IL_0036:
		if (false)
		{
		}
		int num;
		Ptg[] array;
		spr\u252B spr_u252B;
		spr᱒ spr᱒;
		for (;;)
		{
			bool flag;
			num = this.ᜀ(A_0, out flag);
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (array.Length == 0)
					{
						num2 = 8;
						continue;
					}
					spr_u252B = array[0] as spr\u252B;
					num2 = 7;
					continue;
				case 1:
					return;
				case 2:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 9;
						continue;
					}
					spr᱒ = spr\u175E.ᜀ(this.ᜈ, num, this.ᜆ()) as spr᱒;
					array = spr᱒.ᜑ();
					num2 = 5;
					continue;
				}
				case 3:
					return;
				case 4:
					num2 = 0;
					continue;
				case 5:
					if (array != null)
					{
						num2 = 4;
						continue;
					}
					return;
				case 6:
				{
					if (!flag)
					{
						num2 = 1;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
					num2 = 2;
					continue;
				}
				case 7:
					if (spr_u252B == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0144;
				case 8:
					goto IL_00A7;
				case 9:
					return;
				}
				break;
			}
		}
		return;
		IL_00A7:
		return;
		IL_0144:
		spr_u252B.ᜂ(A_1);
		spr_u252B.ᜃ(A_2);
		spr᱒.ᜁ(array);
		int num3 = spr᱒.GetStoreSize(this.ᜆ()) + 4;
		this.ᜀ(num, num3, num3, spr᱒, A_3);
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x001B93C4 File Offset: 0x001B83C4
	public bool \u1718(int A_0)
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
		bool flag;
		this.ᜀ(A_0, out flag);
		return flag;
	}

	// Token: 0x06003072 RID: 12402 RVA: 0x001B940C File Offset: 0x001B840C
	public void ᜀ(sprᱧ A_0, int A_1, IntPtr A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				int num5;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_015A;
				case 1:
				{
					if (A_0.ᜇ <= 0)
					{
						num2 = 11;
						continue;
					}
					if (true)
					{
					}
					this.ᜌ = A_0.ᜌ;
					int num3 = A_0.\u171C();
					int num4 = A_0.\u171E();
					num2 = 7;
					continue;
				}
				case 2:
					goto IL_0081;
				case 4:
				{
					int num7;
					this.ᜈ.MoveMemory(num5 + num6, num5, num7);
					num2 = 2;
					continue;
				}
				case 5:
				{
					int num7;
					if (num7 > 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_0081;
				}
				case 6:
					num2 = 13;
					continue;
				case 7:
					if (this.ᜈ != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0231;
				case 8:
					goto IL_0201;
				case 9:
				{
					if (this.ᜅ >= 0)
					{
						num2 = 15;
						continue;
					}
					int num3;
					this.ᜅ = num3;
					int num4;
					this.ᜆ = num4;
					num2 = 10;
					continue;
				}
				case 10:
					goto IL_01C2;
				case 11:
					return;
				case 12:
					goto IL_0201;
				case 13:
				{
					if (this.ᜇ <= 0)
					{
						num2 = 16;
						continue;
					}
					int num3;
					int num4;
					this.ᜁ(num3, num4, A_1);
					bool flag;
					num5 = this.ᜀ(num3, out flag);
					int num7 = this.ᜇ - num5;
					num6 = A_0.ᜇ;
					this.ᜅ(this.ᜇ + num6, A_1);
					num2 = 5;
					continue;
				}
				case 14:
					goto IL_007C;
				case 15:
				{
					int num3;
					this.ᜅ = Math.Min(this.ᜅ, num3);
					int num4;
					this.ᜆ = Math.Max(this.ᜆ, num4);
					num2 = 0;
					continue;
				}
				case 16:
					goto IL_0231;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 1;
				continue;
				IL_0081:
				A_0.ᜈ.CopyTo(0, this.ᜈ, num5, num6);
				this.ᜇ += num6;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				IL_0201:
				num2 = 9;
				continue;
				IL_0231:
				this.ᜇ = A_0.ᜇ;
				this.ᜁ(A_2);
				this.ᜅ(this.ᜇ, A_1);
				A_0.ᜈ.CopyTo(0, this.ᜈ, 0, this.ᜇ);
				num2 = 8;
			}
			IL_007C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈⑊㡌㵎㉐㙒ݔ㡖⹘", num));
			IL_015A:
			IL_01C2:
			this.ᜋ = -1;
			this.ᜊ = -1;
			return;
		}
		}
	}

	// Token: 0x06003073 RID: 12403 RVA: 0x001B96E8 File Offset: 0x001B86E8
	public void ᜀ(int A_0, int A_1, Rectangle A_2, int A_3, Rectangle A_4, int A_5, XlsWorkbook A_6)
	{
		switch (0)
		{
		default:
		{
			int num = 14;
			for (;;)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_0227;
				case 2:
					if (this.ᜇ > 0)
					{
						num = 11;
						continue;
					}
					return;
				case 3:
					goto IL_0227;
				case 4:
				{
					spr\u225F spr_u225F = spr\u175E.ᜀ(this.ᜈ, num2, this.ᜆ()) as spr\u225F;
					Ptg[] array = spr_u225F.ᜅ();
					spr_u225F.ᜀ(A_6.FormulaUtil.ᜀ(array, A_0, A_1, A_2, A_3, A_4, spr_u225F.ᜉ() + 1, spr_u225F.ᜈ() + 1));
					int num3 = num4 + 4;
					this.ᜀ(num2, num3, spr_u225F.GetStoreSize(this.ᜆ()) + 4, spr_u225F, A_5);
					num4 = spr_u225F.GetStoreSize(this.ᜆ());
					num = 8;
					continue;
				}
				case 5:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num = 4;
						continue;
					}
					goto IL_01C8;
				}
				case 6:
				{
					if (num2 >= this.ᜇ)
					{
						num = 0;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num4 = (int)this.ᜈ.ReadInt16(num2 + 2);
					num = 12;
					continue;
				}
				case 7:
					if (this.ᜅ < 0)
					{
						num = 9;
						continue;
					}
					goto IL_0269;
				case 8:
					goto IL_01C8;
				case 9:
					goto IL_01C3;
				case 10:
				{
					spr᱒ spr᱒ = spr\u175E.ᜀ(this.ᜈ, num2, this.ᜆ()) as spr᱒;
					Ptg[] array2 = spr᱒.ᜑ();
					spr᱒.ᜁ(A_6.FormulaUtil.ᜀ(array2, A_0, A_1, A_2, A_3, A_4, spr᱒.\u1714() + 1, spr᱒.\u1713() + 1));
					this.ᜀ(num2, num4 + 4, spr᱒.GetStoreSize(this.ᜆ()) + 4, spr᱒, A_5);
					num4 = spr᱒.GetStoreSize(this.ᜆ());
					num = 13;
					continue;
				}
				case 11:
					num = 7;
					continue;
				case 12:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Formula)
					{
						num = 10;
						continue;
					}
					num = 5;
					continue;
				}
				case 13:
					goto IL_01C8;
				case 15:
					num = 2;
					continue;
				}
				if (this.ᜈ != null)
				{
					if (true)
					{
					}
					num = 15;
					continue;
				}
				break;
				IL_01C8:
				num2 += num4 + 4;
				num = 3;
				continue;
				IL_0227:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0269:
					num2 = 0;
					int top = A_4.Top;
					int top2 = A_2.Top;
					int left = A_4.Left;
					int left2 = A_2.Left;
					num = 1;
					break;
				}
				default:
					if (false)
					{
					}
					num = 6;
					break;
				}
			}
			IL_01C3:
			return;
		}
		}
	}

	// Token: 0x06003074 RID: 12404 RVA: 0x001B99D4 File Offset: 0x001B89D4
	public void ᜂ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				this.ᜅ += A_1;
				this.ᜆ += A_1;
				int num2 = 12;
				for (;;)
				{
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_013B;
					case 1:
					{
						int num3 = this.\u171A(num);
						this.ᜂ(num, num3 + A_0);
						int num4 = this.ᜉ(num);
						this.ᜁ(num, num4 + A_1);
						num2 = 2;
						continue;
					}
					case 2:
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
							TBIFFRecord tbiffrecord;
							if (tbiffrecord != TBIFFRecord.MulBlank)
							{
								num2 = 5;
								continue;
							}
							goto IL_007B;
						}
						}
						break;
					case 3:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Array)
						{
							num2 = 10;
							continue;
						}
						num2 = 13;
						continue;
					}
					case 4:
					{
						if (num >= this.ᜇ)
						{
							num2 = 9;
							continue;
						}
						short num5 = this.ᜈ.ReadInt16(num);
						TBIFFRecord tbiffrecord = (TBIFFRecord)num5;
						num6 = (int)this.ᜈ.ReadInt16(num + 2);
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 5:
						num2 = 8;
						continue;
					case 6:
						goto IL_01B2;
					case 7:
						goto IL_007B;
					case 8:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.MulRK)
						{
							num2 = 7;
							continue;
						}
						goto IL_01B2;
					}
					case 9:
						return;
					case 10:
					{
						spr\u225F spr_u225F = (spr\u225F)spr\u175E.ᜀ(this.ᜈ, num, this.ᜆ());
						spr\u225F spr_u225F2 = spr_u225F;
						spr_u225F2.ᜃ(spr_u225F2.ᜈ() + A_1);
						spr\u225F spr_u225F3 = spr_u225F;
						spr_u225F3.ᜁ(spr_u225F3.ᜀ() + A_1);
						spr\u225F spr_u225F4 = spr_u225F;
						spr_u225F4.ᜂ(spr_u225F4.ᜉ() + A_0);
						spr\u225F spr_u225F5 = spr_u225F;
						spr_u225F5.ᜀ(spr_u225F5.ᜍ() + A_0);
						int num7 = num6 + 4;
						this.ᜀ(num, num7, num7, spr_u225F, A_2);
						num2 = 11;
						continue;
					}
					case 11:
						goto IL_01B2;
					case 12:
						goto IL_013B;
					case 13:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.String)
						{
							num2 = 1;
							continue;
						}
						goto IL_01B2;
					}
					}
					break;
					IL_007B:
					sprᲀ.ᜀ(this.ᜈ, num, num6, this.ᜆ(), A_1);
					num2 = 6;
					continue;
					IL_013B:
					num2 = 4;
					continue;
					IL_01B2:
					num += num6 + 4;
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x001B9C48 File Offset: 0x001B8C48
	public void ᜀ(XlsWorkbook A_0, int[] A_1, int A_2)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				Ptg[] array;
				spr᥌ spr᥌;
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
					goto IL_00B5;
				case 2:
					goto IL_0112;
				case 3:
					if (true)
					{
					}
					goto IL_0075;
				case 4:
					goto IL_015B;
				case 5:
					if (A_0.FormulaUtil.ᜁ(array, A_1))
					{
						num2 = 9;
						continue;
					}
					goto IL_0075;
				case 6:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 12;
						continue;
					}
					goto IL_00B5;
				}
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Array)
						{
							num2 = 0;
							continue;
						}
						goto IL_0112;
					}
					}
					break;
				case 8:
					return;
				case 9:
					spr᥌.ᜀ(array);
					num2 = 3;
					continue;
				case 10:
					goto IL_015B;
				case 11:
					goto IL_0070;
				case 12:
					num2 = 7;
					continue;
				case 13:
				{
					if (num3 >= this.ᜇ)
					{
						num2 = 8;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num4 = (int)this.ᜈ.ReadInt16(num3 + 2);
					num2 = 6;
					continue;
				}
				}
				if (A_1 == null)
				{
					num2 = 11;
					continue;
				}
				num3 = 0;
				num2 = 4;
				continue;
				IL_0075:
				BiffRecordRaw biffRecordRaw = (BiffRecordRaw)spr᥌;
				this.ᜀ(num3, num4 + 4, biffRecordRaw.GetStoreSize(this.ᜆ()) + 4, biffRecordRaw, A_2);
				num4 = biffRecordRaw.GetStoreSize(this.ᜆ());
				num2 = 2;
				continue;
				IL_00B5:
				spr᥌ = (spr᥌)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
				array = spr᥌.ᜀ();
				num2 = 5;
				continue;
				IL_0112:
				num3 += num4 + 4;
				num2 = 10;
				continue;
				IL_015B:
				num2 = 13;
			}
			IL_0070:
			throw new ArgumentNullException(RecordTableEnumerator.b("⥇㡉㹋M㕏║ᵓ㡕㱗㽙\u245b", num));
		}
		}
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x001B9E68 File Offset: 0x001B8E68
	public void ᜀ(XlsWorkbook A_0, IDictionary<int, int> A_1, int A_2)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				Ptg[] array;
				int num3;
				int num4;
				spr᥌ spr᥌;
				switch (num2)
				{
				case 0:
					goto IL_0112;
				case 1:
					goto IL_0070;
				case 2:
					goto IL_00B5;
				case 3:
					if (A_0.FormulaUtil.ᜀ(array, A_1))
					{
						num2 = 7;
						continue;
					}
					goto IL_0075;
				case 4:
					num2 = 9;
					continue;
				case 5:
				{
					if (num3 >= this.ᜇ)
					{
						num2 = 6;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num4 = (int)this.ᜈ.ReadInt16(num3 + 2);
					num2 = 10;
					continue;
				}
				case 6:
					return;
				case 7:
					spr᥌.ᜀ(array);
					num2 = 8;
					continue;
				case 8:
					if (true)
					{
					}
					goto IL_0075;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Array)
						{
							num2 = 2;
							continue;
						}
						goto IL_0112;
					}
					}
					break;
				case 10:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 4;
						continue;
					}
					goto IL_00B5;
				}
				case 12:
					goto IL_015B;
				case 13:
					goto IL_015B;
				}
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				num3 = 0;
				num2 = 12;
				continue;
				IL_0075:
				BiffRecordRaw biffRecordRaw = (BiffRecordRaw)spr᥌;
				this.ᜀ(num3, num4 + 4, biffRecordRaw.GetStoreSize(this.ᜆ()) + 4, biffRecordRaw, A_2);
				num4 = biffRecordRaw.GetStoreSize(this.ᜆ());
				num2 = 0;
				continue;
				IL_00B5:
				spr᥌ = (spr᥌)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
				array = spr᥌.ᜀ();
				num2 = 3;
				continue;
				IL_0112:
				num3 += num4 + 4;
				num2 = 13;
				continue;
				IL_015B:
				num2 = 5;
			}
			IL_0070:
			throw new ArgumentNullException(RecordTableEnumerator.b("⅄⹆⩈Պ⡌㡎ᡐ㵒ㅔ㉖⅘", num));
		}
		}
	}

	// Token: 0x06003077 RID: 12407 RVA: 0x001BA088 File Offset: 0x001B9088
	[CLSCompliant(false)]
	internal void ᜀ(XlsWorkbook A_0, int A_1, int A_2, spr\u1DE2 A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_0.ReservedHandle.\u171D();
				int num2 = 30;
				for (;;)
				{
					TBIFFRecord tbiffrecord;
					int num3;
					int num5;
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						spr\u252B spr_u252B;
						if (spr_u252B.ᜆ() == A_2)
						{
							num2 = 21;
							continue;
						}
						goto IL_01B3;
					}
					case 2:
						if (tbiffrecord == TBIFFRecord.Formula)
						{
							num2 = 13;
							continue;
						}
						goto IL_01B3;
					case 3:
						num2 = 22;
						continue;
					case 4:
						goto IL_0171;
					case 5:
						goto IL_0271;
					case 6:
					{
						Ptg[] array;
						spr\u252B spr_u252B = (spr\u252B)array[0];
						num2 = 15;
						continue;
					}
					case 7:
						num2 = 18;
						continue;
					case 8:
						this.ᜀ(false, num);
						num2 = 9;
						continue;
					case 9:
						goto IL_032A;
					case 10:
						goto IL_027D;
					case 11:
						if (tbiffrecord != TBIFFRecord.Array)
						{
							num2 = 7;
							continue;
						}
						goto IL_01B3;
					case 12:
						if (this.ᜅ <= A_3.ᜃ())
						{
							num2 = 3;
							continue;
						}
						return;
					case 13:
					{
						spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
						spr᱒.ᜃ(true);
						spr᱒.ᜀ(true);
						spr᱒.ᜄ(false);
						Ptg[] array = spr᱒.ᜑ();
						num2 = 16;
						continue;
					}
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_027D;
						default:
							if (false)
							{
							}
							num2 = 23;
							continue;
						}
						break;
					case 15:
					{
						spr\u252B spr_u252B;
						if (spr_u252B.ᜇ() == A_1)
						{
							num2 = 26;
							continue;
						}
						goto IL_01B3;
					}
					case 16:
					{
						Ptg[] array;
						if (array != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_01B3;
					}
					case 17:
						return;
					case 18:
						if (tbiffrecord != TBIFFRecord.String)
						{
							num2 = 25;
							continue;
						}
						goto IL_01B3;
					case 19:
						num2 = 31;
						continue;
					case 20:
						num2 = 2;
						continue;
					case 21:
					{
						spr᱒ spr᱒;
						int num4;
						Ptg[] array = FormulaUtil.ᜀ(A_3, A_0, spr᱒.\u1714(), num4);
						spr᱒.ᜁ(array);
						int storeSize = spr᱒.GetStoreSize(this.ᜆ());
						this.ᜀ(num3, num5 + 4, storeSize + 4, spr᱒, num);
						num5 = storeSize;
						num2 = 29;
						continue;
					}
					case 22:
					{
						if (this.ᜆ < A_3.ᜈ())
						{
							num2 = 4;
							continue;
						}
						bool flag;
						num3 = this.ᜀ(A_3.ᜈ(), out flag);
						int num4 = -1;
						if (true)
						{
						}
						num2 = 28;
						continue;
					}
					case 23:
					{
						Ptg[] array;
						if (array.Length == 1)
						{
							num2 = 19;
							continue;
						}
						goto IL_01B3;
					}
					case 24:
					{
						int num4;
						if (num4 >= A_3.ᜈ())
						{
							num2 = 20;
							continue;
						}
						goto IL_01B3;
					}
					case 25:
					{
						int num4 = this.ᜉ(num3);
						num2 = 27;
						continue;
					}
					case 26:
						num2 = 1;
						continue;
					case 27:
					{
						int num4;
						if (num4 > A_3.ᜃ())
						{
							num2 = 0;
							continue;
						}
						num2 = 24;
						continue;
					}
					case 28:
						goto IL_0271;
					case 29:
						goto IL_01B3;
					case 30:
						if (this.ᜏ())
						{
							num2 = 8;
							continue;
						}
						goto IL_032A;
					case 31:
					{
						Ptg[] array;
						if (array[0].TokenCode == FormulaToken.tExp)
						{
							num2 = 6;
							continue;
						}
						goto IL_01B3;
					}
					}
					break;
					IL_01B3:
					num3 += num5 + 4;
					num2 = 5;
					continue;
					IL_0271:
					num2 = 10;
					continue;
					IL_027D:
					if (num3 >= this.ᜇ)
					{
						num2 = 17;
						continue;
					}
					tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num5 = (int)this.ᜈ.ReadInt16(num3 + 2);
					num2 = 11;
					continue;
					IL_032A:
					num2 = 12;
				}
			}
			return;
			IL_0171:
			return;
		}
	}

	// Token: 0x06003078 RID: 12408 RVA: 0x001BA4B4 File Offset: 0x001B94B4
	public void ᜀ(List<int> A_0)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num3;
				int num4;
				switch (num2)
				{
				case 0:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.LabelSST)
					{
						num2 = 3;
						continue;
					}
					goto IL_005E;
				}
				case 1:
					goto IL_005E;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (num3 < this.ᜇ)
						{
							TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
							num4 = (int)this.ᜈ.ReadInt16(num3 + 2);
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					num2 = 5;
					continue;
				case 3:
				{
					int num5 = spr\u1C7C.ᜂ(this.ᜈ, num3, this.ᜆ());
					num5 = A_0[num5];
					spr\u1C7C.ᜀ(this.ᜈ, num3, num5, this.ᜆ());
					num2 = 1;
					continue;
				}
				case 5:
					return;
				case 6:
					goto IL_005C;
				case 7:
					goto IL_00D3;
				case 8:
					goto IL_00D3;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num3 = 0;
				num2 = 8;
				continue;
				IL_005E:
				num3 += num4 + 4;
				num2 = 7;
				continue;
				IL_00D3:
				num2 = 2;
			}
			IL_005C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⥇㡉㹋M㕏║ᵓ㡕㱗㽙\u245b㭝\u135f", num));
		}
		}
	}

	// Token: 0x06003079 RID: 12409 RVA: 0x001BA628 File Offset: 0x001B9628
	public List<long> ᜀ(int A_0, int A_1, string A_2, FindType A_3, int A_4, bool A_5, XlsWorkbook A_6)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, ExcelFindOptions.None, A_4, A_5, A_6);
	}

	// Token: 0x0600307A RID: 12410 RVA: 0x001BA678 File Offset: 0x001B9678
	public List<long> ᜀ(int A_0, int A_1, string A_2, FindType A_3, ExcelFindOptions A_4, int A_5, bool A_6, XlsWorkbook A_7)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			List<long> list;
			for (;;)
			{
				bool flag = (A_3 & FindType.Text) == FindType.Text;
				bool flag2 = (A_3 & FindType.Error) == FindType.Error;
				bool flag3 = (A_3 & FindType.Formula) == FindType.Formula;
				bool flag4 = (A_3 & FindType.FormulaStringValue) == FindType.FormulaStringValue;
				int num2 = 2;
				for (;;)
				{
					bool flag5;
					int num3;
					int num4;
					int num7;
					bool flag6;
					switch (num2)
					{
					case 0:
					{
						spr\u21DF spr_u21DF;
						flag5 = spr_u21DF.ᜁ() == A_2;
						num2 = 44;
						continue;
					}
					case 1:
						goto IL_0845;
					case 2:
						if (!flag)
						{
							num2 = 26;
							continue;
						}
						goto IL_0761;
					case 3:
						goto IL_0724;
					case 4:
					{
						string text;
						flag5 = text == A_2;
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_039A;
					case 6:
						if (flag2)
						{
							num2 = 21;
							continue;
						}
						goto IL_021E;
					case 7:
						goto IL_0726;
					case 8:
						if (flag)
						{
							num2 = 38;
							continue;
						}
						goto IL_021E;
					case 9:
					{
						if (num3 >= this.ᜇ)
						{
							num2 = 31;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
						num4 = (int)this.ᜈ.ReadInt16(num3 + 2);
						int num5 = this.\u171A(num3);
						int num6 = this.ᜉ(num3);
						flag5 = false;
						num2 = 23;
						continue;
					}
					case 10:
						if (num7 < this.ᜇ)
						{
							num2 = 66;
							continue;
						}
						goto IL_021E;
					case 11:
					{
						spr\u249B spr_u249B;
						if (spr_u249B.ᜂ())
						{
							num2 = 29;
							continue;
						}
						num2 = 56;
						continue;
					}
					case 12:
					{
						spr\u2170 spr_u;
						flag5 = spr_u.ᜁ() == A_2;
						num2 = 39;
						continue;
					}
					case 13:
						if (!A_6)
						{
							num2 = 7;
							continue;
						}
						return list;
					case 14:
						goto IL_021E;
					case 15:
						goto IL_0309;
					case 16:
						goto IL_021E;
					case 17:
					{
						spr\u249B spr_u249B;
						flag6 = (int)spr_u249B.ᜄ() == A_5;
						goto IL_04AB;
					}
					case 18:
					{
						TBIFFRecord tbiffrecord;
						TBIFFRecord tbiffrecord2 = tbiffrecord;
						num2 = 55;
						continue;
					}
					case 19:
						goto IL_022A;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_022A;
						default:
							if (false)
							{
							}
							goto IL_0509;
						}
						break;
					case 21:
					{
						spr\u249B spr_u249B = (spr\u249B)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
						if (true)
						{
						}
						num2 = 11;
						continue;
					}
					case 22:
						goto IL_021E;
					case 23:
					{
						int num6;
						if (num6 <= A_1)
						{
							num2 = 18;
							continue;
						}
						return list;
					}
					case 24:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 != TBIFFRecord.LabelSST)
						{
							num2 = 63;
							continue;
						}
						int num8 = spr\u1C7C.ᜂ(this.ᜈ, num3, this.ᜆ());
						string text2 = A_7.InnerSST[num8].ᜏ();
						num2 = 41;
						continue;
					}
					case 25:
					{
						spr\u21DF spr_u21DF = (spr\u21DF)spr\u175E.ᜀ(this.ᜈ, num7, this.ᜆ());
						num2 = 48;
						continue;
					}
					case 26:
						num2 = 65;
						continue;
					case 27:
						num2 = 67;
						continue;
					case 28:
					{
						TBIFFRecord tbiffrecord2;
						switch (tbiffrecord2)
						{
						case TBIFFRecord.Label:
							num2 = 8;
							continue;
						case TBIFFRecord.BoolErr:
							num2 = 6;
							continue;
						default:
							num2 = 50;
							continue;
						}
						break;
					}
					case 29:
						num2 = 17;
						continue;
					case 30:
						goto IL_021E;
					case 31:
						goto IL_032E;
					case 32:
						if (this.ᜈ != null)
						{
							num2 = 58;
							continue;
						}
						return list;
					case 33:
						num2 = 62;
						continue;
					case 34:
					{
						spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
						string text = '=' + A_7.FormulaUtil.ᜀ(spr᱒);
						num2 = 37;
						continue;
					}
					case 35:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Array)
						{
							num2 = 64;
							continue;
						}
						goto IL_0509;
					}
					case 36:
						goto IL_0309;
					case 37:
					{
						if (A_4 == ExcelFindOptions.None)
						{
							num2 = 4;
							continue;
						}
						string text;
						flag5 = this.ᜀ(text, A_2, A_4, A_7);
						num2 = 42;
						continue;
					}
					case 38:
					{
						spr\u2170 spr_u = (spr\u2170)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
						num2 = 52;
						continue;
					}
					case 39:
						goto IL_021E;
					case 40:
						num2 = 68;
						continue;
					case 41:
					{
						if (A_4 == ExcelFindOptions.None)
						{
							num2 = 53;
							continue;
						}
						string text2;
						flag5 = this.ᜀ(text2, A_2, A_4, A_7);
						num2 = 45;
						continue;
					}
					case 42:
						goto IL_0845;
					case 43:
						num2 = 60;
						continue;
					case 44:
						goto IL_021E;
					case 45:
						goto IL_021E;
					case 46:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.String)
						{
							num2 = 49;
							continue;
						}
						goto IL_021E;
					}
					case 47:
						if (flag3)
						{
							num2 = 34;
							continue;
						}
						goto IL_0845;
					case 48:
					{
						if (A_4 == ExcelFindOptions.None)
						{
							num2 = 0;
							continue;
						}
						spr\u21DF spr_u21DF;
						flag5 = this.ᜀ(spr_u21DF.ᜁ(), A_2, A_4, A_7);
						num2 = 30;
						continue;
					}
					case 49:
						num3 = num7;
						num2 = 57;
						continue;
					case 50:
						num2 = 14;
						continue;
					case 51:
						goto IL_021E;
					case 52:
					{
						if (A_4 == ExcelFindOptions.None)
						{
							num2 = 12;
							continue;
						}
						spr\u2170 spr_u;
						flag5 = this.ᜀ(spr_u.ᜁ(), A_2, A_4, A_7);
						num2 = 16;
						continue;
					}
					case 53:
					{
						string text2;
						flag5 = text2.ToLower().Contains(A_2.ToLower());
						num2 = 51;
						continue;
					}
					case 54:
						if (this.ᜇ > 0)
						{
							num2 = 43;
							continue;
						}
						return list;
					case 55:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 != TBIFFRecord.Formula)
						{
							num2 = 61;
							continue;
						}
						num2 = 47;
						continue;
					}
					case 56:
						flag6 = false;
						goto IL_04AB;
					case 57:
						if (flag4)
						{
							num2 = 25;
							continue;
						}
						goto IL_021E;
					case 58:
						num2 = 54;
						continue;
					case 59:
					{
						int num5;
						int num6;
						long num9 = sprṔ.ᜀ(num6 + 1, num5 + 1);
						list.Add(num9);
						num2 = 13;
						continue;
					}
					case 60:
						if (A_1 >= this.ᜅ)
						{
							num2 = 40;
							continue;
						}
						return list;
					case 61:
						num2 = 24;
						continue;
					case 62:
						if (!flag4)
						{
							num2 = 3;
							continue;
						}
						goto IL_0761;
					case 63:
						num2 = 28;
						continue;
					case 64:
					{
						num3 = num7;
						num7 = this.ᜃ(num7);
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num7);
						num2 = 20;
						continue;
					}
					case 65:
						if (!flag3)
						{
							num2 = 27;
							continue;
						}
						goto IL_0761;
					case 66:
					{
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num7);
						num2 = 35;
						continue;
					}
					case 67:
						if (!flag2)
						{
							num2 = 33;
							continue;
						}
						goto IL_0761;
					case 68:
						if (A_0 > this.ᜆ)
						{
							num2 = 5;
							continue;
						}
						num3 = this.ᜀ(A_0, out flag5);
						num2 = 36;
						continue;
					}
					break;
					IL_021E:
					num2 = 19;
					continue;
					IL_022A:
					if (flag5)
					{
						num2 = 59;
						continue;
					}
					goto IL_0726;
					IL_0309:
					num2 = 9;
					continue;
					IL_04AB:
					flag5 = flag6;
					num2 = 22;
					continue;
					IL_0509:
					num2 = 46;
					continue;
					IL_0726:
					num3 = this.ᜃ(num3);
					num2 = 15;
					continue;
					IL_0761:
					list = new List<long>();
					num2 = 32;
					continue;
					IL_0845:
					num7 = num3 + num4 + 4;
					num2 = 10;
				}
			}
			return list;
			IL_032E:
			return list;
			IL_039A:
			return list;
			IL_0724:
			throw new ArgumentException(RecordTableEnumerator.b("ᑃ❅㩇⭉⅋⭍\u244f㝑♓癕㹗㙙㵛㥝\u135f䉡\u0d63ᕥ䡧ѩ\u036b\u1a6d偯ѱᕳ\u1a75ᅷṹ剻", num), RecordTableEnumerator.b("≃⩅⥇ⵉ㽋", num));
		}
		}
	}

	// Token: 0x0600307B RID: 12411 RVA: 0x001BAF00 File Offset: 0x001B9F00
	private bool ᜀ(string A_0, string A_1, ExcelFindOptions A_2, XlsWorkbook A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00FA:
				num = 12;
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			StringComparison stringComparison;
			for (;;)
			{
				StringComparison stringComparison2;
				bool flag;
				bool? flag3;
				bool flag4;
				switch (num)
				{
				case 0:
					if (A_0.IndexOf(A_1, 0, stringComparison) != 0)
					{
						num = 8;
						continue;
					}
					return true;
				case 2:
					stringComparison2 = StringComparison.CurrentCultureIgnoreCase;
					goto IL_00BB;
				case 3:
					flag = false;
					goto IL_0171;
				case 4:
					num = 14;
					continue;
				case 5:
					num = 2;
					continue;
				case 6:
					goto IL_00FA;
				case 7:
				{
					bool? flag2;
					if (flag2.GetValueOrDefault())
					{
						num = 4;
						continue;
					}
					num = 3;
					continue;
				}
				case 8:
					return false;
				case 9:
					stringComparison2 = StringComparison.CurrentCulture;
					goto IL_00BB;
				case 10:
					if (flag3 != null)
					{
						num = 6;
						continue;
					}
					goto IL_0181;
				case 11:
				{
					bool? flag2 = A_3.IsStartsOrEndsWith;
					num = 7;
					continue;
				}
				case 12:
					if (!flag4)
					{
						num = 11;
						continue;
					}
					goto IL_0181;
				case 13:
					goto IL_017F;
				case 14:
				{
					bool? flag2;
					flag = flag2 != null;
					goto IL_0171;
				}
				}
				if ((A_2 & ExcelFindOptions.MatchCase) == ExcelFindOptions.None)
				{
					num = 5;
					continue;
				}
				num = 9;
				continue;
				IL_00BB:
				stringComparison = stringComparison2;
				flag4 = (A_2 & ExcelFindOptions.MatchEntireCellContent) != ExcelFindOptions.None;
				flag3 = A_3.IsStartsOrEndsWith;
				if (true)
				{
				}
				num = 10;
				continue;
				IL_0171:
				if (!flag)
				{
					num = 13;
					continue;
				}
				break;
				IL_0181:
				num = 0;
			}
			return A_0.StartsWith(A_1, stringComparison);
			IL_017F:
			return A_0.EndsWith(A_1, stringComparison);
		}
		}
	}

	// Token: 0x0600307C RID: 12412 RVA: 0x001BB0B4 File Offset: 0x001BA0B4
	public List<long> ᜀ(int A_0, int A_1, double A_2, FindType A_3, bool A_4, XlsWorkbook A_5)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			List<long> list;
			for (;;)
			{
				bool flag = (A_3 & FindType.FormulaValue) != (FindType)0;
				bool flag2 = (A_3 & FindType.Number) != (FindType)0;
				int num2 = 17;
				for (;;)
				{
					TBIFFRecord tbiffrecord2;
					int num4;
					int num7;
					int num8;
					switch (num2)
					{
					case 0:
						num2 = 34;
						continue;
					case 1:
						num2 = 16;
						continue;
					case 2:
					{
						if (true)
						{
						}
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.Number)
						{
							num2 = 6;
							continue;
						}
						goto IL_0221;
					}
					case 3:
						if (tbiffrecord2 != TBIFFRecord.Array)
						{
							num2 = 19;
							continue;
						}
						goto IL_03EA;
					case 4:
					{
						int num3;
						if (num3 <= A_1)
						{
							num2 = 5;
							continue;
						}
						return list;
					}
					case 5:
					{
						TBIFFRecord tbiffrecord = tbiffrecord2;
						num2 = 14;
						continue;
					}
					case 6:
						num2 = 22;
						continue;
					case 7:
						goto IL_030A;
					case 8:
					{
						spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(this.ᜈ, num4, this.ᜆ());
						bool flag3 = spr᱒.ᜌ() == A_2;
						num2 = 31;
						continue;
					}
					case 9:
						goto IL_0246;
					case 10:
						if (this.ᜇ > 0)
						{
							num2 = 0;
							continue;
						}
						return list;
					case 11:
						if (flag)
						{
							num2 = 8;
							continue;
						}
						goto IL_01D9;
					case 12:
						goto IL_0246;
					case 13:
					{
						spr\u2230 spr_u = (spr\u2230)spr\u175E.ᜀ(this.ᜈ, num4, this.ᜆ());
						bool flag3 = spr_u.ᜀ() == A_2;
						num2 = 12;
						continue;
					}
					case 14:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.Formula)
						{
							num2 = 20;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 15:
						goto IL_04F6;
					case 16:
					{
						if (A_0 > this.ᜆ)
						{
							num2 = 7;
							continue;
						}
						this.ᜀ(false, A_5.ReservedHandle.\u171D());
						bool flag3;
						num4 = this.ᜀ(A_0, out flag3);
						goto IL_04C3;
					}
					case 17:
						if (!flag)
						{
							num2 = 32;
							continue;
						}
						goto IL_01AE;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04C3;
						default:
							if (false)
							{
							}
							if (!A_4)
							{
								num2 = 37;
								continue;
							}
							return list;
						}
						break;
					case 19:
						num2 = 29;
						continue;
					case 20:
						num2 = 2;
						continue;
					case 21:
						goto IL_0266;
					case 22:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.RK)
						{
							num2 = 27;
							continue;
						}
						goto IL_0246;
					}
					case 23:
						goto IL_028B;
					case 24:
					{
						int num3;
						int num6;
						long num5 = sprṔ.ᜀ(num3 + 1, num6 + 1);
						list.Add(num5);
						num2 = 18;
						continue;
					}
					case 25:
						if (!flag2)
						{
							num2 = 30;
							continue;
						}
						goto IL_01AE;
					case 26:
						tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num7);
						num2 = 15;
						continue;
					case 27:
						goto IL_0221;
					case 28:
						if (num7 < this.ᜇ)
						{
							num2 = 26;
							continue;
						}
						goto IL_0246;
					case 29:
						if (tbiffrecord2 != TBIFFRecord.String)
						{
							num2 = 9;
							continue;
						}
						goto IL_03EA;
					case 30:
						goto IL_02D7;
					case 31:
						goto IL_01D9;
					case 32:
						num2 = 25;
						continue;
					case 33:
					{
						if (num4 >= this.ᜇ)
						{
							num2 = 23;
							continue;
						}
						tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num4);
						num8 = (int)this.ᜈ.ReadInt16(num4 + 2);
						int num6 = this.\u171A(num4);
						int num3 = this.ᜉ(num4);
						bool flag3 = false;
						num2 = 4;
						continue;
					}
					case 34:
						if (A_1 >= this.ᜅ)
						{
							num2 = 1;
							continue;
						}
						return list;
					case 35:
						goto IL_0266;
					case 36:
						if (flag2)
						{
							num2 = 13;
							continue;
						}
						goto IL_0246;
					case 37:
						goto IL_0209;
					case 38:
						goto IL_04F6;
					case 39:
						if (this.ᜈ != null)
						{
							num2 = 40;
							continue;
						}
						return list;
					case 40:
						num2 = 10;
						continue;
					case 41:
					{
						bool flag3;
						if (flag3)
						{
							num2 = 24;
							continue;
						}
						goto IL_0209;
					}
					}
					break;
					IL_01AE:
					list = new List<long>();
					num2 = 39;
					continue;
					IL_01D9:
					num7 = num4 + num8 + 4;
					num2 = 28;
					continue;
					IL_0209:
					num4 = this.ᜃ(num4);
					num2 = 21;
					continue;
					IL_0221:
					num2 = 36;
					continue;
					IL_0246:
					num2 = 41;
					continue;
					IL_0266:
					num2 = 33;
					continue;
					IL_03EA:
					num4 = num7;
					num7 = this.ᜃ(num7);
					tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num7);
					num2 = 38;
					continue;
					IL_04C3:
					num2 = 35;
					continue;
					IL_04F6:
					num2 = 3;
				}
			}
			return list;
			IL_028B:
			return list;
			IL_02D7:
			throw new ArgumentException(RecordTableEnumerator.b("ᝆ⡈㥊ⱌ≎㑐❒ご╖祘㵚ㅜ㹞٠\u1062䕤\u0e66\u1a68䭪\u036cnհ卲ʹᙶᕸቺ\u197c兾", num), RecordTableEnumerator.b("ⅆ╈⩊⩌㱎", num));
			IL_030A:
			return list;
		}
		}
	}

	// Token: 0x0600307D RID: 12413 RVA: 0x001BB604 File Offset: 0x001BA604
	public List<long> ᜀ(int A_0, int A_1, byte A_2, bool A_3, bool A_4, XlsWorkbook A_5)
	{
		switch (0)
		{
		default:
		{
			List<long> list;
			for (;;)
			{
				list = new List<long>();
				int num = 20;
				for (;;)
				{
					TBIFFRecord tbiffrecord2;
					bool flag;
					int num2;
					int num6;
					bool flag2;
					switch (num)
					{
					case 0:
					{
						TBIFFRecord tbiffrecord = tbiffrecord2;
						num = 14;
						continue;
					}
					case 1:
						goto IL_00E6;
					case 2:
						goto IL_02A4;
					case 3:
						goto IL_0387;
					case 4:
					{
						if (true)
						{
						}
						spr\u249B spr_u249B;
						flag = spr_u249B.ᜄ() == A_2;
						goto IL_03F4;
					}
					case 5:
						if (num2 < this.ᜇ)
						{
							num = 10;
							continue;
						}
						goto IL_0176;
					case 6:
						goto IL_02A4;
					case 7:
						num = 17;
						continue;
					case 8:
						if (tbiffrecord2 != TBIFFRecord.Array)
						{
							num = 3;
							continue;
						}
						goto IL_01BC;
					case 9:
						goto IL_00E6;
					case 10:
						tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
						num = 9;
						continue;
					case 11:
						goto IL_01B7;
					case 12:
					{
						int num4;
						int num5;
						long num3 = sprṔ.ᜀ(num4 + 1, num5 + 1);
						list.Add(num3);
						num = 35;
						continue;
					}
					case 13:
						num = 25;
						continue;
					case 14:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.Formula)
						{
							num = 16;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02A4;
						default:
						{
							if (false)
							{
							}
							int num7;
							num2 = num6 + num7 + 4;
							num = 5;
							continue;
						}
						}
						break;
					}
					case 15:
						flag = false;
						goto IL_03F4;
					case 16:
						num = 24;
						continue;
					case 17:
						if (A_0 > this.ᜆ)
						{
							num = 11;
							continue;
						}
						num6 = this.ᜀ(A_0, out flag2);
						num = 2;
						continue;
					case 18:
						num = 4;
						continue;
					case 19:
						goto IL_0176;
					case 20:
						if (this.ᜈ != null)
						{
							num = 27;
							continue;
						}
						return list;
					case 21:
						if (this.ᜇ > 0)
						{
							num = 13;
							continue;
						}
						return list;
					case 22:
						if (flag2)
						{
							num = 12;
							continue;
						}
						goto IL_01E8;
					case 23:
						if (num2 < this.ᜇ)
						{
							num = 28;
							continue;
						}
						goto IL_0387;
					case 24:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.BoolErr)
						{
							num = 36;
							continue;
						}
						goto IL_0176;
					}
					case 25:
						if (A_1 >= this.ᜅ)
						{
							num = 7;
							continue;
						}
						return list;
					case 26:
						goto IL_0176;
					case 27:
						num = 21;
						continue;
					case 28:
						num = 8;
						continue;
					case 29:
					{
						spr\u249B spr_u249B;
						if (spr_u249B.ᜂ() == A_3)
						{
							num = 18;
							continue;
						}
						num = 15;
						continue;
					}
					case 30:
					{
						int num4;
						if (num4 <= A_1)
						{
							num = 0;
							continue;
						}
						return list;
					}
					case 31:
					{
						if (num6 >= this.ᜇ)
						{
							num = 34;
							continue;
						}
						tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num6);
						int num7 = (int)this.ᜈ.ReadInt16(num6 + 2);
						int num5 = this.\u171A(num6);
						int num4 = this.ᜉ(num6);
						flag2 = false;
						num = 30;
						continue;
					}
					case 32:
						goto IL_01E8;
					case 33:
						if (tbiffrecord2 != TBIFFRecord.String)
						{
							num = 19;
							continue;
						}
						goto IL_01BC;
					case 34:
						goto IL_02C8;
					case 35:
						if (!A_4)
						{
							num = 32;
							continue;
						}
						return list;
					case 36:
					{
						spr\u249B spr_u249B = (spr\u249B)spr\u175E.ᜀ(this.ᜈ, num6, this.ᜆ());
						num = 29;
						continue;
					}
					}
					break;
					IL_00E6:
					num = 23;
					continue;
					IL_0176:
					num = 22;
					continue;
					IL_01BC:
					num6 = num2;
					num2 = this.ᜃ(num2);
					tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 1;
					continue;
					IL_01E8:
					num6 = this.ᜃ(num6);
					num = 6;
					continue;
					IL_02A4:
					num = 31;
					continue;
					IL_0387:
					num = 33;
					continue;
					IL_03F4:
					flag2 = flag;
					num = 26;
				}
			}
			IL_01B7:
			return list;
			IL_02C8:
			return list;
		}
		}
	}

	// Token: 0x0600307E RID: 12414 RVA: 0x001BBA60 File Offset: 0x001BAA60
	public void ᜀ(Dictionary<int, object> A_0, List<long> A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
					goto IL_00F4;
				case 1:
					if (this.ᜇ <= 0)
					{
						num = 0;
						continue;
					}
					goto IL_01C4;
				case 2:
					goto IL_00F9;
				case 3:
				{
					int num2;
					if (A_0.ContainsKey(num2))
					{
						num = 12;
						continue;
					}
					goto IL_00F9;
				}
				case 5:
					num = 6;
					continue;
				case 6:
					if (A_0.Count != 0)
					{
						num = 7;
						continue;
					}
					return;
				case 7:
					num = 1;
					continue;
				case 8:
				{
					int num2 = spr\u1C7C.ᜂ(this.ᜈ, num3, this.ᜆ());
					num = 3;
					continue;
				}
				case 9:
					goto IL_019E;
				case 10:
					return;
				case 11:
					if (true)
					{
					}
					goto IL_019E;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C4;
					default:
					{
						if (false)
						{
						}
						int num4 = this.\u171A(num3) + 1;
						int num5 = this.ᜉ(num3) + 1;
						A_1.Add(sprṔ.ᜀ(num5, num4));
						num = 2;
						continue;
					}
					}
					break;
				case 13:
				{
					if (num3 >= this.ᜇ)
					{
						num = 10;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num = 14;
					continue;
				}
				case 14:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.LabelSST)
					{
						num = 8;
						continue;
					}
					goto IL_00F9;
				}
				}
				if (A_0 != null)
				{
					num = 5;
					continue;
				}
				break;
				IL_00F9:
				num3 = this.ᜃ(num3);
				num = 11;
				continue;
				IL_019E:
				num = 13;
				continue;
				IL_01C4:
				num3 = 0;
				num = 9;
			}
			IL_00F4:
			return;
		}
		}
	}

	// Token: 0x0600307F RID: 12415 RVA: 0x001BBC44 File Offset: 0x001BAC44
	public int \u1717(int A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				num = 10;
				continue;
			case 2:
				if (A_0 < this.ᜇ)
				{
					num = 9;
					continue;
				}
				return A_0;
			case 3:
			{
				TBIFFRecord tbiffrecord;
				if (tbiffrecord != TBIFFRecord.String)
				{
					num = 4;
					continue;
				}
				goto IL_00FA;
			}
			case 4:
				return A_0;
			case 6:
				goto IL_00FA;
			case 7:
			{
				TBIFFRecord tbiffrecord = TBIFFRecord.Unknown;
				num = 6;
				continue;
			}
			case 8:
				if (A_0 < this.ᜇ)
				{
					num = 1;
					continue;
				}
				return A_0;
			case 9:
			{
				TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			}
			case 10:
			{
				TBIFFRecord tbiffrecord;
				if (tbiffrecord != TBIFFRecord.Array)
				{
					num = 0;
					continue;
				}
				goto IL_00FA;
			}
			}
			if (A_0 < this.ᜇ)
			{
				if (true)
				{
				}
				num = 7;
				continue;
			}
			break;
			IL_00FA:
			int num2 = (int)this.ᜈ.ReadInt16(A_0 + 2);
			A_0 += 4 + num2;
			num = 2;
		}
		return A_0;
	}

	// Token: 0x06003080 RID: 12416 RVA: 0x001BBD88 File Offset: 0x001BAD88
	public void ᜀ(Dictionary<int, int> A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 10;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					if (num2 >= this.ᜇ)
					{
						num = 17;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 3;
					continue;
				}
				case 1:
					goto IL_0176;
				case 2:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num = 12;
						continue;
					}
					goto IL_008A;
				}
				case 3:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.MulRK)
					{
						num = 16;
						continue;
					}
					goto IL_023F;
				}
				case 4:
				{
					int num3 = (int)this.ᜀ(num2, false);
					num = 13;
					continue;
				}
				case 5:
					return;
				case 6:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.MulBlank)
					{
						num = 8;
						continue;
					}
					num = 2;
					continue;
				}
				case 7:
				{
					int num4;
					int num5;
					if (A_0.TryGetValue(num4, out num5))
					{
						num = 11;
						continue;
					}
					goto IL_0245;
				}
				case 8:
					goto IL_01C3;
				case 9:
					goto IL_01C5;
				case 11:
				{
					int num5;
					this.ᜀ((ushort)num5);
					num = 1;
					continue;
				}
				case 12:
					num = 19;
					continue;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num3;
						int num5;
						if (A_0.TryGetValue(num3, out num5))
						{
							num = 15;
							continue;
						}
						goto IL_008A;
					}
					}
					break;
				case 14:
					goto IL_01C5;
				case 15:
				{
					int num5;
					this.ᜀ(num2, (ushort)num5);
					num = 18;
					continue;
				}
				case 16:
					num = 6;
					continue;
				case 17:
				{
					int num4 = (int)this.ᜇ();
					num = 7;
					continue;
				}
				case 18:
					goto IL_008A;
				case 19:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.String)
					{
						num = 4;
						continue;
					}
					goto IL_008A;
				}
				}
				IL_0070:
				if (this.ᜇ <= 0)
				{
					num = 5;
					continue;
				}
				num2 = 0;
				num = 14;
				continue;
				goto IL_0070;
				IL_008A:
				num2 = this.ᜃ(num2);
				num = 9;
				continue;
				IL_01C5:
				num = 0;
			}
			return;
			IL_0176:
			goto IL_0245;
			IL_01C3:
			IL_023F:
			throw new NotImplementedException();
			IL_0245:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003081 RID: 12417 RVA: 0x001BBFE4 File Offset: 0x001BAFE4
	public void ᜀ(int[] A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 11;
			for (;;)
			{
				int num2;
				TBIFFRecord tbiffrecord;
				switch (num)
				{
				case 0:
					goto IL_0128;
				case 1:
					goto IL_00FF;
				case 2:
					if (true)
					{
					}
					if (num2 >= this.ᜇ)
					{
						num = 0;
						continue;
					}
					tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 8;
					continue;
				case 3:
					goto IL_0173;
				case 4:
					if (tbiffrecord != TBIFFRecord.String)
					{
						num = 5;
						continue;
					}
					goto IL_00C3;
				case 5:
				{
					int num3 = (int)this.ᜀ(num2, false);
					num3 = A_0[num3];
					this.ᜀ(num2, (ushort)num3);
					num = 7;
					continue;
				}
				case 6:
					return;
				case 7:
					goto IL_00C3;
				case 8:
					goto IL_018E;
				case 9:
					num = 12;
					continue;
				case 10:
					num = 4;
					continue;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018E;
					default:
						if (false)
						{
						}
						if (tbiffrecord == TBIFFRecord.MulBlank)
						{
							num = 3;
							continue;
						}
						num = 13;
						continue;
					}
					break;
				case 13:
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num = 10;
						continue;
					}
					goto IL_00C3;
				case 14:
					goto IL_00FF;
				}
				if (this.ᜇ <= 0)
				{
					num = 6;
					continue;
				}
				num2 = 0;
				num = 1;
				continue;
				IL_00C3:
				num2 = this.ᜃ(num2);
				num = 14;
				continue;
				IL_00FF:
				num = 2;
				continue;
				IL_018E:
				if (tbiffrecord == TBIFFRecord.MulRK)
				{
					goto IL_01A4;
				}
				num = 9;
			}
			return;
			IL_0128:
			int num4 = (int)this.ᜇ();
			this.ᜀ((ushort)A_0[num4]);
			return;
			IL_0173:
			IL_01A4:
			throw new NotImplementedException();
		}
		}
	}

	// Token: 0x06003082 RID: 12418 RVA: 0x001BC1AC File Offset: 0x001BB1AC
	public void ᜈ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 9;
				for (;;)
				{
					TBIFFRecord tbiffrecord;
					int num4;
					switch (num2)
					{
					case 0:
						if (tbiffrecord == TBIFFRecord.String)
						{
							goto IL_0050;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B5;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
					{
						ushort num3 = this.ᜀ(num, false);
						num2 = 6;
						continue;
					}
					case 2:
						goto IL_00B5;
					case 3:
						if (num >= this.ᜇ)
						{
							num2 = 8;
							continue;
						}
						tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num4 = (int)this.ᜈ.ReadInt16(num + 2);
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 4:
						this.ᜀ(num, (ushort)A_1);
						num2 = 7;
						continue;
					case 5:
						num2 = 0;
						continue;
					case 6:
					{
						ushort num3;
						if ((int)num3 >= A_0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0050;
					}
					case 7:
						goto IL_0050;
					case 8:
						return;
					case 9:
						goto IL_00CB;
					case 10:
						goto IL_00CB;
					}
					break;
					IL_0050:
					num += num4 + 4;
					num2 = 10;
					continue;
					IL_00CB:
					num2 = 3;
					continue;
					IL_00B5:
					if (tbiffrecord == TBIFFRecord.Array)
					{
						goto IL_0050;
					}
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06003083 RID: 12419 RVA: 0x001BC310 File Offset: 0x001BB310
	public void ᜀ(Dictionary<int, int> A_0, spr\u202C A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				int num4;
				int num6;
				switch (num2)
				{
				case 0:
				{
					int num3 = spr\u1C7C.ᜂ(this.ᜈ, num4, this.ᜆ());
					num2 = 10;
					continue;
				}
				case 1:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.LabelSST)
					{
						num2 = 0;
						continue;
					}
					goto IL_0130;
				}
				case 2:
				{
					int num5;
					int num3 = num5;
					spr\u1C7C.ᜀ(this.ᜈ, num4, num3, this.ᜆ());
					A_1(num3);
					num2 = 11;
					continue;
				}
				case 3:
				{
					if (num4 >= this.ᜇ)
					{
						num2 = 6;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num4);
					num6 = (int)this.ᜈ.ReadInt16(num4 + 2);
					num2 = 1;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0125;
					}
					break;
				case 6:
					return;
				case 7:
					if (A_0.Count == 0)
					{
						num2 = 5;
						continue;
					}
					num4 = 0;
					num2 = 9;
					continue;
				case 8:
					goto IL_0076;
				case 9:
					goto IL_0193;
				case 10:
				{
					int num3;
					int num5;
					if (A_0.TryGetValue(num3, out num5))
					{
						num2 = 2;
						continue;
					}
					goto IL_0130;
				}
				case 11:
					if (true)
					{
					}
					goto IL_0130;
				case 12:
					goto IL_0193;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
				IL_0130:
				num4 += num6 + 4;
				num2 = 12;
				continue;
				IL_0193:
				num2 = 3;
			}
			IL_0076:
			throw new ArgumentNullException(RecordTableEnumerator.b("刵儷夹䠻欽〿♁╃㉅ⵇ⹉Ջ⁍㑏㝑ⱓ㍕⭗", num));
			IL_0125:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06003084 RID: 12420 RVA: 0x001BC4E8 File Offset: 0x001BB4E8
	public void ᜀ(short A_0, short A_1, BiffRecordRaw A_2, int A_3)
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
		this.ᜅ(this.ᜇ + 4 + (int)A_1, A_3);
		this.ᜈ.WriteInt16(this.ᜇ, A_0);
		this.ᜇ += 2;
		this.ᜈ.WriteInt16(this.ᜇ, A_1);
		this.ᜇ += 2;
		A_2.InfillInternalData(this.ᜈ, this.ᜇ, this.ᜆ());
		this.ᜇ += (int)A_1;
	}

	// Token: 0x06003085 RID: 12421 RVA: 0x001BC59C File Offset: 0x001BB59C
	[CLSCompliant(false)]
	public void ᜀ(short A_0, short A_1, byte[] A_2, int A_3)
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
		this.ᜅ(this.ᜇ + 4 + (int)A_1, A_3);
		this.ᜈ.WriteInt16(this.ᜇ, A_0);
		this.ᜇ += 2;
		this.ᜈ.WriteInt16(this.ᜇ, A_1);
		this.ᜇ += 2;
		this.ᜈ.WriteBytes(this.ᜇ, A_2, 0, (int)A_1);
		this.ᜇ += (int)A_1;
	}

	// Token: 0x06003086 RID: 12422 RVA: 0x001BC64C File Offset: 0x001BB64C
	public void ᜀ(int A_0, byte[] A_1, int A_2)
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
		this.ᜅ(this.ᜇ + A_0, A_2);
		this.ᜈ.WriteBytes(this.ᜇ, A_1, 0, A_0);
		this.ᜇ += A_0;
	}

	// Token: 0x06003087 RID: 12423 RVA: 0x001BC6B8 File Offset: 0x001BB6B8
	public void ᜀ(int A_0, int A_1, byte[] A_2, int A_3)
	{
		if (true)
		{
		}
		this.ᜅ(this.ᜇ + A_1, A_3);
		bool flag;
		int num = this.ᜀ(A_0, out flag);
		if (!flag)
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
				this.ᜈ.MoveMemory(num + A_1, num, this.ᜇ - num);
				this.ᜈ.WriteBytes(num, A_2, 0, A_1);
				this.ᜇ += A_1;
				return;
			}
		}
		this.ᜄ(num);
		this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x06003088 RID: 12424 RVA: 0x001BC75C File Offset: 0x001BB75C
	[CLSCompliant(false)]
	public void ᜀ(BiffRecordRaw[] A_0, byte[] A_1, bool A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_0.Length;
				int num2 = 0;
				int num3 = 0;
				int num4 = 7;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						return;
					case 1:
					{
						int num5;
						if (num5 >= num)
						{
							num4 = 0;
							continue;
						}
						BiffRecordRaw biffRecordRaw = A_0[num5];
						this.ᜀ((short)biffRecordRaw.RecordCode, (short)biffRecordRaw.GetStoreSize(this.ᜆ()), biffRecordRaw, A_3);
						num5++;
						num4 = 3;
						continue;
					}
					case 2:
					{
						this.ᜅ(this.ᜇ + num2, A_3);
						int num5 = 0;
						num4 = 4;
						continue;
					}
					case 3:
						IL_0082:
						goto IL_00DE;
					case 4:
						goto IL_00DE;
					case 5:
						if (true)
						{
						}
						goto IL_011C;
					case 6:
					{
						if (num3 >= num)
						{
							num4 = 2;
							continue;
						}
						BiffRecordRaw biffRecordRaw2 = A_0[num3];
						num2 += 4 + biffRecordRaw2.GetStoreSize(this.ᜆ());
						num3++;
						num4 = 5;
						continue;
					}
					case 7:
						goto IL_011C;
					}
					break;
					IL_00DE:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						if (false)
						{
						}
						num4 = 1;
						continue;
					}
					IL_011C:
					num4 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x001BC8A8 File Offset: 0x001BB8A8
	public void ᜀ(bool A_0, int A_1)
	{
		switch (0)
		{
		default:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num = 2;
				int num2;
				sprᲀ sprᲀ;
				sprᨾ sprᨾ;
				List<int> list;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						return;
					case 3:
						if (num2 == 0)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						goto IL_00B5;
					}
					if (!this.ᜏ())
					{
						num = 1;
					}
					else
					{
						sprᲀ = (sprᲀ)spr\u175E.ᜀ(TBIFFRecord.MulBlank);
						sprᨾ = (sprᨾ)spr\u175E.ᜀ(TBIFFRecord.MulRK);
						list = this.ᜀ(sprᲀ, sprᨾ, out num2);
						num = 3;
					}
				}
				return;
				IL_00B5:
				this.ᜅ(this.ᜇ + num2, A_1);
				this.ᜀ(list, num2, sprᲀ, sprᨾ, A_0);
				this.ᜈ(false);
				this.ᜆ(true);
				this.ᜊ = -1;
				this.ᜋ = -1;
				return;
			}
			}
			return;
		}
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x001BC9A0 File Offset: 0x001BB9A0
	public void \u171B()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					goto IL_0067;
				case 2:
					if (this.ᜤ())
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005E;
						}
						goto Block_2;
					}
					IL_005E:
					num = 1;
					continue;
				}
				if (this.ᜇ <= 0)
				{
					break;
				}
				num = 0;
			}
			return;
			IL_0067:
			return;
			Block_2:
			if (false)
			{
			}
			sprᱧ.ᜂ ᜂ = new sprᱧ.ᜂ();
			ᜂ.ᜁ = 0;
			sprᱧ.ᜀ ᜀ = new sprᱧ.ᜀ(this.ᜁ);
			sprᱧ.ᜀ ᜀ2 = new sprᱧ.ᜀ(this.ᜀ);
			sprᱧ.ᜀ ᜀ3 = new sprᱧ.ᜀ(this.ᜂ);
			this.ᜀ(ᜀ, ᜀ2, ᜀ3, ᜂ);
			this.ᜇ = ᜂ.ᜁ;
			this.ᜆ(false);
			return;
		}
		}
	}

	// Token: 0x0600308B RID: 12427 RVA: 0x001BCA90 File Offset: 0x001BBA90
	public bool ᜀ(SSTDictionary A_0, ref Dictionary<long, spr\u1DE2> A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			for (;;)
			{
				List<int> list;
				int num4;
				bool flag;
				int count;
				int num6;
				int num7;
				int num8;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (num3 < 0)
					{
						num2 = 13;
						continue;
					}
					num4 = list[num3];
					this.ᜄ(num4);
					num3--;
					num2 = 5;
					continue;
				}
				case 1:
					flag = false;
					num2 = 33;
					continue;
				case 2:
					goto IL_0341;
				case 3:
					goto IL_040C;
				case 4:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord <= TBIFFRecord.MulBlank)
					{
						num2 = 8;
						continue;
					}
					num2 = 28;
					continue;
				}
				case 5:
					goto IL_028B;
				case 6:
					if (true)
					{
					}
					goto IL_019A;
				case 7:
					num2 = 32;
					continue;
				case 8:
					num2 = 20;
					continue;
				case 9:
					goto IL_040C;
				case 11:
					goto IL_00C6;
				case 12:
					if (count > 0)
					{
						num2 = 27;
						continue;
					}
					return flag;
				case 13:
					return flag;
				case 14:
					num2 = 9;
					continue;
				case 15:
					A_1 = new Dictionary<long, spr\u1DE2>();
					num2 = 25;
					continue;
				case 16:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.SharedFormula2)
					{
						num2 = 29;
						continue;
					}
					list.Add(num4);
					num2 = 30;
					continue;
				}
				case 17:
					goto IL_028B;
				case 18:
					num2 = 16;
					continue;
				case 19:
				{
					if (num4 < 0)
					{
						num2 = 1;
						continue;
					}
					int num5 = this.ᜈ.ReadInt32(num4);
					TBIFFRecord tbiffrecord2 = (TBIFFRecord)(num5 & 65535);
					num6 = num5 >> 16;
					TBIFFRecord tbiffrecord = tbiffrecord2;
					num2 = 4;
					continue;
				}
				case 20:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 7;
						continue;
					}
					num7 = this.\u171A(num4);
					num8 = this.ᜉ(num4);
					num2 = 24;
					continue;
				}
				case 21:
					goto IL_040C;
				case 22:
					goto IL_040C;
				case 23:
					goto IL_0341;
				case 24:
					goto IL_040C;
				case 25:
					goto IL_00CB;
				case 26:
					if (num4 >= this.ᜇ)
					{
						num2 = 6;
						continue;
					}
					num2 = 19;
					continue;
				case 27:
				{
					int num3 = count - 1;
					num2 = 17;
					continue;
				}
				case 28:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.LabelSST)
					{
						num2 = 18;
						continue;
					}
					int num9 = this.ᜈ.ReadInt32(num4 + 6 + 4);
					A_0.AddIncrease(num9);
					num2 = 22;
					continue;
				}
				case 29:
					num2 = 3;
					continue;
				case 30:
					if (A_1 == null)
					{
						num2 = 15;
						continue;
					}
					goto IL_00CB;
				case 31:
					goto IL_040C;
				case 32:
				{
					TBIFFRecord tbiffrecord;
					switch (tbiffrecord)
					{
					case TBIFFRecord.MulRK:
					case TBIFFRecord.MulBlank:
						this.ᜉ |= sprᱧ.StorageOptions.HasMultiRKBlank;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C6;
						default:
							if (false)
							{
							}
							num2 = 31;
							continue;
						}
						break;
					default:
						num2 = 14;
						continue;
					}
					break;
				}
				case 33:
					goto IL_019A;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num7 = -1;
				num8 = -1;
				num4 = 0;
				list = new List<int>();
				flag = true;
				num2 = 2;
				continue;
				IL_00CB:
				spr\u1DE2 spr_u1DE = (spr\u1DE2)spr\u175E.ᜀ(this.ᜈ, num4, this.ᜆ());
				long num10 = sprṔ.ᜀ(num8, num7);
				A_1.Add(num10, spr_u1DE);
				num2 = 21;
				continue;
				IL_019A:
				count = list.Count;
				num2 = 12;
				continue;
				IL_028B:
				num2 = 0;
				continue;
				IL_0341:
				num2 = 26;
				continue;
				IL_040C:
				num4 += num6 + 4;
				num2 = 23;
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽㌿㙁", num));
		}
		}
	}

	// Token: 0x0600308C RID: 12428 RVA: 0x001BCEC4 File Offset: 0x001BBEC4
	[CLSCompliant(false)]
	internal void ᜀ(spr\u20BA A_0, bool A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0049;
				default:
					goto IL_0067;
				}
				break;
			case 1:
				this.ᜅ = (int)A_0.ᜌ();
				this.ᜆ = (int)A_0.ᜀ();
				goto IL_0049;
			}
			if (A_1)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			goto IL_0079;
			IL_0049:
			num = 0;
		}
		IL_0067:
		if (false)
		{
		}
		IL_0079:
		this.\u1712 = (spr\u20BA.OptionFlags)A_0.ᜊ();
		this.ᜑ = A_0.ᜏ();
		this.\u1713 = A_0.ᜑ();
	}

	// Token: 0x0600308D RID: 12429 RVA: 0x001BCF70 File Offset: 0x001BBF70
	[CLSCompliant(false)]
	internal spr\u20BA ᜀ(XlsWorkbook A_0)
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
		spr\u20BA spr_u20BA = (spr\u20BA)spr\u175E.ᜀ(TBIFFRecord.Row);
		spr_u20BA.ᜅ((ushort)Math.Max(0, this.ᜅ));
		spr_u20BA.ᜀ((ushort)Math.Max(0, this.ᜆ));
		spr_u20BA.ᜄ(this.ᜑ);
		spr_u20BA.ᜀ((int)this.\u1712);
		spr_u20BA.ᜃ(((int)this.\u1713 > A_0.MaxXFCount) ? ((ushort)A_0.DefaultXFIndex) : this.\u1713);
		return spr_u20BA;
	}

	// Token: 0x0600308E RID: 12430 RVA: 0x001BD024 File Offset: 0x001BC024
	public void ᜀ(sprᱧ A_0)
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
		this.ᜑ = A_0.ᜑ;
		this.\u1712 = A_0.\u1712;
		this.\u1713 = A_0.ᜇ();
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x001BD084 File Offset: 0x001BC084
	public void ᜢ()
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
		this.\u1712 = spr\u20BA.OptionFlags.ShowOutlineGroups;
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x001BD0CC File Offset: 0x001BC0CC
	public void ᜇ(int A_0, int A_1)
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
		this.ᜅ = ((this.ᜇ == 0 || this.ᜅ < 0) ? A_0 : (this.ᜅ = Math.Min(this.ᜅ, A_0)));
		this.ᜆ = Math.Max(A_1, this.ᜆ);
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x001BD150 File Offset: 0x001BC150
	public void ᜀ(int A_0, int A_1, ExcelVersion A_2)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00CE;
			case 1:
				goto IL_0060;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0060;
				}
				if (false)
				{
				}
				goto IL_00BC;
			case 3:
				num = 5;
				continue;
			case 4:
				goto IL_00FF;
			case 5:
				if (A_0 != 4)
				{
					num = 9;
					continue;
				}
				this.ᜁ();
				num = 2;
				continue;
			case 7:
				num = 4;
				continue;
			case 8:
				if (A_0 != 8)
				{
					if (true)
					{
					}
					num = 7;
					continue;
				}
				this.ᜇ(A_1);
				num = 1;
				continue;
			case 9:
				num = 8;
				continue;
			}
			if (this.\u1712() != A_0)
			{
				num = 3;
				continue;
			}
			break;
			IL_00BC:
			this.ᜌ = A_2;
			num = 0;
			continue;
			IL_0060:
			goto IL_00BC;
		}
		IL_00CE:
		return;
		IL_00FF:
		throw new NotSupportedException();
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x001BD260 File Offset: 0x001BC260
	public int \u171C(int A_0)
	{
		bool flag;
		bool flag2;
		int num = this.ᜀ(A_0, out flag, out flag2, true);
		if (flag)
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
				return (int)this.ᜀ(num, flag2);
			}
		}
		return int.MinValue;
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x001BD2BC File Offset: 0x001BC2BC
	public void ᜀ(SSTDictionary A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0057:
				int num = 0;
				int num2 = 253;
				int num3 = 1;
				for (;;)
				{
					int num6;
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
						{
							int num4 = spr\u1C7C.ᜂ(this.ᜈ, num, this.ᜆ());
							A_0.AddIncrease(num4);
							num3 = 5;
							continue;
						}
						case 1:
							goto IL_00E9;
						case 2:
							return;
						case 3:
							goto IL_00E9;
						case 4:
						{
							int num5;
							if (num5 == num2)
							{
								num3 = 0;
								continue;
							}
							goto IL_0074;
						}
						case 5:
							goto IL_0074;
						case 6:
						{
							if (num >= this.ᜇ)
							{
								num3 = 2;
								continue;
							}
							int num5 = (int)this.ᜈ.ReadInt16(num);
							num6 = (int)this.ᜈ.ReadInt16(num + 2);
							num3 = 4;
							continue;
						}
						}
						goto IL_0057;
						IL_00E9:
						num3 = 6;
						continue;
					}
					IL_0074:
					num += num6 + 4;
					num3 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x001BD3D8 File Offset: 0x001BC3D8
	public void ᜀ(ExcelVersion A_0, int A_1)
	{
		int num = 0;
		int num2 = 5;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				goto IL_00E9;
			case 2:
				goto IL_00AE;
			case 3:
				goto IL_00DC;
			case 4:
				goto IL_00AE;
			case 6:
				switch (A_0)
				{
				case ExcelVersion.Version97to2003:
					this.ᜁ();
					goto IL_0071;
				case ExcelVersion.Version2007:
				case ExcelVersion.Version2010:
					this.ᜇ(A_1);
					num2 = 2;
					continue;
				default:
					num2 = 0;
					continue;
				}
				break;
			case 7:
				num2 = 6;
				continue;
			}
			if (this.ᜆ() != A_0)
			{
				num2 = 7;
				continue;
			}
			break;
			IL_0071:
			num2 = 4;
			continue;
			IL_00AE:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0071;
			default:
				if (false)
				{
				}
				this.ᜌ = A_0;
				num2 = 3;
				break;
			}
		}
		IL_00DC:
		return;
		IL_00E9:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䀵崷䠹伻圽⼿ⱁ", num));
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x001BD4E8 File Offset: 0x001BC4E8
	private void ᜂ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0055:
				this.ᜅ = -1;
				this.ᜆ = -1;
				int num = 0;
				for (;;)
				{
					int num2 = 11;
					for (;;)
					{
						int num4;
						switch (num2)
						{
						case 0:
							num2 = 9;
							continue;
						case 1:
						{
							TBIFFRecord tbiffrecord;
							if (tbiffrecord != TBIFFRecord.MulRK)
							{
								num2 = 8;
								continue;
							}
							goto IL_0070;
						}
						case 2:
						{
							TBIFFRecord tbiffrecord;
							if (tbiffrecord == TBIFFRecord.MulBlank)
							{
								num2 = 10;
								continue;
							}
							goto IL_0175;
						}
						case 3:
						{
							if (num >= this.ᜇ)
							{
								num2 = 5;
								continue;
							}
							short num3 = this.ᜈ.ReadInt16(num);
							TBIFFRecord tbiffrecord = (TBIFFRecord)num3;
							num4 = (int)this.ᜈ.ReadInt16(num + 2);
							int num5 = this.ᜉ(num);
							num2 = 7;
							continue;
						}
						case 4:
							goto IL_00E7;
						case 5:
							goto IL_0108;
						case 6:
							goto IL_0175;
						case 7:
						{
							TBIFFRecord tbiffrecord;
							if (tbiffrecord != TBIFFRecord.Array)
							{
								num2 = 0;
								continue;
							}
							goto IL_0175;
						}
						case 8:
							num2 = 2;
							continue;
						case 9:
						{
							TBIFFRecord tbiffrecord;
							if (tbiffrecord != TBIFFRecord.String)
							{
								num2 = 12;
								continue;
							}
							goto IL_0175;
						}
						case 10:
							goto IL_0070;
						case 11:
							goto IL_00E7;
						case 12:
						{
							int num5;
							this.ᜆ(num5);
							num2 = 1;
							continue;
						}
						}
						goto IL_0055;
						IL_0070:
						int num6 = (int)this.ᜈ.ReadInt16(num + num4 + 4 - 2);
						this.ᜆ(num6);
						num2 = 6;
						continue;
						IL_00E7:
						num2 = 3;
						continue;
						IL_0175:
						num += num4 + 4;
						num2 = 4;
					}
					IL_0108:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_011E;
					}
				}
			}
			IL_011E:
			if (false)
			{
			}
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x001BD6BC File Offset: 0x001BC6BC
	public void ᜀ(sprᱧ.ᜃ A_0, object A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0036;
				case 1:
					goto IL_003E;
				case 2:
					goto IL_0036;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003E;
					default:
						goto IL_009F;
					}
					break;
				}
				break;
				IL_0036:
				num2 = 1;
				continue;
				IL_003E:
				if (num >= this.ᜇ)
				{
					num2 = 3;
				}
				else
				{
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
					int num3 = (int)this.ᜈ.ReadInt16(num + 2);
					A_0(tbiffrecord, num, A_1);
					num += num3 + 4;
					num2 = 2;
				}
			}
		}
		IL_009F:
		if (false)
		{
		}
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x001BD770 File Offset: 0x001BC770
	public void ᜀ(TBIFFRecord A_0, int A_1, object A_2)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 == TBIFFRecord.Array)
				{
					num = 4;
					continue;
				}
				return;
			case 2:
				return;
			case 3:
				num = 0;
				continue;
			case 4:
				goto IL_0060;
			}
			IL_0024:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0024;
			default:
				if (false)
				{
				}
				if (A_0 != TBIFFRecord.Formula)
				{
					num = 3;
					continue;
				}
				break;
			}
			IL_0060:
			spr᥌ spr᥌ = spr\u175E.ᜀ(this.ᜈ, A_1, this.ᜆ()) as spr᥌;
			FormulaUtil.ᜀ(spr᥌.ᜀ(), (bool[])A_2);
			num = 2;
		}
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x001BD834 File Offset: 0x001BC834
	public void ᜁ(TBIFFRecord A_0, int A_1, object A_2)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 == TBIFFRecord.Array)
				{
					num = 2;
					continue;
				}
				return;
			case 2:
				goto IL_0060;
			case 3:
				return;
			case 4:
				num = 0;
				continue;
			}
			IL_0024:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0024;
			default:
				if (false)
				{
				}
				if (A_0 != TBIFFRecord.Formula)
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				break;
			}
			IL_0060:
			spr᥌ spr᥌ = spr\u175E.ᜀ(this.ᜈ, A_1, this.ᜆ()) as spr᥌;
			Ptg[] array = spr᥌.ᜀ();
			FormulaUtil.ᜀ(array, (int[])A_2);
			num = 3;
		}
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x001BD8FC File Offset: 0x001BC8FC
	internal void ᜁ(IntPtr A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				this.ᜈ = spr\u17FF.ᜀ(A_0);
				num = 1;
				continue;
			}
			IL_001C:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_001C;
			default:
				if (false)
				{
				}
				if (this.ᜈ != null)
				{
					return;
				}
				num = 2;
				break;
			}
		}
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x001BD97C File Offset: 0x001BC97C
	public void ᜀ(bool[] A_0)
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
		this.ᜀ(new sprᱧ.ᜃ(this.ᜀ), A_0);
	}

	// Token: 0x0600309B RID: 12443 RVA: 0x001BD9CC File Offset: 0x001BC9CC
	public void ᜀ(int[] A_0)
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
		this.ᜀ(new sprᱧ.ᜃ(this.ᜁ), A_0);
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x001BDA1C File Offset: 0x001BCA1C
	public int ᜀ(TBIFFRecord A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			int num2;
			for (;;)
			{
				TBIFFRecord tbiffrecord;
				int num3;
				int num4;
				switch (num)
				{
				case 0:
					num = 25;
					continue;
				case 1:
					goto IL_021D;
				case 2:
					if (tbiffrecord != A_0)
					{
						num = 14;
						continue;
					}
					goto IL_021D;
				case 3:
					this.ᜊ = num2;
					this.ᜋ = num3;
					num = 31;
					continue;
				case 5:
					goto IL_0149;
				case 6:
					if (tbiffrecord != TBIFFRecord.String)
					{
						num = 8;
						continue;
					}
					goto IL_0149;
				case 7:
					num = 9;
					continue;
				case 8:
					num = 10;
					continue;
				case 9:
					num4 = this.ᜉ(num3);
					goto IL_02D6;
				case 10:
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num = 16;
						continue;
					}
					goto IL_0149;
				case 11:
					goto IL_0293;
				case 12:
					goto IL_02BC;
				case 13:
					num = 22;
					continue;
				case 14:
					num3 = this.ᜃ(num3);
					num = 27;
					continue;
				case 15:
					goto IL_021D;
				case 16:
					num2 = this.ᜉ(num3);
					num = 5;
					continue;
				case 17:
					num = 32;
					continue;
				case 18:
					goto IL_01DF;
				case 19:
					goto IL_0149;
				case 20:
					num2 = A_2 + 1;
					num = 1;
					continue;
				case 21:
					num2 = A_2 + 1;
					num = 18;
					continue;
				case 22:
				{
					if (A_2 > this.ᜆ)
					{
						num = 11;
						continue;
					}
					bool flag;
					num3 = this.ᜀ(A_1, out flag);
					num = 30;
					continue;
				}
				case 23:
					if (num3 >= this.ᜇ)
					{
						num = 21;
						continue;
					}
					goto IL_01DF;
				case 24:
					if (num2 <= A_2)
					{
						num = 17;
						continue;
					}
					return num2;
				case 25:
					if (num3 >= this.ᜇ)
					{
						num = 12;
						continue;
					}
					goto IL_01FD;
				case 26:
					num4 = A_1;
					goto IL_02D6;
				case 27:
					if (num3 >= this.ᜇ)
					{
						num = 20;
						continue;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B3;
					}
					if (false)
					{
					}
					tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num = 6;
					continue;
				case 28:
					if (num2 > A_2)
					{
						num = 15;
						continue;
					}
					num = 2;
					continue;
				case 29:
				{
					bool flag;
					if (!flag)
					{
						num = 7;
						continue;
					}
					num = 26;
					continue;
				}
				case 30:
				{
					bool flag;
					if (!flag)
					{
						num = 0;
						continue;
					}
					goto IL_01FD;
				}
				case 31:
					goto IL_025B;
				case 32:
					if (num3 < this.ᜇ)
					{
						num = 3;
						continue;
					}
					return num2;
				}
				goto IL_00A7;
				IL_00B3:
				num = 13;
				continue;
				IL_00A7:
				if (A_1 <= this.ᜆ)
				{
					goto IL_00B3;
				}
				goto IL_0340;
				IL_0149:
				num = 28;
				continue;
				IL_01DF:
				tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
				num = 19;
				continue;
				IL_01FD:
				num = 29;
				continue;
				IL_021D:
				num = 24;
				continue;
				IL_02D6:
				num2 = num4;
				num = 23;
			}
			IL_025B:
			return num2;
			IL_0293:
			goto IL_0340;
			IL_02BC:
			return A_2 + 1;
			IL_0340:
			return A_2 + 1;
		}
		}
	}

	// Token: 0x0600309D RID: 12445 RVA: 0x001BDD9C File Offset: 0x001BCD9C
	public int ᜉ(int A_0, int A_1)
	{
		int num;
		for (;;)
		{
			bool flag;
			num = this.ᜀ(A_0, out flag);
			int num2 = 0;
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
						continue;
					default:
						if (false)
						{
						}
						if (num >= this.ᜈ())
						{
							num2 = 1;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					num2 = 3;
					continue;
				case 2:
					goto IL_0073;
				case 3:
					goto IL_0087;
				}
				break;
			}
		}
		IL_0073:
		return this.ᜉ(num);
		IL_0087:
		return A_1 + 1;
	}

	// Token: 0x0600309E RID: 12446 RVA: 0x001BDE38 File Offset: 0x001BCE38
	internal void ᜀ(Dictionary<int, object> A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					IL_0177:
					num2 = 7;
					continue;
				case 1:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 0;
						continue;
					}
					goto IL_0071;
				}
				case 3:
					goto IL_00FE;
				case 4:
				{
					if (num3 >= this.ᜇ)
					{
						num2 = 8;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num2 = 1;
					continue;
				}
				case 5:
					goto IL_0135;
				case 6:
					goto IL_0071;
				case 7:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num2 = 6;
						continue;
					}
					goto IL_0135;
				}
				case 8:
					return;
				case 9:
					goto IL_00FE;
				case 10:
					goto IL_006C;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num3 = 0;
				num2 = 9;
				continue;
				IL_0071:
				spr᥌ spr᥌ = (spr᥌)spr\u175E.ᜀ(this.ᜈ, num3, this.ᜆ());
				Ptg[] array = spr᥌.ᜀ();
				this.ᜀ(A_0, array);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0177;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				IL_00FE:
				num2 = 4;
				continue;
				IL_0135:
				num3 = this.ᜃ(num3);
				num2 = 3;
			}
			IL_006C:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄㑆㱈❊㥌", num));
		}
		}
	}

	// Token: 0x0600309F RID: 12447 RVA: 0x001BDFC4 File Offset: 0x001BCFC4
	private void ᜀ(Dictionary<int, object> A_0, Ptg[] A_1)
	{
		int num = 14;
		int num2 = 10;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
			{
				spr\u25A0 spr_u25A;
				A_0[(int)(spr_u25A.ᜀ() - 1)] = null;
				num2 = 3;
				continue;
			}
			case 1:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = A_1.Length - 1;
				num2 = 9;
				continue;
			case 2:
				goto IL_00DB;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					goto IL_010D;
				}
				break;
			case 4:
				return;
			case 5:
			{
				spr\u25A0 spr_u25A;
				if (spr_u25A != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_010D;
			}
			case 6:
				goto IL_0050;
			case 7:
				goto IL_00DD;
			case 8:
			{
				if (num3 < 0)
				{
					num2 = 4;
					continue;
				}
				Ptg ptg = A_1[num3];
				spr\u25A0 spr_u25A = ptg as spr\u25A0;
				num2 = 5;
				continue;
			}
			case 9:
				goto IL_00DD;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 1;
			continue;
			IL_00DD:
			num2 = 8;
			continue;
			IL_010D:
			num3--;
			num2 = 7;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("㙃⍅㭇㽉⁋㩍", num));
		IL_00DB:;
	}

	// Token: 0x060030A0 RID: 12448 RVA: 0x001BE104 File Offset: 0x001BD104
	private void ᜀ(int A_0, BiffRecordRaw[] A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (false)
						{
						}
						int num = 0;
						int num2 = A_1.Length;
						int num3 = 2;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0066;
							case 1:
								return;
							case 2:
								if (true)
								{
								}
								goto IL_0066;
							case 3:
							{
								if (num >= num2)
								{
									num3 = 1;
									continue;
								}
								BiffRecordRaw biffRecordRaw = A_1[num];
								this.ᜈ.WriteInt16(A_0, (short)biffRecordRaw.RecordCode);
								A_0 += 2;
								int storeSize = biffRecordRaw.GetStoreSize(this.ᜆ());
								this.ᜈ.WriteInt16(A_0, (short)storeSize);
								A_0 += 2;
								biffRecordRaw.InfillInternalData(this.ᜈ, A_0, this.ᜆ());
								A_0 += storeSize;
								num++;
								num3 = 0;
								continue;
							}
							}
							break;
							IL_0066:
							num3 = 3;
						}
						break;
					}
					}
				}
			}
			return;
		}
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x001BE1F8 File Offset: 0x001BD1F8
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			int num6;
			for (;;)
			{
				int num2;
				int num3;
				int num5;
				int num9;
				switch (num)
				{
				case 0:
				{
					if (num2 >= this.ᜇ)
					{
						num = 9;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num2 += 2;
					num3 = (int)this.ᜈ.ReadInt16(num2);
					num2 += 2;
					num = 1;
					continue;
				}
				case 1:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num = 8;
						continue;
					}
					goto IL_00A5;
				}
				case 3:
					goto IL_02E7;
				case 4:
				{
					int num4;
					if (num4 <= num5)
					{
						num = 20;
						continue;
					}
					goto IL_040A;
				}
				case 5:
					goto IL_01B7;
				case 6:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num = 7;
						continue;
					}
					spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(this.ᜈ, num2 - 4, ExcelVersion.Version2007);
					int storeSize = spr᱒.GetStoreSize(ExcelVersion.Version97to2003);
					this.ᜈ.WriteInt16(num6, (short)storeSize);
					num6 += 2;
					spr᱒.ᜀ(spr᱒.ᜑ(), true);
					spr᱒.InfillInternalData(this.ᜈ, num6, ExcelVersion.Version97to2003);
					num6 += storeSize;
					num = 3;
					continue;
				}
				case 7:
				{
					int num7 = num3 - 4;
					this.ᜈ.WriteInt16(num6, (short)num7);
					num6 += 2;
					int num4;
					this.ᜈ.WriteUInt16(num6, (ushort)num4);
					num6 += 2;
					int num8;
					this.ᜈ.WriteInt16(num6, (short)num8);
					num6 += 2;
					this.ᜈ.CopyTo(num2 + 8, this.ᜈ, num6, num7);
					num6 += num7 - 4;
					num = 22;
					continue;
				}
				case 8:
					num = 21;
					continue;
				case 9:
					goto IL_0273;
				case 10:
					goto IL_02E7;
				case 11:
					goto IL_022B;
				case 12:
				{
					int num8;
					if (num8 <= num9)
					{
						num = 19;
						continue;
					}
					goto IL_040A;
				}
				case 13:
					return;
				case 14:
					goto IL_02E7;
				case 15:
				{
					BiffRecordRaw biffRecordRaw = spr\u175E.ᜀ(this.ᜈ, num2 - 4, ExcelVersion.Version2007);
					int storeSize2 = biffRecordRaw.GetStoreSize(ExcelVersion.Version97to2003);
					TBIFFRecord tbiffrecord;
					this.ᜈ.WriteInt16(num6, (short)tbiffrecord);
					num6 += 2;
					this.ᜈ.WriteInt16(num6, (short)storeSize2);
					num6 += 2;
					biffRecordRaw.InfillInternalData(this.ᜈ, num6, ExcelVersion.Version97to2003);
					num6 += storeSize2;
					num = 14;
					continue;
				}
				case 16:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num = 15;
						continue;
					}
					this.ᜈ.CopyTo(num2 - 4, this.ᜈ, num6, num3 + 4);
					num6 += num3 + 4;
					num = 10;
					continue;
				}
				case 17:
					if (this.ᜅ > num9)
					{
						num = 5;
						continue;
					}
					goto IL_022B;
				case 18:
				{
					int num4 = this.ᜈ.ReadInt32(num2);
					int num8 = this.ᜈ.ReadInt32(num2 + 4);
					num = 12;
					continue;
				}
				case 19:
					num = 4;
					continue;
				case 20:
				{
					int num8;
					this.ᜆ = num8;
					TBIFFRecord tbiffrecord;
					this.ᜈ.WriteInt16(num6, (short)tbiffrecord);
					num6 += 2;
					num = 6;
					continue;
				}
				case 21:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.String)
					{
						num = 18;
						continue;
					}
					goto IL_00A5;
				}
				case 22:
					goto IL_02E7;
				}
				if ((this.\u1712() == 4) | (this.ᜇ == 0))
				{
					num = 13;
					continue;
				}
				num2 = 0;
				num6 = 0;
				num5 = 65535;
				num9 = 255;
				num = 17;
				continue;
				IL_00A5:
				num = 16;
				continue;
				IL_022B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013C;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 0;
					continue;
				}
				IL_02E7:
				num2 += num3;
				num = 11;
			}
			return;
			IL_013C:
			this.ᜅ = 0;
			this.ᜆ = 0;
			this.ᜇ = num6;
			return;
			IL_01B7:
			goto IL_013C;
			IL_0273:
			IL_040A:
			this.ᜇ = num6;
			return;
		}
		}
	}

	// Token: 0x060030A2 RID: 12450 RVA: 0x001BE618 File Offset: 0x001BD618
	private void ᜇ(int A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			DataProvider dataProvider;
			int num6;
			for (;;)
			{
				int num4;
				int num7;
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.String)
					{
						num2 = 4;
						continue;
					}
					goto IL_00C9;
				}
				case 2:
					goto IL_025C;
				case 3:
					goto IL_025C;
				case 4:
				{
					int num3 = (int)this.ᜈ.ReadUInt16(num4);
					int num5 = (int)this.ᜈ.ReadUInt16(num4 + 2);
					TBIFFRecord tbiffrecord;
					dataProvider.WriteInt16(num6, (short)tbiffrecord);
					num6 += 2;
					num2 = 15;
					continue;
				}
				case 5:
				{
					BiffRecordRaw biffRecordRaw = spr\u175E.ᜀ(this.ᜈ, num4 - 4, ExcelVersion.Version97to2003);
					int storeSize = biffRecordRaw.GetStoreSize(ExcelVersion.Version2007);
					TBIFFRecord tbiffrecord;
					dataProvider.WriteInt16(num6, (short)tbiffrecord);
					num6 += 2;
					dataProvider.WriteInt16(num6, (short)storeSize);
					num6 += 2;
					biffRecordRaw.InfillInternalData(dataProvider, num6, ExcelVersion.Version2007);
					num6 += storeSize;
					num2 = 3;
					continue;
				}
				case 6:
				{
					TBIFFRecord tbiffrecord;
					int num3;
					int num5;
					this.ᜀ(dataProvider, ref num6, num4, tbiffrecord, num7, num3, num5);
					num2 = 2;
					continue;
				}
				case 8:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num2 = 0;
						continue;
					}
					goto IL_00C9;
				}
				case 9:
					goto IL_025C;
				case 10:
					goto IL_02E1;
				case 11:
				{
					if (num4 >= this.ᜇ)
					{
						num2 = 16;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num4);
					num4 += 2;
					num7 = (int)this.ᜈ.ReadInt16(num4);
					num4 += 2;
					num2 = 8;
					continue;
				}
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0159;
					default:
						if (false)
						{
						}
						num2 = 19;
						continue;
					}
					break;
				case 13:
					goto IL_0135;
				case 14:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num2 = 5;
						continue;
					}
					int num8 = num7 + 4;
					this.ᜈ.CopyTo(num4 - 4, dataProvider, num6, num8);
					num6 += num8;
					num2 = 9;
					continue;
				}
				case 15:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 6;
						continue;
					}
					List<spr᱒> list;
					int num9;
					spr᱒ spr᱒ = list[num9];
					spr᱒.ᜀ(spr᱒.ᜑ(), false);
					num9++;
					this.ᜀ(dataProvider, ref num6, spr᱒);
					num2 = 21;
					continue;
				}
				case 16:
					goto IL_0159;
				case 17:
					goto IL_0257;
				case 18:
					if (true)
					{
					}
					goto IL_0135;
				case 19:
				{
					if (this.ᜇ == 0)
					{
						num2 = 10;
						continue;
					}
					num4 = 0;
					num6 = 0;
					dataProvider = spr\u17FF.ᜀ(this.ᜃ());
					List<spr᱒> list = new List<spr᱒>();
					int num10 = this.ᜀ(list);
					dataProvider.EnsureCapacity((num10 / A_0 + 1) * A_0);
					int num9 = 0;
					num2 = 18;
					continue;
				}
				case 20:
				{
					int num10;
					if (num10 != num6)
					{
						num2 = 17;
						continue;
					}
					goto IL_036D;
				}
				case 21:
					goto IL_025C;
				}
				if (this.\u1712() != 8)
				{
					num2 = 12;
					continue;
				}
				break;
				IL_00C9:
				num2 = 14;
				continue;
				IL_0135:
				num2 = 11;
				continue;
				IL_0159:
				num2 = 20;
				continue;
				IL_025C:
				num4 += num7;
				num2 = 13;
			}
			return;
			IL_0257:
			throw new InvalidOperationException(RecordTableEnumerator.b("愵䨷唹刻夽怿ⵁ≃⁅㭇⽉㡋", num));
			IL_02E1:
			return;
			IL_036D:
			this.ᜇ = num6;
			this.ᜊ = -1;
			this.ᜋ = -1;
			this.ᜈ.Dispose();
			this.ᜈ = dataProvider;
			return;
		}
		}
	}

	// Token: 0x060030A3 RID: 12451 RVA: 0x001BE9BC File Offset: 0x001BD9BC
	private void ᜀ(DataProvider A_0, ref int A_1, int A_2, TBIFFRecord A_3, int A_4, int A_5, int A_6)
	{
		int num = 5;
		for (;;)
		{
			bool flag;
			bool flag2;
			int num3;
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				int num2 = (int)this.ᜈ.ReadInt16(A_2 + A_4 - 2);
				A_0.WriteInt32(A_1 - 2, num2);
				A_1 += 2;
				num = 0;
				continue;
			}
			case 2:
				goto IL_004B;
			case 3:
				flag = A_3 == TBIFFRecord.MulBlank;
				goto IL_0069;
			case 4:
				flag = true;
				goto IL_0069;
			case 6:
				goto IL_00F1;
			case 7:
				if (true)
				{
				}
				if (flag2)
				{
					num = 1;
					continue;
				}
				return;
			case 8:
				num3 += 2;
				num = 6;
				continue;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004B;
				default:
					if (false)
					{
					}
					if (flag2)
					{
						num = 8;
						continue;
					}
					goto IL_00F1;
				}
				break;
			}
			if (A_3 != TBIFFRecord.MulRK)
			{
				num = 2;
				continue;
			}
			num = 4;
			continue;
			IL_004B:
			num = 3;
			continue;
			IL_0069:
			flag2 = flag;
			num3 = A_4 + 4;
			num = 9;
			continue;
			IL_00F1:
			A_0.EnsureCapacity(A_1 + num3 + 2);
			A_0.WriteInt16(A_1, (short)num3);
			A_1 += 2;
			A_0.WriteInt32(A_1, A_5);
			A_1 += 4;
			A_0.WriteInt32(A_1, A_6);
			A_1 += 4;
			this.ᜈ.CopyTo(A_2 + 4, A_0, A_1, A_4);
			A_1 += A_4 - 4;
			num = 7;
		}
	}

	// Token: 0x060030A4 RID: 12452 RVA: 0x001BEB38 File Offset: 0x001BDB38
	private void ᜀ(DataProvider A_0, ref int A_1, spr᱒ A_2)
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
		int storeSize = A_2.GetStoreSize(ExcelVersion.Version2007);
		A_0.WriteInt16(A_1, (short)storeSize);
		A_1 += 2;
		A_0.EnsureCapacity(A_1 + storeSize);
		A_2.InfillInternalData(A_0, A_1, ExcelVersion.Version2007);
		A_1 += storeSize;
	}

	// Token: 0x060030A5 RID: 12453 RVA: 0x001BEBA8 File Offset: 0x001BDBA8
	private int ᜀ(List<spr᱒> A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					num2 = 18;
					continue;
				case 1:
					goto IL_016D;
				case 2:
					goto IL_0094;
				case 4:
					return num3;
				case 5:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 12;
						continue;
					}
					break;
				case 6:
				{
					if (num4 >= this.ᜇ)
					{
						num2 = 4;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num4);
					num5 = (int)this.ᜈ.ReadInt16(num4 + 2);
					TBIFFRecord tbiffrecord2 = tbiffrecord;
					num2 = 22;
					continue;
				}
				case 7:
					num2 = 15;
					continue;
				case 8:
					goto IL_022D;
				case 9:
				{
					TBIFFRecord tbiffrecord2;
					if (tbiffrecord2 != TBIFFRecord.Formula)
					{
						num2 = 17;
						continue;
					}
					spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(this.ᜈ, num4, this.ᜆ());
					A_0.Add(spr᱒);
					num3 += spr᱒.GetStoreSize(ExcelVersion.Version2007) + 4;
					num2 = 11;
					continue;
				}
				case 10:
					num2 = 9;
					continue;
				case 11:
					goto IL_022D;
				case 12:
				{
					TBIFFRecord tbiffrecord2;
					if (tbiffrecord2 != TBIFFRecord.Array)
					{
						num2 = 7;
						continue;
					}
					spr\u225F spr_u225F = (spr\u225F)spr\u175E.ᜀ(this.ᜈ, num4, this.ᜆ());
					num3 += spr_u225F.GetStoreSize(ExcelVersion.Version2007) + 4;
					num2 = 8;
					continue;
				}
				case 13:
				{
					TBIFFRecord tbiffrecord2;
					switch (tbiffrecord2)
					{
					case TBIFFRecord.MulRK:
					case TBIFFRecord.MulBlank:
						num3 += num5 + 4 + 6;
						num2 = 20;
						continue;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				case 14:
					goto IL_022D;
				case 15:
					goto IL_0108;
				case 16:
					goto IL_022D;
				case 17:
					num2 = 13;
					continue;
				case 18:
					goto IL_0108;
				case 19:
				{
					TBIFFRecord tbiffrecord2;
					if (tbiffrecord2 != TBIFFRecord.String)
					{
						num2 = 5;
						continue;
					}
					num3 += num5 + 4;
					num2 = 16;
					continue;
				}
				case 20:
					goto IL_022D;
				case 21:
					goto IL_016D;
				case 22:
				{
					TBIFFRecord tbiffrecord2;
					if (tbiffrecord2 <= TBIFFRecord.MulBlank)
					{
						num2 = 10;
						continue;
					}
					num2 = 19;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num4 = 0;
				num3 = 0;
				num2 = 1;
				continue;
				IL_0108:
				num3 += num5 + 4 + 4;
				num2 = 14;
				continue;
				IL_016D:
				num2 = 6;
				continue;
				IL_022D:
				num4 += num5 + 4;
				num2 = 21;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("ℿぁ㙃E❇㡉⅋㭍㱏㍑❓", num));
		}
		}
	}

	// Token: 0x060030A6 RID: 12454 RVA: 0x001BEEAC File Offset: 0x001BDEAC
	private int ᜀ()
	{
		int num2;
		for (;;)
		{
			int num = 0;
			num2 = 0;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0026;
				case 1:
					goto IL_0026;
				case 2:
				{
					if (true)
					{
					}
					if (num >= this.ᜇ)
					{
						num3 = 3;
						continue;
					}
					int num4 = (int)this.ᜈ.ReadInt16(num + 2);
					num += num4 + 4;
					num2++;
					num3 = 0;
					continue;
				}
				case 3:
					goto IL_0047;
				}
				break;
				IL_0026:
				num3 = 2;
			}
		}
		IL_0047:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return num2;
		}
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x060030A7 RID: 12455 RVA: 0x001BEF50 File Offset: 0x001BDF50
	private void ᜀ(SSTDictionary A_0, SSTDictionary A_1, Dictionary<int, int> A_2, Dictionary<string, string> A_3, Dictionary<int, int> A_4, Dictionary<int, int> A_5, Dictionary<int, int> A_6)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			for (;;)
			{
				TBIFFRecord tbiffrecord;
				int num3;
				int num4;
				TBIFFRecord tbiffrecord2;
				switch (num2)
				{
				case 0:
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num2 = 35;
						continue;
					}
					this.ᜀ(A_0, A_1, num3, A_3, A_4, num4, A_6);
					num2 = 21;
					continue;
				case 1:
					num2 = 26;
					continue;
				case 2:
					goto IL_0426;
				case 3:
					goto IL_0341;
				case 4:
					num2 = 15;
					continue;
				case 5:
					goto IL_0421;
				case 6:
					this.ᜀ(A_2, num3, num4, false);
					num2 = 29;
					continue;
				case 7:
					if (tbiffrecord2 != TBIFFRecord.String)
					{
						if (true)
						{
						}
						num2 = 16;
						continue;
					}
					goto IL_0341;
				case 8:
					goto IL_04BC;
				case 9:
					if (tbiffrecord2 != TBIFFRecord.Array)
					{
						num2 = 30;
						continue;
					}
					goto IL_0341;
				case 10:
					this.ᜀ(A_2, num3, num4, true);
					goto IL_048B;
				case 11:
					goto IL_0341;
				case 12:
				{
					int num5 = A_2[num5];
					this.ᜀ(num3, (ushort)num5);
					num2 = 38;
					continue;
				}
				case 14:
				{
					if (tbiffrecord2 == TBIFFRecord.MulBlank)
					{
						num2 = 6;
						continue;
					}
					int num5 = (int)this.ᜀ(num3, false);
					num2 = 31;
					continue;
				}
				case 15:
				{
					int num6;
					XlsWorkbook workbook;
					this.ᜀ(this.\u1719() ? ((ushort)A_2[num6]) : ((ushort)workbook.DefaultXFIndex));
					num2 = 8;
					continue;
				}
				case 16:
					num2 = 9;
					continue;
				case 17:
					if (tbiffrecord == TBIFFRecord.LabelSST)
					{
						num2 = 40;
						continue;
					}
					goto IL_0341;
				case 18:
					if (tbiffrecord2 == TBIFFRecord.LabelSST)
					{
						num2 = 25;
						continue;
					}
					goto IL_0341;
				case 19:
					goto IL_00E6;
				case 20:
					goto IL_0341;
				case 21:
					goto IL_0341;
				case 22:
					num2 = 28;
					continue;
				case 23:
					if (A_2 != null)
					{
						num2 = 22;
						continue;
					}
					goto IL_0426;
				case 24:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_048B;
					default:
						if (false)
						{
						}
						this.ᜀ(A_0, A_1, num3, A_3, A_4, num4, A_6);
						num2 = 20;
						continue;
					}
					break;
				case 25:
					this.ᜀ(A_0, A_1, num3, true, A_5);
					num2 = 3;
					continue;
				case 26:
					if (tbiffrecord2 == TBIFFRecord.MulRK)
					{
						num2 = 10;
						continue;
					}
					num2 = 14;
					continue;
				case 27:
					return;
				case 28:
					if (A_2.Count > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0426;
				case 29:
					goto IL_0426;
				case 30:
					num2 = 37;
					continue;
				case 31:
				{
					int num5;
					if (A_2.ContainsKey(num5))
					{
						num2 = 12;
						continue;
					}
					goto IL_0426;
				}
				case 32:
					num2 = 23;
					continue;
				case 33:
					if (num3 >= this.ᜇ)
					{
						num2 = 27;
						continue;
					}
					tbiffrecord2 = (TBIFFRecord)this.ᜈ.ReadInt16(num3);
					num4 = (int)this.ᜈ.ReadInt16(num3 + 2);
					num2 = 7;
					continue;
				case 34:
					if (tbiffrecord2 == TBIFFRecord.Formula)
					{
						num2 = 24;
						continue;
					}
					num2 = 18;
					continue;
				case 35:
					num2 = 17;
					continue;
				case 36:
					goto IL_04BC;
				case 37:
				{
					bool flag;
					if (!flag)
					{
						num2 = 32;
						continue;
					}
					num2 = 34;
					continue;
				}
				case 38:
					goto IL_0426;
				case 39:
				{
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num3 = 0;
					int num6 = (int)this.ᜇ();
					bool flag = A_0 == A_1;
					XlsWorkbook workbook = A_1.Workbook;
					num2 = 41;
					continue;
				}
				case 40:
					this.ᜀ(A_0, A_1, num3, false, A_5);
					num2 = 11;
					continue;
				case 41:
				{
					int num6;
					if (A_2.ContainsKey(num6))
					{
						num2 = 4;
						continue;
					}
					goto IL_04BC;
				}
				}
				if (A_0 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 39;
				continue;
				IL_0341:
				num3 += num4 + 4;
				num2 = 36;
				continue;
				IL_0426:
				tbiffrecord = tbiffrecord2;
				num2 = 0;
				continue;
				IL_048B:
				num2 = 2;
				continue;
				IL_04BC:
				num2 = 33;
			}
			IL_00E6:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑆♈㹊㽌ⱎ㑐R\u0654\u0356", num));
			IL_0421:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍆ⱈ㡊㥌ᱎɐݒ", num));
		}
		}
	}

	// Token: 0x060030A8 RID: 12456 RVA: 0x001BF440 File Offset: 0x001BE440
	private void ᜀ(Dictionary<int, int> A_0, int A_1, int A_2, bool A_3)
	{
		for (;;)
		{
			IL_0034:
			A_2 = A_1 + 4 + A_2 - 2;
			A_1 += 8;
			int num = 7;
			for (;;)
			{
				int num2;
				int num4;
				switch (num)
				{
				case 0:
					num = 6;
					continue;
				case 1:
				{
					if (num2 >= A_2)
					{
						num = 4;
						continue;
					}
					int num3 = (int)this.ᜈ.ReadInt16(num2);
					num = 9;
					continue;
				}
				case 2:
					goto IL_00B4;
				case 3:
					goto IL_0102;
				case 4:
					return;
				case 5:
					num4 = 6;
					goto IL_0113;
				case 6:
					num4 = 2;
					goto IL_0113;
				case 7:
					if (!A_3)
					{
						num = 0;
						continue;
					}
					num = 5;
					continue;
				case 8:
				{
					int num3;
					this.ᜈ.WriteInt16(num2, (short)num3);
					num = 3;
					continue;
				}
				case 9:
				{
					int num3;
					if (A_0.TryGetValue(num3, out num3))
					{
						num = 8;
						continue;
					}
					goto IL_0102;
				}
				case 10:
					goto IL_00B4;
				}
				break;
				IL_00B4:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				IL_0102:
				int num5;
				num2 += num5;
				num = 2;
				continue;
				IL_0113:
				num5 = num4;
				num2 = A_1;
				num = 10;
			}
		}
	}

	// Token: 0x060030A9 RID: 12457 RVA: 0x001BF57C File Offset: 0x001BE57C
	private void ᜀ(SSTDictionary A_0, SSTDictionary A_1, int A_2, bool A_3, Dictionary<int, int> A_4)
	{
		int num = 19;
		int num2 = 0;
		int num3;
		spr\u223A spr_u223A;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00C1;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_00E8;
			case 4:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num3 = spr\u1C7C.ᜂ(this.ᜈ, A_2, this.ᜆ());
				num2 = 9;
				continue;
			case 5:
				goto IL_012A;
			case 6:
				num2 = 3;
				continue;
			case 7:
				if (spr_u223A.ᜆ() != 0)
				{
					num2 = 6;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0110;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 8:
				goto IL_004C;
			case 9:
				goto IL_0110;
			}
			if (A_0 == null)
			{
				num2 = 8;
				continue;
			}
			num2 = 4;
			continue;
			IL_0110:
			if (true)
			{
			}
			if (A_3)
			{
				num2 = 5;
			}
			else
			{
				spr_u223A = A_0[num3];
				num2 = 7;
			}
		}
		IL_004C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㩈⑊㡌㵎㉐㙒\u0654і൘", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("ⵈ⹊㹌㭎ɐRŔ", num));
		IL_00C1:
		object obj = spr_u223A.ᜏ();
		goto IL_0143;
		IL_00E8:
		obj = spr_u223A.ᜁ(A_4);
		goto IL_0143;
		IL_012A:
		A_1.AddIncrease(num3);
		return;
		IL_0143:
		object obj2 = obj;
		num3 = A_1.AddIncrease(obj2);
		spr\u1C7C.ᜀ(this.ᜈ, A_2, num3, this.ᜆ());
	}

	// Token: 0x060030AA RID: 12458 RVA: 0x001BF6E8 File Offset: 0x001BE6E8
	private void ᜀ(SSTDictionary A_0, SSTDictionary A_1, int A_2, Dictionary<string, string> A_3, Dictionary<int, int> A_4, int A_5, Dictionary<int, int> A_6)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr᱒ spr᱒ = (spr᱒)spr\u175E.ᜀ(this.ᜈ, A_2, this.ᜆ());
				spr᱒.ParseStructure(this.ᜈ, A_2 + 4, A_5, this.ᜆ());
				XlsWorkbook workbook = A_1.Workbook;
				bool flag = this.ᜀ(spr᱒, A_3, A_0.Workbook, workbook, A_4, A_6);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							if (flag)
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
					case 1:
						goto IL_00AA;
					case 2:
						return;
					}
					break;
					IL_00AA:
					spr᱒.ᜅ(true);
					int storeSize = spr᱒.GetStoreSize(this.ᜆ());
					this.ᜀ(A_2, A_5 + 4, storeSize + 4, spr᱒, workbook.ReservedHandle.\u171D());
					num = 2;
				}
			}
			return;
		}
	}

	// Token: 0x060030AB RID: 12459 RVA: 0x001BF7E8 File Offset: 0x001BE7E8
	private bool ᜀ(spr᱒ A_0, IDictionary A_1, XlsWorkbook A_2, XlsWorkbook A_3)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				bool flag;
				int num3;
				string text;
				spr\u2086 spr_u;
				switch (num2)
				{
				case 0:
				{
					if (A_2 == null)
					{
						num2 = 14;
						continue;
					}
					Ptg[] array = A_0.ᜑ();
					A_0.GetStoreSize(this.ᜆ());
					flag = false;
					num3 = 0;
					int num4 = array.Length;
					num2 = 13;
					continue;
				}
				case 1:
					goto IL_0141;
				case 2:
					goto IL_00F6;
				case 3:
					text = (string)A_1[text];
					num2 = 11;
					continue;
				case 4:
					return flag;
				case 6:
					goto IL_0075;
				case 7:
				{
					Ptg ptg;
					if (!(ptg is spr\u2086))
					{
						goto IL_00F6;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006C;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				}
				case 8:
				{
					Ptg ptg;
					spr_u = (spr\u2086)ptg;
					ushort num5 = spr_u.ᜁ();
					text = A_2.GetSheetNameByReference((int)num5);
					num2 = 12;
					continue;
				}
				case 9:
					if (A_1.Contains(text))
					{
						num2 = 3;
						continue;
					}
					goto IL_011C;
				case 10:
					num2 = 9;
					continue;
				case 11:
					goto IL_011C;
				case 12:
					if (A_1 != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_011C;
				case 13:
					goto IL_0141;
				case 14:
					goto IL_00F1;
				case 15:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 4;
						continue;
					}
					Ptg[] array;
					Ptg ptg = array[num3];
					num2 = 7;
					continue;
				}
				}
				goto IL_0069;
				IL_006C:
				num2 = 6;
				continue;
				IL_0069:
				if (A_0 == null)
				{
					goto IL_006C;
				}
				num2 = 0;
				continue;
				IL_00F6:
				num3++;
				num2 = 1;
				continue;
				IL_011C:
				int num6 = A_3.AddSheetReference(text);
				spr_u.ᜂ((ushort)num6);
				flag = true;
				num2 = 2;
				continue;
				IL_0141:
				num2 = 15;
			}
			IL_0075:
			throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅㩇❉㥋≍ㅏ", num));
			IL_00F1:
			throw new ArgumentNullException(RecordTableEnumerator.b("♃⥅❇ⅉ", num));
		}
		}
	}

	// Token: 0x060030AC RID: 12460 RVA: 0x001BFA20 File Offset: 0x001BEA20
	private bool ᜀ(spr᱒ A_0, Dictionary<int, int> A_1)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				bool flag;
				int num3;
				spr\u25A0 spr_u25A;
				int num5;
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
						goto IL_00BB;
					default:
						if (false)
						{
						}
						goto IL_0146;
					}
					break;
				case 2:
					num2 = 4;
					continue;
				case 3:
					return flag;
				case 4:
				{
					int num4;
					num3 = num4;
					goto IL_0128;
				}
				case 5:
				{
					int num4;
					if (!A_1.ContainsKey(num4))
					{
						num2 = 2;
						continue;
					}
					num2 = 9;
					continue;
				}
				case 6:
					goto IL_00DE;
				case 7:
					if (spr_u25A != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_00DE;
				case 8:
					goto IL_0146;
				case 9:
				{
					int num4;
					num3 = A_1[num4];
					goto IL_0128;
				}
				case 10:
				{
					int num4 = (int)(spr_u25A.ᜀ() - 1);
					num2 = 5;
					continue;
				}
				case 11:
					goto IL_0071;
				case 12:
				{
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					Ptg[] array = A_0.ᜑ();
					A_0.GetStoreSize(this.ᜆ());
					flag = false;
					num5 = 0;
					int num6 = array.Length;
					num2 = 8;
					continue;
				}
				case 13:
					goto IL_00D9;
				case 14:
				{
					int num6;
					if (num5 >= num6)
					{
						num2 = 3;
						continue;
					}
					Ptg[] array;
					spr_u25A = array[num5] as spr\u25A0;
					num2 = 7;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				IL_00BB:
				num2 = 12;
				continue;
				IL_00DE:
				num5++;
				num2 = 0;
				continue;
				IL_0128:
				int num7 = num3;
				spr_u25A.ᜀ((ushort)(num7 + 1));
				flag = true;
				num2 = 6;
				continue;
				IL_0146:
				num2 = 14;
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("帷唹主匽㔿⹁╃", num));
			IL_00D9:
			throw new ArgumentNullException(RecordTableEnumerator.b("尷匹弻瀽ℿ⽁⅃ཅ♇⹉⥋㙍㕏⅑", num));
		}
		}
	}

	// Token: 0x060030AD RID: 12461 RVA: 0x001BFC24 File Offset: 0x001BEC24
	private bool ᜀ(spr᱒ A_0, Dictionary<string, string> A_1, XlsWorkbook A_2, XlsWorkbook A_3, Dictionary<int, int> A_4, Dictionary<int, int> A_5)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 15;
			for (;;)
			{
				string text;
				int num3;
				int num5;
				int num7;
				bool flag;
				spr\u1B76 spr_u1B;
				spr\u25A0 spr_u25A;
				spr\u2086 spr_u;
				switch (num2)
				{
				case 0:
					goto IL_03FB;
				case 1:
					goto IL_027C;
				case 2:
					if (A_1.ContainsKey(text))
					{
						num2 = 25;
						continue;
					}
					goto IL_03FB;
				case 3:
				{
					int num4;
					num3 = num4;
					goto IL_03DC;
				}
				case 4:
				{
					int num6;
					num5 = num6;
					goto IL_023F;
				}
				case 5:
					num2 = 4;
					continue;
				case 6:
					goto IL_02D8;
				case 7:
				{
					if (true)
					{
					}
					int num8;
					if (num7 >= num8)
					{
						num2 = 8;
						continue;
					}
					Ptg[] array;
					Ptg ptg = array[num7];
					num2 = 32;
					continue;
				}
				case 8:
					return flag;
				case 9:
					goto IL_0299;
				case 10:
					goto IL_00C6;
				case 11:
				{
					if (A_4 == null)
					{
						num2 = 1;
						continue;
					}
					Ptg[] array = A_0.ᜑ();
					A_0.GetStoreSize(this.ᜆ());
					flag = false;
					num7 = 0;
					int num8 = array.Length;
					num2 = 30;
					continue;
				}
				case 12:
					goto IL_029B;
				case 13:
				{
					ushort num9;
					if (!A_2.IsExternalReference((int)num9))
					{
						num2 = 20;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D8;
					default:
					{
						if (false)
						{
						}
						Ptg ptg;
						spr_u1B = ptg as spr\u1B76;
						num2 = 16;
						continue;
					}
					}
					break;
				}
				case 14:
					num2 = 3;
					continue;
				case 16:
					if (spr_u1B != null)
					{
						num2 = 24;
						continue;
					}
					goto IL_029B;
				case 17:
					if (A_2 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 11;
					continue;
				case 18:
				{
					int num4;
					num3 = A_5[num4];
					goto IL_03DC;
				}
				case 19:
				{
					int num6;
					num5 = A_4[num6];
					goto IL_023F;
				}
				case 20:
				{
					ushort num9;
					text = A_2.GetSheetNameByReference((int)num9);
					num2 = 29;
					continue;
				}
				case 21:
					goto IL_037D;
				case 22:
					if (spr_u25A != null)
					{
						num2 = 28;
						continue;
					}
					goto IL_029B;
				case 23:
				{
					int num6;
					if (!A_4.ContainsKey(num6))
					{
						num2 = 5;
						continue;
					}
					num2 = 19;
					continue;
				}
				case 24:
				{
					int num4 = (int)spr_u1B.ᜃ();
					num2 = 26;
					continue;
				}
				case 25:
					text = A_1[text];
					num2 = 0;
					continue;
				case 26:
				{
					int num4;
					if (!A_5.ContainsKey(num4))
					{
						num2 = 14;
						continue;
					}
					num2 = 18;
					continue;
				}
				case 27:
					goto IL_029B;
				case 28:
				{
					int num6 = (int)(spr_u25A.ᜀ() - 1);
					num2 = 23;
					continue;
				}
				case 29:
					if (A_1 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_03FB;
				case 30:
					goto IL_037D;
				case 31:
					goto IL_029B;
				case 32:
				{
					Ptg ptg;
					if (ptg is spr\u2086)
					{
						num2 = 33;
						continue;
					}
					spr_u25A = ptg as spr\u25A0;
					num2 = 22;
					continue;
				}
				case 33:
				{
					Ptg ptg;
					spr_u = (spr\u2086)ptg;
					ushort num9 = spr_u.ᜁ();
					num2 = 13;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 17;
				continue;
				IL_023F:
				int num10 = num5;
				spr_u25A.ᜀ((ushort)(num10 + 1));
				flag = true;
				num2 = 12;
				continue;
				IL_029B:
				num7++;
				num2 = 21;
				continue;
				IL_02D8:
				num2 = 2;
				continue;
				IL_037D:
				num2 = 7;
				continue;
				IL_03DC:
				int num11 = num3;
				spr_u1B.ᜁ((ushort)num11);
				flag = true;
				num2 = 31;
				continue;
				IL_03FB:
				int num12 = A_3.AddSheetReference(text);
				spr_u.ᜂ((ushort)num12);
				flag = true;
				num2 = 27;
			}
			IL_00C6:
			throw new ArgumentNullException(RecordTableEnumerator.b("娻儽㈿⽁ㅃ⩅⥇", num));
			IL_027C:
			throw new ArgumentNullException(RecordTableEnumerator.b("堻圽⌿\u0c41╃⭅ⵇ\u0349≋⩍㕏⩑ㅓ╕", num));
			IL_0299:
			throw new ArgumentNullException(RecordTableEnumerator.b("帻儽⼿⥁", num));
		}
		}
	}

	// Token: 0x060030AE RID: 12462 RVA: 0x001C0058 File Offset: 0x001BF058
	private bool ᜀ(spr\u23A5 A_0, int A_1)
	{
		int num = 12;
		int num2 = 6;
		int num3;
		for (;;)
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
			{
				if (false)
				{
				}
				int num4;
				TBIFFRecord tbiffrecord;
				switch (num2)
				{
				case 0:
					goto IL_0068;
				case 1:
					goto IL_00B5;
				case 2:
					goto IL_0080;
				case 3:
					return false;
				case 4:
					if (num3 >= num4)
					{
						num2 = 3;
						continue;
					}
					num2 = 7;
					continue;
				case 5:
					goto IL_009F;
				case 7:
					if (sprᱧ.ᜄ[num3] == tbiffrecord)
					{
						num2 = 5;
						continue;
					}
					num3 += 2;
					num2 = 2;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_1);
				num3 = 0;
				num4 = sprᱧ.ᜄ.Length;
				num2 = 1;
				continue;
			}
			}
			IL_00B5:
			num2 = 4;
			continue;
			IL_0080:
			goto IL_00B5;
		}
		IL_0068:
		throw new ArgumentNullException(RecordTableEnumerator.b("⅁⅃⩅⑇", num));
		IL_009F:
		return sprᱧ.ᜄ[num3 + 1] == A_0.get_TypeCode();
	}

	// Token: 0x060030AF RID: 12463 RVA: 0x001C0170 File Offset: 0x001BF170
	private int ᜀ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0057:
				BiffRecordRaw biffRecordRaw = spr\u175E.ᜀ(this.ᜈ, A_0, this.ᜆ());
				sprᤞ sprᤞ = (sprᤞ)biffRecordRaw;
				int num = biffRecordRaw.GetStoreSize(this.ᜆ()) + 4;
				spr\u23A5[] array = sprᤞ.ᜂ(A_1);
				int num2 = array.Length;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					IL_0093:
					int num5 = 1;
					for (;;)
					{
						int num7;
						switch (num5)
						{
						case 0:
							goto IL_01B0;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0093;
							default:
								if (false)
								{
								}
								goto IL_01D3;
							}
							break;
						case 2:
						{
							int num6 = num3 - num;
							this.ᜅ(this.ᜇ + num6, A_2);
							this.ᜀ(A_0, num, 0, null, A_2);
							num7 = 0;
							num5 = 12;
							continue;
						}
						case 3:
							num3 += biffRecordRaw.GetStoreSize(this.ᜆ()) + 4;
							num5 = 9;
							continue;
						case 4:
						{
							if (num7 >= num2)
							{
								num5 = 14;
								continue;
							}
							BiffRecordRaw biffRecordRaw2 = (BiffRecordRaw)array[num7];
							num5 = 5;
							continue;
						}
						case 5:
						{
							BiffRecordRaw biffRecordRaw2;
							if (biffRecordRaw2 != null)
							{
								num5 = 8;
								continue;
							}
							goto IL_0133;
						}
						case 6:
							goto IL_01D3;
						case 7:
							if (num7 == 0)
							{
								num5 = 13;
								continue;
							}
							goto IL_0133;
						case 8:
						{
							if (true)
							{
							}
							BiffRecordRaw biffRecordRaw2;
							int num8 = biffRecordRaw2.GetStoreSize(this.ᜆ()) + 4;
							this.ᜀ(A_0, 0, num8, biffRecordRaw2, A_2);
							num5 = 7;
							continue;
						}
						case 9:
							goto IL_01F6;
						case 10:
							goto IL_0133;
						case 11:
						{
							if (num4 >= num2)
							{
								num5 = 2;
								continue;
							}
							BiffRecordRaw biffRecordRaw3 = (BiffRecordRaw)array[num4];
							num5 = 15;
							continue;
						}
						case 12:
							goto IL_01B0;
						case 13:
						{
							int num8;
							A_0 += num8;
							num5 = 10;
							continue;
						}
						case 14:
							return A_0;
						case 15:
							if (biffRecordRaw != null)
							{
								num5 = 3;
								continue;
							}
							goto IL_01F6;
						}
						goto IL_0057;
						IL_0133:
						num7++;
						num5 = 0;
						continue;
						IL_01B0:
						num5 = 4;
						continue;
						IL_01D3:
						num5 = 11;
						continue;
						IL_01F6:
						num4++;
						num5 = 6;
					}
				}
			}
			return A_0;
		}
	}

	// Token: 0x060030B0 RID: 12464 RVA: 0x001C03C0 File Offset: 0x001BF3C0
	private void ᜁ(int A_0, spr\u23A5 A_1)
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
		sprᤞ sprᤞ = (sprᤞ)spr\u175E.ᜀ(this.ᜈ, A_0, this.ᜆ());
		sprᤞ.ᜀ(A_1);
	}

	// Token: 0x060030B1 RID: 12465 RVA: 0x001C041C File Offset: 0x001BF41C
	private void ᜀ(int A_0, int A_1, int A_2, BiffRecordRaw A_3, int A_4)
	{
		for (;;)
		{
			int num = A_2 - A_1;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005F;
				case 1:
					goto IL_015B;
				case 2:
					this.ᜈ.WriteInt16(A_0, (short)A_3.TypeCode);
					this.ᜆ();
					this.ᜈ.WriteInt16(A_0 + 2, (short)A_3.GetStoreSize(this.ᜆ()));
					A_3.InfillInternalData(this.ᜈ, A_0 + 4, this.ᜆ());
					num2 = 11;
					continue;
				case 3:
					this.ᜅ(num + this.ᜇ, A_4);
					goto IL_014B;
				case 4:
					if (num > 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_009B;
				case 5:
					if (A_1 != A_2)
					{
						num2 = 8;
						continue;
					}
					goto IL_015B;
				case 6:
					if (A_3 != null)
					{
						num2 = 2;
						continue;
					}
					return;
				case 7:
				{
					int num3;
					if (num3 > 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_005F;
				}
				case 8:
				{
					int num3 = this.ᜇ - A_0 - A_1;
					num2 = 7;
					continue;
				}
				case 9:
					goto IL_009B;
				case 10:
				{
					int num3;
					this.ᜈ.MoveMemory(A_0 + A_2, A_0 + A_1, num3);
					num2 = 0;
					continue;
				}
				case 11:
					return;
				}
				break;
				IL_005F:
				this.ᜇ += A_2 - A_1;
				num2 = 1;
				continue;
				IL_009B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_014B:
					num2 = 9;
					continue;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				IL_015B:
				num2 = 6;
			}
		}
	}

	// Token: 0x060030B2 RID: 12466 RVA: 0x001C05D0 File Offset: 0x001BF5D0
	private void ᜀ(int A_0, int A_1, IList A_2, int A_3)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				int num6;
				switch (num2)
				{
				case 0:
				{
					int count;
					if (count > 0)
					{
						num2 = 2;
						continue;
					}
					return;
				}
				case 1:
					goto IL_01BF;
				case 2:
				{
					int num3 = 0;
					num2 = 12;
					continue;
				}
				case 3:
				{
					int num4;
					if (num4 > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0099;
				}
				case 4:
				{
					int num5 = num6 - A_1;
					num2 = 19;
					continue;
				}
				case 5:
				{
					int num4 = this.ᜇ - A_0 - A_1;
					num2 = 3;
					continue;
				}
				case 6:
					return;
				case 7:
				{
					int num4;
					this.ᜈ.MoveMemory(A_0 + num6, A_0 + A_1, num4);
					num2 = 13;
					continue;
				}
				case 8:
					goto IL_00BF;
				case 9:
					goto IL_0094;
				case 10:
					goto IL_01E0;
				case 12:
					goto IL_019D;
				case 13:
					goto IL_0099;
				case 14:
					goto IL_01E0;
				case 15:
				{
					int count;
					int num7;
					if (num7 >= count)
					{
						num2 = 4;
						continue;
					}
					BiffRecordRaw biffRecordRaw = (BiffRecordRaw)A_2[num7];
					int storeSize = biffRecordRaw.GetStoreSize(this.ᜆ());
					num6 += storeSize + 4;
					int num8 = Math.Max(storeSize, num8);
					num7++;
					num2 = 10;
					continue;
				}
				case 16:
					if (A_1 != num6)
					{
						num2 = 5;
						continue;
					}
					goto IL_017C;
				case 17:
				{
					int num5;
					this.ᜅ(num5 + this.ᜇ, A_3);
					num2 = 1;
					continue;
				}
				case 18:
				{
					int count;
					int num3;
					if (num3 >= count)
					{
						num2 = 6;
						continue;
					}
					BiffRecordRaw biffRecordRaw2 = (BiffRecordRaw)A_2[num3];
					this.ᜈ.WriteInt16(A_0, (short)biffRecordRaw2.TypeCode);
					this.ᜈ.WriteInt16(A_0 + 2, (short)biffRecordRaw2.GetStoreSize(this.ᜆ()));
					biffRecordRaw2.InfillInternalData(this.ᜈ, A_0, this.ᜆ());
					A_0 += biffRecordRaw2.Length + 4;
					num3++;
					num2 = 20;
					continue;
				}
				case 19:
				{
					int num5;
					if (num5 > 0)
					{
						num2 = 17;
						continue;
					}
					goto IL_01BF;
				}
				case 20:
					goto IL_019D;
				}
				if (A_2 == null)
				{
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				default:
				{
					if (false)
					{
					}
					num6 = 0;
					int count = A_2.Count;
					int num8 = 0;
					int num7 = 0;
					num2 = 14;
					continue;
				}
				}
				IL_0099:
				this.ᜇ += num6 - A_1;
				num2 = 8;
				continue;
				IL_017C:
				num2 = 0;
				continue;
				IL_00BF:
				goto IL_017C;
				IL_019D:
				num2 = 18;
				continue;
				IL_01BF:
				num2 = 16;
				continue;
				IL_01E0:
				num2 = 15;
			}
			IL_0094:
			throw new ArgumentNullException(RecordTableEnumerator.b("帾㍀ㅂᝄ≆⩈⑊㽌⭎≐", num));
		}
		}
	}

	// Token: 0x060030B3 RID: 12467 RVA: 0x001C08DC File Offset: 0x001BF8DC
	private int ᜀ(int A_0, out bool A_1)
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
		bool flag;
		return this.ᜀ(A_0, out A_1, out flag, false);
	}

	// Token: 0x060030B4 RID: 12468 RVA: 0x001C0924 File Offset: 0x001BF924
	private int ᜀ(int A_0, out bool A_1, out bool A_2, bool A_3)
	{
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				A_1 = false;
				A_2 = false;
				int num = 30;
				for (;;)
				{
					int num4;
					bool flag;
					int num5;
					bool flag2;
					bool flag3;
					bool flag4;
					bool flag5;
					switch (num)
					{
					case 0:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.Array)
						{
							num = 5;
							continue;
						}
						goto IL_023F;
					}
					case 1:
						num = 12;
						continue;
					case 2:
						num = 11;
						continue;
					case 3:
					{
						if (num2 >= this.ᜇ)
						{
							num = 25;
							continue;
						}
						long num3 = this.ᜈ.ReadInt64(num2);
						TBIFFRecord tbiffrecord = (TBIFFRecord)(num3 & 65535L);
						num3 >>= 16;
						num4 = (int)(num3 & 65535L);
						num = 9;
						continue;
					}
					case 4:
						goto IL_01DA;
					case 5:
					{
						long num3;
						num3 >>= 32;
						num = 21;
						continue;
					}
					case 6:
						num = 0;
						continue;
					case 7:
						goto IL_01DA;
					case 8:
						if (!flag)
						{
							goto IL_023F;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0271;
						default:
							if (false)
							{
							}
							num = 32;
							continue;
						}
						break;
					case 9:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.String)
						{
							num = 6;
							continue;
						}
						goto IL_023F;
					}
					case 10:
					{
						TBIFFRecord tbiffrecord;
						if (!this.ᜀ(ref num2, num4, num5, A_0, ref A_2, tbiffrecord, A_3))
						{
							num = 20;
							continue;
						}
						goto IL_01DA;
					}
					case 11:
						if (!A_2)
						{
							num = 17;
							continue;
						}
						return num2;
					case 12:
						flag2 = this.ᜊ >= 0;
						goto IL_0305;
					case 13:
						num = 10;
						continue;
					case 14:
						if (A_0 >= this.ᜊ)
						{
							num = 1;
							continue;
						}
						num = 37;
						continue;
					case 15:
						flag3 = true;
						goto IL_0350;
					case 16:
						num = 42;
						continue;
					case 17:
						this.ᜊ = num5;
						this.ᜋ = num2;
						goto IL_0271;
					case 18:
						num2 = this.ᜋ;
						num5 = this.ᜊ;
						num = 39;
						continue;
					case 19:
						num2 = this.ᜇ;
						num5 = int.MaxValue;
						num = 27;
						continue;
					case 20:
						goto IL_023F;
					case 21:
						if (this.\u1712() == 4)
						{
							num = 34;
							continue;
						}
						num5 = this.ᜈ.ReadInt32(num2 + 4 + 4);
						num = 28;
						continue;
					case 22:
						if (flag4)
						{
							num = 13;
							continue;
						}
						goto IL_023F;
					case 23:
						goto IL_049A;
					case 24:
						goto IL_027D;
					case 25:
						num5 = int.MaxValue;
						num = 4;
						continue;
					case 26:
						goto IL_0282;
					case 27:
						goto IL_01DA;
					case 28:
						goto IL_049A;
					case 29:
						if (num5 >= A_0)
						{
							num = 7;
							continue;
						}
						goto IL_0282;
					case 30:
						if (A_0 >= this.ᜅ)
						{
							num = 36;
							continue;
						}
						return 0;
					case 31:
						return 0;
					case 32:
						num = 35;
						continue;
					case 33:
						if (A_1)
						{
							num = 2;
							continue;
						}
						return num2;
					case 34:
					{
						long num3;
						num5 = (int)(num3 & 65535L);
						num = 23;
						continue;
					}
					case 35:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.MulRK)
						{
							num = 16;
							continue;
						}
						num = 15;
						continue;
					}
					case 36:
						if (true)
						{
						}
						num = 38;
						continue;
					case 37:
						flag2 = false;
						goto IL_0305;
					case 38:
						if (this.ᜇ <= 0)
						{
							num = 31;
							continue;
						}
						num = 41;
						continue;
					case 39:
						goto IL_0282;
					case 40:
						if (flag5)
						{
							num = 18;
							continue;
						}
						num5 = this.ᜅ;
						num = 26;
						continue;
					case 41:
						if (A_0 > this.ᜆ)
						{
							num = 19;
							continue;
						}
						num2 = 0;
						num = 14;
						continue;
					case 42:
					{
						TBIFFRecord tbiffrecord;
						flag3 = tbiffrecord == TBIFFRecord.MulBlank;
						goto IL_0350;
					}
					}
					break;
					IL_01DA:
					A_1 = num5 <= A_0;
					num = 33;
					continue;
					IL_023F:
					num = 29;
					continue;
					IL_0271:
					num = 24;
					continue;
					IL_0282:
					num2 += num4 + 4;
					num = 3;
					continue;
					IL_0305:
					flag5 = flag2;
					num4 = -4;
					flag = this.ᜏ();
					num = 40;
					continue;
					IL_0350:
					flag4 = flag3;
					num = 22;
					continue;
					IL_049A:
					num = 8;
				}
			}
			IL_027D:
			return num2;
		}
		}
	}

	// Token: 0x060030B5 RID: 12469 RVA: 0x001C0E0C File Offset: 0x001BFE0C
	private bool ᜀ(ref int A_0, int A_1, int A_2, int A_3, ref bool A_4, TBIFFRecord A_5, bool A_6)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num = this.\u1712();
				int num2 = A_0 + 4 + A_1 - num / 2;
				int num3 = 10;
				for (;;)
				{
					int num4;
					int num5;
					int num7;
					int num8;
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						num3 = 5;
						continue;
					case 1:
						if (A_5 != TBIFFRecord.MulRK)
						{
							num3 = 11;
							continue;
						}
						num3 = 7;
						continue;
					case 2:
						A_4 = true;
						num3 = 1;
						continue;
					case 3:
						num4 = this.ᜈ.ReadInt32(num2);
						goto IL_00D8;
					case 4:
						goto IL_0084;
					case 5:
						if (num5 >= A_3)
						{
							num3 = 2;
							continue;
						}
						return flag;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0108;
						default:
						{
							if (false)
							{
							}
							this.ᜊ = A_2;
							this.ᜋ = A_0;
							int num6 = A_3 - A_2;
							A_0 = A_0 + 4 + num + num6 * num7;
							num3 = 4;
							continue;
						}
						}
						break;
					case 7:
						num8 = 6;
						goto IL_018B;
					case 8:
						if (A_2 <= A_3)
						{
							num3 = 0;
							continue;
						}
						return flag;
					case 9:
						num4 = (int)this.ᜈ.ReadInt16(num2);
						goto IL_00D8;
					case 10:
						if (num != 4)
						{
							num3 = 12;
							continue;
						}
						goto IL_0108;
					case 11:
						num3 = 15;
						continue;
					case 12:
						num3 = 3;
						continue;
					case 13:
						return flag;
					case 14:
						if (A_6)
						{
							num3 = 6;
							continue;
						}
						goto IL_0084;
					case 15:
						num8 = 2;
						goto IL_018B;
					}
					break;
					IL_0084:
					flag = true;
					num3 = 13;
					continue;
					IL_00D8:
					num5 = num4;
					flag = false;
					num3 = 8;
					continue;
					IL_0108:
					num3 = 9;
					continue;
					IL_018B:
					num7 = num8;
					num3 = 14;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060030B6 RID: 12470 RVA: 0x001C0FFC File Offset: 0x001BFFFC
	private void ᜅ(int A_0, int A_1)
	{
		int num = 2;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0086;
				default:
					goto IL_004E;
				}
				break;
			case 1:
				if (this.ᜍ != null)
				{
					goto IL_0086;
				}
				goto IL_00A0;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_008E;
			}
			if (this.ᜈ == null)
			{
				num = 0;
				continue;
			}
			num2 = A_0 / A_1 * A_1 + A_1;
			num = 1;
			continue;
			IL_0086:
			num = 3;
		}
		IL_004E:
		if (false)
		{
		}
		throw new NotImplementedException();
		IL_008E:
		this.ᜈ.EnsureCapacity(num2, this.ᜍ.MaxImportRows);
		return;
		IL_00A0:
		this.ᜈ.EnsureCapacity(num2);
	}

	// Token: 0x060030B7 RID: 12471 RVA: 0x001C10B8 File Offset: 0x001C00B8
	private void ᜆ(int A_0)
	{
		int num = 17;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0039;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				}
				goto Block_1;
			}
			goto IL_002D;
			IL_0031:
			num2 = 0;
			continue;
			IL_002D:
			if (A_0 < 0)
			{
				goto IL_0031;
			}
			num2 = 2;
		}
		IL_0039:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹆\u0a48⑊⅌㩎㱐㵒᱔㥖㵘㹚╜", num), RecordTableEnumerator.b("ц♈❊㡌≎㽐獒㱔㥖㵘㹚╜罞ɠɢ\u0b64०٨Ὢ䵬൮ᑰ卲ᥴቶ\u0a78ࡺ嵼\u0b7e\ue980\ue282\ueb84Ꞇ릈", num));
		Block_1:
		if (false)
		{
		}
		this.ᜅ = ((this.ᜅ >= 0) ? Math.Min(this.ᜅ, A_0) : A_0);
		this.ᜆ = Math.Max(this.ᜆ, A_0);
	}

	// Token: 0x060030B8 RID: 12472 RVA: 0x001C1184 File Offset: 0x001C0184
	private void ᜀ(int A_0, spr\u23A5 A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			int num3;
			for (;;)
			{
				int num4;
				int num6;
				switch (num2)
				{
				case 0:
					goto IL_0236;
				case 1:
					num2 = 23;
					continue;
				case 2:
					num2 = 10;
					continue;
				case 4:
					num2 = 27;
					continue;
				case 5:
					num2 = 15;
					continue;
				case 6:
					if (true)
					{
					}
					num3 = -1;
					num4 = 0;
					num2 = 7;
					continue;
				case 7:
					goto IL_01EC;
				case 8:
					if (A_0 == this.ᜅ)
					{
						num2 = 4;
						continue;
					}
					num2 = 19;
					continue;
				case 9:
					goto IL_0190;
				case 10:
					goto IL_00DA;
				case 11:
					goto IL_00A9;
				case 12:
					num2 = 21;
					continue;
				case 13:
					goto IL_02EA;
				case 14:
					if (A_1 != null)
					{
						num2 = 2;
						continue;
					}
					num2 = 8;
					continue;
				case 15:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.String)
					{
						num2 = 1;
						continue;
					}
					goto IL_0122;
				}
				case 16:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Array)
					{
						num2 = 5;
						continue;
					}
					goto IL_0122;
				}
				case 17:
					num2 = 26;
					continue;
				case 18:
					goto IL_0122;
				case 19:
					if (A_0 == this.ᜆ)
					{
						num2 = 6;
						continue;
					}
					return;
				case 20:
					goto IL_01EC;
				case 21:
				{
					IL_0106:
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.MulRK)
					{
						num2 = 13;
						continue;
					}
					num3 = this.ᜉ(num4);
					num2 = 24;
					continue;
				}
				case 22:
					goto IL_02D7;
				case 23:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.MulBlank)
					{
						num2 = 12;
						continue;
					}
					goto IL_02EA;
				}
				case 24:
					goto IL_0122;
				case 25:
				{
					if (num4 >= this.ᜇ)
					{
						num2 = 17;
						continue;
					}
					short num5 = this.ᜈ.ReadInt16(num4);
					TBIFFRecord tbiffrecord = (TBIFFRecord)num5;
					num6 = (int)this.ᜈ.ReadInt16(num4 + 2);
					num2 = 16;
					continue;
				}
				case 26:
					if (num3 >= 0)
					{
						num2 = 9;
						continue;
					}
					this.ᜅ = -1;
					this.ᜆ = -1;
					this.ᜇ = 0;
					num2 = 0;
					continue;
				case 27:
					if (A_0 == this.ᜆ)
					{
						num2 = 22;
						continue;
					}
					goto IL_02DC;
				}
				if (A_0 < 0)
				{
					num2 = 11;
					continue;
				}
				num2 = 14;
				continue;
				IL_02EA:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0106;
				default:
					if (false)
					{
					}
					num3 = this.ᜀ(num4, num6);
					num2 = 18;
					continue;
				}
				IL_0122:
				num4 += 4 + num6;
				num2 = 20;
				continue;
				IL_01EC:
				num2 = 25;
			}
			IL_00A9:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ\u0949⍋≍╏㽑㩓ὕ㙗㹙㥛♝", num), RecordTableEnumerator.b("\u0b47╉⁋㭍㵏㱑瑓㽕㙗㹙㥛♝䁟šգࡥ٧թᡫ乭ቯ\u1771味\u1a75ᵷॹ\u0f7b幽\uf47f\uea81\ue583\ue885ꢇ몉", num));
			IL_00DA:
			this.ᜅ = ((this.ᜅ >= 0) ? Math.Min(this.ᜅ, A_0) : A_0);
			this.ᜆ = Math.Max(this.ᜆ, A_0);
			return;
			IL_0190:
			this.ᜆ = num3;
			return;
			IL_0236:
			return;
			IL_02D7:
			this.ᜆ = (this.ᜅ = -1);
			this.ᜇ = 0;
			return;
			IL_02DC:
			this.ᜅ = this.ᜉ(0);
			return;
		}
		}
	}

	// Token: 0x060030B9 RID: 12473 RVA: 0x001C152C File Offset: 0x001C052C
	private int ᜅ(int A_0)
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
		int num;
		return this.ᜀ(A_0, out num);
	}

	// Token: 0x060030BA RID: 12474 RVA: 0x001C1570 File Offset: 0x001C0570
	private int ᜀ(int A_0, out int A_1)
	{
		int num2;
		for (;;)
		{
			A_1 = -1;
			int num = 13;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜄ(num2);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num2;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 1:
					return num2;
				case 2:
					goto IL_0110;
				case 3:
					num = 9;
					continue;
				case 4:
					goto IL_01FC;
				case 5:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.String)
					{
						num = 0;
						continue;
					}
					return num2;
				}
				case 6:
				{
					bool flag;
					if (!flag)
					{
						num = 7;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 15;
					continue;
				}
				case 7:
					return -1;
				case 8:
					return num2;
				case 9:
				{
					if (A_0 > this.ᜆ)
					{
						num = 4;
						continue;
					}
					bool flag;
					num2 = this.ᜀ(A_0, out flag);
					num = 6;
					continue;
				}
				case 10:
				{
					if (num2 >= this.ᜇ)
					{
						num = 8;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 14;
					continue;
				}
				case 11:
					return -1;
				case 12:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num = 16;
						continue;
					}
					goto IL_0146;
				}
				case 13:
					if (A_0 >= this.ᜅ)
					{
						num = 3;
						continue;
					}
					return -1;
				case 14:
					goto IL_0146;
				case 15:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num = 11;
						continue;
					}
					A_1 = num2;
					num2 = this.ᜃ(num2);
					num = 17;
					continue;
				}
				case 16:
					if (true)
					{
					}
					num2 = this.ᜃ(num2);
					num = 10;
					continue;
				case 17:
				{
					if (num2 >= this.ᜇ)
					{
						num = 1;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 12;
					continue;
				}
				}
				break;
				IL_0146:
				num = 5;
			}
		}
		return num2;
		IL_0110:
		return num2;
		IL_01FC:
		return -1;
	}

	// Token: 0x060030BB RID: 12475 RVA: 0x001C1784 File Offset: 0x001C0784
	private void ᜄ(int A_0)
	{
		int num = 5;
		int num3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				this.ᜋ = -1;
				this.ᜊ = -1;
				if (true)
				{
				}
				num = 3;
				continue;
			case 1:
				goto IL_0053;
			case 2:
				if (num2 > 0)
				{
					num = 4;
					continue;
				}
				goto IL_00D0;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0053;
				default:
					if (false)
					{
					}
					goto IL_0055;
				}
				break;
			case 4:
				this.ᜈ.MoveMemory(A_0, A_0 + num3, num2);
				num = 1;
				continue;
			}
			if (A_0 < this.ᜋ)
			{
				num = 0;
				continue;
			}
			IL_0055:
			num3 = (int)(this.ᜈ.ReadInt16(A_0 + 2) + 4);
			num2 = this.ᜇ - A_0 - num3;
			num = 2;
		}
		IL_0053:
		IL_00D0:
		this.ᜇ -= num3;
	}

	// Token: 0x060030BC RID: 12476 RVA: 0x001C1870 File Offset: 0x001C0870
	private int ᜃ(int A_0)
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
		int num = (int)this.ᜈ.ReadInt16(A_0 + 2);
		return A_0 + 4 + num;
	}

	// Token: 0x060030BD RID: 12477 RVA: 0x001C18C0 File Offset: 0x001C08C0
	private Point ᜀ(int A_0, int A_1, out int A_2, out int A_3)
	{
		switch (0)
		{
		default:
		{
			int num3;
			int num4;
			for (;;)
			{
				A_2 = -1;
				A_3 = -1;
				int num = 12;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num)
					{
					case 0:
						if (A_0 > A_1)
						{
							num = 1;
							continue;
						}
						num = 26;
						continue;
					case 1:
						goto IL_0351;
					case 2:
					{
						TBIFFRecord tbiffrecord;
						flag = tbiffrecord == TBIFFRecord.MulBlank;
						goto IL_0141;
					}
					case 3:
					{
						int num2;
						if (num2 <= A_1)
						{
							num = 20;
							continue;
						}
						goto IL_044C;
					}
					case 4:
						if (num3 >= this.ᜇ)
						{
							num = 24;
							continue;
						}
						A_0 = this.ᜉ(num3);
						A_2 = A_0;
						A_3 = A_0;
						num4 = num3;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02AE;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 8;
							continue;
						}
						break;
					case 5:
						goto IL_0171;
					case 6:
						num4 = this.ᜂ(num4);
						num = 5;
						continue;
					case 7:
						num = 2;
						continue;
					case 8:
						if (A_3 == A_1)
						{
							num = 6;
							continue;
						}
						goto IL_0205;
					case 9:
					{
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num4);
						num = 28;
						continue;
					}
					case 10:
						goto IL_0430;
					case 11:
						goto IL_00CD;
					case 12:
						if (this.ᜅ < 0)
						{
							num = 11;
							continue;
						}
						A_0 = Math.Max(this.ᜅ, A_0);
						A_1 = Math.Min(this.ᜆ, A_1);
						num = 0;
						continue;
					case 13:
					{
						if (num4 >= this.ᜇ)
						{
							num = 10;
							continue;
						}
						short num5 = this.ᜈ.ReadInt16(num4);
						TBIFFRecord tbiffrecord = (TBIFFRecord)num5;
						int num6 = (int)this.ᜈ.ReadInt16(num4 + 2);
						int num2 = this.ᜉ(num4);
						num = 3;
						continue;
					}
					case 14:
						goto IL_0205;
					case 15:
						flag = true;
						goto IL_0141;
					case 16:
						num = 33;
						continue;
					case 17:
						if (num4 < this.ᜇ)
						{
							num = 9;
							continue;
						}
						goto IL_0205;
					case 18:
						num4 = this.ᜃ(num4);
						num = 32;
						continue;
					case 19:
						num4 = this.ᜃ(num4);
						num = 14;
						continue;
					case 20:
					{
						int num6;
						num4 += 4 + num6;
						num = 30;
						continue;
					}
					case 21:
						if (A_3 < A_1)
						{
							num = 27;
							continue;
						}
						goto IL_044C;
					case 22:
					{
						int num2;
						A_3 = (flag2 ? ((int)this.ᜈ.ReadInt16(num4 - 2)) : num2);
						goto IL_02AE;
					}
					case 23:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.String)
						{
							num = 19;
							continue;
						}
						goto IL_0205;
					}
					case 24:
						goto IL_02A8;
					case 25:
						goto IL_02D7;
					case 26:
						if (A_0 == this.ᜅ)
						{
							num = 16;
							continue;
						}
						goto IL_027A;
					case 27:
						num = 13;
						continue;
					case 28:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Array)
						{
							num = 18;
							continue;
						}
						goto IL_02D7;
					}
					case 29:
					{
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num4);
						num = 25;
						continue;
					}
					case 30:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.MulRK)
						{
							num = 7;
							continue;
						}
						num = 15;
						continue;
					}
					case 31:
						goto IL_0381;
					case 32:
						if (num4 < this.ᜇ)
						{
							num = 29;
							continue;
						}
						goto IL_02D7;
					case 33:
						if (A_1 == this.ᜆ)
						{
							num = 31;
							continue;
						}
						goto IL_027A;
					}
					break;
					IL_0141:
					flag2 = flag;
					num = 22;
					continue;
					IL_0205:
					num = 21;
					continue;
					IL_027A:
					bool flag3;
					num3 = this.ᜀ(A_0, out flag3);
					num = 4;
					continue;
					IL_02AE:
					num = 17;
					continue;
					IL_02D7:
					num = 23;
				}
			}
			IL_00CD:
			return Point.Empty;
			IL_0171:
			goto IL_044C;
			IL_02A8:
			return Point.Empty;
			IL_0351:
			return Point.Empty;
			IL_0381:
			A_2 = A_0;
			A_3 = A_1;
			return new Point(0, this.ᜇ);
			IL_0430:
			IL_044C:
			return new Point(num3, num4);
		}
		}
	}

	// Token: 0x060030BE RID: 12478 RVA: 0x001C1D20 File Offset: 0x001C0D20
	private int ᜂ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013F;
				default:
					if (false)
					{
					}
					A_0 = this.ᜃ(A_0);
					num = 4;
					continue;
				}
				break;
			case 1:
				A_0 = this.ᜃ(A_0);
				num = 6;
				continue;
			case 2:
			{
				TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
				goto IL_013F;
			}
			case 4:
				if (A_0 < this.ᜇ)
				{
					num = 10;
					continue;
				}
				return A_0;
			case 5:
				A_0 = this.ᜃ(A_0);
				num = 9;
				continue;
			case 6:
				if (A_0 < this.ᜇ)
				{
					num = 2;
					continue;
				}
				goto IL_0072;
			case 7:
			{
				TBIFFRecord tbiffrecord;
				if (tbiffrecord == TBIFFRecord.String)
				{
					num = 5;
					continue;
				}
				return A_0;
			}
			case 8:
			{
				TBIFFRecord tbiffrecord;
				if (tbiffrecord == TBIFFRecord.Array)
				{
					num = 1;
					continue;
				}
				goto IL_0072;
			}
			case 9:
				return A_0;
			case 10:
			{
				TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
				num = 8;
				continue;
			}
			case 11:
				if (true)
				{
				}
				goto IL_0072;
			}
			if (A_0 < this.ᜇ)
			{
				num = 0;
				continue;
			}
			break;
			IL_0072:
			num = 7;
			continue;
			IL_013F:
			num = 11;
		}
		return A_0;
	}

	// Token: 0x060030BF RID: 12479 RVA: 0x001C1E90 File Offset: 0x001C0E90
	private sprᤞ ᜀ(TBIFFRecord A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 2;
				continue;
			case 1:
				goto IL_0068;
			case 2:
				goto IL_0077;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0068;
			default:
				if (false)
				{
				}
				if (A_0 != TBIFFRecord.RK)
				{
					num = 0;
				}
				else
				{
					num = 1;
				}
				break;
			}
		}
		IL_0068:
		TBIFFRecord tbiffrecord = TBIFFRecord.MulRK;
		goto IL_007E;
		IL_0077:
		tbiffrecord = TBIFFRecord.MulBlank;
		IL_007E:
		TBIFFRecord tbiffrecord2 = tbiffrecord;
		return (sprᤞ)spr\u175E.ᜀ(tbiffrecord2);
	}

	// Token: 0x060030C0 RID: 12480 RVA: 0x001C1F28 File Offset: 0x001C0F28
	private spr\u23A5 ᜀ(int A_0, spr\u23A5 A_1, ref int A_2, bool A_3)
	{
		spr\u23A5 spr_u23A;
		for (;;)
		{
			int num = A_0;
			spr_u23A = null;
			int num2 = 0;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011D;
					default:
						if (false)
						{
						}
						if (A_3)
						{
							num2 = 11;
							continue;
						}
						goto IL_00CB;
					}
					break;
				case 1:
					spr_u23A = A_1;
					num2 = 13;
					continue;
				case 2:
					if (true)
					{
					}
					if (num3 == A_0 + 1)
					{
						num2 = 5;
						continue;
					}
					return spr_u23A;
				case 3:
					A_2 += (int)(4 + this.ᜈ.ReadInt16(A_2 + 2));
					num2 = 12;
					continue;
				case 4:
					goto IL_011D;
				case 5:
					spr_u23A = (spr\u23A5)this.ᜈ(A_2);
					num2 = 10;
					continue;
				case 6:
					if (num >= A_0 + 1)
					{
						num2 = 1;
						continue;
					}
					num2 = 7;
					continue;
				case 7:
					if (A_1 != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0079;
				case 8:
					if (A_2 < this.ᜇ)
					{
						num2 = 4;
						continue;
					}
					return spr_u23A;
				case 9:
					goto IL_00CB;
				case 10:
					return spr_u23A;
				case 11:
					num = this.ᜁ(A_2);
					num2 = 9;
					continue;
				case 12:
					goto IL_0079;
				case 13:
					return spr_u23A;
				}
				break;
				IL_0079:
				num2 = 8;
				continue;
				IL_00CB:
				num2 = 6;
				continue;
				IL_011D:
				num3 = this.ᜉ(A_2);
				num2 = 2;
			}
		}
		return spr_u23A;
	}

	// Token: 0x060030C1 RID: 12481 RVA: 0x001C20B4 File Offset: 0x001C10B4
	private int ᜁ(int A_0)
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
		int num = (int)this.ᜈ.ReadInt16(A_0 + 2);
		return (int)this.ᜈ.ReadInt16(A_0 + 4 + num - 2);
	}

	// Token: 0x060030C2 RID: 12482 RVA: 0x001C2110 File Offset: 0x001C1110
	private void ᜀ(int A_0, spr\u23A5 A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			BiffRecordRaw biffRecordRaw;
			int num4;
			int num3;
			for (;;)
			{
				int num2;
				bool flag;
				switch (num)
				{
				case 0:
					num = 25;
					continue;
				case 1:
					if (biffRecordRaw == null)
					{
						num = 16;
						continue;
					}
					num = 9;
					continue;
				case 2:
					goto IL_00D8;
				case 4:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.String)
					{
						num = 19;
						continue;
					}
					goto IL_0128;
				}
				case 5:
					if (num2 < this.ᜇ)
					{
						num = 27;
						continue;
					}
					goto IL_0128;
				case 6:
					num3 = (int)(this.ᜈ.ReadInt16(num4 + 2) + 4);
					num2 = num4 + num3;
					num = 5;
					continue;
				case 7:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num = 29;
						continue;
					}
					goto IL_00D8;
				}
				case 8:
					if (!this.ᜤ())
					{
						num = 22;
						continue;
					}
					goto IL_0202;
				case 9:
					goto IL_0275;
				case 10:
					goto IL_00FE;
				case 11:
					goto IL_017D;
				case 12:
					goto IL_0202;
				case 13:
					if (num2 < this.ᜇ)
					{
						num = 24;
						continue;
					}
					goto IL_00D8;
				case 14:
				{
					TBIFFRecord typeCode;
					if (typeCode != TBIFFRecord.RK)
					{
						num = 0;
						continue;
					}
					goto IL_00FE;
				}
				case 15:
					if (A_1 != null)
					{
						num = 18;
						continue;
					}
					goto IL_017D;
				case 16:
					goto IL_014F;
				case 17:
					num = 8;
					continue;
				case 18:
					num = 28;
					continue;
				case 19:
					num = 15;
					continue;
				case 20:
					if (flag)
					{
						num = 6;
						continue;
					}
					this.ᜋ = -1;
					this.ᜊ = -1;
					num = 26;
					continue;
				case 21:
					goto IL_01AF;
				case 22:
				{
					TBIFFRecord typeCode = A_1.get_TypeCode();
					num = 14;
					continue;
				}
				case 23:
					goto IL_0128;
				case 24:
				{
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 2;
					continue;
				}
				case 25:
				{
					TBIFFRecord typeCode;
					if (typeCode == TBIFFRecord.Blank)
					{
						num = 10;
						continue;
					}
					goto IL_0202;
				}
				case 26:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014F;
					default:
						if (false)
						{
						}
						goto IL_0128;
					}
					break;
				case 27:
				{
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 7;
					continue;
				}
				case 28:
					if (A_1.get_TypeCode() != TBIFFRecord.Formula)
					{
						num = 11;
						continue;
					}
					goto IL_0128;
				case 29:
				{
					int num5 = (int)this.ᜈ.ReadInt16(num2 + 2);
					int num6 = num5 + 4;
					num2 += num6;
					num3 += num6;
					num = 13;
					continue;
				}
				}
				if (A_1 != null)
				{
					num = 17;
					continue;
				}
				goto IL_0202;
				IL_00D8:
				num = 4;
				continue;
				IL_00FE:
				if (true)
				{
				}
				this.ᜆ(true);
				num = 12;
				continue;
				IL_0128:
				biffRecordRaw = (BiffRecordRaw)A_1;
				num = 1;
				continue;
				IL_014F:
				num = 21;
				continue;
				IL_017D:
				int num7 = (int)this.ᜈ.ReadInt16(num2 + 2);
				num3 += num7 + 4;
				num = 23;
				continue;
				IL_0202:
				num4 = this.ᜀ(A_0, out flag);
				num3 = 0;
				num = 20;
			}
			IL_01AF:
			int num8 = 0;
			goto IL_0391;
			IL_0275:
			num8 = biffRecordRaw.GetStoreSize(this.ᜆ()) + 4;
			IL_0391:
			int num9 = num8;
			this.ᜀ(num4, num3, num9, biffRecordRaw, A_2);
			this.ᜀ(A_0, A_1);
			return;
		}
		}
	}

	// Token: 0x060030C3 RID: 12483 RVA: 0x001C24C8 File Offset: 0x001C14C8
	private int ᜀ(sprᱧ.ᜀ A_0, sprᱧ.ᜀ A_1, sprᱧ.ᜀ A_2, object A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_013A;
					case 1:
						goto IL_00C9;
					case 2:
						goto IL_013A;
					case 3:
						if (true)
						{
						}
						num2 = 5;
						continue;
					case 4:
					{
						if (num >= this.ᜇ)
						{
							num2 = 6;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						int num3 = (int)this.ᜈ.ReadInt16(num + 2);
						TBIFFRecord tbiffrecord2 = tbiffrecord;
						num2 = 7;
						continue;
					}
					case 5:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 == TBIFFRecord.RK)
						{
							num2 = 9;
							continue;
						}
						goto IL_00C9;
					}
					case 6:
						return num;
					case 7:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 <= TBIFFRecord.String)
						{
							num2 = 15;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 8:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 != TBIFFRecord.Blank)
						{
							num2 = 10;
							continue;
						}
						num = A_1(A_3);
						num2 = 12;
						continue;
					}
					case 9:
						num = A_0(A_3);
						num2 = 2;
						continue;
					case 10:
						num2 = 13;
						continue;
					case 11:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 != TBIFFRecord.Array)
						{
							num2 = 3;
							continue;
						}
						goto IL_00C9;
					}
					case 12:
						goto IL_013A;
					case 13:
					{
						TBIFFRecord tbiffrecord2;
						if (tbiffrecord2 != TBIFFRecord.String)
						{
							goto IL_01AE;
						}
						goto IL_00C9;
					}
					case 14:
						num2 = 1;
						continue;
					case 15:
						num2 = 8;
						continue;
					case 16:
						goto IL_013A;
					}
					break;
					IL_00C9:
					num = A_2(A_3);
					num2 = 16;
					continue;
					IL_013A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01AE:
						num2 = 14;
						continue;
					}
					if (false)
					{
					}
					num2 = 4;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060030C4 RID: 12484 RVA: 0x001C26C4 File Offset: 0x001C16C4
	private int ᜅ(object A_0)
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
		sprᱧ.ᜁ ᜁ = (sprᱧ.ᜁ)A_0;
		int num = ᜁ.ᜀ;
		int num2 = (int)this.ᜈ.ReadInt16(num + 2);
		int num3 = num2 + 4;
		ᜁ.ᜁ += num3;
		num += num3;
		ᜁ.ᜀ = num;
		return num;
	}

	// Token: 0x060030C5 RID: 12485 RVA: 0x001C273C File Offset: 0x001C173C
	private int ᜄ(object A_0)
	{
		switch (0)
		{
		default:
		{
			sprᱧ.ᜁ ᜁ;
			int num;
			int num5;
			for (;;)
			{
				ᜁ = (sprᱧ.ᜁ)A_0;
				num = ᜁ.ᜀ;
				int num2 = this.ᜉ(num);
				int num3 = num2;
				int num4 = (int)(4 + this.ᜈ.ReadInt16(num + 2));
				num += num4;
				num5 = ᜁ.ᜁ;
				int num6 = 5;
				for (;;)
				{
					int num7;
					switch (num6)
					{
					case 0:
						if (num7 > 1)
						{
							num6 = 1;
							continue;
						}
						num5 += num4;
						num6 = 2;
						continue;
					case 1:
						num5 += 6 * num7 + 6 + 4;
						num6 = 10;
						continue;
					case 2:
						goto IL_0131;
					case 3:
					{
						if (num >= this.ᜇ)
						{
							num6 = 8;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num6 = 11;
						continue;
					}
					case 4:
					{
						if (true)
						{
						}
						num += (int)(4 + this.ᜈ.ReadInt16(num + 2));
						int num8;
						num3 = num8;
						goto IL_01B0;
					}
					case 5:
						goto IL_00B2;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B0;
						default:
						{
							if (false)
							{
							}
							int num8;
							if (num3 + 1 == num8)
							{
								num6 = 4;
								continue;
							}
							goto IL_0089;
						}
						}
						break;
					case 7:
						goto IL_00B2;
					case 8:
						goto IL_0089;
					case 9:
					{
						int num8 = this.ᜉ(num);
						num6 = 6;
						continue;
					}
					case 10:
						goto IL_0190;
					case 11:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.RK)
						{
							num6 = 9;
							continue;
						}
						goto IL_0089;
					}
					}
					break;
					IL_0089:
					num7 = num3 - num2 + 1;
					num6 = 0;
					continue;
					IL_00B2:
					num6 = 3;
					continue;
					IL_01B0:
					num6 = 7;
				}
			}
			IL_0131:
			IL_0190:
			ᜁ.ᜁ = num5;
			ᜁ.ᜀ = num;
			return num;
		}
		}
	}

	// Token: 0x060030C6 RID: 12486 RVA: 0x001C291C File Offset: 0x001C191C
	private int ᜃ(object A_0)
	{
		switch (0)
		{
		default:
		{
			sprᱧ.ᜁ ᜁ;
			int num;
			int num5;
			for (;;)
			{
				ᜁ = (sprᱧ.ᜁ)A_0;
				num = ᜁ.ᜀ;
				int num2 = this.ᜉ(num);
				int num3 = num2;
				int num4 = (int)(4 + this.ᜈ.ReadInt16(num + 2));
				num += num4;
				num5 = ᜁ.ᜁ;
				int num6 = 5;
				for (;;)
				{
					int num8;
					switch (num6)
					{
					case 0:
						goto IL_0089;
					case 1:
					{
						int num7;
						if (num3 + 1 == num7)
						{
							num6 = 3;
							continue;
						}
						goto IL_0089;
					}
					case 2:
						goto IL_00BC;
					case 3:
					{
						int num7;
						num3 = num7;
						num += (int)(4 + this.ᜈ.ReadInt16(num + 2));
						num6 = 2;
						continue;
					}
					case 4:
					{
						int num7 = this.ᜉ(num);
						num6 = 1;
						continue;
					}
					case 5:
						goto IL_00BC;
					case 6:
						goto IL_013B;
					case 7:
						if (num8 > 1)
						{
							num6 = 9;
							continue;
						}
						num5 += num4;
						num6 = 6;
						continue;
					case 8:
						goto IL_0192;
					case 9:
						goto IL_0179;
					case 10:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Blank)
						{
							num6 = 4;
							continue;
						}
						goto IL_0089;
					}
					case 11:
					{
						if (num >= this.ᜇ)
						{
							num6 = 0;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num6 = 10;
						continue;
					}
					}
					break;
					IL_0089:
					num8 = num3 - num2 + 1;
					num6 = 7;
					continue;
					IL_00BC:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0179:
						num5 += 2 * num8 + 6 + 4;
						num6 = 8;
						break;
					default:
						if (false)
						{
						}
						num6 = 11;
						break;
					}
				}
			}
			IL_013B:
			if (true)
			{
			}
			IL_0192:
			ᜁ.ᜁ = num5;
			ᜁ.ᜀ = num;
			return num;
		}
		}
	}

	// Token: 0x060030C7 RID: 12487 RVA: 0x001C2AF4 File Offset: 0x001C1AF4
	private int ᜂ(object A_0)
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
		sprᱧ.ᜂ ᜂ = (sprᱧ.ᜂ)A_0;
		int num = ᜂ.ᜀ;
		int num2 = (int)this.ᜈ.ReadInt16(num + 2);
		int num3 = num2 + 4;
		this.ᜈ.MoveMemory(ᜂ.ᜁ, num, num3);
		ᜂ.ᜁ += num3;
		num += num3;
		ᜂ.ᜀ = num;
		return num;
	}

	// Token: 0x060030C8 RID: 12488 RVA: 0x001C2B80 File Offset: 0x001C1B80
	private int ᜁ(object A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				if (true)
				{
				}
				sprᱧ.ᜂ ᜂ = (sprᱧ.ᜂ)A_0;
				num = ᜂ.ᜀ;
				int num2 = ᜂ.ᜁ;
				int num3 = this.ᜉ(num);
				int num4 = num3;
				int num5 = (int)(4 + this.ᜈ.ReadInt16(num + 2));
				num += num5;
				int num6 = 9;
				for (;;)
				{
					int num8;
					switch (num6)
					{
					case 0:
					{
						int num7;
						if (num4 + 1 == num7)
						{
							num6 = 3;
							continue;
						}
						goto IL_0090;
					}
					case 1:
					{
						if (num >= this.ᜇ)
						{
							num6 = 5;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num6 = 8;
						continue;
					}
					case 2:
						return num;
					case 3:
					{
						num += (int)(4 + this.ᜈ.ReadInt16(num + 2));
						int num7;
						num4 = num7;
						num6 = 6;
						continue;
					}
					case 4:
						return num;
					case 5:
						goto IL_0090;
					case 6:
						goto IL_00C3;
					case 7:
						if (num8 > 1)
						{
							num6 = 11;
							continue;
						}
						num = this.ᜂ(A_0);
						num6 = 4;
						continue;
					case 8:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.RK)
						{
							num6 = 10;
							continue;
						}
						goto IL_0090;
					}
					case 9:
						goto IL_00C3;
					case 10:
					{
						int num7 = this.ᜉ(num);
						num6 = 0;
						continue;
					}
					case 11:
						goto IL_0179;
					}
					break;
					IL_0090:
					num8 = num4 - num3 + 1;
					num6 = 7;
					continue;
					IL_00C3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0179:
						this.ᜀ(ᜂ, num8);
						this.ᜈ(true);
						num6 = 2;
						break;
					default:
						if (false)
						{
						}
						num6 = 1;
						break;
					}
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060030C9 RID: 12489 RVA: 0x001C2D50 File Offset: 0x001C1D50
	private int ᜀ(object A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				sprᱧ.ᜂ ᜂ = (sprᱧ.ᜂ)A_0;
				num = ᜂ.ᜀ;
				int num2 = ᜂ.ᜁ;
				int num3 = this.ᜉ(num);
				int num4 = num3;
				int num5 = (int)(4 + this.ᜈ.ReadInt16(num + 2));
				num += num5;
				int num6 = 8;
				for (;;)
				{
					int num8;
					switch (num6)
					{
					case 0:
						return num;
					case 1:
						goto IL_0144;
					case 2:
					{
						num += (int)(4 + this.ᜈ.ReadInt16(num + 2));
						int num7;
						num4 = num7;
						num6 = 4;
						continue;
					}
					case 3:
					{
						if (num >= this.ᜇ)
						{
							num6 = 5;
							continue;
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num6 = 10;
						continue;
					}
					case 4:
						goto IL_00C0;
					case 5:
						goto IL_0089;
					case 6:
						if (num8 > 1)
						{
							num6 = 11;
							continue;
						}
						num = this.ᜂ(A_0);
						num6 = 1;
						continue;
					case 7:
					{
						int num7;
						if (num4 + 1 == num7)
						{
							num6 = 2;
							continue;
						}
						goto IL_0089;
					}
					case 8:
						goto IL_00C0;
					case 9:
					{
						int num7 = this.ᜉ(num);
						num6 = 7;
						continue;
					}
					case 10:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Blank)
						{
							num6 = 9;
							continue;
						}
						goto IL_0089;
					}
					case 11:
						goto IL_0188;
					}
					break;
					IL_0089:
					num8 = num4 - num3 + 1;
					num6 = 6;
					continue;
					IL_00C0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_0188:
						int num9 = 2 * num8 + 6;
						BiffRecordRaw biffRecordRaw = this.ᜃ(ᜂ.ᜀ, num8);
						this.ᜈ.WriteInt16(num2, (short)biffRecordRaw.RecordCode);
						num2 += 2;
						this.ᜈ.WriteInt16(num2, (short)num9);
						num2 += 2;
						biffRecordRaw.InfillInternalData(this.ᜈ, num2, this.ᜆ());
						num2 += num9;
						num9 += 4;
						ᜂ.ᜁ += num9;
						ᜂ.ᜀ = num;
						this.ᜈ(true);
						num6 = 0;
						break;
					}
					default:
						if (false)
						{
						}
						num6 = 3;
						break;
					}
				}
			}
			IL_0144:
			if (true)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x060030CA RID: 12490 RVA: 0x001C2F9C File Offset: 0x001C1F9C
	private sprᨾ ᜀ(sprᱧ.ᜂ A_0, int A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num3;
			int num5;
			short num8;
			for (;;)
			{
				IL_0017:
				int num2 = 7;
				for (;;)
				{
					int num4;
					byte[] array;
					switch (num2)
					{
					case 0:
						goto IL_007D;
					case 1:
						if (num3 < this.ᜋ)
						{
							num2 = 8;
							continue;
						}
						goto IL_0154;
					case 2:
						goto IL_00F1;
					case 3:
						goto IL_00F1;
					case 4:
						goto IL_0111;
					case 5:
						if (num4 >= A_1)
						{
							num2 = 4;
							continue;
						}
						this.ᜈ.ReadArray(num3, array);
						this.ᜈ.WriteBytes(num5, array, 0, 6);
						num3 += 14;
						num5 += 6;
						num4++;
						num2 = 2;
						continue;
					case 6:
						goto IL_0154;
					case 8:
						if (true)
						{
						}
						this.ᜋ = -1;
						this.ᜊ = -1;
						num2 = 6;
						continue;
					}
					if (this.ᜆ() == ExcelVersion.Version97to2003)
					{
						num3 = A_0.ᜀ;
						num5 = A_0.ᜁ;
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0017;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					IL_00F1:
					num2 = 5;
					continue;
					IL_0154:
					this.ᜈ.WriteInt16(num5, 189);
					num3 += 2;
					num5 += 2;
					int num6 = 6 + 6 * A_1;
					this.ᜈ.WriteInt16(num5, (short)num6);
					num3 += 2;
					num5 += 2;
					array = new byte[6];
					this.ᜈ.ReadArray(num3, array, 4);
					short num7 = this.ᜈ.ReadInt16(num3 + 2);
					num8 = (short)((int)num7 + A_1 - 1);
					this.ᜈ.WriteBytes(num5, array, 0, 4);
					num5 += 4;
					num3 = A_0.ᜀ + 4 + 4;
					num4 = 0;
					num2 = 3;
				}
			}
			IL_007D:
			throw new NotSupportedException(RecordTableEnumerator.b("樽⠿⭁㝃晅╇⽉㡋♍㽏㙑瑓㽕⭗穙⽛⭝\u105fቡ\u0b63ᑥᱧཀྵ\u086b乭Ὧᱱᡳ\u0f75塷ᱹ፻౽ꁿ잁ﲃ\ue585\ued87\ue689떋릍붏ꂑ꒓ꚕꮗ몙瀞\uf79d첟잡蒣삥잧\ud8a9솫쾭쒯", num));
			IL_0111:
			this.ᜈ.WriteInt16(num5, num8);
			num5 += 2;
			A_0.ᜁ = num5;
			A_0.ᜀ = num3 - 4 - 4;
			return null;
		}
		}
	}

	// Token: 0x060030CB RID: 12491 RVA: 0x001C31B8 File Offset: 0x001C21B8
	private sprᨾ ᜄ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			List<sprᨾ.ᜀ> list;
			sprᨾ sprᨾ;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
				{
					if (num2 >= A_1)
					{
						num = 2;
						continue;
					}
					ushort num3 = this.ᜀ(A_0, false);
					int num4 = this.ᜈ.ReadInt32(A_0 + 10);
					sprᨾ.ᜀ ᜀ = new sprᨾ.ᜀ(num3, num4);
					list.Add(ᜀ);
					A_0 += 14;
					num2++;
					num = 5;
					continue;
				}
				case 2:
					goto IL_0157;
				case 3:
					goto IL_0138;
				case 4:
					goto IL_00A2;
				case 5:
					goto IL_0138;
				case 6:
					this.ᜋ = -1;
					this.ᜊ = -1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				}
				if (true)
				{
				}
				if (A_0 < this.ᜋ)
				{
					num = 6;
					continue;
				}
				IL_00A2:
				sprᨾ = (sprᨾ)spr\u175E.ᜀ(TBIFFRecord.MulRK);
				sprᨾ.ᜇ(this.\u171A(A_0));
				sprᨾ.ᜂ(this.ᜉ(A_0));
				sprᨾ.ᜁ(sprᨾ.ᜅ() + A_1 - 1);
				list = new List<sprᨾ.ᜀ>(A_1);
				num2 = 0;
				num = 3;
				continue;
				IL_0138:
				num = 0;
			}
			IL_0157:
			sprᨾ.ᜀ(list);
			return sprᨾ;
		}
		}
	}

	// Token: 0x060030CC RID: 12492 RVA: 0x001C3328 File Offset: 0x001C2328
	private sprᲀ ᜃ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			List<ushort> list;
			sprᲀ sprᲀ;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0119;
				case 1:
					if (true)
					{
					}
					goto IL_0119;
				case 2:
					goto IL_0138;
				case 4:
					this.ᜋ = -1;
					this.ᜊ = -1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 5:
					goto IL_0083;
				case 6:
				{
					if (num2 >= A_1)
					{
						num = 2;
						continue;
					}
					ushort num3 = this.ᜀ(A_0, false);
					list.Add(num3);
					A_0 += 10;
					num2++;
					num = 1;
					continue;
				}
				}
				if (A_0 < this.ᜋ)
				{
					num = 4;
					continue;
				}
				IL_0083:
				sprᲀ = (sprᲀ)spr\u175E.ᜀ(TBIFFRecord.MulBlank);
				sprᲀ.ᜇ(this.\u171A(A_0));
				sprᲀ.ᜂ(this.ᜉ(A_0));
				sprᲀ.ᜁ(sprᲀ.ᜆ() + A_1 - 1);
				list = new List<ushort>(A_1);
				num2 = 0;
				num = 0;
				continue;
				IL_0119:
				num = 6;
			}
			IL_0138:
			sprᲀ.ᜀ(list);
			return sprᲀ;
		}
		}
	}

	// Token: 0x060030CD RID: 12493 RVA: 0x001C3478 File Offset: 0x001C2478
	private List<int> ᜀ(sprᲀ A_0, sprᨾ A_1, out int A_2)
	{
		switch (0)
		{
		default:
		{
			List<int> list;
			for (;;)
			{
				A_2 = 0;
				int num = 0;
				list = new List<int>();
				int num2 = 1;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return list;
						default:
							if (false)
							{
							}
							goto IL_00ED;
						}
						break;
					case 1:
						goto IL_00ED;
					case 2:
						goto IL_0056;
					case 3:
					{
						if (num >= this.ᜇ)
						{
							num2 = 6;
							continue;
						}
						sprᤞ sprᤞ = this.ᜀ(num, A_0, A_1, out num3);
						num2 = 5;
						continue;
					}
					case 4:
					{
						sprᤞ sprᤞ;
						A_2 += (sprᤞ.ᜁ() - sprᤞ.ᜀ() + 1) * sprᤞ.ᜀ(this.ᜆ()) - num3;
						list.Add(num);
						num2 = 2;
						continue;
					}
					case 5:
					{
						sprᤞ sprᤞ;
						if (sprᤞ != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0056;
					}
					case 6:
						return list;
					}
					break;
					IL_0056:
					num += num3;
					if (true)
					{
					}
					num2 = 0;
					continue;
					IL_00ED:
					num2 = 3;
				}
			}
			return list;
		}
		}
	}

	// Token: 0x060030CE RID: 12494 RVA: 0x001C3598 File Offset: 0x001C2598
	private void ᜀ(List<int> A_0, int A_1, sprᲀ A_2, sprᨾ A_3, bool A_4)
	{
		int num2;
		int num;
		int num3;
		sprᤞ sprᤞ;
		int num4;
		int num6;
		int num7;
		int num8;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_00FA:
			num = A_0[num2];
			sprᤞ = this.ᜀ(num, A_2, A_3, out num3);
			num4 = num + num3;
			int num5 = num6 - A_1;
			num7 = num5 - num4;
			num8 = 2;
			break;
		}
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0059;
			}
			break;
		}
		for (;;)
		{
			IL_0036:
			switch (num8)
			{
			case 0:
				goto IL_0085;
			case 1:
				if (num2 < 0)
				{
					num8 = 3;
					continue;
				}
				goto IL_00FA;
			case 2:
				if (num7 > 0)
				{
					if (true)
					{
					}
					num8 = 4;
					continue;
				}
				goto IL_0085;
			case 3:
				return;
			case 4:
				this.ᜈ.MoveMemory(num4 + A_1, num4, num7);
				num8 = 0;
				continue;
			case 5:
				goto IL_014B;
			case 6:
				goto IL_014B;
			}
			goto IL_0059;
			IL_0085:
			int num9 = (sprᤞ.ᜁ() - sprᤞ.ᜀ() + 1) * sprᤞ.ᜀ(this.ᜆ());
			BiffRecordRaw[] array = sprᤞ.ᜀ(A_4);
			this.ᜀ(num, array);
			num6 = num4 + A_1;
			A_1 -= num9 - num3;
			num2--;
			num8 = 6;
			continue;
			IL_014B:
			num8 = 1;
		}
		return;
		IL_0059:
		this.ᜇ += A_1;
		num6 = this.ᜇ;
		num2 = A_0.Count - 1;
		num8 = 5;
		goto IL_0036;
	}

	// Token: 0x060030CF RID: 12495 RVA: 0x001C3714 File Offset: 0x001C2714
	private sprᤞ ᜀ(int A_0, sprᲀ A_1, sprᨾ A_2, out int A_3)
	{
		sprᤞ sprᤞ;
		for (;;)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					sprᤞ = null;
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
					int num = (int)this.ᜈ.ReadInt16(A_0 + 2);
					A_3 = num + 4;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (tbiffrecord == TBIFFRecord.MulRK)
							{
								num2 = 5;
								continue;
							}
							num2 = 3;
							continue;
						case 1:
							return sprᤞ;
						case 2:
							goto IL_00AE;
						case 3:
							if (tbiffrecord == TBIFFRecord.MulBlank)
							{
								num2 = 4;
								continue;
							}
							return sprᤞ;
						case 4:
							A_1.Length = num;
							A_1.ParseStructure(this.ᜈ, A_0 + 4, 0, this.ᜆ());
							sprᤞ = A_1;
							num2 = 2;
							continue;
						case 5:
							A_2.Length = num;
							A_2.ParseStructure(this.ᜈ, A_0 + 4, 0, this.ᜆ());
							sprᤞ = A_2;
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_00AE:
		if (true)
		{
		}
		return sprᤞ;
	}

	// Token: 0x060030D0 RID: 12496 RVA: 0x001C3828 File Offset: 0x001C2828
	private void ᜀ(int A_0, sprᤞ A_1, bool A_2)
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
		BiffRecordRaw[] array = A_1.ᜀ(A_2);
		this.ᜀ(A_0, array);
	}

	// Token: 0x060030D1 RID: 12497 RVA: 0x001C3874 File Offset: 0x001C2874
	public int \u171A(int A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			ExcelVersion excelVersion = this.ᜆ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0096;
				case 1:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					IL_0085:
					if (false)
					{
					}
					num = 0;
					continue;
					goto IL_0085;
				case 2:
					switch (excelVersion)
					{
					case ExcelVersion.Version97to2003:
						goto IL_0056;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						goto IL_0047;
					default:
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0047:
		return this.ᜈ.ReadInt32(A_0 + 4);
		IL_0056:
		return (int)this.ᜈ.ReadUInt16(A_0 + 4);
		IL_0096:
		throw new NotImplementedException();
	}

	// Token: 0x060030D2 RID: 12498 RVA: 0x001C3920 File Offset: 0x001C2920
	private void ᜂ(int A_0, int A_1)
	{
		for (;;)
		{
			ExcelVersion excelVersion = this.ᜆ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (excelVersion)
					{
					case ExcelVersion.Version97to2003:
						goto IL_004F;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						goto IL_003F;
					default:
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_0099;
				case 2:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0076;
						}
					}
					IL_0076:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_003F:
		this.ᜈ.WriteInt32(A_0 + 4, A_1);
		return;
		IL_004F:
		this.ᜈ.WriteUInt16(A_0 + 4, (ushort)A_1);
		return;
		IL_0099:
		throw new NotImplementedException();
	}

	// Token: 0x060030D3 RID: 12499 RVA: 0x001C39D0 File Offset: 0x001C29D0
	public int ᜉ(int A_0)
	{
		for (;;)
		{
			ExcelVersion excelVersion = this.ᜆ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009A;
				case 1:
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					IL_0089:
					if (false)
					{
					}
					num = 0;
					continue;
					goto IL_0089;
				case 2:
					switch (excelVersion)
					{
					case ExcelVersion.Version97to2003:
						goto IL_0050;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						goto IL_003F;
					default:
						num = 1;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_003F:
		return this.ᜈ.ReadInt32(A_0 + 4 + 4);
		IL_0050:
		return (int)this.ᜈ.ReadUInt16(A_0 + 4 + 2);
		IL_009A:
		throw new NotImplementedException();
	}

	// Token: 0x060030D4 RID: 12500 RVA: 0x001C3A80 File Offset: 0x001C2A80
	private void ᜁ(int A_0, int A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			ExcelVersion excelVersion = this.ᜆ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (excelVersion)
					{
					case ExcelVersion.Version97to2003:
						goto IL_0059;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						goto IL_0047;
					default:
						num = 2;
						continue;
					}
					break;
				case 1:
					goto IL_009D;
				case 2:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						break;
					}
					IL_008C:
					if (false)
					{
					}
					num = 1;
					continue;
					goto IL_008C;
				}
				break;
			}
		}
		IL_0047:
		this.ᜈ.WriteInt32(A_0 + 4 + 4, A_1);
		return;
		IL_0059:
		this.ᜈ.WriteUInt16(A_0 + 4 + 2, (ushort)A_1);
		return;
		IL_009D:
		throw new NotImplementedException();
	}

	// Token: 0x060030D5 RID: 12501 RVA: 0x001C3B34 File Offset: 0x001C2B34
	private int ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			ExcelVersion excelVersion = this.ᜆ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009E;
				case 1:
					switch (excelVersion)
					{
					case ExcelVersion.Version97to2003:
						goto IL_0052;
					case ExcelVersion.Version2007:
					case ExcelVersion.Version2010:
						goto IL_003F;
					default:
						num = 2;
						continue;
					}
					break;
				case 2:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_007B;
						}
					}
					IL_007B:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_003F:
		return this.ᜈ.ReadInt32(A_0 + 4 + A_1 - 4);
		IL_0052:
		return (int)this.ᜈ.ReadInt16(A_0 + 4 + A_1 - 2);
		IL_009E:
		throw new NotImplementedException();
	}

	// Token: 0x060030D6 RID: 12502 RVA: 0x001C3BE8 File Offset: 0x001C2BE8
	[CLSCompliant(false)]
	public ushort ᜀ(int A_0, bool A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0058;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 2:
			{
				ExcelVersion excelVersion;
				if (excelVersion == ExcelVersion.Version2010)
				{
					num = 5;
					continue;
				}
				goto IL_00AE;
			}
			case 4:
			{
				ExcelVersion excelVersion;
				if (excelVersion != ExcelVersion.Version2007)
				{
					num = 1;
					continue;
				}
				goto IL_004B;
			}
			case 5:
				goto IL_004B;
			case 6:
			{
				A_0 += 8;
				ExcelVersion excelVersion = this.ᜆ();
				num = 4;
				continue;
			}
			}
			if (true)
			{
			}
			if (!A_1)
			{
				num = 6;
				continue;
			}
			break;
			IL_0050:
			num = 0;
			continue;
			IL_004B:
			A_0 += 4;
			goto IL_0050;
		}
		IL_0058:
		IL_00AE:
		return this.ᜈ.ReadUInt16(A_0);
	}

	// Token: 0x060030D7 RID: 12503 RVA: 0x001C3CB0 File Offset: 0x001C2CB0
	private void ᜀ(int A_0, ushort A_1)
	{
		if (true)
		{
		}
		ExcelVersion excelVersion;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0055:
			if (excelVersion == ExcelVersion.Version2007)
			{
				goto IL_0063;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0040;
		}
		for (;;)
		{
			IL_0026:
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				num = 4;
				continue;
			case 2:
				goto IL_0085;
			case 3:
				goto IL_0055;
			case 4:
				if (excelVersion == ExcelVersion.Version2010)
				{
					num = 2;
					continue;
				}
				goto IL_0091;
			}
			goto IL_0040;
		}
		IL_006F:
		goto IL_0091;
		IL_0085:
		goto IL_0063;
		IL_0091:
		int num2;
		this.ᜈ.WriteUInt16(num2, A_1);
		return;
		IL_0040:
		num2 = A_0 + 4 + 4;
		excelVersion = this.ᜆ();
		num = 3;
		goto IL_0026;
		IL_0063:
		num2 += 4;
		num = 0;
		goto IL_0026;
	}

	// Token: 0x060030D8 RID: 12504 RVA: 0x001C3D5C File Offset: 0x001C2D5C
	internal void ᜎ()
	{
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_004C:
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A9;
				case 1:
					spr᱒.ᜀ(this.ᜈ, num2);
					num = 6;
					continue;
				case 2:
					return;
				case 3:
				{
					if (num2 >= this.ᜇ)
					{
						num = 2;
						continue;
					}
					TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num2);
					num = 5;
					continue;
				}
				case 4:
					goto IL_00A9;
				case 5:
				{
					TBIFFRecord tbiffrecord;
					if (tbiffrecord == TBIFFRecord.Formula)
					{
						num = 1;
						continue;
					}
					goto IL_0056;
				}
				case 6:
					goto IL_0056;
				}
				goto IL_004A;
				IL_0056:
				if (true)
				{
				}
				num2 = this.ᜃ(num2);
				num = 0;
				continue;
				IL_00A9:
				num = 3;
			}
			return;
		}
		default:
			if (false)
			{
			}
			break;
		}
		IL_004A:
		num2 = 0;
		goto IL_004C;
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x001C3E34 File Offset: 0x001C2E34
	private void ᜀ(int A_0, ushort A_1, int A_2, int A_3)
	{
		ExcelVersion excelVersion;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005C:
			if (excelVersion == ExcelVersion.Version2007)
			{
				goto IL_006A;
			}
			num = 4;
			break;
		default:
			if (false)
			{
			}
			goto IL_0038;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_0077;
			case 1:
				if (excelVersion == ExcelVersion.Version2010)
				{
					num = 3;
					continue;
				}
				goto IL_0099;
			case 2:
				goto IL_005C;
			case 3:
				goto IL_008D;
			case 4:
				num = 1;
				continue;
			}
			goto IL_0038;
		}
		IL_0077:
		goto IL_0099;
		IL_008D:
		goto IL_006A;
		IL_0099:
		int num2;
		A_0 += A_3 * (A_2 - num2);
		this.ᜈ.WriteUInt16(A_0, A_1);
		return;
		IL_0038:
		if (true)
		{
		}
		num2 = this.ᜉ(A_0);
		A_0 += 8;
		excelVersion = this.ᜆ();
		num = 2;
		goto IL_001E;
		IL_006A:
		A_0 += 4;
		num = 0;
		goto IL_001E;
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x001C3EF4 File Offset: 0x001C2EF4
	public TBIFFRecord ᜉ()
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
		return (TBIFFRecord)(-1);
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x001C3F30 File Offset: 0x001C2F30
	public int ᜊ()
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
		return -1;
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x001C3F6C File Offset: 0x001C2F6C
	public bool ᜐ()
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
		return true;
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x001C3FA8 File Offset: 0x001C2FA8
	public long \u171A()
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
		return -1L;
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x001C3FE8 File Offset: 0x001C2FE8
	public void ᜀ(long A_0)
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
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x001C4024 File Offset: 0x001C3024
	public int ᜀ(ExcelVersion A_0)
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
		this.\u171B();
		return Math.Max(0, this.ᜇ - 4);
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x001C4074 File Offset: 0x001C3074
	public int ᜀ(BinaryWriter A_0, DataProvider A_1, IEncryptor A_2, int A_3)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				int num3;
				short num4;
				int num5;
				spr\u24E5 spr_u24E;
				int num6;
				byte[] array;
				switch (num2)
				{
				case 1:
					num2 = 5;
					continue;
				case 2:
					if (num3 >= this.ᜇ)
					{
						num2 = 1;
						continue;
					}
					num4 = this.ᜈ.ReadInt16(num3);
					num5 = (int)this.ᜈ.ReadUInt16(num3 + 2);
					A_3 += 4;
					num3 += 4;
					num2 = 11;
					continue;
				case 3:
					if (true)
					{
					}
					goto IL_0176;
				case 4:
					spr_u24E.WriteInto(A_0, 0, num6, array);
					num6 = 0;
					num2 = 14;
					continue;
				case 5:
					if (num6 != 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0252;
				case 6:
					goto IL_0153;
				case 7:
					spr_u24E.WriteInto(A_0, 0, num6, array);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0110;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 8:
				{
					num3 = 0;
					num6 = 0;
					int num7 = array.Length;
					num2 = 3;
					continue;
				}
				case 9:
					goto IL_01BF;
				case 10:
					goto IL_0176;
				case 11:
				{
					int num7;
					if (num7 < num6 + num5 + 4)
					{
						num2 = 4;
						continue;
					}
					goto IL_0096;
				}
				case 12:
					goto IL_0074;
				case 13:
					if (A_2 != null)
					{
						goto IL_0110;
					}
					this.ᜈ.WriteInto(A_0, 0, this.ᜇ, array);
					num2 = 9;
					continue;
				case 14:
					goto IL_0096;
				}
				if (A_0 == null)
				{
					num2 = 12;
					continue;
				}
				spr_u24E = (spr\u24E5)A_1;
				array = spr_u24E.ᜅ();
				num2 = 13;
				continue;
				IL_0096:
				spr_u24E.WriteInt16(num6, num4);
				num6 += 2;
				spr_u24E.WriteInt16(num6, (short)num5);
				num6 += 2;
				this.ᜈ.CopyTo(num3, array, num6, num5);
				A_2.Encrypt(spr_u24E, num6, num5, (long)A_3);
				num6 += num5;
				A_3 += num5;
				num3 += num5;
				num2 = 10;
				continue;
				IL_0110:
				num2 = 8;
				continue;
				IL_0176:
				num2 = 2;
			}
			IL_0074:
			throw new ArgumentNullException(RecordTableEnumerator.b("㕁㙃⽅㱇⽉㹋", num));
			IL_0153:
			IL_01BF:
			IL_0252:
			return this.ᜇ;
		}
		}
	}

	// Token: 0x060030E1 RID: 12513 RVA: 0x001C42DC File Offset: 0x001C32DC
	public int \u1719(int A_0)
	{
		int num2;
		int num;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00DD:
			num = spr\u249B.ᜂ(this.ᜈ, num2, this.ᜆ());
			num3 = 5;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0055;
			}
			break;
		}
		bool flag;
		for (;;)
		{
			IL_0036:
			switch (num3)
			{
			case 0:
				goto IL_00DD;
			case 1:
				return num;
			case 2:
			{
				int num4;
				if (num4 == 517)
				{
					num3 = 0;
					continue;
				}
				return 0;
			}
			case 3:
				if (flag)
				{
					num3 = 4;
					continue;
				}
				return 0;
			case 4:
			{
				int num4 = (int)this.ᜈ.ReadInt16(num2);
				num3 = 2;
				continue;
			}
			case 5:
				if ((num & 65280) == 0)
				{
					num3 = 1;
					continue;
				}
				return 0;
			}
			goto IL_0055;
		}
		return num;
		IL_0055:
		num2 = this.ᜀ(A_0, out flag);
		if (true)
		{
		}
		num3 = 3;
		goto IL_0036;
	}

	// Token: 0x060030E2 RID: 12514 RVA: 0x001C43CC File Offset: 0x001C33CC
	public int ᜏ(int A_0)
	{
		if (true)
		{
		}
		int num2;
		ulong num;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00F4:
			num = (ulong)spr᱒.ᜃ(this.ᜈ, num2, this.ᜆ());
			num3 = 0;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_005D;
			}
			break;
		}
		bool flag;
		for (;;)
		{
			IL_003E:
			switch (num3)
			{
			case 0:
				if ((num & 18446462598732841215UL) == 18446462598732840961UL)
				{
					num3 = 2;
					continue;
				}
				return 0;
			case 1:
			{
				int num4;
				if (num4 == 6)
				{
					num3 = 3;
					continue;
				}
				return 0;
			}
			case 2:
				goto IL_00C9;
			case 3:
				goto IL_00F4;
			case 4:
				if (flag)
				{
					num3 = 5;
					continue;
				}
				return 0;
			case 5:
			{
				int num4 = (int)this.ᜈ.ReadInt16(num2);
				num3 = 1;
				continue;
			}
			}
			goto IL_005D;
		}
		IL_00C9:
		return (int)(num & 16711680UL);
		IL_005D:
		num2 = this.ᜀ(A_0, out flag);
		num3 = 4;
		goto IL_003E;
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x001C44D0 File Offset: 0x001C34D0
	public string ᜍ(int A_0)
	{
		int num2;
		int num;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EF:
			num = spr\u249B.ᜂ(this.ᜈ, num2, this.ᜆ());
			num3 = 5;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0055;
			}
			break;
		}
		bool flag;
		for (;;)
		{
			IL_0036:
			switch (num3)
			{
			case 0:
			{
				int num4 = (int)this.ᜈ.ReadInt16(num2);
				num3 = 4;
				continue;
			}
			case 1:
				if (flag)
				{
					num3 = 0;
					continue;
				}
				goto IL_00F1;
			case 2:
				goto IL_00EF;
			case 3:
				goto IL_00C0;
			case 4:
			{
				int num4;
				if (num4 == 517)
				{
					num3 = 2;
					continue;
				}
				goto IL_00F1;
			}
			case 5:
				if ((num & 65280) != 0)
				{
					if (true)
					{
					}
					num3 = 3;
					continue;
				}
				goto IL_00F1;
			}
			goto IL_0055;
		}
		IL_00C0:
		return this.\u171B(num & 255);
		IL_00F1:
		return null;
		IL_0055:
		num2 = this.ᜀ(A_0, out flag);
		num3 = 1;
		goto IL_0036;
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x001C45D0 File Offset: 0x001C35D0
	public string ᜋ(int A_0)
	{
		int num2;
		ulong num;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00FD:
			num = (ulong)spr᱒.ᜃ(this.ᜈ, num2, this.ᜆ());
			num3 = 1;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0055;
			}
			break;
		}
		bool flag;
		for (;;)
		{
			IL_0036:
			switch (num3)
			{
			case 0:
				goto IL_00FD;
			case 1:
				if (true)
				{
				}
				if ((num & 18446462598732841215UL) == 18446462598732840962UL)
				{
					num3 = 3;
					continue;
				}
				goto IL_00FF;
			case 2:
			{
				int num4;
				if (num4 == 6)
				{
					num3 = 0;
					continue;
				}
				goto IL_00FF;
			}
			case 3:
				goto IL_00D2;
			case 4:
				if (flag)
				{
					num3 = 5;
					continue;
				}
				goto IL_00FF;
			case 5:
			{
				int num4 = (int)this.ᜈ.ReadInt16(num2);
				num3 = 2;
				continue;
			}
			}
			goto IL_0055;
		}
		IL_00D2:
		return this.\u171B((int)((num & 16711680UL) >> 16));
		IL_00FF:
		return null;
		IL_0055:
		num2 = this.ᜀ(A_0, out flag);
		num3 = 4;
		goto IL_0036;
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x001C46E0 File Offset: 0x001C36E0
	public double \u171D(int A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			DateTime dateTime;
			for (;;)
			{
				bool flag;
				bool flag2;
				num = this.ᜀ(A_0, out flag, out flag2, true);
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3 = spr\u1C7C.ᜂ(this.ᜈ, num, this.ᜆ());
						string text = this.ᜍ.InnerSST[num3].ᜏ();
						string text2 = this.ᜍ.ActiveSheet[this.ᜎ, A_0 + 1].NumberFormat;
						XlsRange xlsRange = this.ᜍ.ActiveSheet[this.ᜎ, A_0 + 1] as XlsRange;
						num2 = 20;
						continue;
					}
					case 1:
						goto IL_0276;
					case 2:
					{
						string text2;
						int num4 = text2.IndexOf(';');
						num2 = 18;
						continue;
					}
					case 3:
						if (flag)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						goto IL_032B;
					case 4:
					{
						DateTime dateTime2;
						dateTime = dateTime2;
						num2 = 8;
						continue;
					}
					case 5:
						num2 = 7;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					case 7:
					{
						XlsRange xlsRange;
						if (xlsRange != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_01A1;
					}
					case 8:
						goto IL_01F4;
					case 9:
					{
						string text;
						XlsRange xlsRange;
						DateTime dateTime2;
						if (xlsRange.ᜁ(text, out dateTime2))
						{
							num2 = 4;
							continue;
						}
						goto IL_01A1;
					}
					case 10:
					{
						if (flag2)
						{
							num2 = 1;
							continue;
						}
						int num5 = (int)this.ᜈ.ReadInt16(num);
						num2 = 19;
						continue;
					}
					case 11:
						num2 = 9;
						continue;
					case 12:
					{
						string text;
						string text2;
						if (DateTime.TryParseExact(text, text2, CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
						{
							num2 = 5;
							continue;
						}
						goto IL_032B;
					}
					case 13:
					{
						int num5;
						if (num5 == 253)
						{
							num2 = 0;
							continue;
						}
						goto IL_032B;
					}
					case 14:
						goto IL_0131;
					case 15:
						goto IL_023A;
					case 16:
						goto IL_00A4;
					case 17:
					{
						int num5;
						if (num5 == 638)
						{
							num2 = 15;
							continue;
						}
						num2 = 13;
						continue;
					}
					case 18:
					{
						int num4;
						if (num4 != -1)
						{
							num2 = 21;
							continue;
						}
						goto IL_00A4;
					}
					case 19:
					{
						int num5;
						if (num5 == 515)
						{
							num2 = 14;
							continue;
						}
						num2 = 17;
						continue;
					}
					case 20:
					{
						string text2;
						if (this.ᜀ(text2))
						{
							num2 = 2;
							continue;
						}
						goto IL_032B;
					}
					case 21:
					{
						int num4;
						string text2 = text2.Remove(num4, text2.Length - num4);
						num2 = 16;
						continue;
					}
					}
					break;
					IL_00A4:
					num2 = 12;
				}
			}
			IL_0131:
			return spr\u19FF.ᜂ(this.ᜈ, num, this.ᜆ());
			IL_01A1:
			return dateTime.ToOADate();
			IL_01F4:
			goto IL_01A1;
			IL_023A:
			int num6 = sprỔ.ᜂ(this.ᜈ, num, this.ᜆ());
			return sprỔ.ᜂ(num6);
			IL_0276:
			return sprỔ.ᜂ(this.ᜈ.ReadInt32(num + 2));
			IL_032B:
			return double.NaN;
		}
		}
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x001C4A24 File Offset: 0x001C3A24
	private bool ᜀ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				string[] array = this.ᜏ;
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00E7;
					case 1:
						goto IL_0054;
					case 2:
					{
						if (num2 >= array.Length)
						{
							num3 = 1;
							continue;
						}
						string text = array[num2];
						num3 = 7;
						continue;
					}
					case 3:
						if (num > 1)
						{
							num3 = 8;
							continue;
						}
						return false;
					case 4:
						if (true)
						{
						}
						num++;
						num3 = 6;
						continue;
					case 5:
						goto IL_00E7;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						default:
							if (false)
							{
							}
							goto IL_006F;
						}
						break;
					case 7:
					{
						string text;
						if (A_0.Contains(text))
						{
							num3 = 4;
							continue;
						}
						goto IL_006F;
					}
					case 8:
						return true;
					}
					break;
					IL_0054:
					num3 = 3;
					continue;
					IL_006F:
					num2++;
					num3 = 5;
					continue;
					IL_00E7:
					num3 = 2;
				}
			}
			return true;
		}
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x001C4B3C File Offset: 0x001C3B3C
	public double \u1714(int A_0)
	{
		int num;
		for (;;)
		{
			IL_0034:
			bool flag;
			num = this.ᜀ(A_0, out flag);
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
						goto IL_009F;
					case 1:
						if (flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A1;
					case 2:
					{
						int num3;
						if (num3 == 6)
						{
							goto IL_0094;
						}
						goto IL_00A1;
					}
					case 3:
					{
						if (true)
						{
						}
						int num3 = (int)this.ᜈ.ReadInt16(num);
						num2 = 2;
						continue;
					}
					}
					goto IL_0034;
				}
				IL_0094:
				num2 = 0;
			}
		}
		IL_009F:
		return spr᱒.ᜂ(this.ᜈ, num, this.ᜆ());
		IL_00A1:
		return double.NaN;
	}

	// Token: 0x060030E8 RID: 12520 RVA: 0x001C4BF4 File Offset: 0x001C3BF4
	public string ᜀ(int A_0, SSTDictionary A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num4;
			for (;;)
			{
				bool flag;
				num = this.ᜀ(A_0, out flag);
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0128;
					case 1:
					{
						int num3;
						if (num3 == 214)
						{
							num2 = 2;
							continue;
						}
						goto IL_00DD;
					}
					case 2:
						goto IL_007B;
					case 3:
					{
						int num3;
						if (num3 == 253)
						{
							num2 = 10;
							continue;
						}
						num2 = 6;
						continue;
					}
					case 4:
						if (this.ᜆ() != ExcelVersion.Version97to2003)
						{
							num2 = 5;
							continue;
						}
						goto IL_010E;
					case 5:
						num4 += 4;
						num2 = 8;
						continue;
					case 6:
					{
						int num3;
						if (num3 != 516)
						{
							num2 = 0;
							continue;
						}
						goto IL_007B;
					}
					case 7:
					{
						int num3 = (int)this.ᜈ.ReadInt16(num);
						num2 = 3;
						continue;
					}
					case 8:
						goto IL_0076;
					case 9:
						if (flag)
						{
							num2 = 7;
							continue;
						}
						goto IL_017C;
					case 10:
						goto IL_010C;
					}
					break;
					IL_007B:
					num4 = 10;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0128:
						num2 = 1;
						break;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
			}
			IL_0076:
			goto IL_010E;
			IL_00DD:
			return null;
			IL_010C:
			int num5 = spr\u1C7C.ᜂ(this.ᜈ, num, this.ᜆ());
			return spr\u223A.ᜀ(A_1[num5]);
			IL_010E:
			if (true)
			{
			}
			int num6;
			return this.ᜈ.ReadString16Bit(num + num4, out num6);
			IL_017C:
			return null;
		}
		}
	}

	// Token: 0x060030E9 RID: 12521 RVA: 0x001C4D80 File Offset: 0x001C3D80
	public string ᜌ(int A_0)
	{
		bool flag;
		int num = this.ᜀ(A_0, out flag);
		if (!flag)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return null;
		}
		return this.ᜐ(num);
	}

	// Token: 0x060030EA RID: 12522 RVA: 0x001C4DD4 File Offset: 0x001C3DD4
	public string ᜐ(int A_0)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0069:
					if (tbiffrecord != TBIFFRecord.Formula)
					{
						num = 1;
					}
					else
					{
						int num2 = (int)this.ᜈ.ReadInt16(A_0 + 2);
						A_0 += 4 + num2;
						num = 0;
					}
					break;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (A_0 >= this.ᜇ)
						{
							num = 4;
							continue;
						}
						tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(A_0);
						num = 5;
						continue;
					case 1:
						goto IL_0076;
					case 2:
						goto IL_00A2;
					case 3:
						goto IL_0069;
					case 4:
						goto IL_00EB;
					case 5:
						if (tbiffrecord != TBIFFRecord.String)
						{
							num = 2;
							continue;
						}
						goto IL_00ED;
					}
					break;
				}
			}
			IL_0076:
			return null;
			IL_00A2:
			return null;
			IL_00EB:
			return null;
			IL_00ED:
			A_0 += 4;
			int num3 = (int)this.ᜈ.ReadInt16(A_0);
			int num4;
			return this.ᜈ.ReadString(A_0 + 2, num3, out num4, false);
		}
		}
	}

	// Token: 0x060030EB RID: 12523 RVA: 0x001C4EF4 File Offset: 0x001C3EF4
	public Ptg[] \u1712(int A_0)
	{
		int num;
		for (;;)
		{
			IL_0034:
			bool flag;
			num = this.ᜀ(A_0, out flag);
			if (true)
			{
			}
			int num2 = 3;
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
						goto IL_009F;
					case 1:
					{
						int num3;
						if (num3 == 6)
						{
							goto IL_0094;
						}
						goto IL_00A1;
					}
					case 2:
					{
						int num3 = (int)this.ᜈ.ReadInt16(num);
						num2 = 1;
						continue;
					}
					case 3:
						if (flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_00A1;
					}
					goto IL_0034;
				}
				IL_0094:
				num2 = 0;
			}
		}
		IL_009F:
		return spr᱒.ᜄ(this.ᜈ, num, this.ᜆ());
		IL_00A1:
		return null;
	}

	// Token: 0x060030EC RID: 12524 RVA: 0x001C4FA4 File Offset: 0x001C3FA4
	public XlsWorksheet.TRangeValueType ᜁ(int A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				bool flag;
				num = this.ᜀ(A_0, out flag);
				int num2 = 8;
				for (;;)
				{
					if (true)
					{
					}
					int num4;
					switch (num2)
					{
					case 0:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.RK)
						{
							num2 = 3;
							continue;
						}
						return XlsWorksheet.TRangeValueType.Number;
					}
					case 1:
						goto IL_00C3;
					case 2:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.MulRK)
						{
							num2 = 25;
							continue;
						}
						return XlsWorksheet.TRangeValueType.Number;
					}
					case 3:
						num2 = 18;
						continue;
					case 4:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.Formula)
						{
							num2 = 5;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 5:
						num2 = 2;
						continue;
					case 6:
						num2 = 21;
						continue;
					case 7:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.RString)
						{
							num2 = 6;
							continue;
						}
						return XlsWorksheet.TRangeValueType.String;
					}
					case 8:
						if (flag)
						{
							num2 = 14;
							continue;
						}
						return XlsWorksheet.TRangeValueType.Blank;
					case 9:
					{
						TBIFFRecord tbiffrecord;
						switch (tbiffrecord)
						{
						case TBIFFRecord.Number:
							return XlsWorksheet.TRangeValueType.Number;
						case TBIFFRecord.Label:
							return XlsWorksheet.TRangeValueType.String;
						case TBIFFRecord.BoolErr:
							goto IL_0128;
						default:
							num2 = 11;
							continue;
						}
						break;
					}
					case 10:
						if (!A_1)
						{
							num2 = 13;
							continue;
						}
						num2 = 15;
						continue;
					case 11:
						num2 = 0;
						continue;
					case 12:
						goto IL_00FB;
					case 13:
						num2 = 12;
						continue;
					case 14:
					{
						int num3 = (int)this.ᜈ.ReadInt16(num);
						TBIFFRecord tbiffrecord = (TBIFFRecord)num3;
						num2 = 20;
						continue;
					}
					case 15:
						goto IL_019A;
					case 16:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord != TBIFFRecord.LabelSST)
						{
							num2 = 19;
							continue;
						}
						return XlsWorksheet.TRangeValueType.String;
					}
					case 17:
						num2 = 1;
						continue;
					case 18:
						goto IL_025F;
					case 19:
						num2 = 9;
						continue;
					case 20:
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord <= TBIFFRecord.RString)
						{
							num2 = 22;
							continue;
						}
						num2 = 16;
						continue;
					}
					case 21:
						goto IL_018C;
					case 22:
						num2 = 4;
						continue;
					case 23:
						goto IL_02CE;
					case 24:
						if ((num4 & 65280) == 0)
						{
							num2 = 23;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0128;
						default:
							if (false)
							{
							}
							num2 = 17;
							continue;
						}
						break;
					case 25:
						num2 = 7;
						continue;
					}
					break;
					IL_0128:
					num4 = spr\u249B.ᜂ(this.ᜈ, num, this.ᜆ());
					num2 = 24;
				}
			}
			return XlsWorksheet.TRangeValueType.String;
			IL_00C3:
			return XlsWorksheet.TRangeValueType.Error;
			IL_00FB:
			return XlsWorksheet.TRangeValueType.Formula;
			IL_018C:
			return XlsWorksheet.TRangeValueType.Blank;
			IL_019A:
			return this.ᜀ(num);
			IL_025F:
			return XlsWorksheet.TRangeValueType.Blank;
			IL_02CE:
			return XlsWorksheet.TRangeValueType.Boolean;
		}
		}
	}

	// Token: 0x060030ED RID: 12525 RVA: 0x001C5284 File Offset: 0x001C4284
	private XlsWorksheet.TRangeValueType ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			XlsWorksheet.TRangeValueType trangeValueType;
			for (;;)
			{
				trangeValueType = XlsWorksheet.TRangeValueType.Formula;
				ulong num = (ulong)spr᱒.ᜃ(this.ᜈ, A_0, this.ᜆ());
				ulong num2 = num & 18446462598732841215UL;
				int num3 = 9;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num3)
					{
					case 0:
						goto IL_0102;
					case 1:
						if (num2 == 18446462598732840962UL)
						{
							goto IL_01E9;
						}
						num3 = 5;
						continue;
					case 2:
						goto IL_0126;
					case 3:
					{
						int num4;
						flag = this.ᜈ.ReadInt16(num4) == 519;
						goto IL_012B;
					}
					case 4:
						trangeValueType = trangeValueType;
						num3 = 0;
						continue;
					case 5:
					{
						if (num2 == 18446462598732840963UL)
						{
							num3 = 4;
							continue;
						}
						int num5 = (int)this.ᜈ.ReadInt16(A_0 + 2);
						int num4 = A_0 + 4 + num5;
						flag2 = num4 < this.ᜇ;
						num3 = 7;
						continue;
					}
					case 6:
						num3 = 3;
						continue;
					case 7:
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						num3 = 12;
						continue;
					case 8:
						trangeValueType |= XlsWorksheet.TRangeValueType.Boolean;
						num3 = 2;
						continue;
					case 9:
						if (num2 == 18446462598732840961UL)
						{
							num3 = 8;
							continue;
						}
						num3 = 1;
						continue;
					case 10:
						goto IL_01C4;
					case 11:
						trangeValueType |= (flag2 ? XlsWorksheet.TRangeValueType.String : XlsWorksheet.TRangeValueType.Number);
						num3 = 10;
						continue;
					case 12:
						flag = false;
						goto IL_012B;
					case 13:
						goto IL_00EF;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E9;
						default:
							if (false)
							{
							}
							trangeValueType |= XlsWorksheet.TRangeValueType.Error;
							num3 = 13;
							continue;
						}
						break;
					}
					break;
					IL_012B:
					flag2 = flag;
					num3 = 11;
					continue;
					IL_01E9:
					num3 = 14;
				}
			}
			IL_00EF:
			IL_0102:
			IL_0126:
			return trangeValueType;
			IL_01C4:
			if (true)
			{
			}
			return trangeValueType;
		}
		}
	}

	// Token: 0x060030EE RID: 12526 RVA: 0x001C5490 File Offset: 0x001C4490
	public bool \u1716(int A_0)
	{
		for (;;)
		{
			IL_0034:
			bool flag;
			int num = this.ᜀ(A_0, out flag);
			int num2 = 2;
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
					{
						TBIFFRecord tbiffrecord;
						if (tbiffrecord == TBIFFRecord.Formula)
						{
							goto IL_0080;
						}
						return false;
					}
					case 1:
						return true;
					case 2:
						if (flag)
						{
							num2 = 3;
							continue;
						}
						return false;
					case 3:
					{
						if (true)
						{
						}
						TBIFFRecord tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num2 = 0;
						continue;
					}
					}
					goto IL_0034;
				}
				IL_0080:
				num2 = 1;
			}
		}
		return true;
	}

	// Token: 0x060030EF RID: 12527 RVA: 0x001C552C File Offset: 0x001C452C
	public bool ᜊ(int A_0)
	{
		for (;;)
		{
			bool flag;
			int num = this.ᜀ(A_0, out flag);
			int num2 = 6;
			for (;;)
			{
				TBIFFRecord tbiffrecord;
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					if (num < this.ᜇ)
					{
						num2 = 7;
						continue;
					}
					return false;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (false)
						{
						}
						tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
						num2 = 5;
						continue;
					}
					break;
				case 3:
					if (tbiffrecord == TBIFFRecord.Array)
					{
						num2 = 0;
						continue;
					}
					return false;
				case 4:
					num = this.ᜃ(num);
					num2 = 1;
					continue;
				case 5:
					if (tbiffrecord == TBIFFRecord.Formula)
					{
						num2 = 4;
						continue;
					}
					return false;
				case 6:
					if (true)
					{
					}
					if (flag)
					{
						num2 = 2;
						continue;
					}
					return false;
				case 7:
					goto IL_006E;
				}
				break;
				IL_006E:
				tbiffrecord = (TBIFFRecord)this.ᜈ.ReadInt16(num);
				num2 = 3;
			}
		}
		return true;
	}

	// Token: 0x060030F0 RID: 12528 RVA: 0x001C5634 File Offset: 0x001C4634
	internal string \u171B(int A_0)
	{
		IDictionary errorCodeToName = FormulaUtil.ErrorCodeToName;
		if (!errorCodeToName.Contains(A_0))
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return null;
		}
		return (string)errorCodeToName[A_0];
	}

	// Token: 0x060030F1 RID: 12529 RVA: 0x001C5698 File Offset: 0x001C4698
	internal void ᜀ(XlsWorkbook A_0, int A_1)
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
		this.ᜍ = A_0;
		this.ᜎ = A_1;
	}

	// Token: 0x060030F2 RID: 12530 RVA: 0x001C56E4 File Offset: 0x001C46E4
	[CLSCompliant(false)]
	internal void ᜀ(int A_0, double A_1, spr\u21DF A_2, int A_3)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag;
				int num2 = this.ᜀ(A_0, out flag);
				int num3 = 7;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_012F;
					case 1:
					{
						int num4;
						if (num4 == 519)
						{
							num3 = 12;
							continue;
						}
						goto IL_0150;
					}
					case 2:
						goto IL_0097;
					case 3:
						goto IL_0150;
					case 4:
					{
						int num5 = A_2.GetStoreSize(this.ᜆ()) + 4;
						this.ᜀ(num2, 0, num5, A_2, A_3);
						num3 = 0;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006A;
						default:
						{
							if (false)
							{
							}
							int num4;
							if (num4 == 545)
							{
								num3 = 11;
								continue;
							}
							goto IL_0097;
						}
						}
						break;
					case 6:
						goto IL_0073;
					case 7:
						if (!flag)
						{
							goto IL_006A;
						}
						spr᱒.ᜀ(this.ᜈ, num2, this.ᜆ(), A_1);
						num2 += (int)(this.ᜈ.ReadInt16(num2 + 2) + 4);
						num3 = 10;
						continue;
					case 8:
					{
						int num4 = (int)this.ᜈ.ReadInt16(num2);
						num3 = 5;
						continue;
					}
					case 9:
						if (A_2 != null)
						{
							num3 = 4;
							continue;
						}
						return;
					case 10:
						if (num2 < this.ᜇ)
						{
							num3 = 8;
							continue;
						}
						goto IL_0150;
					case 11:
					{
						num2 = this.ᜃ(num2);
						int num4 = (int)this.ᜈ.ReadInt16(num2);
						num3 = 2;
						continue;
					}
					case 12:
						this.ᜄ(num2);
						num3 = 3;
						continue;
					}
					break;
					IL_006A:
					num3 = 6;
					continue;
					IL_0097:
					num3 = 1;
					continue;
					IL_0150:
					num3 = 9;
				}
			}
			IL_0073:
			throw new ApplicationException(RecordTableEnumerator.b("縼帾⽀ⵂ⩄㍆楈㡊⡌㭎煐㕒㩔╖㑘⹚ㅜ㹞䅠\u0d62\u1064੦୨\u0e6aὬ䅮", num));
			IL_012F:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x060030F3 RID: 12531 RVA: 0x001C58D8 File Offset: 0x001C48D8
	public ushort \u1718()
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
		return this.ᜑ;
	}

	// Token: 0x060030F4 RID: 12532 RVA: 0x001C591C File Offset: 0x001C491C
	public void ᜃ(ushort A_0)
	{
		int num = 8;
		if ((double)A_0 > 8190.0)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				break;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("瘽┿⭁⍃⹅㱇", num));
		}
		this.ᜑ = A_0;
	}

	// Token: 0x060030F5 RID: 12533 RVA: 0x001C598C File Offset: 0x001C498C
	public ushort ᜇ()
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
		return this.\u1713;
	}

	// Token: 0x060030F6 RID: 12534 RVA: 0x001C59D0 File Offset: 0x001C49D0
	public void ᜀ(ushort A_0)
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0067;
			default:
			{
				if (false)
				{
				}
				this.\u1713 = A_0;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0067;
					case 1:
						this.ᜇ(true);
						num = 0;
						continue;
					case 2:
						if (A_0 != 15)
						{
							num = 1;
							continue;
						}
						goto IL_0069;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0067:
		IL_0069:
		if (true)
		{
		}
	}

	// Token: 0x060030F7 RID: 12535 RVA: 0x001C5A50 File Offset: 0x001C4A50
	public ushort \u1717()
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
		return (ushort)(this.\u1712 & (spr\u20BA.OptionFlags)7);
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x001C5A94 File Offset: 0x001C4A94
	public void ᜂ(ushort A_0)
	{
		if (A_0 > 7)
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
				throw new ArgumentOutOfRangeException();
			}
		}
		int num = (int)this.\u1712;
		num &= -8;
		num |= (int)(A_0 & 7);
		this.\u1712 = (spr\u20BA.OptionFlags)num;
	}

	// Token: 0x060030F9 RID: 12537 RVA: 0x001C5AF4 File Offset: 0x001C4AF4
	public bool ᜣ()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.Colapsed) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x060030FA RID: 12538 RVA: 0x001C5B40 File Offset: 0x001C4B40
	public void ᜁ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.Colapsed;
				return;
			}
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-17);
	}

	// Token: 0x060030FB RID: 12539 RVA: 0x001C5BA0 File Offset: 0x001C4BA0
	public bool ᜅ()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.ZeroHeight) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x060030FC RID: 12540 RVA: 0x001C5BEC File Offset: 0x001C4BEC
	public void ᜅ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.ZeroHeight;
				return;
			}
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-33);
	}

	// Token: 0x060030FD RID: 12541 RVA: 0x001C5C4C File Offset: 0x001C4C4C
	public bool \u1713()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.BadFontHeight) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x060030FE RID: 12542 RVA: 0x001C5C98 File Offset: 0x001C4C98
	public void ᜊ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.BadFontHeight;
				return;
			}
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-65);
	}

	// Token: 0x060030FF RID: 12543 RVA: 0x001C5CF8 File Offset: 0x001C4CF8
	public bool \u1719()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.Formatted) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x06003100 RID: 12544 RVA: 0x001C5D48 File Offset: 0x001C4D48
	public void ᜇ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.Formatted;
				return;
			}
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-129);
	}

	// Token: 0x06003101 RID: 12545 RVA: 0x001C5DB0 File Offset: 0x001C4DB0
	public bool ᜟ()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.SpaceAbove) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x06003102 RID: 12546 RVA: 0x001C5E00 File Offset: 0x001C4E00
	public void ᜂ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.SpaceAbove;
				return;
			}
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-268435457);
	}

	// Token: 0x06003103 RID: 12547 RVA: 0x001C5E68 File Offset: 0x001C4E68
	public bool ᜑ()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.SpaceBelow) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x06003104 RID: 12548 RVA: 0x001C5EB8 File Offset: 0x001C4EB8
	public void ᜄ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.SpaceBelow;
				return;
			}
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-536870913);
	}

	// Token: 0x06003105 RID: 12549 RVA: 0x001C5F20 File Offset: 0x001C4F20
	public bool \u1715()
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
		return (this.\u1712 & spr\u20BA.OptionFlags.ShowOutlineGroups) != (spr\u20BA.OptionFlags)0;
	}

	// Token: 0x06003106 RID: 12550 RVA: 0x001C5F70 File Offset: 0x001C4F70
	public void ᜉ(bool A_0)
	{
		if (A_0)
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
				this.\u1712 |= spr\u20BA.OptionFlags.ShowOutlineGroups;
				return;
			}
		}
		if (true)
		{
		}
		this.\u1712 &= (spr\u20BA.OptionFlags)(-257);
	}

	// Token: 0x06003107 RID: 12551 RVA: 0x001C5FD8 File Offset: 0x001C4FD8
	ushort spr\u2502.\u1714()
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
		throw new NotImplementedException();
	}

	// Token: 0x06003108 RID: 12552 RVA: 0x001C6018 File Offset: 0x001C5018
	void spr\u2502.ᜁ(ushort A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003109 RID: 12553 RVA: 0x001C6058 File Offset: 0x001C5058
	// Note: this type is marked as 'beforefieldinit'.
	static sprᱧ()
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
		sprᱧ.ᜃ = new short[] { 190, 189 };
		sprᱧ.ᜄ = new TBIFFRecord[]
		{
			TBIFFRecord.MulBlank,
			TBIFFRecord.Blank,
			TBIFFRecord.MulRK,
			TBIFFRecord.RK
		};
	}

	// Token: 0x04001592 RID: 5522
	private const int ᜀ = 128;

	// Token: 0x04001593 RID: 5523
	private const int ᜁ = 6;

	// Token: 0x04001594 RID: 5524
	private const int ᜂ = 2;

	// Token: 0x04001595 RID: 5525
	private static readonly short[] ᜃ;

	// Token: 0x04001596 RID: 5526
	private static readonly TBIFFRecord[] ᜄ;

	// Token: 0x04001597 RID: 5527
	private int ᜅ;

	// Token: 0x04001598 RID: 5528
	private int ᜆ;

	// Token: 0x04001599 RID: 5529
	private int ᜇ;

	// Token: 0x0400159A RID: 5530
	private DataProvider ᜈ;

	// Token: 0x0400159B RID: 5531
	private sprᱧ.StorageOptions ᜉ;

	// Token: 0x0400159C RID: 5532
	private int ᜊ;

	// Token: 0x0400159D RID: 5533
	private int ᜋ;

	// Token: 0x0400159E RID: 5534
	private ExcelVersion ᜌ;

	// Token: 0x0400159F RID: 5535
	private XlsWorkbook ᜍ;

	// Token: 0x040015A0 RID: 5536
	private int ᜎ;

	// Token: 0x040015A1 RID: 5537
	private string[] ᜏ;

	// Token: 0x040015A2 RID: 5538
	private bool ᜐ;

	// Token: 0x040015A3 RID: 5539
	private ushort ᜑ;

	// Token: 0x040015A4 RID: 5540
	private spr\u20BA.OptionFlags \u1712;

	// Token: 0x040015A5 RID: 5541
	private ushort \u1713;

	// Token: 0x02000314 RID: 788
	[Flags]
	private enum StorageOptions
	{
		// Token: 0x040015A7 RID: 5543
		None = 0,
		// Token: 0x040015A8 RID: 5544
		HasRKBlank = 1,
		// Token: 0x040015A9 RID: 5545
		HasMultiRKBlank = 2,
		// Token: 0x040015AA RID: 5546
		Disposed = 4
	}

	// Token: 0x02000315 RID: 789
	// (Invoke) Token: 0x0600310B RID: 12555
	public delegate void ᜃ(TBIFFRecord A_0, int A_1, object A_2);

	// Token: 0x02000316 RID: 790
	private class ᜁ
	{
		// Token: 0x040015AB RID: 5547
		public int ᜀ;

		// Token: 0x040015AC RID: 5548
		public int ᜁ;
	}

	// Token: 0x02000317 RID: 791
	private class ᜂ
	{
		// Token: 0x040015AD RID: 5549
		public int ᜀ;

		// Token: 0x040015AE RID: 5550
		public int ᜁ;
	}

	// Token: 0x02000318 RID: 792
	// (Invoke) Token: 0x06003111 RID: 12561
	private delegate int ᜀ(object A_0);
}
