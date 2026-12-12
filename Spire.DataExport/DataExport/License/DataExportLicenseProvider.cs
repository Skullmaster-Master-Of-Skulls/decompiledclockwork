using System;
using System.ComponentModel;
using Spire.License;

namespace Spire.DataExport.License
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000194 RID: 404
	public class DataExportLicenseProvider : global::System.ComponentModel.LicenseProvider
	{
		// Token: 0x06000B23 RID: 2851 RVA: 0x000732E0 File Offset: 0x000722E0
		public override License GetLicense(LicenseContext context, Type type, object instance, bool allowExceptions)
		{
			License license;
			for (;;)
			{
				license = new Spire.License.LicenseProvider().GetLicense(context, type, instance, allowExceptions);
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0040;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						if (((LicenseInfo)license).IsUpdateRightExpired)
						{
							num = 3;
							continue;
						}
						num = 5;
						continue;
					case 3:
						goto IL_00EF;
					case 4:
						goto IL_0076;
					case 5:
						if (((LicenseInfo)license).Type != LicenseType.Runtime)
						{
							num = 4;
							continue;
						}
						goto IL_00F1;
					case 6:
						if (true)
						{
						}
						num = 7;
						continue;
					case 7:
						if (license.GetType() == typeof(LicenseInfo))
						{
							num = 1;
							continue;
						}
						goto IL_0078;
					}
					break;
					IL_0040:
					if (license == null)
					{
						goto IL_0078;
					}
					num = 6;
				}
			}
			IL_0076:
			return null;
			IL_0078:
			return null;
			IL_00EF:
			goto IL_0078;
			IL_00F1:
			return new spr\u21E5(license.LicenseKey);
		}
	}
}
