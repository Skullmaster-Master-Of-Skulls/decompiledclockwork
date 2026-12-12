using System;
using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace System.Data.OleDb
{
	/// <summary>Provides a mechanism for enumerating all available OLE DB providers within the local network.</summary>
	// Token: 0x0200024D RID: 589
	public sealed class OleDbEnumerator
	{
		/// <summary>Retrieves a <see cref="T:System.Data.DataTable" /> that contains information about all visible OLE DB providers.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that contains information about the visible OLE DB providers.</returns>
		/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
		/// <exception cref="T:System.Data.OleDb.OleDbException">Exception has occurred in the underlying provider.</exception>
		// Token: 0x0600258F RID: 9615 RVA: 0x001003D0 File Offset: 0x000FF7D0
		public DataTable GetElements()
		{
			OleDbConnection.ExecutePermission.Demand();
			DataTable dataTable = new DataTable("MSDAENUM");
			dataTable.Locale = CultureInfo.InvariantCulture;
			OleDbDataReader rootEnumerator = OleDbEnumerator.GetRootEnumerator();
			OleDbDataAdapter.FillDataTable(rootEnumerator, new DataTable[] { dataTable });
			return dataTable;
		}

		/// <summary>Uses a specific OLE DB enumerator to return an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the currently installed OLE DB providers, without requiring an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
		/// <param name="type">A <see cref="T:System.Type" />.</param>
		/// <returns>An <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the requested OLE DB providers, using the specified OLE DB enumerator.</returns>
		/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
		/// <exception cref="T:System.Data.OleDb.OleDbException">An exception has occurred in the underlying provider.</exception>
		// Token: 0x06002590 RID: 9616 RVA: 0x00100414 File Offset: 0x000FF814
		public static OleDbDataReader GetEnumerator(Type type)
		{
			OleDbConnection.ExecutePermission.Demand();
			return OleDbEnumerator.GetEnumeratorFromType(type);
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x00100434 File Offset: 0x000FF834
		internal static OleDbDataReader GetEnumeratorFromType(Type type)
		{
			object obj = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public, null, null, CultureInfo.InvariantCulture, null);
			return OleDbEnumerator.GetEnumeratorReader(obj);
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x00100458 File Offset: 0x000FF858
		private static OleDbDataReader GetEnumeratorReader(object value)
		{
			NativeMethods.ISourcesRowset sourcesRowset = null;
			try
			{
				sourcesRowset = (NativeMethods.ISourcesRowset)value;
			}
			catch (InvalidCastException)
			{
				throw ODB.ISourcesRowsetNotSupported();
			}
			if (sourcesRowset == null)
			{
				throw ODB.ISourcesRowsetNotSupported();
			}
			value = null;
			int num = 0;
			IntPtr ptrZero = ADP.PtrZero;
			Bid.Trace("<oledb.ISourcesRowset.GetSourcesRowset|API|OLEDB> IID_IRowset\n");
			OleDbHResult sourcesRowset2 = sourcesRowset.GetSourcesRowset(ADP.PtrZero, ODB.IID_IRowset, num, ptrZero, out value);
			Bid.Trace("<oledb.ISourcesRowset.GetSourcesRowset|API|OLEDB|RET> %08X{HRESULT}\n", sourcesRowset2);
			Exception ex = OleDbConnection.ProcessResults(sourcesRowset2, null, null);
			if (ex != null)
			{
				throw ex;
			}
			OleDbDataReader oleDbDataReader = new OleDbDataReader(null, null, 0, CommandBehavior.Default);
			oleDbDataReader.InitializeIRowset(value, ChapterHandle.DB_NULL_HCHAPTER, ADP.RecordsUnaffected);
			oleDbDataReader.BuildMetaInfo();
			oleDbDataReader.HasRowsRead();
			return oleDbDataReader;
		}

		/// <summary>Returns an <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the currently installed OLE DB providers, without requiring an instance of the <see cref="T:System.Data.OleDb.OleDbEnumerator" /> class.</summary>
		/// <returns>A <see cref="T:System.Data.OleDb.OleDbDataReader" /> that contains information about the visible OLE DB providers.</returns>
		/// <exception cref="T:System.InvalidCastException">The provider does not support ISourcesRowset.</exception>
		/// <exception cref="T:System.Data.OleDb.OleDbException">Exception has occurred in the underlying provider.</exception>
		// Token: 0x06002593 RID: 9619 RVA: 0x00100510 File Offset: 0x000FF910
		public static OleDbDataReader GetRootEnumerator()
		{
			OleDbConnection.ExecutePermission.Demand();
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<oledb.OleDbEnumerator.GetRootEnumerator|API>\n");
			OleDbDataReader enumeratorFromType;
			try
			{
				Type typeFromProgID = Type.GetTypeFromProgID("MSDAENUM", true);
				enumeratorFromType = OleDbEnumerator.GetEnumeratorFromType(typeFromProgID);
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
			return enumeratorFromType;
		}
	}
}
