using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000081 RID: 129
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class BuildInDropTree : C1DropDownControl
	{
		// Token: 0x060004D2 RID: 1234 RVA: 0x00020A6C File Offset: 0x0001EC6C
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

		// Token: 0x060004D3 RID: 1235 RVA: 0x00020B18 File Offset: 0x0001ED18
		internal BuildInDropTree(string A_0, string A_1, string A_2, string A_3, char A_4, string A_5, string A_6) : this(OO_00oOO.DataTables[A_0], A_1, A_2, A_3, A_4, A_5, A_6)
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00020B38 File Offset: 0x0001ED38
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

		// Token: 0x17000127 RID: 295
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00020BEC File Offset: 0x0001EDEC
		internal Row Row
		{
			set
			{
				this.o_o__o_0.0..oOOo.oo0O. = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00020BFA File Offset: 0x0001EDFA
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00020C02 File Offset: 0x0001EE02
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

		// Token: 0x060004D8 RID: 1240 RVA: 0x00020C0B File Offset: 0x0001EE0B
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			this.o_o__o_0.0..oo0.0. = false;
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00020C19 File Offset: 0x0001EE19
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o__o_0.0..o0ooo.0.().SelectedNode = null;
			this.o_o__o_0.0..oo0.0. = true;
			this.o_o__o_0.0..Owner = null;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00020C44 File Offset: 0x0001EE44
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (!this.AllowEditValue && A_1.KeyCode == Keys.Delete)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00020C66 File Offset: 0x0001EE66
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.AllowEditValue)
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00020C7E File Offset: 0x0001EE7E
		private void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			this.o_o__o_0.0..o0ooo.0.().Font = this.Font;
		}

		// Token: 0x04000144 RID: 324
		internal oO0 <<EMPTY_NAME>>;

		// Token: 0x04000145 RID: 325
		private bool <<EMPTY_NAME>>;
	}
}
