using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020001A7 RID: 423
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0ooo_O_Oo : IEnumerator<Foxtable.WinForm.ListViewGroup>
	{
		// Token: 0x060013FA RID: 5114 RVA: 0x000803B8 File Offset: 0x0007E5B8
		public o0ooo_O_Oo(ListViewGroupCollection A_0)
		{
			this.Index = -1;
			this.disposedValue = false;
			this.Groups = A_0;
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x000803D5 File Offset: 0x0007E5D5
		public Foxtable.WinForm.ListViewGroup get_Current()
		{
			return new Foxtable.WinForm.ListViewGroup(this.Groups[this.Index]);
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x000803ED File Offset: 0x0007E5ED
		public object get_Current1()
		{
			return new Foxtable.WinForm.ListViewGroup(this.Groups[this.Index]);
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x00080408 File Offset: 0x0007E608
		public bool MoveNext()
		{
			this.Index++;
			return this.Index <= this.Groups.Count - 1;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0008043F File Offset: 0x0007E63F
		public void Reset()
		{
			this.Index = -1;
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00080448 File Offset: 0x0007E648
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
			}
			this.disposedValue = true;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0008045B File Offset: 0x0007E65B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x040007CD RID: 1997
		private ListViewGroupCollection Groups;

		// Token: 0x040007CE RID: 1998
		private int Index;

		// Token: 0x040007CF RID: 1999
		private bool disposedValue;
	}
}
