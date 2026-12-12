using System;
using System.Threading;

namespace System.Net.Sockets
{
	// Token: 0x0200038D RID: 909
	internal class OverlappedCache
	{
		// Token: 0x06002219 RID: 8729 RVA: 0x000A347E File Offset: 0x000A167E
		internal OverlappedCache(Overlapped overlapped, object[] pinnedObjectsArray, IOCompletionCallback callback)
		{
			this.m_Overlapped = overlapped;
			this.m_PinnedObjects = pinnedObjectsArray;
			this.m_PinnedObjectsArray = pinnedObjectsArray;
			this.m_NativeOverlapped = new SafeNativeOverlapped(overlapped.UnsafePack(callback, pinnedObjectsArray));
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x000A34AE File Offset: 0x000A16AE
		internal OverlappedCache(Overlapped overlapped, object pinnedObjects, IOCompletionCallback callback, bool alreadyTriedCast)
		{
			this.m_Overlapped = overlapped;
			this.m_PinnedObjects = pinnedObjects;
			this.m_PinnedObjectsArray = (alreadyTriedCast ? null : NclConstants.EmptyObjectArray);
			this.m_NativeOverlapped = new SafeNativeOverlapped(overlapped.UnsafePack(callback, pinnedObjects));
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000A34E9 File Offset: 0x000A16E9
		internal Overlapped Overlapped
		{
			get
			{
				return this.m_Overlapped;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x000A34F1 File Offset: 0x000A16F1
		internal SafeNativeOverlapped NativeOverlapped
		{
			get
			{
				return this.m_NativeOverlapped;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x000A34F9 File Offset: 0x000A16F9
		internal object PinnedObjects
		{
			get
			{
				return this.m_PinnedObjects;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x000A3504 File Offset: 0x000A1704
		internal object[] PinnedObjectsArray
		{
			get
			{
				object[] array = this.m_PinnedObjectsArray;
				if (array != null && array.Length == 0)
				{
					array = this.m_PinnedObjects as object[];
					if (array != null && array.Length == 0)
					{
						this.m_PinnedObjectsArray = null;
					}
					else
					{
						this.m_PinnedObjectsArray = array;
					}
				}
				return this.m_PinnedObjectsArray;
			}
		}

		// Token: 0x0600221F RID: 8735 RVA: 0x000A3548 File Offset: 0x000A1748
		internal void Free()
		{
			this.InternalFree();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002220 RID: 8736 RVA: 0x000A3556 File Offset: 0x000A1756
		private void InternalFree()
		{
			this.m_Overlapped = null;
			this.m_PinnedObjects = null;
			if (this.m_NativeOverlapped != null)
			{
				if (!this.m_NativeOverlapped.IsInvalid)
				{
					this.m_NativeOverlapped.Dispose();
				}
				this.m_NativeOverlapped = null;
			}
		}

		// Token: 0x06002221 RID: 8737 RVA: 0x000A3590 File Offset: 0x000A1790
		internal static void InterlockedFree(ref OverlappedCache overlappedCache)
		{
			OverlappedCache overlappedCache2 = ((overlappedCache == null) ? null : Interlocked.Exchange<OverlappedCache>(ref overlappedCache, null));
			if (overlappedCache2 != null)
			{
				overlappedCache2.Free();
			}
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x000A35B8 File Offset: 0x000A17B8
		~OverlappedCache()
		{
			if (!NclUtilities.HasShutdownStarted)
			{
				this.InternalFree();
			}
		}

		// Token: 0x04001F4D RID: 8013
		internal Overlapped m_Overlapped;

		// Token: 0x04001F4E RID: 8014
		internal SafeNativeOverlapped m_NativeOverlapped;

		// Token: 0x04001F4F RID: 8015
		internal object m_PinnedObjects;

		// Token: 0x04001F50 RID: 8016
		internal object[] m_PinnedObjectsArray;
	}
}
