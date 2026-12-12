using System;

namespace System.Diagnostics
{
	/// <summary>Holds instance data associated with a performance counter sample.</summary>
	// Token: 0x020004D7 RID: 1239
	public class InstanceData
	{
		/// <summary>Initializes a new instance of the InstanceData class, using the specified sample and performance counter instance.</summary>
		/// <param name="instanceName">The name of an instance associated with the performance counter.</param>
		/// <param name="sample">A <see cref="T:System.Diagnostics.CounterSample" /> taken from the instance specified by the <paramref name="instanceName" /> parameter.</param>
		// Token: 0x06002EC8 RID: 11976 RVA: 0x000D2575 File Offset: 0x000D0775
		public InstanceData(string instanceName, CounterSample sample)
		{
			this.instanceName = instanceName;
			this.sample = sample;
		}

		/// <summary>Gets the instance name associated with this instance data.</summary>
		/// <returns>The name of an instance associated with the performance counter.</returns>
		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x000D258B File Offset: 0x000D078B
		public string InstanceName
		{
			get
			{
				return this.instanceName;
			}
		}

		/// <summary>Gets the performance counter sample that generated this data.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.CounterSample" /> taken from the instance specified by the <see cref="P:System.Diagnostics.InstanceData.InstanceName" /> property.</returns>
		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x000D2593 File Offset: 0x000D0793
		public CounterSample Sample
		{
			get
			{
				return this.sample;
			}
		}

		/// <summary>Gets the raw data value associated with the performance counter sample.</summary>
		/// <returns>The raw value read by the performance counter sample associated with the <see cref="P:System.Diagnostics.InstanceData.Sample" /> property.</returns>
		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002ECB RID: 11979 RVA: 0x000D259B File Offset: 0x000D079B
		public long RawValue
		{
			get
			{
				return this.sample.RawValue;
			}
		}

		// Token: 0x04002784 RID: 10116
		private string instanceName;

		// Token: 0x04002785 RID: 10117
		private CounterSample sample;
	}
}
