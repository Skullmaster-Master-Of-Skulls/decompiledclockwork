using System;
using System.IO;
using System.Windows.Forms;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004F9 RID: 1273
internal class spr\u2322 : spr\u214D
{
	// Token: 0x06004DC8 RID: 19912 RVA: 0x002F799C File Offset: 0x002F699C
	public spr\u2322()
		: this(null)
	{
	}

	// Token: 0x06004DC9 RID: 19913 RVA: 0x002F79B0 File Offset: 0x002F69B0
	public spr\u2322(spr\u214D A_0)
	{
		int num = 7;
		base..ctor(null, A_0);
		this.ᜂ(RecordTableEnumerator.b("缼嘾❀╂組", num));
	}

	// Token: 0x06004DCA RID: 19914 RVA: 0x002F79E4 File Offset: 0x002F69E4
	public spr\u2322(IWorksheet A_0, spr\u214D A_1)
	{
		int num = 4;
		base..ctor(A_0, A_1);
		this.ᜂ(RecordTableEnumerator.b("砹唻堽☿穁", num));
	}

	// Token: 0x06004DCB RID: 19915 RVA: 0x002F7A18 File Offset: 0x002F6A18
	protected override IWorkbook ᜀ(IDataObject A_0, IWorkbooks A_1)
	{
		int num = 11;
		int num2 = 1;
		object data;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0063;
			case 2:
				if (data != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00DC;
			case 3:
				goto IL_00A1;
			case 4:
				data = A_0.GetData(RecordTableEnumerator.b("\u0340⩂⍄ⅆ煈", num), true);
				num2 = 2;
				continue;
			case 5:
				if (A_0.GetDataPresent(RecordTableEnumerator.b("\u0340⩂⍄ⅆ煈", num), true))
				{
					num2 = 4;
					continue;
				}
				goto IL_00DC;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0063:
				num2 = 5;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (A_0 == null)
				{
					goto IL_00DC;
				}
				num2 = 0;
				break;
			}
		}
		IL_00A1:
		Stream stream = (Stream)data;
		return A_1.Open(stream, ExcelParseOptions.Default);
		IL_00DC:
		return null;
	}

	// Token: 0x06004DCC RID: 19916 RVA: 0x002F7B04 File Offset: 0x002F6B04
	protected override void ᜀ(IDataObject A_0)
	{
		int num = 12;
		if (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("♁╃㉅⥇Չ⹋\u244d㕏ㅑ⁓", num));
			}
		}
		A_0.SetData(this.ᜇ(), this.ᜁ());
	}

	// Token: 0x06004DCD RID: 19917 RVA: 0x002F7B74 File Offset: 0x002F6B74
	protected override void ᜀ(IDataObject A_0, IXLSRange A_1)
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

	// Token: 0x06004DCE RID: 19918 RVA: 0x002F7BB0 File Offset: 0x002F6BB0
	private MemoryStream ᜁ()
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				XlsWorkbook xlsWorkbook = (XlsWorkbook)base.ᜅ();
				RecordArrayList recordArrayList = new RecordArrayList();
				xlsWorkbook.ᜀ(recordArrayList, (XlsWorksheet)base.ᜆ());
				recordArrayList.UpdateBiffRecordsOffsets();
				memoryStream = new MemoryStream();
				spr\u2496 spr_u = xlsWorkbook.AppImplementation.ᜄ();
				try
				{
					spr\u20C3 spr_u20C = spr_u.ᜀ();
					spr\u1FDC spr_u1FDC = spr_u20C.ᜀ(RecordTableEnumerator.b("樼倾㍀⡂❄⡆♈⁊", num));
					try
					{
						sprᡄ sprᡄ = new sprᡄ(spr_u1FDC, false);
						try
						{
							sprᡄ.ᜀ(recordArrayList, null);
						}
						finally
						{
							int num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_00CA;
								case 2:
									((IDisposable)sprᡄ).Dispose();
									num2 = 0;
									continue;
								}
								if (sprᡄ == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_00CA:;
						}
						spr_u1FDC.Flush();
					}
					finally
					{
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_0113;
							case 2:
								((IDisposable)spr_u1FDC).Dispose();
								num2 = 1;
								continue;
							}
							if (spr_u1FDC == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_0113:;
					}
					spr_u.ᜀ(memoryStream);
				}
				finally
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							spr_u.Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_015A;
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_015A:;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0173;
				}
			}
			IL_0173:
			if (true)
			{
			}
			if (false)
			{
			}
			return memoryStream;
		}
		}
	}

	// Token: 0x06004DCF RID: 19919 RVA: 0x002F7D74 File Offset: 0x002F6D74
	public override IDataObject ᜀ()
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
		MemoryStream memoryStream = this.ᜁ();
		return new DataObject(this.ᜇ(), memoryStream);
	}

	// Token: 0x06004DD0 RID: 19920 RVA: 0x002F7DC4 File Offset: 0x002F6DC4
	public override IDataObject ᜀ(IXLSRange A_0)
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
		return new DataObject();
	}

	// Token: 0x04002335 RID: 9013
	public new const string ᜀ = "Biff8";
}
