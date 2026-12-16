using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	// Token: 0x020004F8 RID: 1272
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReportCollection : IEnumerable<Report>
	{
		// Token: 0x06005356 RID: 21334 RVA: 0x0025637B File Offset: 0x0025457B
		public ReportCollection()
		{
			this.O.O_oo0o0_0o. = new Dictionary<string, Report>();
			this.O.O_oo0o0_0o. = true;
		}

		// Token: 0x06005357 RID: 21335 RVA: 0x00256398 File Offset: 0x00254598
		internal void <<EMPTY_NAME>>()
		{
			this.O.O_oo0o0_0o..Clear();
			foreach (DataRow a_ in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Select("[Type] = " + Conversions.ToString(5)))
			{
				Report report = new Report(a_);
				this.O.O_oo0o0_0o..Add(report.Name, report);
			}
		}

		// Token: 0x17001231 RID: 4657
		public Report this[string Name]
		{
			get
			{
				return this.O.O_oo0o0_0o.[Name];
			}
		}

		// Token: 0x06005359 RID: 21337 RVA: 0x00256413 File Offset: 0x00254613
		public IEnumerator<Report> GetEnumerator()
		{
			return (IEnumerator<Report>)this.O.O_oo0o0_0o..Values.GetEnumerator();
		}

		// Token: 0x0600535A RID: 21338 RVA: 0x0025642F File Offset: 0x0025462F
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.O.O_oo0o0_0o..Values.GetEnumerator();
		}

		// Token: 0x04002299 RID: 8857
		private Dictionary<string, Report> <<EMPTY_NAME>>;

		// Token: 0x0400229A RID: 8858
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x0400229B RID: 8859
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x0400229C RID: 8860
		internal bool <<EMPTY_NAME>>;
	}
}
