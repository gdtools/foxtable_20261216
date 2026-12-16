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
	// Token: 0x020003DD RID: 989
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3000 : DropDownForm
	{
		// Token: 0x06003EF9 RID: 16121 RVA: 0x001B32E8 File Offset: 0x001B14E8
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

		// Token: 0x06003EFA RID: 16122 RVA: 0x001B3328 File Offset: 0x001B1528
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

		// Token: 0x06003EFB RID: 16123 RVA: 0x001B3634 File Offset: 0x001B1834
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0oooo.0.;
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x001B363C File Offset: 0x001B183C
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

		// Token: 0x06003EFD RID: 16125 RVA: 0x001B367F File Offset: 0x001B187F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0__.0_0o0OOO.;
		}

		// Token: 0x06003EFE RID: 16126 RVA: 0x001B3688 File Offset: 0x001B1888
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

		// Token: 0x06003EFF RID: 16127 RVA: 0x001B36CB File Offset: 0x001B18CB
		[CompilerGenerated]
		internal virtual CustomCheckedListBox <<EMPTY_NAME>>()
		{
			return this.o_0oooo.0.;
		}

		// Token: 0x06003F00 RID: 16128 RVA: 0x001B36D3 File Offset: 0x001B18D3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CustomCheckedListBox A_0)
		{
			this.o_0oooo.0. = A_0;
		}

		// Token: 0x06003F01 RID: 16129 RVA: 0x001B36DC File Offset: 0x001B18DC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_O0Oo_0oO0.O.;
		}

		// Token: 0x06003F02 RID: 16130 RVA: 0x001B36E4 File Offset: 0x001B18E4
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

		// Token: 0x06003F03 RID: 16131 RVA: 0x001B3727 File Offset: 0x001B1927
		public o\u3000\u3002\u3000()
		{
			base.PostChanges += this.oO0.0_0.;
			this.o_0oooo.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06003F04 RID: 16132 RVA: 0x001B375C File Offset: 0x001B195C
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

		// Token: 0x06003F05 RID: 16133 RVA: 0x001B37B1 File Offset: 0x001B19B1
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.OK;
			base.OwnerControl.CloseDropDown();
		}

		// Token: 0x06003F06 RID: 16134 RVA: 0x001B37C5 File Offset: 0x001B19C5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
			base.OwnerControl.CloseDropDown();
		}

		// Token: 0x06003F07 RID: 16135 RVA: 0x001B37DC File Offset: 0x001B19DC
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

		// Token: 0x04001991 RID: 6545
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001992 RID: 6546
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001993 RID: 6547
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001994 RID: 6548
		[CompilerGenerated]
		private CustomCheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001995 RID: 6549
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
