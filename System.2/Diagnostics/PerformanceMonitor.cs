using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004E2 RID: 1250
	internal class PerformanceMonitor
	{
		// Token: 0x06002F53 RID: 12115 RVA: 0x000D5919 File Offset: 0x000D3B19
		internal PerformanceMonitor(string machineName)
		{
			this.machineName = machineName;
			this.Init();
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000D5930 File Offset: 0x000D3B30
		private void Init()
		{
			try
			{
				if (this.machineName != "." && string.Compare(this.machineName, PerformanceCounterLib.ComputerName, StringComparison.OrdinalIgnoreCase) != 0)
				{
					new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
					this.perfDataKey = RegistryKey.OpenRemoteBaseKey(RegistryHive.PerformanceData, this.machineName);
				}
				else
				{
					this.perfDataKey = Registry.PerformanceData;
				}
			}
			catch (UnauthorizedAccessException)
			{
				throw new Win32Exception(5);
			}
			catch (IOException ex)
			{
				throw new Win32Exception(Marshal.GetHRForException(ex));
			}
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000D59C4 File Offset: 0x000D3BC4
		internal void Close()
		{
			if (this.perfDataKey != null)
			{
				this.perfDataKey.Close();
			}
			this.perfDataKey = null;
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000D59E0 File Offset: 0x000D3BE0
		internal byte[] GetData(string item)
		{
			int i = 17;
			int num = 0;
			int num2 = 0;
			new RegistryPermission(PermissionState.Unrestricted).Assert();
			while (i > 0)
			{
				try
				{
					return (byte[])this.perfDataKey.GetValue(item);
				}
				catch (IOException ex)
				{
					num2 = Marshal.GetHRForException(ex);
					if (num2 <= 167)
					{
						if (num2 != 6)
						{
							if (num2 != 21 && num2 != 167)
							{
								goto IL_00A1;
							}
							goto IL_0089;
						}
					}
					else if (num2 <= 258)
					{
						if (num2 != 170 && num2 != 258)
						{
							goto IL_00A1;
						}
						goto IL_0089;
					}
					else if (num2 != 1722 && num2 != 1726)
					{
						goto IL_00A1;
					}
					this.Init();
					IL_0089:
					i--;
					if (num == 0)
					{
						num = 10;
					}
					else
					{
						Thread.Sleep(num);
						num *= 2;
					}
					continue;
					IL_00A1:
					throw SharedUtils.CreateSafeWin32Exception(num2);
				}
				catch (InvalidCastException ex2)
				{
					throw new InvalidOperationException(SR.GetString("CounterDataCorrupt", new object[] { this.perfDataKey.ToString() }), ex2);
				}
			}
			throw SharedUtils.CreateSafeWin32Exception(num2);
		}

		// Token: 0x040027D0 RID: 10192
		private RegistryKey perfDataKey;

		// Token: 0x040027D1 RID: 10193
		private string machineName;
	}
}
