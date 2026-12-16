using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003ED RID: 1005
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3000 : DropDownForm
	{
		// Token: 0x06004166 RID: 16742 RVA: 0x001D8874 File Offset: 0x001D6A74
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.O0_OO_O__0. != null)
				{
					this.o.O0_OO_O__0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x001D88B4 File Offset: 0x001D6AB4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_0oooo.0.(new C1Button());
			this.O0__.0_0o0OOO.(new C1Button());
			this.o_0oooo.0.(new CustomCheckedListBox());
			this.OO_O0Oo_0oO0.O.(new C1Button());
			((ISupportInitialize)this.OoO.0Oo.()).BeginInit();
			((ISupportInitialize)this.oo.00o.()).BeginInit();
			((ISupportInitialize)this.O0__o0o.OO000O.()).BeginInit();
			base.SuspendLayout();
			this.OoO.0Oo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.OoO.0Oo.().Location = new Point(90, 202);
			this.OoO.0Oo.().Name = "btnOK";
			this.OoO.0Oo.().Size = new Size(46, 21);
			this.OoO.0Oo.().TabIndex = 1;
			this.OoO.0Oo.().Text = "确定";
			this.OoO.0Oo.().UseVisualStyleBackColor = true;
			this.oo.00o.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.oo.00o.().DialogResult = DialogResult.Cancel;
			this.oo.00o.().Location = new Point(140, 202);
			this.oo.00o.().Name = "btnCancel";
			this.oo.00o.().Size = new Size(46, 21);
			this.oo.00o.().TabIndex = 2;
			this.oo.00o.().Text = "取消";
			this.oo.00o.().UseVisualStyleBackColor = true;
			this.o_0oooo.0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.o_0oooo.0.().CheckOnClick = true;
			this.o_0oooo.0.().FormattingEnabled = true;
			this.o_0oooo.0.().Location = new Point(2, 3);
			this.o_0oooo.0.().Name = "CheckedListBox";
			this.o_0oooo.0.().SelectedValue2 = null;
			this.o_0oooo.0.().Separator = ",";
			this.o_0oooo.0.().Size = new Size(185, 164);
			this.o_0oooo.0.().TabIndex = 0;
			this.o_0oooo.0.().Value = "";
			this.O0__o0o.OO000O.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.O0__o0o.OO000O.().Location = new Point(2, 202);
			this.O0__o0o.OO000O.().Name = "btnSelectAll";
			this.O0__o0o.OO000O.().Size = new Size(46, 21);
			this.O0__o0o.OO000O.().TabIndex = 3;
			this.O0__o0o.OO000O.().Text = "全选";
			this.O0__o0o.OO000O.().UseVisualStyleBackColor = true;
			base.AcceptButton = this.OoO.0Oo.();
			base.AutoScaleMode = AutoScaleMode.None;
			base.CancelButton = this.oo.00o.();
			base.ClientSize = new Size(187, 224);
			base.Controls.Add(this.O0__o0o.OO000O.());
			base.Controls.Add(this.o_0oooo.0.());
			base.Controls.Add(this.oo.00o.());
			base.Controls.Add(this.OoO.0Oo.());
			base.Name = "frmMultiValueEditor";
			this.Text = "frmMultiValue";
			((ISupportInitialize)this.OoO.0Oo.()).EndInit();
			((ISupportInitialize)this.oo.00o.()).EndInit();
			((ISupportInitialize)this.O0__o0o.OO000O.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x001D8BC0 File Offset: 0x001D6DC0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0oooo.0.;
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x001D8BC8 File Offset: 0x001D6DC8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.00o.);
			C1Button c1Button = this.o_0oooo.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0oooo.0. = A_0;
			c1Button = this.o_0oooo.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x001D8C0B File Offset: 0x001D6E0B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0__.0_0o0OOO.;
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x001D8C14 File Offset: 0x001D6E14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0__o0o.OO000O.);
			C1Button o0__.0_0o0OOO. = this.O0__.0_0o0OOO.;
			if (o0__.0_0o0OOO. != null)
			{
				o0__.0_0o0OOO..Click -= value;
			}
			this.O0__.0_0o0OOO. = A_0;
			o0__.0_0o0OOO. = this.O0__.0_0o0OOO.;
			if (o0__.0_0o0OOO. != null)
			{
				o0__.0_0o0OOO..Click += value;
			}
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x001D8C57 File Offset: 0x001D6E57
		[CompilerGenerated]
		internal virtual CustomCheckedListBox <<EMPTY_NAME>>()
		{
			return this.o_0oooo.0.;
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x001D8C5F File Offset: 0x001D6E5F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CustomCheckedListBox A_0)
		{
			this.o_0oooo.0. = A_0;
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x001D8C68 File Offset: 0x001D6E68
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_O0Oo_0oO0.O.;
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x001D8C70 File Offset: 0x001D6E70
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OoO.0Oo.);
			C1Button oo_O0Oo_0oO0.O. = this.OO_O0Oo_0oO0.O.;
			if (oo_O0Oo_0oO0.O. != null)
			{
				oo_O0Oo_0oO0.O..Click -= value;
			}
			this.OO_O0Oo_0oO0.O. = A_0;
			oo_O0Oo_0oO0.O. = this.OO_O0Oo_0oO0.O.;
			if (oo_O0Oo_0oO0.O. != null)
			{
				oo_O0Oo_0oO0.O..Click += value;
			}
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x001D8CB3 File Offset: 0x001D6EB3
		public o\u3000\u3002\u3000()
		{
			base.PostChanges += this.oO0.0_0.;
			this.o_0oooo.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x001D8CE8 File Offset: 0x001D6EE8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DialogResult == DialogResult.OK)
			{
				base.OwnerControl.Value = this.o_0oooo.0.().Value;
				if (base.OwnerControl.DataBindings.Count > 0)
				{
					base.OwnerControl.DataBindings[0].WriteValue();
				}
			}
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x001D8D3D File Offset: 0x001D6F3D
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.OK;
			base.OwnerControl.CloseDropDown();
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x001D8D51 File Offset: 0x001D6F51
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
			base.OwnerControl.CloseDropDown();
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x001D8D68 File Offset: 0x001D6F68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.OwnerControl.Select();
			int num = 0;
			int num2 = this.o_0oooo.0.().Items.Count - 1;
			for (int i = 0; i <= num2; i++)
			{
				if (this.o_0oooo.0.().GetItemChecked(i))
				{
					num++;
				}
			}
			bool value = num != this.o_0oooo.0.().Items.Count;
			int num3 = this.o_0oooo.0.().Items.Count - 1;
			for (int j = 0; j <= num3; j++)
			{
				this.o_0oooo.0.().SetItemChecked(j, value);
			}
		}

		// Token: 0x04001A61 RID: 6753
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001A62 RID: 6754
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001A63 RID: 6755
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001A64 RID: 6756
		[CompilerGenerated]
		private CustomCheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001A65 RID: 6757
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
