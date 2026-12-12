using System;

namespace System.Configuration
{
	// Token: 0x020008A6 RID: 2214
	internal static class ConfigPathUtility
	{
		// Token: 0x06006781 RID: 26497 RVA: 0x0016FE24 File Offset: 0x0016E024
		internal static bool IsValid(string configPath)
		{
			if (string.IsNullOrEmpty(configPath))
			{
				return false;
			}
			int num = -1;
			for (int i = 0; i <= configPath.Length; i++)
			{
				char c;
				if (i < configPath.Length)
				{
					c = configPath[i];
				}
				else
				{
					c = '/';
				}
				if (c == '\\')
				{
					return false;
				}
				if (c == '/')
				{
					if (i == num + 1)
					{
						return false;
					}
					if (i == num + 2 && configPath[num + 1] == '.')
					{
						return false;
					}
					if (i == num + 3 && configPath[num + 1] == '.' && configPath[num + 2] == '.')
					{
						return false;
					}
					num = i;
				}
			}
			return true;
		}

		// Token: 0x06006782 RID: 26498 RVA: 0x0016FEB4 File Offset: 0x0016E0B4
		internal static string GetParent(string configPath)
		{
			if (string.IsNullOrEmpty(configPath))
			{
				return null;
			}
			int num = configPath.LastIndexOf('/');
			string text;
			if (num == -1)
			{
				text = null;
			}
			else
			{
				text = configPath.Substring(0, num);
			}
			return text;
		}

		// Token: 0x040035AE RID: 13742
		private const char SeparatorChar = '/';
	}
}
