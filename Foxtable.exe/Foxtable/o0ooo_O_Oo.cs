using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001B4 RID: 436
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0ooo_O_Oo : IEnumerator<Foxtable.WinForm.ListViewGroup>
	{
		// Token: 0x06001549 RID: 5449 RVA: 0x000987E0 File Offset: 0x000969E0
		public o0ooo_O_Oo(ListViewGroupCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Groups = A_0;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000987FD File Offset: 0x000969FD
		public Foxtable.WinForm.ListViewGroup get_Current()
		{
			return new Foxtable.WinForm.ListViewGroup(this.Groups[this.Index]);
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x00098815 File Offset: 0x00096A15
		public object get_Current1()
		{
			return new Foxtable.WinForm.ListViewGroup(this.Groups[this.Index]);
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00098830 File Offset: 0x00096A30
		public bool MoveNext()
		{
			this.Index++;
			return this.Index <= this.Groups.Count - 1;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00098867 File Offset: 0x00096A67
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x00098870 File Offset: 0x00096A70
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00098883 File Offset: 0x00096A83
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400085A RID: 2138
		private ListViewGroupCollection Groups;

		// Token: 0x0400085B RID: 2139
		private int Index;

		// Token: 0x0400085C RID: 2140
		private bool disposedValue;
	}
}
