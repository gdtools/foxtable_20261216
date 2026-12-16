using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000061 RID: 97
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3000\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x06000328 RID: 808 RVA: 0x000094C4 File Offset: 0x000076C4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO_00_O.0oo0_o. != null)
				{
					this.oO_00_O.0oo0_o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00009504 File Offset: 0x00007704
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O.O0_OoO__ooO.(new C1TextBox());
			this.O.O0_OoO__ooO.(new CheckedListBox());
			this.O.O0_OoO__ooO.(new C1Button());
			this.o__.oO0OOo.(new C1Button());
			((ISupportInitialize)this.O.O0_OoO__ooO.()).BeginInit();
			((ISupportInitialize)this.o__.oO0OOo.()).BeginInit();
			((ISupportInitialize)this.O.O0_OoO__ooO.()).BeginInit();
			base.SuspendLayout();
			this.O.O0_OoO__ooO.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.O.O0_OoO__ooO.().Location = new Point(12, 16);
			this.O.O0_OoO__ooO.().Name = "TextBox1";
			this.O.O0_OoO__ooO.().Size = new Size(415, 19);
			this.O.O0_OoO__ooO.().TabIndex = 0;
			this.O.O0_OoO__ooO.().Tag = null;
			this.O.O0_OoO__ooO.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O.O0_OoO__ooO.().CheckOnClick = true;
			this.O.O0_OoO__ooO.().FormattingEnabled = true;
			this.O.O0_OoO__ooO.().IntegralHeight = false;
			this.O.O0_OoO__ooO.().Location = new Point(12, 43);
			this.O.O0_OoO__ooO.().Name = "CheckedListBox1";
			this.O.O0_OoO__ooO.().Size = new Size(415, 268);
			this.O.O0_OoO__ooO.().TabIndex = 1;
			this.o__.oO0OOo.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o__.oO0OOo.().Location = new Point(271, 324);
			this.o__.oO0OOo.().Name = "Button1";
			this.o__.oO0OOo.().Size = new Size(75, 23);
			this.o__.oO0OOo.().TabIndex = 2;
			this.o__.oO0OOo.().Text = "确定";
			this.o__.oO0OOo.().UseVisualStyleBackColor = true;
			this.O.O0_OoO__ooO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.O.O0_OoO__ooO.().Location = new Point(352, 324);
			this.O.O0_OoO__ooO.().Name = "Button2";
			this.O.O0_OoO__ooO.().Size = new Size(75, 23);
			this.O.O0_OoO__ooO.().TabIndex = 3;
			this.O.O0_OoO__ooO.().Text = "取消";
			this.O.O0_OoO__ooO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(439, 355);
			base.Controls.Add(this.O.O0_OoO__ooO.());
			base.Controls.Add(this.o__.oO0OOo.());
			base.Controls.Add(this.O.O0_OoO__ooO.());
			base.Controls.Add(this.O.O0_OoO__ooO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frmColumnsSelector";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "选择列";
			((ISupportInitialize)this.O.O0_OoO__ooO.()).EndInit();
			((ISupportInitialize)this.o__.oO0OOo.()).EndInit();
			((ISupportInitialize)this.O.O0_OoO__ooO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000097FB File Offset: 0x000079FB
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO_00_O.0oo0_o.;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00009803 File Offset: 0x00007A03
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO_00_O.0oo0_o. = A_0;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000980C File Offset: 0x00007A0C
		[CompilerGenerated]
		internal virtual CheckedListBox <<EMPTY_NAME>>()
		{
			return this.oO_00_O.0oo0_o.;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00009814 File Offset: 0x00007A14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(CheckedListBox A_0)
		{
			ItemCheckEventHandler value = new ItemCheckEventHandler(this.oO0_00o.O.);
			CheckedListBox checkedListBox = this.oO_00_O.0oo0_o.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck -= value;
			}
			this.oO_00_O.0oo0_o. = A_0;
			checkedListBox = this.oO_00_O.0oo0_o.;
			if (checkedListBox != null)
			{
				checkedListBox.ItemCheck += value;
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00009857 File Offset: 0x00007A57
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.O0_OoO__ooO.;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00009860 File Offset: 0x00007A60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO0_00o.O.);
			C1Button o.O0_OoO__ooO. = this.O.O0_OoO__ooO.;
			if (o.O0_OoO__ooO. != null)
			{
				o.O0_OoO__ooO..Click -= value;
			}
			this.O.O0_OoO__ooO. = A_0;
			o.O0_OoO__ooO. = this.O.O0_OoO__ooO.;
			if (o.O0_OoO__ooO. != null)
			{
				o.O0_OoO__ooO..Click += value;
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000098A3 File Offset: 0x00007AA3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO_.oO_0o0.;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x000098AC File Offset: 0x00007AAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_0o_o_0.O.);
			C1Button ooo_.oO_0o0. = this.OOO_.oO_0o0.;
			if (ooo_.oO_0o0. != null)
			{
				ooo_.oO_0o0..Click -= value;
			}
			this.OOO_.oO_0o0. = A_0;
			ooo_.oO_0o0. = this.OOO_.oO_0o0.;
			if (ooo_.oO_0o0. != null)
			{
				ooo_.oO_0o0..Click += value;
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000098F0 File Offset: 0x00007AF0
		public o\u3000\u3002\u3002\u3000\u3000\u3002\u3000\u3000\u3000\u3002\u3000\u3002(Table A_0, string A_1)
		{
			base.FormClosed += this.oO0_00o.O.;
			this.O.O0_OoO__ooO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			List<string> list = new List<string>();
			this.oO_00_O.0oo0_o. = A_0;
			if (Operators.CompareString(A_1, "", true) > 0)
			{
				list.AddRange(A_1.Split(new char[]
				{
					'|'
				}));
			}
			try
			{
				foreach (Col col in A_0.Cols)
				{
					this.O.O0_OoO__ooO.().Items.Add(col.Name);
					if (list.Contains(col.Name))
					{
						this.O.O0_OoO__ooO.().SetItemChecked(this.O.O0_OoO__ooO.().Items.Count - 1, true);
					}
				}
			}
			finally
			{
				IEnumerator<Col> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			for (int i = list.Count - 1; i >= 0; i += -1)
			{
				if (!A_0.Cols.Contains(list[i]))
				{
					list.RemoveAt(i);
				}
			}
			if (list.Count > 0)
			{
				string text = string.Join("|", list.ToArray());
				this.oO_00_O.0oo0_o. = text.Trim(new char[]
				{
					'|'
				});
				this.O.O0_OoO__ooO.().Value = this.oO_00_O.0oo0_o.;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00009A5C File Offset: 0x00007C5C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00009A65 File Offset: 0x00007C65
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO_00_O.0oo0_o. = this.O.O0_OoO__ooO.().Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00009A80 File Offset: 0x00007C80
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			List<string> list = new List<string>();
			if (Operators.CompareString(this.O.O0_OoO__ooO.().Text, "", true) > 0)
			{
				list.AddRange(this.O.O0_OoO__ooO.().Text.Split(new char[]
				{
					'|'
				}));
			}
			string item = this.O.O0_OoO__ooO.().Items[A_1.Index].ToString();
			if (A_1.NewValue == CheckState.Checked)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
			else if (list.Contains(item))
			{
				list.Remove(item);
			}
			this.O.O0_OoO__ooO.().Value = string.Join("|", list.ToArray());
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00009B30 File Offset: 0x00007D30
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400008A RID: 138
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400008B RID: 139
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400008C RID: 140
		[CompilerGenerated]
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x0400008D RID: 141
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400008E RID: 142
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400008F RID: 143
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000090 RID: 144
		internal string <<EMPTY_NAME>>;
	}
}
