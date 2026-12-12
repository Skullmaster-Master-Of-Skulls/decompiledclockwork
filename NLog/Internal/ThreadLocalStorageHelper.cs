using System;
using System.Threading;

namespace NLog.Internal
{
	/// <summary>
	/// Helper for dealing with thread-local storage.
	/// </summary>
	// Token: 0x020000B5 RID: 181
	internal static class ThreadLocalStorageHelper
	{
		/// <summary>
		/// Allocates the data slot for storing thread-local information.
		/// </summary>
		/// <returns>Allocated slot key.</returns>
		// Token: 0x06000574 RID: 1396 RVA: 0x0000C472 File Offset: 0x0000A672
		public static object AllocateDataSlot()
		{
			return Thread.AllocateDataSlot();
		}

		/// <summary>
		/// Gets the data for a slot in thread-local storage.
		/// </summary>
		/// <typeparam name="T">Type of the data.</typeparam>
		/// <param name="slot">The slot to get data for.</param>
		/// <returns>
		/// Slot data (will create T if null).
		/// </returns>
		// Token: 0x06000575 RID: 1397 RVA: 0x0000C47C File Offset: 0x0000A67C
		public static T GetDataForSlot<T>(object slot) where T : class, new()
		{
			LocalDataStoreSlot localDataStoreSlot = (LocalDataStoreSlot)slot;
			object obj = Thread.GetData(localDataStoreSlot);
			if (obj == null)
			{
				obj = new T();
				Thread.SetData(localDataStoreSlot, obj);
			}
			return (T)((object)obj);
		}
	}
}
