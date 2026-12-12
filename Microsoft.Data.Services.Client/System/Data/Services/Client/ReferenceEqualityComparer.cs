using System;
using System.Collections;

namespace System.Data.Services.Client
{
	/// <summary>Equality comparer implementation that uses reference equality.</summary>
	// Token: 0x020000B1 RID: 177
	internal class ReferenceEqualityComparer : IEqualityComparer
	{
		/// <summary>Initializes a new <see cref="T:System.Data.Services.Client.ReferenceEqualityComparer" /> instance.</summary>
		// Token: 0x060005B8 RID: 1464 RVA: 0x00015C15 File Offset: 0x00013E15
		protected ReferenceEqualityComparer()
		{
		}

		/// <summary>Determines whether two objects are the same.</summary>
		/// <param name="x">First object to compare.</param>
		/// <param name="y">Second object to compare.</param>
		/// <returns>true if both are the same; false otherwise.</returns>
		// Token: 0x060005B9 RID: 1465 RVA: 0x00015C1D File Offset: 0x00013E1D
		bool IEqualityComparer.Equals(object x, object y)
		{
			return object.ReferenceEquals(x, y);
		}

		/// <summary>Serves as hashing function for collections.</summary>
		/// <param name="obj">Object to hash.</param>
		/// <returns>
		/// Hash code for the object; shouldn't change through the lifetime 
		/// of <paramref name="obj" />.
		/// </returns>
		// Token: 0x060005BA RID: 1466 RVA: 0x00015C26 File Offset: 0x00013E26
		int IEqualityComparer.GetHashCode(object obj)
		{
			if (obj == null)
			{
				return 0;
			}
			return obj.GetHashCode();
		}
	}
}
