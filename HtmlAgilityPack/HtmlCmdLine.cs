using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000007 RID: 7
	internal class HtmlCmdLine
	{
		// Token: 0x06000041 RID: 65 RVA: 0x00002844 File Offset: 0x00000A44
		static HtmlCmdLine()
		{
			HtmlCmdLine.ParseArgs();
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002854 File Offset: 0x00000A54
		internal static string GetOption(string name, string def)
		{
			string text = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetStringArg(commandLineArgs[i], name, ref text);
			}
			return text;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002884 File Offset: 0x00000A84
		internal static string GetOption(int index, string def)
		{
			string text = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			int num = 0;
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				if (HtmlCmdLine.GetStringArg(commandLineArgs[i], ref text))
				{
					if (index == num)
					{
						return text;
					}
					text = def;
					num++;
				}
			}
			return text;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000028C4 File Offset: 0x00000AC4
		internal static bool GetOption(string name, bool def)
		{
			bool flag = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], name, ref flag);
			}
			return flag;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000028F4 File Offset: 0x00000AF4
		internal static int GetOption(string name, int def)
		{
			int num = def;
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetIntArg(commandLineArgs[i], name, ref num);
			}
			return num;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002924 File Offset: 0x00000B24
		private static void GetBoolArg(string Arg, string Name, ref bool ArgValue)
		{
			if (Arg.Length < Name.Length + 1)
			{
				return;
			}
			if ('/' != Arg[0] && '-' != Arg[0])
			{
				return;
			}
			if (Arg.Substring(1, Name.Length).ToLower() == Name.ToLower())
			{
				ArgValue = true;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000297C File Offset: 0x00000B7C
		private static void GetIntArg(string Arg, string Name, ref int ArgValue)
		{
			if (Arg.Length < Name.Length + 3)
			{
				return;
			}
			if ('/' != Arg[0] && '-' != Arg[0])
			{
				return;
			}
			if (Arg.Substring(1, Name.Length).ToLower() == Name.ToLower())
			{
				try
				{
					ArgValue = Convert.ToInt32(Arg.Substring(Name.Length + 2, Arg.Length - Name.Length - 2));
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002A0C File Offset: 0x00000C0C
		private static bool GetStringArg(string Arg, ref string ArgValue)
		{
			if ('/' == Arg[0] || '-' == Arg[0])
			{
				return false;
			}
			ArgValue = Arg;
			return true;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002A2C File Offset: 0x00000C2C
		private static void GetStringArg(string Arg, string Name, ref string ArgValue)
		{
			if (Arg.Length < Name.Length + 3)
			{
				return;
			}
			if ('/' != Arg[0] && '-' != Arg[0])
			{
				return;
			}
			if (Arg.Substring(1, Name.Length).ToLower() == Name.ToLower())
			{
				ArgValue = Arg.Substring(Name.Length + 2, Arg.Length - Name.Length - 2);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002AA0 File Offset: 0x00000CA0
		private static void ParseArgs()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 1; i < commandLineArgs.Length; i++)
			{
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], "?", ref HtmlCmdLine.Help);
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], "h", ref HtmlCmdLine.Help);
				HtmlCmdLine.GetBoolArg(commandLineArgs[i], "help", ref HtmlCmdLine.Help);
			}
		}

		// Token: 0x04000016 RID: 22
		internal static bool Help = false;
	}
}
