using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200000A RID: 10
	internal static class LocalAppContext
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000226A File Offset: 0x0000046A
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002271 File Offset: 0x00000471
		private static bool DisableCaching { get; set; }

		// Token: 0x0600000A RID: 10 RVA: 0x00002279 File Offset: 0x00000479
		static LocalAppContext()
		{
			AppContextDefaultValues.PopulateDefaultValues();
			LocalAppContext.DisableCaching = LocalAppContext.IsSwitchEnabled("TestSwitch.LocalAppContext.DisableCaching");
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022B0 File Offset: 0x000004B0
		public static bool IsSwitchEnabled(string switchName)
		{
			bool flag;
			if (LocalAppContext.s_canForwardCalls && LocalAppContext.TryGetSwitchFromCentralAppContext(switchName, out flag))
			{
				return flag;
			}
			return LocalAppContext.IsSwitchEnabledLocal(switchName);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022DC File Offset: 0x000004DC
		private static bool IsSwitchEnabledLocal(string switchName)
		{
			Dictionary<string, bool> dictionary = LocalAppContext.s_switchMap;
			bool flag3;
			bool flag2;
			lock (dictionary)
			{
				flag2 = LocalAppContext.s_switchMap.TryGetValue(switchName, out flag3);
			}
			return flag2 && flag3;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000232C File Offset: 0x0000052C
		private static bool SetupDelegate()
		{
			Type type = typeof(object).Assembly.GetType("System.AppContext");
			if (type == null)
			{
				return false;
			}
			MethodInfo method = type.GetMethod("TryGetSwitch", BindingFlags.Static | BindingFlags.Public, null, new Type[]
			{
				typeof(string),
				typeof(bool).MakeByRefType()
			}, null);
			if (method == null)
			{
				return false;
			}
			LocalAppContext.TryGetSwitchFromCentralAppContext = (LocalAppContext.TryGetSwitchDelegate)Delegate.CreateDelegate(typeof(LocalAppContext.TryGetSwitchDelegate), method);
			return true;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023B9 File Offset: 0x000005B9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int switchValue)
		{
			return switchValue >= 0 && (switchValue > 0 || LocalAppContext.GetCachedSwitchValueInternal(switchName, ref switchValue));
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000023D0 File Offset: 0x000005D0
		private static bool GetCachedSwitchValueInternal(string switchName, ref int switchValue)
		{
			if (LocalAppContext.DisableCaching)
			{
				return LocalAppContext.IsSwitchEnabled(switchName);
			}
			bool flag = LocalAppContext.IsSwitchEnabled(switchName);
			switchValue = (flag ? 1 : (-1));
			return flag;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023FC File Offset: 0x000005FC
		internal static void DefineSwitchDefault(string switchName, bool initialValue)
		{
			LocalAppContext.s_switchMap[switchName] = initialValue;
		}

		// Token: 0x040000A3 RID: 163
		private static LocalAppContext.TryGetSwitchDelegate TryGetSwitchFromCentralAppContext;

		// Token: 0x040000A4 RID: 164
		private static bool s_canForwardCalls = LocalAppContext.SetupDelegate();

		// Token: 0x040000A5 RID: 165
		private static Dictionary<string, bool> s_switchMap = new Dictionary<string, bool>();

		// Token: 0x040000A6 RID: 166
		private static readonly object s_syncLock = new object();

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x0600010B RID: 267
		private delegate bool TryGetSwitchDelegate(string switchName, out bool value);
	}
}
