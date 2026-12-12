using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000060 RID: 96
	internal static class LocalAppContext
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000D798 File Offset: 0x0000B998
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000D79F File Offset: 0x0000B99F
		private static bool DisableCaching { get; set; }

		// Token: 0x06000360 RID: 864 RVA: 0x0000D7A7 File Offset: 0x0000B9A7
		static LocalAppContext()
		{
			AppContextDefaultValues.PopulateDefaultValues();
			LocalAppContext.DisableCaching = LocalAppContext.IsSwitchEnabled("TestSwitch.LocalAppContext.DisableCaching");
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000D7DC File Offset: 0x0000B9DC
		public static bool IsSwitchEnabled(string switchName)
		{
			bool flag;
			if (LocalAppContext.s_canForwardCalls && LocalAppContext.TryGetSwitchFromCentralAppContext(switchName, out flag))
			{
				return flag;
			}
			return LocalAppContext.IsSwitchEnabledLocal(switchName);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000D808 File Offset: 0x0000BA08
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

		// Token: 0x06000363 RID: 867 RVA: 0x0000D858 File Offset: 0x0000BA58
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

		// Token: 0x06000364 RID: 868 RVA: 0x0000D8E5 File Offset: 0x0000BAE5
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal static bool GetCachedSwitchValue(string switchName, ref int switchValue)
		{
			return switchValue >= 0 && (switchValue > 0 || LocalAppContext.GetCachedSwitchValueInternal(switchName, ref switchValue));
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000D8FC File Offset: 0x0000BAFC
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

		// Token: 0x06000366 RID: 870 RVA: 0x0000D928 File Offset: 0x0000BB28
		internal static void DefineSwitchDefault(string switchName, bool initialValue)
		{
			LocalAppContext.s_switchMap[switchName] = initialValue;
		}

		// Token: 0x04000187 RID: 391
		private static LocalAppContext.TryGetSwitchDelegate TryGetSwitchFromCentralAppContext;

		// Token: 0x04000188 RID: 392
		private static bool s_canForwardCalls = LocalAppContext.SetupDelegate();

		// Token: 0x04000189 RID: 393
		private static Dictionary<string, bool> s_switchMap = new Dictionary<string, bool>();

		// Token: 0x0400018A RID: 394
		private static readonly object s_syncLock = new object();

		// Token: 0x02000306 RID: 774
		// (Invoke) Token: 0x06002D9B RID: 11675
		private delegate bool TryGetSwitchDelegate(string switchName, out bool value);
	}
}
