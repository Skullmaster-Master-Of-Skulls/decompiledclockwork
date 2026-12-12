using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Use this class to compare objects by reference in collections such as 
	/// dictionary or hashsets.
	/// </summary>
	/// <typeparam name="T">Type of objects to compare.</typeparam>
	/// <remarks>
	/// Typically accesses statically as eg 
	/// ReferenceEqualityComparer&lt;Expression&gt;.Instance.
	/// </remarks>
	// Token: 0x020000B2 RID: 178
	internal sealed class ReferenceEqualityComparer<T> : ReferenceEqualityComparer, IEqualityComparer<T>
	{
		/// <summary>Initializes a new <see cref="T:System.Data.Services.Client.ReferenceEqualityComparer" /> instance.</summary>
		// Token: 0x060005BB RID: 1467 RVA: 0x00015C33 File Offset: 0x00013E33
		private ReferenceEqualityComparer()
		{
		}

		/// <summary>Returns a singleton instance for this comparer type.</summary>
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x00015C3C File Offset: 0x00013E3C
		internal static ReferenceEqualityComparer<T> Instance
		{
			get
			{
				if (ReferenceEqualityComparer<T>.instance == null)
				{
					ReferenceEqualityComparer<T> referenceEqualityComparer = new ReferenceEqualityComparer<T>();
					Interlocked.CompareExchange<ReferenceEqualityComparer<T>>(ref ReferenceEqualityComparer<T>.instance, referenceEqualityComparer, null);
				}
				return ReferenceEqualityComparer<T>.instance;
			}
		}

		/// <summary>Determines whether two objects are the same.</summary>
		/// <param name="x">First object to compare.</param>
		/// <param name="y">Second object to compare.</param>
		/// <returns>true if both are the same; false otherwise.</returns>
		// Token: 0x060005BD RID: 1469 RVA: 0x00015C68 File Offset: 0x00013E68
		public bool Equals(T x, T y)
		{
			return object.ReferenceEquals(x, y);
		}

		/// <summary>Serves as hashing function for collections.</summary>
		/// <param name="obj">Object to hash.</param>
		/// <returns>
		/// Hash code for the object; shouldn't change through the lifetime 
		/// of <paramref name="obj" />.
		/// </returns>
		// Token: 0x060005BE RID: 1470 RVA: 0x00015C7B File Offset: 0x00013E7B
		public int GetHashCode(T obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}

		/// <summary>Single instance per 'T' for comparison.</summary>
		// Token: 0x04000317 RID: 791
		private static ReferenceEqualityComparer<T> instance;
	}
}
