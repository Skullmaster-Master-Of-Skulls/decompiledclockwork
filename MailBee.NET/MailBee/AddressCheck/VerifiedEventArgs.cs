using System;
using System.Data;
using a;
using a.d;

namespace MailBee.AddressCheck
{
	/// <summary>
	/// Contains the event data for <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> event.
	/// </summary>
	/// <remarks>Many event properties of <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verified" /> and <see cref="E:MailBee.AddressCheck.EmailAddressValidator.Verifying" /> events have the same
	/// meaning and described in detail only in <see cref="T:MailBee.AddressCheck.VerifyingEventArgs" /> topic.</remarks>
	// Token: 0x02000088 RID: 136
	public class VerifiedEventArgs : CommonEventArgs
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x0000CF2A File Offset: 0x0000BF2A
		internal VerifiedEventArgs(string A_0, global::a.d.k A_1, AddressValidationLevel A_2, MailBeeException A_3, bc A_4)
			: base(A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		/// <summary>
		/// The e-mail address just checked.
		/// </summary>
		/// <value>The string containing the e-mail address. Cannot be a null reference (<b>Nothing</b> in Visual Basic).</value>
		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000CF51 File Offset: 0x0000BF51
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
		/// <value>A reference to the data row which contains the cell with the given e-mail address. Set when <see cref="P:MailBee.AddressCheck.VerifiedEventArgs.Table" /> is set.</value>
		/// <remarks>See <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Row" /> for explanations.</remarks>
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000CF59 File Offset: 0x0000BF59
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
		/// <value>A non-negative number which denotes the index of the <see cref="P:MailBee.AddressCheck.VerifiedEventArgs.Row" /> in the source data <see cref="P:MailBee.AddressCheck.VerifiedEventArgs.Table" />.</value>
		/// <remarks>See <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.RowIndex" /> for explanations.</remarks>
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000CF8A File Offset: 0x0000BF8A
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
		/// <remarks>See <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.Table" /> for explanations.</remarks>
		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000CF97 File Offset: 0x0000BF97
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
		/// <remarks>See <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.DataReader" /> for explanations.</remarks>
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000CFA4 File Offset: 0x0000BFA4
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
		/// <remarks>See <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.DataReaderRowValues" /> for explanations.</remarks>
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000CFB1 File Offset: 0x0000BFB1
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
		/// <remarks>See <see cref="P:MailBee.AddressCheck.VerifyingEventArgs.DataReaderColumnNames" /> for explanations.</remarks>
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0000CFC8 File Offset: 0x0000BFC8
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
		/// The result of verification of the given e-mail address.
		/// </summary>
		/// <value><see cref="F:MailBee.AddressCheck.AddressValidationLevel.OK" /> if the e-mail address successfully passed the requested verification procedures; otherwise,
		/// the level at which the verification failed.</value>
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000CFDF File Offset: 0x0000BFDF
		public AddressValidationLevel Result
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// A reference to the exception object which contains the reason why the given e-mail address failed the verification.
		/// </summary>
		/// <value>A reference to the exception object representing the reason of the e-mail address failure; or a null reference
		/// (<b>Nothing</b> in Visual Basic) if the e-mail address successfully passed the verification.</value>
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000CFE7 File Offset: 0x0000BFE7
		public MailBeeException Reason
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x0400021B RID: 539
		private string a;

		// Token: 0x0400021C RID: 540
		private global::a.d.k b;

		// Token: 0x0400021D RID: 541
		private AddressValidationLevel c;

		// Token: 0x0400021E RID: 542
		private MailBeeException d;
	}
}
