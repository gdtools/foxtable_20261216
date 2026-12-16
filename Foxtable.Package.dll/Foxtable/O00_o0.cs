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
	// Token: 0x0200019A RID: 410
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O00_o0 : WebBrowser
	{
		// Token: 0x06001387 RID: 4999 RVA: 0x0007ED4E File Offset: 0x0007CF4E
		public O00_o0()
		{
			base.DocumentCompleted += this.o0o.O.;
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x0007ED68 File Offset: 0x0007CF68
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

		// Token: 0x06001389 RID: 5001 RVA: 0x0007EDE0 File Offset: 0x0007CFE0
		internal bool <<EMPTY_NAME>>()
		{
			return this.o0o.O.;
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0007EDE8 File Offset: 0x0007CFE8
		internal void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0o.O. = A_0;
			if (this.o00._0oO.() && (this.o0o.O. ^ this.o00._0oO.))
			{
				this.o0o.O.();
			}
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0007EE10 File Offset: 0x0007D010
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

		// Token: 0x0600138C RID: 5004 RVA: 0x0007EE80 File Offset: 0x0007D080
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

		// Token: 0x0600138D RID: 5005 RVA: 0x0007EEF0 File Offset: 0x0007D0F0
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

		// Token: 0x0600138E RID: 5006 RVA: 0x0007EF9E File Offset: 0x0007D19E
		private void <<EMPTY_NAME>>(object A_0, WebBrowserDocumentCompletedEventArgs A_1)
		{
			if (this.o00._0oO.() && (this.o0o.O. ^ this.o00._0oO.))
			{
				this.o0o.O.();
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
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

		// Token: 0x040007B1 RID: 1969
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040007B2 RID: 1970
		private bool <<EMPTY_NAME>>;
	}
}
