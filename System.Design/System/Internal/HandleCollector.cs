using System;
using System.Threading;

namespace System.Internal
{
	// Token: 0x02000397 RID: 919
	internal sealed class HandleCollector
	{
		// Token: 0x14000057 RID: 87
		// (add) Token: 0x0600256F RID: 9583 RVA: 0x000EB07C File Offset: 0x000E927C
		// (remove) Token: 0x06002570 RID: 9584 RVA: 0x000EB0B0 File Offset: 0x000E92B0
		internal static event HandleChangeEventHandler HandleAdded;

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x06002571 RID: 9585 RVA: 0x000EB0E4 File Offset: 0x000E92E4
		// (remove) Token: 0x06002572 RID: 9586 RVA: 0x000EB118 File Offset: 0x000E9318
		internal static event HandleChangeEventHandler HandleRemoved;

		// Token: 0x06002573 RID: 9587 RVA: 0x000EB14B File Offset: 0x000E934B
		internal static IntPtr Add(IntPtr handle, int type)
		{
			HandleCollector.handleTypes[type - 1].Add(handle);
			return handle;
		}

		// Token: 0x06002574 RID: 9588 RVA: 0x000EB160 File Offset: 0x000E9360
		internal static void SuspendCollect()
		{
			object obj = HandleCollector.internalSyncObject;
			lock (obj)
			{
				HandleCollector.suspendCount++;
			}
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x000EB1A8 File Offset: 0x000E93A8
		internal static void ResumeCollect()
		{
			bool flag = false;
			object obj = HandleCollector.internalSyncObject;
			lock (obj)
			{
				if (HandleCollector.suspendCount > 0)
				{
					HandleCollector.suspendCount--;
				}
				if (HandleCollector.suspendCount == 0)
				{
					for (int i = 0; i < HandleCollector.handleTypeCount; i++)
					{
						HandleCollector.HandleType handleType = HandleCollector.handleTypes[i];
						lock (handleType)
						{
							if (HandleCollector.handleTypes[i].NeedCollection())
							{
								flag = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				GC.Collect();
			}
		}

		// Token: 0x06002576 RID: 9590 RVA: 0x000EB258 File Offset: 0x000E9458
		internal static int RegisterType(string typeName, int expense, int initialThreshold)
		{
			object obj = HandleCollector.internalSyncObject;
			int num;
			lock (obj)
			{
				if (HandleCollector.handleTypeCount == 0 || HandleCollector.handleTypeCount == HandleCollector.handleTypes.Length)
				{
					HandleCollector.HandleType[] array = new HandleCollector.HandleType[HandleCollector.handleTypeCount + 10];
					if (HandleCollector.handleTypes != null)
					{
						Array.Copy(HandleCollector.handleTypes, 0, array, 0, HandleCollector.handleTypeCount);
					}
					HandleCollector.handleTypes = array;
				}
				HandleCollector.handleTypes[HandleCollector.handleTypeCount++] = new HandleCollector.HandleType(typeName, expense, initialThreshold);
				num = HandleCollector.handleTypeCount;
			}
			return num;
		}

		// Token: 0x06002577 RID: 9591 RVA: 0x000EB2F8 File Offset: 0x000E94F8
		internal static IntPtr Remove(IntPtr handle, int type)
		{
			return HandleCollector.handleTypes[type - 1].Remove(handle);
		}

		// Token: 0x04001B53 RID: 6995
		private static HandleCollector.HandleType[] handleTypes;

		// Token: 0x04001B54 RID: 6996
		private static int handleTypeCount;

		// Token: 0x04001B55 RID: 6997
		private static int suspendCount;

		// Token: 0x04001B58 RID: 7000
		private static object internalSyncObject = new object();

		// Token: 0x020005AD RID: 1453
		private class HandleType
		{
			// Token: 0x060033C2 RID: 13250 RVA: 0x0011B255 File Offset: 0x00119455
			internal HandleType(string name, int expense, int initialThreshHold)
			{
				this.name = name;
				this.initialThreshHold = initialThreshHold;
				this.threshHold = initialThreshHold;
				this.deltaPercent = 100 - expense;
			}

			// Token: 0x060033C3 RID: 13251 RVA: 0x0011B27C File Offset: 0x0011947C
			internal void Add(IntPtr handle)
			{
				if (handle == IntPtr.Zero)
				{
					return;
				}
				bool flag = false;
				int num = 0;
				lock (this)
				{
					this.handleCount++;
					flag = this.NeedCollection();
					num = this.handleCount;
				}
				object internalSyncObject = HandleCollector.internalSyncObject;
				lock (internalSyncObject)
				{
					if (HandleCollector.HandleAdded != null)
					{
						HandleCollector.HandleAdded(this.name, handle, num);
					}
				}
				if (!flag)
				{
					return;
				}
				if (flag)
				{
					GC.Collect();
					int num2 = (100 - this.deltaPercent) / 4;
					Thread.Sleep(num2);
				}
			}

			// Token: 0x060033C4 RID: 13252 RVA: 0x0011B348 File Offset: 0x00119548
			internal int GetHandleCount()
			{
				int num;
				lock (this)
				{
					num = this.handleCount;
				}
				return num;
			}

			// Token: 0x060033C5 RID: 13253 RVA: 0x0011B388 File Offset: 0x00119588
			internal bool NeedCollection()
			{
				if (HandleCollector.suspendCount > 0)
				{
					return false;
				}
				if (this.handleCount > this.threshHold)
				{
					this.threshHold = this.handleCount + this.handleCount * this.deltaPercent / 100;
					return true;
				}
				int num = 100 * this.threshHold / (100 + this.deltaPercent);
				if (num >= this.initialThreshHold && this.handleCount < (int)((float)num * 0.9f))
				{
					this.threshHold = num;
				}
				return false;
			}

			// Token: 0x060033C6 RID: 13254 RVA: 0x0011B404 File Offset: 0x00119604
			internal IntPtr Remove(IntPtr handle)
			{
				if (handle == IntPtr.Zero)
				{
					return handle;
				}
				int num = 0;
				lock (this)
				{
					this.handleCount--;
					if (this.handleCount < 0)
					{
						this.handleCount = 0;
					}
					num = this.handleCount;
				}
				object internalSyncObject = HandleCollector.internalSyncObject;
				lock (internalSyncObject)
				{
					if (HandleCollector.HandleRemoved != null)
					{
						HandleCollector.HandleRemoved(this.name, handle, num);
					}
				}
				return handle;
			}

			// Token: 0x040022B4 RID: 8884
			internal readonly string name;

			// Token: 0x040022B5 RID: 8885
			private int initialThreshHold;

			// Token: 0x040022B6 RID: 8886
			private int threshHold;

			// Token: 0x040022B7 RID: 8887
			private int handleCount;

			// Token: 0x040022B8 RID: 8888
			private readonly int deltaPercent;
		}
	}
}
