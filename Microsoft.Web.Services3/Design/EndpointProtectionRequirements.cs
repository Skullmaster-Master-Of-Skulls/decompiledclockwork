using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x0200011C RID: 284
	public class EndpointProtectionRequirements
	{
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x000274E8 File Offset: 0x000264E8
		public MessageProtectionRequirements Request
		{
			get
			{
				return this.defaultOperation.Request;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x000274F5 File Offset: 0x000264F5
		public MessageProtectionRequirements Response
		{
			get
			{
				return this.defaultOperation.Response;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00027502 File Offset: 0x00026502
		public MessageProtectionRequirements Fault
		{
			get
			{
				return this.defaultOperation.Fault;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0002750F File Offset: 0x0002650F
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x00027517 File Offset: 0x00026517
		public OperationProtectionRequirements DefaultOperation
		{
			get
			{
				return this.defaultOperation;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.defaultOperation = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0002752E File Offset: 0x0002652E
		public IDictionary<string, OperationProtectionRequirements> Operations
		{
			get
			{
				return this.operations;
			}
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00027536 File Offset: 0x00026536
		public EndpointProtectionRequirements()
		{
			this.defaultOperation = new OperationProtectionRequirements();
			this.operations = new Dictionary<string, OperationProtectionRequirements>();
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00027554 File Offset: 0x00026554
		public EndpointProtectionRequirements(EndpointProtectionRequirements other)
		{
			if (other == null)
			{
				throw new ArgumentNullException("other");
			}
			this.defaultOperation = new OperationProtectionRequirements(other.defaultOperation);
			this.operations = new Dictionary<string, OperationProtectionRequirements>();
			foreach (string text in other.operations.Keys)
			{
				this.operations[text] = new OperationProtectionRequirements(other.operations[text]);
			}
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x000275F4 File Offset: 0x000265F4
		public void WriteInnerXml(XmlWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.defaultOperation.WriteElements(writer, "protection", null);
			foreach (string text in this.operations.Keys)
			{
				this.operations[text].WriteElements(writer, "protection", text);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00027680 File Offset: 0x00026680
		public void ReadInnerXml(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			bool flag = false;
			while (reader.MoveToContent() == XmlNodeType.Element && reader.Name == "protection")
			{
				OperationProtectionRequirements operationProtectionRequirements = new OperationProtectionRequirements();
				string text;
				operationProtectionRequirements.ReadElements(reader, "protection", out text);
				if (text == null)
				{
					if (flag)
					{
						throw new FormatException("More than one <protection> elements without the 'requestAction' attribute specified. Only one 'protection' element without the request action is allowed.");
					}
					this.defaultOperation = operationProtectionRequirements;
					flag = true;
				}
				else
				{
					if (this.operations.ContainsKey(text))
					{
						throw new FormatException(string.Format(CultureInfo.CurrentCulture, "More than one <protection> elements with the 'requestAction' attribute value of '{0}' specified. Only one 'protection' element per request action is allowed.", new object[] { text }));
					}
					this.operations[text] = operationProtectionRequirements;
				}
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002772C File Offset: 0x0002672C
		internal OperationProtectionRequirements GetRequirementsForRequest(SoapEnvelope envelope)
		{
			if (envelope == null)
			{
				throw new ArgumentNullException("envelope");
			}
			string text = (string)envelope.Context.Addressing.Action;
			OperationProtectionRequirements operationProtectionRequirements;
			if (text != null && this.operations.TryGetValue(text, out operationProtectionRequirements) && operationProtectionRequirements != null)
			{
				return operationProtectionRequirements;
			}
			return this.defaultOperation;
		}

		// Token: 0x0400068C RID: 1676
		private OperationProtectionRequirements defaultOperation;

		// Token: 0x0400068D RID: 1677
		private Dictionary<string, OperationProtectionRequirements> operations;
	}
}
