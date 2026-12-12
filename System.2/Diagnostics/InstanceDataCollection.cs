using System;
using System.Collections;
using System.Globalization;

namespace System.Diagnostics
{
	/// <summary>Provides a strongly typed collection of <see cref="T:System.Diagnostics.InstanceData" /> objects.</summary>
	// Token: 0x020004D8 RID: 1240
	public class InstanceDataCollection : DictionaryBase
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.InstanceDataCollection" /> class, using the specified performance counter (which defines a performance instance).</summary>
		/// <param name="counterName">The name of the counter, which often describes the quantity that is being counted.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="counterName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002ECC RID: 11980 RVA: 0x000D25A8 File Offset: 0x000D07A8
		[Obsolete("This constructor has been deprecated.  Please use System.Diagnostics.InstanceDataCollectionCollection.get_Item to get an instance of this collection instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
		public InstanceDataCollection(string counterName)
		{
			if (counterName == null)
			{
				throw new ArgumentNullException("counterName");
			}
			this.counterName = counterName;
		}

		/// <summary>Gets the name of the performance counter whose instance data you want to get.</summary>
		/// <returns>The performance counter name.</returns>
		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x000D25C5 File Offset: 0x000D07C5
		public string CounterName
		{
			get
			{
				return this.counterName;
			}
		}

		/// <summary>Gets the object and counter registry keys for the objects associated with this instance data.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that represents a set of object-specific registry keys.</returns>
		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000D25CD File Offset: 0x000D07CD
		public ICollection Keys
		{
			get
			{
				return base.Dictionary.Keys;
			}
		}

		/// <summary>Gets the raw counter values that comprise the instance data for the counter.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> that represents the counter's raw data values.</returns>
		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x000D25DA File Offset: 0x000D07DA
		public ICollection Values
		{
			get
			{
				return base.Dictionary.Values;
			}
		}

		/// <summary>Gets the instance data associated with this counter. This is typically a set of raw counter values.</summary>
		/// <param name="instanceName">The name of the performance counter category instance, or an empty string ("") if the category contains a single instance.</param>
		/// <returns>An <see cref="T:System.Diagnostics.InstanceData" /> item, by which the <see cref="T:System.Diagnostics.InstanceDataCollection" /> object is indexed.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="instanceName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x17000B65 RID: 2917
		public InstanceData this[string instanceName]
		{
			get
			{
				if (instanceName == null)
				{
					throw new ArgumentNullException("instanceName");
				}
				if (instanceName.Length == 0)
				{
					instanceName = "systemdiagnosticsperfcounterlibsingleinstance";
				}
				object obj = instanceName.ToLower(CultureInfo.InvariantCulture);
				return (InstanceData)base.Dictionary[obj];
			}
		}

		// Token: 0x06002ED1 RID: 11985 RVA: 0x000D2630 File Offset: 0x000D0830
		internal void Add(string instanceName, InstanceData value)
		{
			object obj = instanceName.ToLower(CultureInfo.InvariantCulture);
			base.Dictionary.Add(obj, value);
		}

		/// <summary>Determines whether a performance instance with a specified name (identified by one of the indexed <see cref="T:System.Diagnostics.InstanceData" /> objects) exists in the collection.</summary>
		/// <param name="instanceName">The name of the instance to find in this collection.</param>
		/// <returns>
		///   <see langword="true" /> if the instance exists in the collection; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="instanceName" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06002ED2 RID: 11986 RVA: 0x000D2658 File Offset: 0x000D0858
		public bool Contains(string instanceName)
		{
			if (instanceName == null)
			{
				throw new ArgumentNullException("instanceName");
			}
			object obj = instanceName.ToLower(CultureInfo.InvariantCulture);
			return base.Dictionary.Contains(obj);
		}

		/// <summary>Copies the items in the collection to the specified one-dimensional array at the specified index.</summary>
		/// <param name="instances">The one-dimensional <see cref="T:System.Array" /> that is the destination of the values copied from the collection.</param>
		/// <param name="index">The zero-based index value at which to add the new instances.</param>
		// Token: 0x06002ED3 RID: 11987 RVA: 0x000D268B File Offset: 0x000D088B
		public void CopyTo(InstanceData[] instances, int index)
		{
			base.Dictionary.Values.CopyTo(instances, index);
		}

		// Token: 0x04002786 RID: 10118
		private string counterName;
	}
}
