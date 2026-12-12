using System;
using System.Collections;
using System.Configuration;
using System.IO;
using System.Threading;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000152 RID: 338
	public sealed class ReferralCache
	{
		// Token: 0x06000A8D RID: 2701 RVA: 0x0002DE7D File Offset: 0x0002CE7D
		private ReferralCache()
		{
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0002DE85 File Offset: 0x0002CE85
		private static void AcquireReadLock()
		{
			ReferralCache._lock.AcquireReaderLock(-1);
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0002DE92 File Offset: 0x0002CE92
		private static void AcquireWriteLock()
		{
			ReferralCache._lock.AcquireWriterLock(-1);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0002DEA0 File Offset: 0x0002CEA0
		private static void Add(Referral referral)
		{
			if (referral == null)
			{
				throw new ArgumentException("referral");
			}
			try
			{
				ReferralCache.AcquireWriteLock();
				ReferralCache._referrals.Add(referral);
				if (referral.For.Exact != null)
				{
					ArrayList arrayList = (ArrayList)ReferralCache._exact[referral.For.Exact];
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						ReferralCache._exact.Add(referral.For.Exact, arrayList);
					}
					arrayList.Add(referral);
				}
				else
				{
					ArrayList arrayList2 = (ArrayList)ReferralCache._prefix[referral.For.Prefix];
					if (arrayList2 == null)
					{
						arrayList2 = new ArrayList();
						ReferralCache._prefix.Add(referral.For.Prefix, arrayList2);
					}
					arrayList2.Add(referral);
				}
			}
			finally
			{
				ReferralCache.ReleaseWriteLock();
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x0002DF7C File Offset: 0x0002CF7C
		private static bool CheckConditions()
		{
			return true;
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x0002DF80 File Offset: 0x0002CF80
		private static void Initialize()
		{
			if (ReferralCache._initialized)
			{
				return;
			}
			if (WebServicesConfiguration.ReferralConfiguration.CacheFile != null)
			{
				ReferralCache._cacheFile = WebServicesConfiguration.ReferralConfiguration.CacheFile;
				if (!File.Exists(ReferralCache._cacheFile))
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE615", new object[] { ReferralCache._cacheFile }));
				}
				try
				{
					ReferralCache.AcquireWriteLock();
					if (ReferralCache._initialized)
					{
						return;
					}
					ReferralCache.Load();
				}
				catch (Exception ex)
				{
					if (ReferralCache._cacheStream != null)
					{
						ReferralCache._cacheStream.Close();
						ReferralCache._cacheStream = null;
					}
					throw new ReferralException(SR.GetString("WSE618", new object[] { ReferralCache._cacheFile }), ex);
				}
				finally
				{
					ReferralCache.ReleaseWriteLock();
				}
			}
			ReferralCache._initialized = true;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x0002E058 File Offset: 0x0002D058
		private static void Load()
		{
			if (ReferralCache._cacheFile != null)
			{
				if (ReferralCache._cacheStream == null)
				{
					ReferralCache._cacheStream = File.Open(ReferralCache._cacheFile, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
				}
				if (ReferralCache._cacheStream != null)
				{
					ReferralCache._cacheStream.Position = 0L;
					ReferralCache._referrals.Clear();
					ReferralCache._prefix.Clear();
					ReferralCache._exact.Clear();
					ReferralCache._referrals.Load(ReferralCache._cacheStream);
					DateTime dateTime = File.GetLastWriteTime(ReferralCache._cacheFile).ToUniversalTime();
					bool flag = false;
					foreach (object obj in ReferralCache._referrals)
					{
						Referral referral = (Referral)obj;
						if (referral.If.Ttl != 0L && referral.Created == DateTime.MinValue)
						{
							referral.Created = dateTime;
							flag = true;
						}
						if (referral.Expired)
						{
							flag = true;
						}
					}
					if (flag)
					{
						ReferralCache.Save();
					}
					ReferralCache.LoadIndexes();
				}
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x0002E16C File Offset: 0x0002D16C
		private static void LoadIndexes()
		{
			ReferralCache._exact.Clear();
			ReferralCache._prefix.Clear();
			foreach (object obj in ReferralCache._referrals)
			{
				Referral referral = (Referral)obj;
				if (referral.For.Exact != null)
				{
					ArrayList arrayList = (ArrayList)ReferralCache._exact[referral.For.Exact];
					if (arrayList == null)
					{
						arrayList = new ArrayList();
						ReferralCache._exact.Add(referral.For.Exact, arrayList);
					}
					arrayList.Add(referral);
				}
				else
				{
					ArrayList arrayList2 = (ArrayList)ReferralCache._prefix[referral.For.Prefix];
					if (arrayList2 == null)
					{
						arrayList2 = new ArrayList();
						ReferralCache._prefix.Add(referral.For.Prefix, arrayList2);
					}
					arrayList2.Add(referral);
				}
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0002E274 File Offset: 0x0002D274
		public static QueryResponse Query(Query referralQuery)
		{
			ReferralCache.Initialize();
			if (ReferralCache._cacheStream == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE601"));
			}
			if (referralQuery == null)
			{
				throw new ArgumentNullException("referralQuery");
			}
			if (referralQuery.For == null || (null == referralQuery.For.Exact && null == referralQuery.For.Prefix))
			{
				throw new ArgumentException(SR.GetString("WSE2214"));
			}
			QueryResponse queryResponse = new QueryResponse();
			try
			{
				ReferralCache.AcquireReadLock();
				if (null != referralQuery.For.Exact)
				{
					if (!ReferralCache._exact.Contains(referralQuery.For.Exact))
					{
						goto IL_02A9;
					}
					using (IEnumerator enumerator = ((ArrayList)ReferralCache._exact[referralQuery.For.Exact]).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							Referral referral = (Referral)obj;
							if (ReferralCache.CheckConditions() && !referral.Expired)
							{
								queryResponse.Referrals.Add(referral.Clone() as Referral);
							}
						}
						goto IL_02A9;
					}
				}
				foreach (object obj2 in ReferralCache._prefix.Keys)
				{
					Uri uri = (Uri)obj2;
					if (GxaUri.PrefixEquals(uri, referralQuery.For.Prefix))
					{
						foreach (object obj3 in ((ArrayList)ReferralCache._prefix[uri]))
						{
							Referral referral2 = (Referral)obj3;
							if (ReferralCache.CheckConditions() && !referral2.Expired)
							{
								queryResponse.Referrals.Add(referral2.Clone() as Referral);
							}
						}
					}
				}
				foreach (object obj4 in ReferralCache._exact.Keys)
				{
					Uri uri2 = (Uri)obj4;
					if (GxaUri.PrefixEquals(uri2, referralQuery.For.Prefix))
					{
						foreach (object obj5 in ((ArrayList)ReferralCache._exact[uri2]))
						{
							Referral referral3 = (Referral)obj5;
							if (ReferralCache.CheckConditions() && !referral3.Expired)
							{
								queryResponse.Referrals.Add(referral3.Clone() as Referral);
							}
						}
					}
				}
				IL_02A9:;
			}
			finally
			{
				ReferralCache.ReleaseReadLock();
			}
			return queryResponse;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0002E5C8 File Offset: 0x0002D5C8
		public static void Register(Referral referral)
		{
			ReferralCache.Initialize();
			if (ReferralCache._cacheStream == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE601"));
			}
			if (referral == null)
			{
				throw new ArgumentNullException("referral");
			}
			referral.CheckValid();
			try
			{
				ReferralCache.AcquireWriteLock();
				Referral referral2 = ReferralCache._referrals[referral.RefId];
				if (referral2 != null)
				{
					if (!referral2.Expired)
					{
						throw new ArgumentException(SR.GetString("WSE623", new object[] { referral.RefId }), "referral");
					}
					ReferralCache._referrals.Remove(referral.RefId);
				}
				Referral referral3 = (Referral)referral.Clone();
				if (referral3.If.Ttl != 0L && referral3.Created == DateTime.MinValue)
				{
					referral3.Created = DateTime.UtcNow;
				}
				ReferralCache.Add(referral3);
				if (referral.If.Invalidates != null)
				{
					foreach (object obj in referral.If.Invalidates)
					{
						Uri uri = (Uri)obj;
						ReferralCache.Remove(uri);
					}
				}
				if (ReferralCache._cacheStream != null)
				{
					ReferralCache.Save();
					ReferralCache.LoadIndexes();
				}
			}
			finally
			{
				ReferralCache.ReleaseWriteLock();
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0002E728 File Offset: 0x0002D728
		private static void ReleaseReadLock()
		{
			ReferralCache._lock.ReleaseReaderLock();
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0002E734 File Offset: 0x0002D734
		private static void ReleaseWriteLock()
		{
			ReferralCache._lock.ReleaseWriterLock();
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x0002E740 File Offset: 0x0002D740
		public static bool Remove(Uri refid)
		{
			ReferralCache.Initialize();
			if (ReferralCache._cacheStream == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE601"));
			}
			bool flag;
			try
			{
				ReferralCache.AcquireWriteLock();
				if (ReferralCache._referrals.Contains(refid))
				{
					Referral referral = ReferralCache._referrals[refid];
					if (referral.For.Exact != null)
					{
						ArrayList arrayList = (ArrayList)ReferralCache._exact[referral.For.Exact];
						if (arrayList != null)
						{
							arrayList.Remove(referral);
							if (arrayList.Count == 0)
							{
								ReferralCache._exact.Remove(referral.For.Exact);
							}
						}
					}
					if (referral.For.Prefix != null)
					{
						ArrayList arrayList2 = (ArrayList)ReferralCache._prefix[referral.For.Prefix];
						if (arrayList2 != null)
						{
							arrayList2.Remove(referral);
							if (arrayList2.Count == 0)
							{
								ReferralCache._prefix.Remove(referral.For.Prefix);
							}
						}
					}
					ReferralCache._referrals.Remove(referral.RefId);
					flag = true;
				}
				else
				{
					flag = false;
				}
			}
			finally
			{
				ReferralCache.ReleaseWriteLock();
			}
			return flag;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x0002E864 File Offset: 0x0002D864
		private static Referral Resolve(Uri destination)
		{
			if (null == destination)
			{
				throw new ArgumentNullException("destination");
			}
			Uri uri = null;
			Referral referral = null;
			try
			{
				ReferralCache.AcquireReadLock();
				if (ReferralCache._exact.Contains(destination))
				{
					foreach (object obj in ((ArrayList)ReferralCache._exact[destination]))
					{
						Referral referral2 = (Referral)obj;
						if (ReferralCache.CheckConditions() && !referral2.Expired)
						{
							return referral2;
						}
					}
				}
				foreach (object obj2 in ReferralCache._prefix.Keys)
				{
					Uri uri2 = (Uri)obj2;
					if (GxaUri.PrefixEquals(destination, uri2))
					{
						foreach (object obj3 in ((ArrayList)ReferralCache._prefix[uri2]))
						{
							Referral referral3 = (Referral)obj3;
							if (ReferralCache.CheckConditions() && !referral3.Expired)
							{
								if (null == uri)
								{
									uri = uri2;
									referral = referral3;
									break;
								}
								if (uri2.ToString().Length > uri.ToString().Length)
								{
									uri = uri2;
									referral = referral3;
									break;
								}
								break;
							}
						}
					}
				}
				if (referral != null)
				{
					return referral;
				}
			}
			finally
			{
				ReferralCache.ReleaseReadLock();
			}
			return null;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0002EA48 File Offset: 0x0002DA48
		public static Uri ResolvePath(Uri uri)
		{
			ReferralCache.Initialize();
			if (ReferralCache._cacheStream == null)
			{
				return null;
			}
			Referral referral = ReferralCache.Resolve(uri);
			if (referral != null && referral.Go.Count > 0)
			{
				referral.CheckValid();
				return referral.Go[0].Value;
			}
			return null;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0002EA94 File Offset: 0x0002DA94
		private static void Save()
		{
			if (ReferralCache._cacheStream != null)
			{
				ReferralCache._cacheStream.Position = 0L;
				ReferralCache._cacheStream.SetLength(0L);
				ReferralCache._referrals.Save(ReferralCache._cacheStream);
				ReferralCache._cacheStream.Flush();
			}
		}

		// Token: 0x040006D9 RID: 1753
		private static string _cacheFile = "referralCache.config";

		// Token: 0x040006DA RID: 1754
		private static Stream _cacheStream = null;

		// Token: 0x040006DB RID: 1755
		private static Hashtable _exact = new Hashtable();

		// Token: 0x040006DC RID: 1756
		private static Hashtable _prefix = new Hashtable();

		// Token: 0x040006DD RID: 1757
		private static ReferralCollection _referrals = new ReferralCollection();

		// Token: 0x040006DE RID: 1758
		private static ReaderWriterLock _lock = new ReaderWriterLock();

		// Token: 0x040006DF RID: 1759
		private static bool _initialized = false;
	}
}
