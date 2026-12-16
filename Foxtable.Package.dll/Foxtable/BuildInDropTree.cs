using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000074 RID: 116
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BuildInDropTree : C1DropDownControl
	{
		// Token: 0x060003FB RID: 1019 RVA: 0x0000DF5C File Offset: 0x0000C15C
		public BuildInDropTree(string A_0, string A_1, bool A_2 = true)
		{
			base.DropDownClosed += this.o_O.o_.;
			base.DropDownOpened += this.o_O.o_.;
			base.KeyDown += this.o_O.o_.;
			base.KeyPress += this.o_O.o_.;
			base.BeforeDropDownOpen += this.o_O.o_.;
			this.o_o__o_0.0. = true;
			this.ShowUpDownButtons = false;
			this.DataType = typeof(string);
			this.o_o__o_0.0. = new oO0(A_0, A_1, A_2);
			this.DropDownForm = this.o_o__o_0.0.;
			base.VisualStyle = VisualStyle.System;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000E008 File Offset: 0x0000C208
		internal BuildInDropTree(string A_0, string A_1, string A_2, string A_3, char A_4, string A_5, string A_6) : this(OO_00oOO.DataTables[A_0], A_1, A_2, A_3, A_4, A_5, A_6)
		{
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000E028 File Offset: 0x0000C228
		internal BuildInDropTree(DataTable A_0, string A_1, string A_2, string A_3, char A_4, string A_5, string A_6)
		{
			base.DropDownClosed += this.o_O.o_.;
			base.DropDownOpened += this.o_O.o_.;
			base.KeyDown += this.o_O.o_.;
			base.KeyPress += this.o_O.o_.;
			base.BeforeDropDownOpen += this.o_O.o_.;
			this.o_o__o_0.0. = true;
			this.ShowUpDownButtons = false;
			this.DataType = typeof(string);
			this.o_o__o_0.0. = new oO0(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
			this.DropDownForm = this.o_o__o_0.0.;
			base.VisualStyle = VisualStyle.System;
		}

		// Token: 0x17000126 RID: 294
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x0000E0DC File Offset: 0x0000C2DC
		internal Row Row
		{
			set
			{
				this.o_o__o_0.0..oOOo.oo0O. = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000E0EA File Offset: 0x0000C2EA
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x0000E0F2 File Offset: 0x0000C2F2
		public bool AllowEditValue
		{
			get
			{
				return this.o_o__o_0.0.;
			}
			set
			{
				this.o_o__o_0.0. = value;
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000E0FB File Offset: 0x0000C2FB
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			this.o_o__o_0.0..oo0.0. = false;
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000E109 File Offset: 0x0000C309
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o__o_0.0..o0ooo.0.().SelectedNode = null;
			this.o_o__o_0.0..oo0.0. = true;
			this.o_o__o_0.0..Owner = null;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000E134 File Offset: 0x0000C334
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (!this.AllowEditValue && A_1.KeyCode == Keys.Delete)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000E156 File Offset: 0x0000C356
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.AllowEditValue)
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000E16E File Offset: 0x0000C36E
		private void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			this.o_o__o_0.0..o0ooo.0.().Font = this.Font;
		}

		// Token: 0x040000D9 RID: 217
		internal oO0 <<EMPTY_NAME>>;

		// Token: 0x040000DA RID: 218
		private bool <<EMPTY_NAME>>;
	}
}
