using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.XLS
{
	// Token: 0x020004E5 RID: 1253
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReportCollection : IEnumerable<Report>
	{
		// Token: 0x0600506C RID: 20588 RVA: 0x002194C3 File Offset: 0x002176C3
		public ReportCollection()
		{
			this.O.O_oo0o0_0o. = new Dictionary<string, Report>();
			this.O.O_oo0o0_0o. = true;
		}

		// Token: 0x0600506D RID: 20589 RVA: 0x002194E0 File Offset: 0x002176E0
		internal void <<EMPTY_NAME>>()
		{
			this.O.O_oo0o0_0o..Clear();
			foreach (DataRow a_ in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Select("[Type] = " + Conversions.ToString(5)))
			{
				Report report = new Report(a_);
				this.O.O_oo0o0_0o..Add(report.Name, report);
			}
		}

		// Token: 0x1700122C RID: 4652
		public Report this[string Name]
		{
			get
			{
				return this.O.O_oo0o0_0o.[Name];
			}
		}

		// Token: 0x0600506F RID: 20591 RVA: 0x0021955B File Offset: 0x0021775B
		public IEnumerator<Report> GetEnumerator()
		{
			return (IEnumerator<Report>)this.O.O_oo0o0_0o..Values.GetEnumerator();
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x00219577 File Offset: 0x00217777
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.O.O_oo0o0_0o..Values.GetEnumerator();
		}

		// Token: 0x040021A7 RID: 8615
		private Dictionary<string, Report> <<EMPTY_NAME>>;

		// Token: 0x040021A8 RID: 8616
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x040021A9 RID: 8617
		private Assembly <<EMPTY_NAME>>;

		// Token: 0x040021AA RID: 8618
		internal bool <<EMPTY_NAME>>;
	}
}
