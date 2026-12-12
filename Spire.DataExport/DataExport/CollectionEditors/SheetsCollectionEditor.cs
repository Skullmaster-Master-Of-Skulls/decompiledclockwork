using System;
using System.ComponentModel.Design;
using Spire.DataExport.XLS;

namespace Spire.DataExport.CollectionEditors
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000196 RID: 406
	public class SheetsCollectionEditor : CollectionEditor
	{
		// Token: 0x06000B27 RID: 2855 RVA: 0x000735AC File Offset: 0x000725AC
		public SheetsCollectionEditor(Type Type)
			: base(Type)
		{
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x000735C0 File Offset: 0x000725C0
		protected override object CreateInstance(Type itemType)
		{
			int num = 7;
			WorkSheet workSheet;
			for (;;)
			{
				IL_002D:
				workSheet = base.CreateInstance(itemType) as WorkSheet;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E4:
					num2 = 1;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (base.Context != null)
						{
							num2 = 5;
							continue;
						}
						return workSheet;
					case 1:
						return workSheet;
					case 2:
						if (base.Context.Instance is CellExport)
						{
							num2 = 4;
							continue;
						}
						return workSheet;
					case 3:
						num2 = 2;
						continue;
					case 4:
						goto IL_0119;
					case 5:
						num2 = 6;
						continue;
					case 6:
						if (base.Context.Instance != null)
						{
							num2 = 3;
							continue;
						}
						return workSheet;
					}
					goto IL_002D;
				}
				IL_0119:
				workSheet.ExportCell = base.Context.Instance as CellExport;
				workSheet.SheetName = string.Format(HyperlinksCollectionEditor.b("瀢䴤䈦䰨弪ബ吮İ串", num), (base.Context.Instance as CellExport).Sheets.Count + 1);
				workSheet.Name = workSheet.SheetName;
				goto IL_00E4;
			}
			return workSheet;
		}
	}
}
