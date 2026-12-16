using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000300 RID: 768
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DragColumnEventArgs
	{
		// Token: 0x060029BC RID: 10684 RVA: 0x0012B3D8 File Offset: 0x001295D8
		public DragColumnEventArgs(Table A_0, int A_1, int A_2, int A_3)
		{
			this.oO0OOO.O0_0. = A_0;
			this.oo_0Oo0.o0O. = A_1;
			this.oo__oOO0O.__00. = A_2;
			this.O0O._oO0_O. = A_3;
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060029BD RID: 10685 RVA: 0x0012B3FD File Offset: 0x001295FD
		public Table Table
		{
			get
			{
				return this.oO0OOO.O0_0.;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x060029BE RID: 10686 RVA: 0x0012B405 File Offset: 0x00129605
		public int c1
		{
			get
			{
				return this.oo_0Oo0.o0O.;
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x060029BF RID: 10687 RVA: 0x0012B40D File Offset: 0x0012960D
		public int c2
		{
			get
			{
				return this.oo__oOO0O.__00.;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x060029C0 RID: 10688 RVA: 0x0012B415 File Offset: 0x00129615
		// (set) Token: 0x060029C1 RID: 10689 RVA: 0x0012B41D File Offset: 0x0012961D
		public int Position
		{
			get
			{
				return this.O0O._oO0_O.;
			}
			set
			{
				this.O0O._oO0_O. = value;
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x060029C2 RID: 10690 RVA: 0x0012B426 File Offset: 0x00129626
		// (set) Token: 0x060029C3 RID: 10691 RVA: 0x0012B42E File Offset: 0x0012962E
		public bool Cancel
		{
			get
			{
				return this.oO0OOO.O0_0.;
			}
			set
			{
				this.oO0OOO.O0_0. = value;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x060029C4 RID: 10692 RVA: 0x0012B437 File Offset: 0x00129637
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001142 RID: 4418
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001143 RID: 4419
		private int <<EMPTY_NAME>>;

		// Token: 0x04001144 RID: 4420
		private int <<EMPTY_NAME>>;

		// Token: 0x04001145 RID: 4421
		private int <<EMPTY_NAME>>;

		// Token: 0x04001146 RID: 4422
		private bool <<EMPTY_NAME>>;
	}
}
