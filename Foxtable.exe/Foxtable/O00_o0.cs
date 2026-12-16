using System;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001A7 RID: 423
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O00_o0 : WebBrowser
	{
		// Token: 0x060014D6 RID: 5334 RVA: 0x00097176 File Offset: 0x00095376
		public O00_o0()
		{
			base.DocumentCompleted += this.o0o.O.;
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x00097190 File Offset: 0x00095390
		private void <<EMPTY_NAME>>()
		{
			object objectValue = RuntimeHelpers.GetObjectValue(base.ActiveXInstance);
			object value = Missing.Value;
			object[] args = new object[]
			{
				24,
				2,
				RuntimeHelpers.GetObjectValue(value),
				RuntimeHelpers.GetObjectValue(value)
			};
			objectValue.GetType().InvokeMember("ExecWB", BindingFlags.InvokeMethod, null, RuntimeHelpers.GetObjectValue(objectValue), args);
			this.o00._0oO. = !this.o00._0oO.;
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x00097208 File Offset: 0x00095408
		internal bool <<EMPTY_NAME>>()
		{
			return this.o0o.O.;
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x00097210 File Offset: 0x00095410
		internal void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0o.O. = A_0;
			if (this.o00._0oO.() && (this.o0o.O. ^ this.o00._0oO.))
			{
				this.o0o.O.();
			}
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00097238 File Offset: 0x00095438
		public void <<EMPTY_NAME>>()
		{
			if (this.o00._0oO.())
			{
				object objectValue = RuntimeHelpers.GetObjectValue(base.ActiveXInstance);
				object value = Missing.Value;
				object[] args = new object[]
				{
					3,
					2,
					RuntimeHelpers.GetObjectValue(value),
					RuntimeHelpers.GetObjectValue(value)
				};
				objectValue.GetType().InvokeMember("ExecWB", BindingFlags.InvokeMethod, null, RuntimeHelpers.GetObjectValue(objectValue), args);
			}
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x000972A8 File Offset: 0x000954A8
		public void <<EMPTY_NAME>>()
		{
			if (this.o00._0oO.())
			{
				object objectValue = RuntimeHelpers.GetObjectValue(base.ActiveXInstance);
				object value = Missing.Value;
				object[] args = new object[]
				{
					6,
					6,
					RuntimeHelpers.GetObjectValue(value),
					RuntimeHelpers.GetObjectValue(value)
				};
				objectValue.GetType().InvokeMember("ExecWB", BindingFlags.InvokeMethod, null, RuntimeHelpers.GetObjectValue(objectValue), args);
			}
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x00097318 File Offset: 0x00095518
		internal Workbook <<EMPTY_NAME>>()
		{
			if (this.o00._0oO.())
			{
				string text = base.DocumentTitle.ToLower();
				if (text.EndsWith(".xls") || text.EndsWith(".xlsx"))
				{
					return (Workbook)NewLateBinding.LateGet(RuntimeHelpers.GetObjectValue(base.ActiveXInstance), null, "Document", new object[0], null, null, null);
				}
				if (text.EndsWith(".doc") || text.EndsWith(".docx"))
				{
					return (Workbook)((Document)NewLateBinding.LateGet(RuntimeHelpers.GetObjectValue(base.ActiveXInstance), null, "Document", new object[0], null, null, null));
				}
			}
			return null;
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x000973C6 File Offset: 0x000955C6
		private void <<EMPTY_NAME>>(object A_0, WebBrowserDocumentCompletedEventArgs A_1)
		{
			if (this.o00._0oO.() && (this.o0o.O. ^ this.o00._0oO.))
			{
				this.o0o.O.();
			}
		}

		// Token: 0x060014DE RID: 5342 RVA: 0x000973E8 File Offset: 0x000955E8
		internal bool <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(base.DocumentTitle, "", true) > 0)
			{
				string text = base.DocumentTitle.ToLower();
				if (text.EndsWith(".xls") || text.EndsWith(".xlsx") || text.EndsWith(".doc") || text.EndsWith(".docx"))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0400083E RID: 2110
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400083F RID: 2111
		private bool <<EMPTY_NAME>>;
	}
}
