using System;
using System.Collections;
using System.Data;

namespace MailBee.SmtpMail
{
	/// <summary>
	/// Represents a collection of assigned tasks of sending e-mails.
	/// <seealso cref="T:MailBee.SmtpMail.SendMailJob" />
	/// </summary>
	/// <remarks>
	/// <para>In MailBee, instances of this class contain lists of mail messages
	/// or mail merge tasks which will be (or already have been) processed.</para>
	/// <para>
	/// <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />,
	/// and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> properties of <see cref="T:MailBee.SmtpMail.Smtp" /> class have <see cref="T:MailBee.SmtpMail.SendMailJobCollection" /> type.</para>
	/// <para><see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> contains jobs to be processed, <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> - currently being
	/// processed, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> and <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> - finished jobs.</para>
	/// <para>During processing, jobs migrate between the collections (i.e. the job which had originally been placed
	/// into <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> moves into <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> when processing starts,
	/// and ends up in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />).</para>
	/// <para>However, mail merge jobs may spawn additional jobs. I.e. if a mail merge job of processing 10 data table rows
	/// goes into processing, it resides in <see cref="P:MailBee.SmtpMail.Smtp.JobsPending" /> for a while (and the number of rows yet to be processed
	/// sequentially decrements to 9, 8, etc). At the same time, rows which are being processed are converted into <see cref="T:MailBee.SmtpMail.SendMailJob" />
	/// objects representing tasks to process a single data row as mail merge. Thus, usually mail merge of 10 data rows (a single job) finally ends
	/// up in 10 <see cref="T:MailBee.SmtpMail.SendMailJob" /> objects in <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" /> or <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" /> collections.
	/// To change this behavior, create mail merge jobs using <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)">Smtp.AddJob(string, string, EmailAddressCollection, DataTable, object, bool, bool)</see> overload
	/// or its <see cref="T:System.Data.IDataReader" /> version (<see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.IDataReader,System.Boolean,System.Boolean)">Smtp.AddJob(string, string, EmailAddressCollection, IDataReader, object, bool, bool)</see>).</para>
	/// <note>In .NET Core and UWP apps, only single-message mail jobs are supported. There is no mail merge over database support.</note>
	/// </remarks>
	// Token: 0x0200013F RID: 319
	public class SendMailJobCollection : ICollection
	{
		// Token: 0x06000A39 RID: 2617 RVA: 0x0002EFD5 File Offset: 0x0002DFD5
		internal SendMailJobCollection(bool A_0, object A_1)
		{
			this.a = null;
			this.b = A_0;
			this.c = A_1;
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0002EFF2 File Offset: 0x0002DFF2
		private ArrayList InnerList
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ArrayList();
				}
				return this.a;
			}
		}

		/// <summary>
		/// Gets the number of elements contained in the collection.
		/// </summary>
		/// <value>The number of elements contained in the collection.</value>
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0002F00D File Offset: 0x0002E00D
		public int Count
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Count;
				}
				return 0;
			}
		}

		/// <summary>
		/// Gets a value indicating whether access to the collection is synchronized (thread-safe).
		/// </summary>
		/// <value><b>true</b> if access to the collection is synchronized (thread-safe); otherwise, <b>false</b>. The default is <b>false</b>.</value>
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0002F024 File Offset: 0x0002E024
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets an object that can be used to synchronize access to the collection.
		/// </summary>
		/// <value>
		/// An object that can be used to synchronize access to the collection.
		/// </value>
		/// <remarks>
		/// <para>Synchronized access to the collection is required in multi-thread mode when multiple threads
		/// can access it at the same time.</para>
		/// <para><see cref="P:MailBee.SmtpMail.SendMailJobCollection.SyncRoot" /> property can be used just in the same way as other <b>SyncRoot</b> properties in the .NET framework,
		/// for instance, <see cref="P:System.Array.SyncRoot">Array.SyncRoot</see>.</para>
		/// </remarks>
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0002F027 File Offset: 0x0002E027
		public object SyncRoot
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Copies the entire collection to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.
		/// </summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the collection. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <remarks>This method simply calls <see cref="M:System.Collections.ArrayList.CopyTo(System.Array)" /> to copy the elements
		/// and thus may also throw exceptions specific to that method.</remarks>
		// Token: 0x06000A3E RID: 2622 RVA: 0x0002F02F File Offset: 0x0002E02F
		public void CopyTo(Array array, int index)
		{
			this.InnerList.CopyTo(array, index);
		}

		/// <summary>
		/// Returns an enumerator that can iterate through the collection.
		/// </summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the collection.</returns>
		/// <remarks>This method simply calls <see cref="M:System.Collections.ArrayList.GetEnumerator" /> to get the enumerator.</remarks>
		// Token: 0x06000A3F RID: 2623 RVA: 0x0002F03E File Offset: 0x0002E03E
		public IEnumerator GetEnumerator()
		{
			return this.InnerList.GetEnumerator();
		}

		/// <summary>
		/// Gets the element at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index of the entry to get.</param>
		/// <value>The element at the specified index.</value>
		/// <remarks>This method simply calls <see cref="P:System.Collections.ArrayList.Item(System.Int32)" /> to get the element
		/// and thus may also throw exceptions specific to that method.</remarks>
		// Token: 0x17000330 RID: 816
		public SendMailJob this[int index]
		{
			get
			{
				return (SendMailJob)this.InnerList[index];
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0002F05E File Offset: 0x0002E05E
		internal void a(SendMailJob A_0)
		{
			this.InnerList.Add(A_0);
		}

		/// <summary>
		/// Adds a send-mail job into the collection.
		/// </summary>
		/// <param name="job">A job of sending a single e-mail or processing one or more data table rows as mail merge.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="job" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The collection is read-only.</exception>
		/// <remarks><see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection is read-only. Only MailBee itself can modify this collection.
		/// Other collections (<see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />)
		/// are editable.</remarks>
		// Token: 0x06000A42 RID: 2626 RVA: 0x0002F06D File Offset: 0x0002E06D
		public void Add(SendMailJob job)
		{
			if (this.b)
			{
				throw new MailBeeInvalidStateException(12);
			}
			if (job == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.a(job);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0002F091 File Offset: 0x0002E091
		internal void c(SendMailJob A_0)
		{
			this.InnerList.Insert(0, A_0);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0002F0A0 File Offset: 0x0002E0A0
		internal void b(SendMailJob A_0)
		{
			this.InnerList.Remove(A_0);
		}

		/// <summary>
		/// Removes the specified <see cref="T:MailBee.SmtpMail.SendMailJob" /> from the collection.
		/// </summary>
		/// <param name="job">The job (which assumes sending a single e-mail or processing one or
		/// more data table rows as mail merge) to be removed from the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The collection is read-only.</exception>
		/// <remarks><see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection is read-only. Only MailBee itself can modify this collection.
		/// Other collections (<see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />)
		/// are editable.</remarks>
		// Token: 0x06000A45 RID: 2629 RVA: 0x0002F0AE File Offset: 0x0002E0AE
		public void Remove(SendMailJob job)
		{
			if (this.b)
			{
				throw new MailBeeInvalidStateException(12);
			}
			this.b(job);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0002F0C7 File Offset: 0x0002E0C7
		internal void a(int A_0)
		{
			this.InnerList.RemoveAt(A_0);
		}

		/// <summary>
		/// Removes the job with the specified index from the collection.
		/// </summary>
		/// <param name="index">The zero-based index of <see cref="T:MailBee.SmtpMail.SendMailJob" />
		/// to be removed from the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The collection is read-only.</exception>
		/// <remarks>
		/// <para><see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection is read-only. Only MailBee itself can modify this collection.
		/// Other collections (<see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />)
		/// are editable.</para>
		/// <para>Except for read-only check, this method simply calls <see cref="M:System.Collections.ArrayList.RemoveAt(System.Int32)" />
		/// and thus may also throw exceptions specific to that method.</para>
		/// </remarks>
		// Token: 0x06000A47 RID: 2631 RVA: 0x0002F0D5 File Offset: 0x0002E0D5
		public void RemoveAt(int index)
		{
			if (this.b)
			{
				throw new MailBeeInvalidStateException(12);
			}
			this.a(index);
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0002F0EE File Offset: 0x0002E0EE
		internal void b()
		{
			this.InnerList.Clear();
		}

		/// <summary>
		/// Removes all elements from the collection.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">The collection is read-only.</exception>
		/// <remarks>
		/// <see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> collection is read-only. Only MailBee itself can modify this collection.
		/// Other collections (<see cref="P:MailBee.SmtpMail.Smtp.JobsPending" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />, <see cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />)
		/// are editable.</remarks>
		// Token: 0x06000A49 RID: 2633 RVA: 0x0002F0FB File Offset: 0x0002E0FB
		public void Clear()
		{
			if (this.b)
			{
				throw new MailBeeInvalidStateException(12);
			}
			this.b();
		}

		/// <summary>
		/// Gets whether the collection may not be modified.
		/// </summary>
		/// <value><b>true</b> if the collection may not be modified and any attempt to call a method
		/// which modifies the collection will raise <see cref="T:MailBee.MailBeeInvalidStateException" /> exception;
		/// otherwise, <b>false</b>.</value>
		/// <remarks><see cref="P:MailBee.SmtpMail.Smtp.JobsRunning" /> is a collection which may not be modified by the application.
		/// MailBee maintains this collection itself, the application is only allowed to monitor it (for instance, to
		/// keep track of the jobs currently being processed).</remarks>
		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0002F113 File Offset: 0x0002E113
		public bool IsReadOnly
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Returns the integer array containing list of data table row indices
		/// associated with the jobs belonging to the collection.
		/// <seealso cref="M:MailBee.SmtpMail.SendMailJobCollection.GetIndicesAsString(System.Data.DataTable,System.String)" />
		/// </summary>
		/// <param name="mergeTable">A reference to the data table for which data row indices should be returned,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if data rows should be returned regardless
		/// with which mail merge tables they are associated.</param>
		/// <param name="tag">The string equal to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> of jobs for which data row indices should be returned,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if data rows should be returned regardless
		/// of their <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> value. String comparison is case-sensitive, i.e. <i>Merge1</i> and <i>MERGE1</i> won't match!</param>
		/// <returns>The integer array containing list of data table row indices
		/// associated with the jobs belonging to the collection and associated with the given data table, or an empty integer array
		/// if the collection is empty.</returns>
		/// <remarks>
		/// This method is identical to <see cref="M:MailBee.SmtpMail.SendMailJobCollection.GetIndicesAsString(System.Data.DataTable,System.String)" /> except for the type of the returned value.
		/// </remarks>
		// Token: 0x06000A4B RID: 2635 RVA: 0x0002F11C File Offset: 0x0002E11C
		public int[] GetIndicesAsArray(DataTable mergeTable, string tag)
		{
			if (this.a == null)
			{
				return new int[0];
			}
			int num = 0;
			for (int i = 0; i < this.a.Count; i++)
			{
				if ((mergeTable == null || mergeTable == ((SendMailJob)this.a[i]).MergeTable) && (tag == null || tag == ((SendMailJob)this.a[i]).Tag))
				{
					num += ((SendMailJob)this.a[i]).a(null, 0);
				}
			}
			int[] array = new int[num];
			int j = 0;
			int num2 = 0;
			while (j < this.a.Count)
			{
				if ((mergeTable == null || mergeTable == ((SendMailJob)this.a[j]).MergeTable) && (tag == null || tag == ((SendMailJob)this.a[j]).Tag))
				{
					num2 += ((SendMailJob)this.a[j]).a(array, num2);
				}
				j++;
			}
			return array;
		}

		/// <summary>
		/// Returns the string containing comma-separated list of data table row indices
		/// associated with the jobs belonging to the collection.
		/// <seealso cref="M:MailBee.SmtpMail.SendMailJob.GetIndicesAsString" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsPending" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsSuccessful" />
		/// <seealso cref="P:MailBee.SmtpMail.Smtp.JobsFailed" />
		/// </summary>
		/// <param name="mergeTable">A reference to the data table for which data row indices should be returned,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if data rows should be returned regardless
		/// with which mail merge tables they are associated.</param>
		/// <param name="tag">The string equal to <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> of jobs for which data row indices should be returned,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if data rows should be returned regardless
		/// of their <see cref="P:MailBee.SmtpMail.SendMailJob.Tag" /> value. String comparison is case-sensitive, i.e. <i>Merge1</i> and <i>MERGE1</i> won't match!</param>
		/// <returns>The string containing comma-separated list of data table row indices
		/// associated with the jobs belonging to the collection and associated with the given data table, or an empty string
		/// if the collection is empty.</returns>
		/// <remarks>
		/// <para>This method can be typically used to get the results of mail merge (which rows have been
		/// processed successfully, which have been failed, etc). Later, <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)">Smtp.AddJobs</see>
		/// method can be used to populate <see cref="P:MailBee.SmtpMail.Smtp.JobsPending">Smtp.JobsPending</see> collection with the stored values.</para>
		/// <para>If, for some reason, the developer needs to work with indices of particular jobs, this can be done using
		/// <see cref="M:MailBee.SmtpMail.SendMailJob.GetIndicesAsString">SendMailJob.GetIndicesAsString</see> method. The current method internally uses
		/// <see cref="M:MailBee.SmtpMail.SendMailJob.GetIndicesAsString">SendMailJob.GetIndicesAsString</see>
		/// to get indices for jobs that match the given criteria. See <see cref="M:MailBee.SmtpMail.SendMailJob.GetIndicesAsString">SendMailJob.GetIndicesAsString</see>
		/// method documentation for more information on how MailBee returns indices of a single job's data rows.</para>
		/// <note>
		/// <para>To place failed jobs back into <see cref="P:MailBee.SmtpMail.Smtp.JobsPending">Smtp.JobsPending</see> collection, it's easier to use
		/// <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs">Smtp.RetryFailedJobs</see> method. However, <see cref="M:MailBee.SmtpMail.Smtp.RetryFailedJobs">Smtp.RetryFailedJobs</see> method
		/// cannot be used in the case if the application shuts down after performing mail merge cycle and thus all the information
		/// in the <c>Smtp.JobsXXX</c> collections gets lost.</para>
		/// <para>In this case, the developer may want to get the list of failed data rows and then save it into persistent storage such as a file or a database.
		/// Later, the application starts again, loads this file and gets the list of data rows to process,
		/// and processes them. This scenario can be implemented with <see cref="M:MailBee.SmtpMail.SendMailJobCollection.GetIndicesAsString(System.Data.DataTable,System.String)" /> and
		/// <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)">Smtp.AddJobs</see> methods.</para>
		/// </note>
		/// </remarks>
		/// <example>You can find the example at <see cref="M:MailBee.SmtpMail.Smtp.AddJob(System.String,System.String,MailBee.Mime.EmailAddressCollection,System.Data.DataTable,System.Object,System.Boolean,System.Boolean)" /> topic.</example>
		// Token: 0x06000A4C RID: 2636 RVA: 0x0002F224 File Offset: 0x0002E224
		public string GetIndicesAsString(DataTable mergeTable, string tag)
		{
			if (this.a == null)
			{
				return string.Empty;
			}
			int num;
			if (mergeTable == null && tag == null)
			{
				num = this.a.Count;
			}
			else
			{
				num = 0;
				for (int i = 0; i < this.a.Count; i++)
				{
					if ((mergeTable == null || mergeTable == ((SendMailJob)this.a[i]).MergeTable) && (tag == null || tag == ((SendMailJob)this.a[i]).Tag))
					{
						num++;
					}
				}
			}
			string[] array = new string[num];
			int j = 0;
			int num2 = 0;
			while (j < this.a.Count)
			{
				if ((mergeTable == null || mergeTable == ((SendMailJob)this.a[j]).MergeTable) && (tag == null || tag == ((SendMailJob)this.a[j]).Tag))
				{
					array[num2] = ((SendMailJob)this.a[j]).GetIndicesAsString();
					num2++;
				}
				j++;
			}
			return string.Join(",", array);
		}

		// Token: 0x04000806 RID: 2054
		private ArrayList a;

		// Token: 0x04000807 RID: 2055
		private bool b;

		// Token: 0x04000808 RID: 2056
		private object c;
	}
}
