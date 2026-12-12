using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200000C RID: 12
	internal static class LocalAppContext
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000013 RID: 19 RVA: 0x0000211C File Offset: 0x0000031C
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002123 File Offset: 0x00000323
		private static bool DisableCaching { get; set; }

		// Token: 0x06000015 RID: 21 RVA: 0x0000212B File Offset: 0x0000032B
		static LocalAppContext()
		{
			AppContextDefaultValues.PopulateDefaultValues();
			LocalAppContext.DisableCaching = LocalAppContext.IsSwitchEnabled("TestSwitch.LocalAppContext.DisableCaching");
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002160 File Offset: 0x00000360
		public static bool IsSwitchEnabled(string switchName)
		{
			bool flag;
			if (LocalAppContext.s_canForwardCalls && LocalAppContext.TryGetSwitchFromCentralAppContext(switchName, out flag))
			{
				return flag;
			}
			return LocalAppContext.IsSwitchEnabledLocal(switchName);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000218C File Offset: 0x0000038C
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

		// Token: 0x06000018 RID: 24 RVA: 0x000021DC File Offset: 0x000003DC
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

		// Token: 0x06000019 RID: 25 RVA: 0x00002269 File Offset: 0x00000469
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int switchValue)
		{
			return switchValue >= 0 && (switchValue > 0 || LocalAppContext.GetCachedSwitchValueInternal(switchName, ref switchValue));
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002280 File Offset: 0x00000480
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

		// Token: 0x0600001B RID: 27 RVA: 0x000022AC File Offset: 0x000004AC
		internal static void DefineSwitchDefault(string switchName, bool initialValue)
		{
			LocalAppContext.s_switchMap[switchName] = initialValue;
		}

		// Token: 0x040000A8 RID: 168
		private static LocalAppContext.TryGetSwitchDelegate TryGetSwitchFromCentralAppContext;

		// Token: 0x040000A9 RID: 169
		private static bool s_canForwardCalls = LocalAppContext.SetupDelegate();

		// Token: 0x040000AA RID: 170
		private static Dictionary<string, bool> s_switchMap = new Dictionary<string, bool>();

		// Token: 0x040000AB RID: 171
		private static readonly object s_syncLock = new object();

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x060007C6 RID: 1990
		private delegate bool TryGetSwitchDelegate(string switchName, out bool value);
	}
}
