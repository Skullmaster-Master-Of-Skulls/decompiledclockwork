using System;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004E5 RID: 1253
	internal class CounterDefinitionSample
	{
		// Token: 0x06002F5C RID: 12124 RVA: 0x000D629C File Offset: 0x000D449C
		internal CounterDefinitionSample(Microsoft.Win32.NativeMethods.PERF_COUNTER_DEFINITION perfCounter, CategorySample categorySample, int instanceNumber)
		{
			this.NameIndex = perfCounter.CounterNameTitleIndex;
			this.CounterType = perfCounter.CounterType;
			this.offset = perfCounter.CounterOffset;
			this.size = perfCounter.CounterSize;
			if (instanceNumber == -1)
			{
				this.instanceValues = new long[1];
			}
			else
			{
				this.instanceValues = new long[instanceNumber];
			}
			this.categorySample = categorySample;
		}

		// Token: 0x06002F5D RID: 12125 RVA: 0x000D6304 File Offset: 0x000D4504
		private long ReadValue(IntPtr pointer)
		{
			if (this.size == 4)
			{
				return (long)((ulong)Marshal.ReadInt32((IntPtr)((long)pointer + (long)this.offset)));
			}
			if (this.size == 8)
			{
				return Marshal.ReadInt64((IntPtr)((long)pointer + (long)this.offset));
			}
			return -1L;
		}

		// Token: 0x06002F5E RID: 12126 RVA: 0x000D6358 File Offset: 0x000D4558
		internal CounterSample GetInstanceValue(string instanceName)
		{
			if (!this.categorySample.InstanceNameTable.ContainsKey(instanceName))
			{
				if (instanceName.Length > 127)
				{
					instanceName = instanceName.Substring(0, 127);
				}
				if (!this.categorySample.InstanceNameTable.ContainsKey(instanceName))
				{
					throw new InvalidOperationException(SR.GetString("CantReadInstance", new object[] { instanceName }));
				}
			}
			int num = (int)this.categorySample.InstanceNameTable[instanceName];
			long num2 = this.instanceValues[num];
			long num3 = 0L;
			if (this.BaseCounterDefinitionSample != null)
			{
				CategorySample categorySample = this.BaseCounterDefinitionSample.categorySample;
				int num4 = (int)categorySample.InstanceNameTable[instanceName];
				num3 = this.BaseCounterDefinitionSample.instanceValues[num4];
			}
			return new CounterSample(num2, num3, this.categorySample.CounterFrequency, this.categorySample.SystemFrequency, this.categorySample.TimeStamp, this.categorySample.TimeStamp100nSec, (PerformanceCounterType)this.CounterType, this.categorySample.CounterTimeStamp);
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x000D6458 File Offset: 0x000D4658
		internal InstanceDataCollection ReadInstanceData(string counterName)
		{
			InstanceDataCollection instanceDataCollection = new InstanceDataCollection(counterName);
			string[] array = new string[this.categorySample.InstanceNameTable.Count];
			this.categorySample.InstanceNameTable.Keys.CopyTo(array, 0);
			int[] array2 = new int[this.categorySample.InstanceNameTable.Count];
			this.categorySample.InstanceNameTable.Values.CopyTo(array2, 0);
			for (int i = 0; i < array.Length; i++)
			{
				long num = 0L;
				if (this.BaseCounterDefinitionSample != null)
				{
					CategorySample categorySample = this.BaseCounterDefinitionSample.categorySample;
					int num2 = (int)categorySample.InstanceNameTable[array[i]];
					num = this.BaseCounterDefinitionSample.instanceValues[num2];
				}
				CounterSample counterSample = new CounterSample(this.instanceValues[array2[i]], num, this.categorySample.CounterFrequency, this.categorySample.SystemFrequency, this.categorySample.TimeStamp, this.categorySample.TimeStamp100nSec, (PerformanceCounterType)this.CounterType, this.categorySample.CounterTimeStamp);
				instanceDataCollection.Add(array[i], new InstanceData(array[i], counterSample));
			}
			return instanceDataCollection;
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000D6580 File Offset: 0x000D4780
		internal CounterSample GetSingleValue()
		{
			long num = this.instanceValues[0];
			long num2 = 0L;
			if (this.BaseCounterDefinitionSample != null)
			{
				num2 = this.BaseCounterDefinitionSample.instanceValues[0];
			}
			return new CounterSample(num, num2, this.categorySample.CounterFrequency, this.categorySample.SystemFrequency, this.categorySample.TimeStamp, this.categorySample.TimeStamp100nSec, (PerformanceCounterType)this.CounterType, this.categorySample.CounterTimeStamp);
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000D65F4 File Offset: 0x000D47F4
		internal void SetInstanceValue(int index, IntPtr dataRef)
		{
			long num = this.ReadValue(dataRef);
			this.instanceValues[index] = num;
		}

		// Token: 0x040027E0 RID: 10208
		internal readonly int NameIndex;

		// Token: 0x040027E1 RID: 10209
		internal readonly int CounterType;

		// Token: 0x040027E2 RID: 10210
		internal CounterDefinitionSample BaseCounterDefinitionSample;

		// Token: 0x040027E3 RID: 10211
		private readonly int size;

		// Token: 0x040027E4 RID: 10212
		private readonly int offset;

		// Token: 0x040027E5 RID: 10213
		private long[] instanceValues;

		// Token: 0x040027E6 RID: 10214
		private CategorySample categorySample;
	}
}
