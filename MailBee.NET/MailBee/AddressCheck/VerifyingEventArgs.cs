using System;
using System.Data;
using a;
using a.d;

namespace MailBee.AddressCheck
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> event.
	/// </summary>
	// Token: 0x02000086 RID: 134
	public class VerifyingEventArgs : CommonEventArgs
	{
		// Token: 0x0600049D RID: 1181 RVA: 0x0000CE6D File Offset: 0x0000BE6D
		internal VerifyingEventArgs(string A_0, global::a.d.k A_1, bc A_2)
			: base(A_2)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = true;
		}

		/// <summary>
		/// The e-mail address to be checked.
		/// </summary>
		/// <value>The string containing the e-mail address. Cannot be a null reference (<b>Nothing</b> in Visual Basic).</value>
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000CE8B File Offset: 0x0000BE8B
		public string Email
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// The data row containing the given e-mail address.
		/// </summary>
		/// <value>A reference to the data row which contains the cell with the given e-mail address. Set when <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" /> is set.</value>
		/// <remarks>
		/// <para>When you supply <see cref="T:System.Data.DataTable" />
		/// in <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.Data.DataTable,System.String)" /> call, MailBee uses that <see cref="T:System.Data.DataTable" /> and makes
		/// it available in this event handler with <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" /> property. When you supply a string array as the data source
		/// (using <see cref="M:MailBee.AddressCheck.EmailAddressValidator.Verify(System.String[])" /> call),
		/// MailBee builds <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" /> from the input string array. Anyway, during the bulk check, MailBee goes through the <see cref="T:System.Data.DataTable" /> picking up data rows
		/// one-by-one and getting e-mail addresses from there.</para>
		/// <para>If the input is a string array, the row will contain a single column named "email".</para>
		/// <para>When the input is <see cref="T:System.Data.IDataReader" /> rather than <see cref="T:System.Data.DataTable" />,
		/// this property is a null reference (<b>Nothing</b> in Visual Basic).</para>
		/// </remarks>
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0000CE93 File Offset: 0x0000BE93
		public DataRow Row
		{
			get
			{
				if (this.b.c() != null)
				{
					return this.b.c().Rows[this.b.a()];
				}
				return null;
			}
		}

		/// <summary>
		/// The index of the data row in the source data table.
		/// </summary>
		/// <value>A non-negative number which denotes the index of the <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Row" /> in the source data <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" />.</value>
		/// <remarks>When the input is <see cref="T:System.Data.IDataReader" /> rather than <see cref="T:System.Data.DataTable" />, this property returns -1.</remarks>
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0000CEC4 File Offset: 0x0000BEC4
		public int RowIndex
		{
			get
			{
				return this.b.a();
			}
		}

		/// <summary>
		/// The data table which was used as a source of e-mail addresses to verify.
		/// </summary>
		/// <value>A reference to the data table passed by the caller as input, or the data table built by MailBee if the input was a string array,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if the input was <see cref="T:System.Data.IDataReader" />.</value>
		/// <remarks>When <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" /> is set, <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Row" /> denotes the row with <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.RowIndex" /> in <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" />.</remarks>
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000CED1 File Offset: 0x0000BED1
		public DataTable Table
		{
			get
			{
				return this.b.c();
			}
		}

		/// <summary>
		/// The data reader from which MailBee takes e-mail addresses to verify.
		/// </summary>
		/// <value>A reference to the data reader if it was passed as an input, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the input was <see cref="T:System.Data.DataTable" /> or a string array.</value>
		/// <remarks>
		/// Note that you must not advance the position of data reader (such as with <see cref="M:System.Data.IDataReader.Read" /> method).
		/// MailBee will do this itself.
		/// Also, if the verification process is multi-threaded, you cannot use this property to access the current row. Another thread
		/// may already use the reader to read the next data row. Use <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.DataReaderRowValues" /> and <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.DataReaderColumnNames" />
		/// propeties to read the field values corresponding to the current row.</remarks>
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0000CEDE File Offset: 0x0000BEDE
		public IDataReader DataReader
		{
			get
			{
				return this.b.e();
			}
		}

		/// <summary>
		/// Gets the array of all fields' values of the current row of the data reader.
		/// </summary>
		/// <value>A reference to the result of <see cref="M:System.Data.IDataRecord.GetValues(System.Object[])" /> call made at the moment when the component extracted data
		/// from the current data row, or a null reference (<b>Nothing</b> in Visual Basic) in case if the input wasn't <see cref="T:System.Data.IDataReader" />.</value>
		/// <remarks>This property is useful in case of multi-threaded e-mail verification when the <see cref="T:System.Data.IDataReader" /> could have already advance to next records
		/// to the moment when this event occurs. It guarantees that the data in this array will correspond to that e-mail address for which this event was raised.</remarks>
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0000CEEB File Offset: 0x0000BEEB
		public object[] DataReaderRowValues
		{
			get
			{
				if (this.b != null)
				{
					return this.b.d();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets the array of all fields' names of the current row of the data reader.
		/// </summary>
		/// <value>A reference to the string array where each item is the result of <see cref="M:System.Data.IDataRecord.GetName(System.Int32)" /> call for each column, made at the moment when the component extracted data
		/// from the current data row, or a null reference (<b>Nothing</b> in Visual Basic) in case if the input wasn't <see cref="T:System.Data.IDataReader" />.</value>
		/// <remarks>
		/// <para>Can be used in conjunction with <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.DataReaderRowValues" /> property to access elements by their names, such as
		/// with <c>e.DataReaderRowValues[Array.IndexOf(e.DataReaderColumnNames, "id")]</c> call (in C# syntax, assuming <c>e</c> is <see cref="T:MailBee.AddressCheck.VerifyingEventArgs" /> instance).
		/// </para>
		/// <para>If you know the index of the field you need to access, you can use it directly, such as <c>e.DataReaderRowValues[0]</c>.</para>
		/// </remarks>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000CF02 File Offset: 0x0000BF02
		public string[] DataReaderColumnNames
		{
			get
			{
				if (this.b != null)
				{
					return this.b.b();
				}
				return null;
			}
		}

		/// <summary>
		/// Gets or sets if MailBee should verify the given e-mail address or skip it.
		/// </summary>
		/// <value>If <b>true</b>, the given e-mail address will be verified; if <b>false</b>, it will be skipped. The default value is <b>true</b>.</value>
		/// <remarks>This property lets you implement whitelists and blacklists. If you encounter certain address which does not need validation
		/// (it self or its domain is known to be good, or bad in case of blacklist), you can tell MailBee to skip it. You can implement any logic here.</remarks>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0000CF19 File Offset: 0x0000BF19
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0000CF21 File Offset: 0x0000BF21
		public bool VerifyIt
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x04000218 RID: 536
		private string a;

		// Token: 0x04000219 RID: 537
		private global::a.d.k b;

		// Token: 0x0400021A RID: 538
		private bool c;
	}
}
